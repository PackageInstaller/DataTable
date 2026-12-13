using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ShowTipWindowProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (m_actionProcess is ActionProcessShowTipWindow actionProcessShowTipWindow)
		{
			ConfigDataBattleString configDataBattleString = ConfigDataLoader.Instance.GetConfigDataBattleString(actionProcessShowTipWindow.m_battleStringId);
			if (configDataBattleString != null)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024MGb(configDataBattleString.StringStrKey));
			}
		}
		End();
	}
}
