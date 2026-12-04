#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public abstract class InGameUIProcessor : BaseStateProcessor
{
	protected virtual void InitInGameUI()
	{
		MonoSingleton<UIViewManager>.Instance.IsUIManagerInit = true;
	}

	protected virtual void ResetInGameUI()
	{
		MonoSingleton<UIViewManager>.Instance.IsUIManagerInit = false;
	}

	public override void StartStateProcess(uint idMS)
	{
		base.StartStateProcess(idMS);
		LoadInGameInputConfig(idMS);
	}

	protected void LoadInGameInputConfig(uint idMS)
	{
		int modeIdByIdMS = (int)LevelUtils.GetModeIdByIdMS(idMS);
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeIdByIdMS);
		if (modeSceneConfig != null)
		{
			cfg.common.InputConfig inputConfig = PbConfigManager.GetTables().TbInputConfig.Get(modeSceneConfig.InputConfig);
			if (inputConfig != null)
			{
				InGameInputManager.InitInputData(inputConfig);
			}
		}
	}

	public virtual void OnInGameUIReConnectedSuccess()
	{
		Log.Publish("-------------[UI][Network]:OnInGameUIReConnectedSuccess-------------");
	}

	public virtual void OnInGameUIReConnectedFail()
	{
		Log.Publish("-------------[UI][Network]:OnInGameUIReConnectedFail-------------");
	}

	public virtual void OnInGameUIReConnectedDisconnect()
	{
		Log.Publish("-------------[UI][Network]:OnInGameUIReConnectedDisconnect-------------");
	}

	protected static void HandleCommon(uint idMS)
	{
		if (idMS != 88888888)
		{
			int modeIdByIdMS = (int)LevelUtils.GetModeIdByIdMS(idMS);
			ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeIdByIdMS);
			List<int> list = ((MonoSingleton<GuideManager>.Instance.NoviceOrVeteran == eNoviceOrVeteran.Novice) ? modeSceneConfig.GuideModeParamsNovice : modeSceneConfig.GuideModeParams);
			if (list != null && list.Count == 3)
			{
				int item = MonoSingleton<GuideManager>.Instance.GetPlayerPlayCountByMode(modeIdByIdMS).Item1;
				Log.Publish($"GetPlayerPlayCountByMode curCount:{item}");
				MonoSingleton<UIViewManager>.Instance.OpenScreen("OpenGuidePanelController");
			}
		}
	}
}
