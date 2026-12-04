using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.HotUpdate;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class ProcedureEntry
{
	public static ResLoader permanentResloader { get; } = ResLoader.Create();

	public static async UniTaskVoid EnterGame()
	{
		ConcurrentClassPool<ReceivePackage>.Init(2);
		ConcurrentClassPool<SendPackage>.Init((NetSession.CACHE_MESSAGE_COUNT + 1) * 2);
		ConcurrentClassPool<PacketHeader>.Init(2);
		UpdateUIMgr.ShowInfo(UpdateUIMgr.i18nAset.Info_ConfigLoad);
		await UniTask.DelayFrame(1);
		await TableCenter.LoadTables();
		UICoreHelper.getAutoI18NText = GetAutoI18NText;
		FrameworkEntry.Instance.EnterGame();
		UpdateUIMgr.ShowInfo(UpdateUIMgr.i18nAset.Info_FrameworkInit);
		await UniTask.DelayFrame(1);
		await InitFrameworkExt();
		UIManager.exitGame = () =>
		{
			ManagerCenter.UI.ShowWindow<UIConfirmExitGame>();
		};
		ExHrefText.HrefParser = (Func<string, ExText, string>)Delegate.Combine(ExHrefText.HrefParser, new Func<string, ExText, string>(HrefParseUtil.ParseHref));
		ExHrefText.ClickEvent = (Action<ExText, int, string, Vector2>)Delegate.Combine(ExHrefText.ClickEvent, new Action<ExText, int, string, Vector2>(HrefParseUtil.ClickHrefText));
		UpdateUIMgr.ShowInfo(UpdateUIMgr.i18nAset.Info_ShaderCompile);
		await UniTask.DelayFrame(1);
		await ManagerCenter.Render.InitRenderManager();
		UIGlobalEventControllerFactory.RegisterCreateFunc(UIMsgDispatcher.NewFromPool);
		Singleton<GamePermanentResMgr>.Instance.Init(permanentResloader);
		await Singleton<GamePermanentResMgr>.Instance.Load();
		Singleton<PCInputManager>.Instance.Init();
		Singleton<ProcedureFSM>.Instance.AddState<ProcedureLaunch>();
		Singleton<ProcedureFSM>.Instance.AddState<ProcedureLogin>();
		Singleton<ProcedureFSM>.Instance.AddState<ProcedureGame>();
		Singleton<ProcedureFSM>.Instance.AddState<ProcedureReset>();
		Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureLaunch>();
	}

	private static string GetAutoI18NText(long guid, out bool isAutoSetActivated)
	{
		isAutoSetActivated = LanguageGlobal.language != eLanguageType.ZH_CN;
		if (!isAutoSetActivated)
		{
			return string.Empty;
		}
		if (!TableCenter.autoTextI18N.guidMap.TryGetValue(guid, out var value))
		{
			LogGame.LogError($"找不到guid：{guid}");
			return string.Empty;
		}
		return TableCenter.autoTextI18N.Get(value).Text;
	}

	private static async UniTask InitFrameworkExt()
	{
		GameObject gameObject = await permanentResloader.LoadABAssetAwait<GameObject>("Res/03_Prefabs/Framework/FrameworkExt.prefab");
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
		gameObject2.name = gameObject.name;
		GameLauncher gameLauncher = UnityEngine.Object.FindObjectOfType<GameLauncher>();
		gameObject2.transform.SetParent(gameLauncher.transform, worldPositionStays: false);
		await UniTask.DelayFrame(1);
	}
}
