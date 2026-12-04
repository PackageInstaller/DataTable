using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;
using IQIGame.Rendering;

namespace IQIGame.Onigao.GamePlay;

public class ProcedureLaunch : ProcedureBase
{
	public override void OnEnter()
	{
		Process().Forget();
	}

	private async UniTaskVoid Process()
	{
		GameRenderLOD.SetResolution(1080);
		Singleton<SettingModule>.Instance.Initialize();
		Singleton<GameCmdModule>.Instance.InitModule();
		UpdateUIMgr.ShowInfo(UpdateUIMgr.i18nAset.Info_SdkInit);
		await UniTask.DelayFrame(1);
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			Singleton<SDKModule>.Instance.InitSDKCallBack();
		}
		CGameNetHandler.Instance.Init();
		Singleton<NetManager>.Instance.CreateNetworkChannel("Game", 15, 1, 1000000);
		Singleton<NetManager>.Instance.CreateNetworkChannel("Logic", 15, 1000001, 2000000);
		ChangeState<ProcedureLogin>();
		UpdateUIMgr.CloseUI();
	}

	public override void OnLeave()
	{
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}
}
