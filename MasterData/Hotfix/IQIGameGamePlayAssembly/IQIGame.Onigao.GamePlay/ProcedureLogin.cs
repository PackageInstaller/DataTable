using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class ProcedureLogin : ProcedureBase
{
	public override async void OnEnter()
	{
		Singleton<RedDotManager>.Instance.Init();
		if (ProcedureGame.enterMode == EnterGameType.Login)
		{
			await Singleton<LoginModule>.Instance.ShowLoginView();
			await Singleton<LoginModule>.Instance.LoadLoginBulletinsAsync();
			LoginResponseGetBulletins currentLoginBulletins = Singleton<LoginModule>.Instance.CurrentLoginBulletins;
			if (currentLoginBulletins != null && currentLoginBulletins.data?.bulletins?.Count > 0 && await ManagerCenter.UI.ShowWindowAsync<UIBulletins>())
			{
				UIBulletins interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIBulletins>();
				if (interactTaskUI != null)
				{
					await interactTaskUI.AwaitOperation();
				}
			}
			if (Singleton<SDKModule>.Instance.IsSDKMode())
			{
				Singleton<SDKModule>.Instance.StartLogin();
			}
		}
		else
		{
			ChangeState<ProcedureGame>();
		}
	}

	public override void OnLeave()
	{
		Singleton<LoginModule>.Instance.ClearLoginBulletins();
		ManagerCenter.UI.CloseWindow<UIBulletins>();
		Singleton<LoginModule>.Instance.HideUILogin();
		ManagerCenter.UI.CloseWindow<UIRoleCreate>();
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}
}
