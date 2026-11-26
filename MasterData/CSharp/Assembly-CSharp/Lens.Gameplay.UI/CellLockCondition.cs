using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellLockCondition : UIModule
{
	protected const string TXT_LOCK_DESC = "txt_lockDesc";

	protected const string SHOW_GOTO = "show_goto";

	protected const string ON_CLICK = "onClick";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockDesc;

	protected GameObjectBinderWrapBool m_showGoto;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	private int m_lockJumpId;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_lockDesc", bind);
		m_showGoto = new GameObjectBinderWrapBool("show_goto", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClick.Add = onClickGoto;
	}

	public override void OnClose()
	{
		disposeTimer();
		m_onClick.Remove = onClickGoto;
	}

	public void UpdateView(int lockJumpId, string lockDesc)
	{
		m_lockJumpId = lockJumpId;
		m_txtLockDesc.Value = lockDesc;
		disposeTimer();
		if (lockJumpId > 0)
		{
			m_showGoto.Value = true;
			return;
		}
		m_showGoto.Value = false;
		startDateTimer();
	}

	private void onClickGoto()
	{
		if (m_lockJumpId > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(m_lockJumpId);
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
