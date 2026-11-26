using Azur.Gameplay.Log;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeBuildingCustomAction : WorldInteractActionBase
{
	private uint m_buildingGuid;

	private string m_customKey;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_buildingGuid = 0u;
		m_customKey = null;
		string overrideParam = interact.Data.overrideParam;
		if (string.IsNullOrEmpty(overrideParam))
		{
			MJLog.LogError("{0} InitAction overrideParam empty", GetType(), ELogModule.Home);
			return;
		}
		int num = overrideParam.IndexOf('#');
		if (num <= 0 || num >= overrideParam.Length - 1)
		{
			MJLog.LogError("{0} InitAction overrideParam invalid: {1}", GetType(), overrideParam, ELogModule.Home);
		}
		else if (!uint.TryParse(overrideParam.Substring(0, num), out m_buildingGuid) || m_buildingGuid == 0)
		{
			MJLog.LogError("{0} InitAction buildingGuid parse failed: {1}", GetType(), overrideParam, ELogModule.Home);
		}
		else
		{
			m_customKey = overrideParam.Substring(num + 1);
		}
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			OnClickBtn();
		}
	}

	private void OnClickBtn()
	{
		if (m_buildingGuid == 0 || string.IsNullOrEmpty(m_customKey))
		{
			MJLog.LogError("{0} OnClickBtn invalid param buildingGuid:{1} key:{2}", GetType(), m_buildingGuid, m_customKey, ELogModule.Home);
			return;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
		if (buildData == null)
		{
			MJLog.LogError("{0} OnClickBtn homeBuildData null buildingGuid:{1}", GetType(), m_buildingGuid, ELogModule.Home);
			return;
		}
		int buildType = (int)buildData.GetBuildType();
		if (AzurWorld.HomeMgr.CheckBuildingUnlock(buildType) && AzurWorld.HomeMgr.OnCheckCanOpenBuildView(buildType, showTips: true))
		{
			if (!HomeBuildingCustomInteractRegistry.TryGetDef(buildData.GetBuildType(), m_customKey, out var def) || def == null || def.onClick == null)
			{
				MJLog.LogError("{0} OnClickBtn no callback buildType:{1} key:{2}", GetType(), buildType, m_customKey, ELogModule.Home);
			}
			else
			{
				def.onClick(m_buildingGuid, buildData);
			}
		}
	}
}
