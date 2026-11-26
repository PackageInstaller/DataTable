using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellLightLockCondition : UIModule
{
	protected const string TXT_LOCK_DESC = "txt_lockDesc";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockDesc;

	private int m_lockJumpId;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_lockDesc", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		disposeTimer();
	}

	public void UpdateView(int lockJumpId, string lockDesc)
	{
		m_lockJumpId = lockJumpId;
		m_txtLockDesc.Value = lockDesc;
		disposeTimer();
		if (lockJumpId <= 0)
		{
			startDateTimer();
		}
	}

	private void startDateTimer()
	{
		disposeTimer();
		double num = TimeUtility.TimestampOfGameDatetime();
		double gapTime = num - TimeUtility.NowServer;
		updateLockDescWithTime(gapTime);
		m_timer.AddTimer("LockCondTimer", (float dt) =>
		{
			gapTime -= dt;
			if (gapTime > 0.0)
			{
				updateLockDescWithTime(gapTime);
			}
			else
			{
				m_txtLockDesc.Value = "";
				disposeTimer();
			}
		}, 1f);
	}

	private void updateLockDescWithTime(double gapTime)
	{
		string arg = TimeUtility.SecondToLangString((float)gapTime);
		m_txtLockDesc.Value = TDWordsTable.Get("ui_cellLockCondition", arg);
	}

	private void disposeTimer()
	{
		m_timer?.RemoveTimer("LockCondTimer");
	}
}
