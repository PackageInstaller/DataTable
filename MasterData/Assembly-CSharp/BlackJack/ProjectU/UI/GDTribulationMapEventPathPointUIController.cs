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
			gameObject.SetActiveSafely(_1: true);
			m_pathStateCtrl.SetToUIStateExtra("None");
			m_signStateCtrl.SetActiveSafely(_1: true);
			CommonUIStateController signStateCtrl = m_signStateCtrl;
			string text;
			if (IsUnlock)
			{
				text = (IsPathPointPass() ? "EventFinish" : "Event");
			}
			else
			{
				text = "None";
			}
			signStateCtrl.SetToUIStateExtra(text);
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
			m_signStateCtrl.SetActiveSafely(_1: false);
		}
	}

	protected bool CanShow()
	{
		ConfigDataGDTribulationDialogInfo configDataGDTribulationDialogInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationDialogInfo(ConfigId);
		if (configDataGDTribulationDialogInfo == null)
		{
			return false;
		}
		int  = 0;
		if (IsUnlock && GameStaticVar.gamePlayer._0024kkD(configDataGDTribulationDialogInfo.ShowCond, out ))
		{
			if (configDataGDTribulationDialogInfo.HideCond != null && configDataGDTribulationDialogInfo.HideCond.Count != 0)
			{
				return !GameStaticVar.gamePlayer._0024kkD(configDataGDTribulationDialogInfo.HideCond, out );
			}
			return true;
		}
		return false;
	}
}
