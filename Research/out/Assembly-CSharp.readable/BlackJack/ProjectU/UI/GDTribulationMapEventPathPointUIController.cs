using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMapEventPathPointUIController : GDTribulationMapPathPointUIController
{
	public override bool IsDialogueEvent => true;

	protected override bool IsUnlock
	{
		get
		{
			ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(ConfigId);
			if (configDataGDTribulationLevelInfo == null)
			{
				return false;
			}
			if (GDTribulationMainUtil.IsLevelTimeUnlock(m_entryId, ConfigId))
			{
				if (configDataGDTribulationLevelInfo.PreLevelID != 0)
				{
					return GDTribulationMainUtil.IsLevelPass(m_entryId, configDataGDTribulationLevelInfo.PreLevelID);
				}
				return true;
			}
			return false;
		}
	}

	protected override void UpdatePathPointState()
	{
		if (CanShow())
		{
			gameObject.SetActiveSafely(p2: true);
			m_pathStateCtrl.SetToUIStateExtra("None");
			m_signStateCtrl.SetActiveSafely(p2: true);
			CommonUIStateController signStateCtrl = m_signStateCtrl;
			string p;
			if (IsUnlock)
			{
				p = (IsPathPointPass() ? "EventFinish" : "Event");
			}
			else
			{
				p = "None";
			}
			signStateCtrl.SetToUIStateExtra(p);
		}
		else
		{
			gameObject.SetActiveSafely(p2: false);
			m_signStateCtrl.SetActiveSafely(p2: false);
		}
	}

	protected bool CanShow()
	{
		ConfigDataGDTribulationDialogInfo configDataGDTribulationDialogInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(ConfigId);
		if (configDataGDTribulationDialogInfo == null)
		{
			return false;
		}
		int p = 0;
		if (IsUnlock && GameStaticVar.gamePlayer._0024cQD(configDataGDTribulationDialogInfo.ShowCond, out p))
		{
			if (configDataGDTribulationDialogInfo.HideCond != null && configDataGDTribulationDialogInfo.HideCond.Count != 0)
			{
				return !GameStaticVar.gamePlayer._0024cQD(configDataGDTribulationDialogInfo.HideCond, out p);
			}
			return true;
		}
		return false;
	}
}
