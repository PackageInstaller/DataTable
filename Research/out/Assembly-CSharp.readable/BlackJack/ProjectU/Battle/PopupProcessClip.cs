using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PopupProcessClip : ProcessClip
{
	public enum EPopupType
	{
		Character,
		RelicMission
	}

	public int PopupId { get; set; }

	public int PopupType { get; set; }

	protected override void OnStartClip()
	{
		if (isInstant || Singleton<BattleManager>.Instance.NeedSkipPopup)
		{
			End();
			return;
		}
		switch (PopupType)
		{
		case 0:
			BattleCharacterPopupUITask.StartUITask(PopupId, End);
			break;
		case 1:
			if (BattleUITask.GetUITask() != null)
			{
				BattleUITask.GetUITask().ShowRelicMissionUI(PopupId, End);
			}
			break;
		default:
			End();
			break;
		}
	}
}
