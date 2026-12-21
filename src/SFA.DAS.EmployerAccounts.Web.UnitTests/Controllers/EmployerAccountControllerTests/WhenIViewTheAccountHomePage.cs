using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SFA.DAS.EmployerAccounts.Queries.GetTaskSummary;
using SFA.DAS.EmployerAccounts.Web.RouteValues;
using SFA.DAS.Encoding;

namespace SFA.DAS.EmployerAccounts.Web.UnitTests.Controllers.EmployerAccountControllerTests;

public class WhenIViewTheAccountHomePage
{
    [Test]
    public void Then_The_Home_Page_Has_A_Separate_Route_And_Requires_Account_Access()
    {
        var action = typeof(EmployerAccountController).GetMethod(nameof(EmployerAccountController.Home));
        var route = action.GetCustomAttribute<RouteAttribute>();

        route.Template.Should().Be("{HashedAccountId}/home");
        route.Name.Should().Be(RouteNames.EmployerAccountHome);
        action.GetCustomAttribute<AuthorizeAttribute>().Policy.Should().Be(PolicyNames.HasEmployerViewerTransactorOwnerAccount);
    }

    [Test, MoqAutoData]
    public async Task Then_The_Task_Summary_For_The_Account_Is_Returned(
        string hashedAccountId,
        long accountId,
        GetTaskSummaryResponse response,
        [Frozen] Mock<IEncodingService> encodingService,
        [Frozen] Mock<IMediator> mediator,
        [NoAutoProperties] EmployerAccountController controller)
    {
        // Arrange
        encodingService.Setup(x => x.Decode(hashedAccountId, EncodingType.AccountId)).Returns(accountId);
        mediator.Setup(x => x.Send(It.Is<GetTaskSummaryQuery>(q => q.AccountId == accountId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await controller.Home(hashedAccountId);

        // Assert
        var view = result.Should().BeOfType<ViewResult>().Subject;
        var model = view.Model.Should().BeOfType<OrchestratorResponse<TaskSummary>>().Subject;
        model.Data.Should().BeSameAs(response.TaskSummary);
        mediator.Verify(x => x.Send(It.IsAny<GetTaskSummaryQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        mediator.VerifyNoOtherCalls();
    }
}
