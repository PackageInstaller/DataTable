using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayTimer;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class ModuleDungeonTimerNormal : ModuleDungeonTimerBase
{
	private const string TXT_TIMER_NUMBER = "txt_timer_number";

	private LTextMeshProUGUI m_txtTimerNumber;

	public override EPlayTimerMode timerMode => EPlayTimerMode.Normal;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTimerNumber = bind.GetComponent<LTextMeshProUGUI>("txt_timer_number");
	}

	protected override void RefreshUIDisplay()
	{
		RefreshTimerNumber();
	}

	protected override void SetCurTime(long curTime)
	{
		m_CurTime = curTime;
	}

	protected override void InitDataFromOption()
	{
		ResetData();
	}

	protected override void ResetData()
	{
		base.ResetData();
	}

	protected override void RefreshTimerNumber()
	{
		m_txtTimerNumber.SetText(TimeUtility.SecondToString((int)(m_CurTime / 1000)));
	}
}
