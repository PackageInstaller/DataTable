using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleHeadPat : UIModule
{
	protected const string HEAD_PAY_AREA = "headPayArea";

	protected const string ARROW = "arrow";

	protected GameObjectBinderWrapBool m_headPayArea;

	protected GameObjectBinderWrapBool m_arrow;

	protected const string ANIMATOR = "animator";

	protected const string MODULEHEAD_PAT = "moduleheadPat";

	protected Animator m_animator;

	protected RectTransform m_moduleheadPat;

	private static readonly int Property = Animator.StringToHash("in");

	private static readonly int Close = Animator.StringToHash("close");

	private const string SHOW_TIP_TIMER = "ModuleHeadPatShowTip";

	private const float SHOW_TIP_DELAY = 1.3f;

	private const string CLOSE_ANIM_TIMER = "ModuleHeadPatCloseAnim";

	private const float CLOSE_ANIM_DURATION = 0.2f;

	private const string FAIL_RESET_TIMER = "ModuleHeadPatFailReset";

	private const float FAIL_RESET_MIN_DRAG_TIME = 1f;

	private TimerComponent m_timer;

	private bool m_draging;

	private bool m_waitingRsp;

	private float m_dragStartTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator = bind.GetComponent<Animator>("animator");
		m_moduleheadPat = bind.GetComponent<RectTransform>("moduleheadPat");
		m_headPayArea = new GameObjectBinderWrapBool("headPayArea", bind);
		m_arrow = new GameObjectBinderWrapBool("arrow", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		DragCompleteDetector component = m_moduleheadPat.GetComponent<DragCompleteDetector>();
		component.OnDragComplete += OnDragCompl;
		component.OnStartDrag += OnDragStart;
		component.OnDragFail += OnDragFail;
		m_headPayArea.Value = false;
		m_arrow.Value = false;
		m_draging = false;
		m_waitingRsp = false;
	}

	private void OnDragFail()
	{
		float num = (float)m_timer.nowTime - m_dragStartTime;
		if (num < 1f)
		{
			m_timer.AddTimerOnce("ModuleHeadPatFailReset", OnFailResetTimer, 1f - num);
		}
		else
		{
			ResetAfterDragFail();
		}
	}

	private void OnFailResetTimer(float deltaTime)
	{
		ResetAfterDragFail();
	}

	private void ResetAfterDragFail()
	{
		m_draging = false;
		AzurWorld.scenarioManager.ScenarioStage.Play("caressstart");
		m_animator.ResetTrigger(Close);
		m_animator.SetTrigger(Property);
	}

	public override void OnClose()
	{
		m_timer.RemoveTimer("ModuleHeadPatShowTip");
		m_timer.RemoveTimer("ModuleHeadPatCloseAnim");
		m_timer.RemoveTimer("ModuleHeadPatFailReset");
	}

	private void OnShowTipTimer(float deltaTime)
	{
		m_headPayArea.Value = true;
		m_arrow.Value = true;
		m_animator.SetTrigger(Property);
	}

	private void OnDragStart()
	{
		if (!m_draging)
		{
			m_draging = true;
			m_dragStartTime = (float)m_timer.nowTime;
			m_timer.RemoveTimer("ModuleHeadPatFailReset");
			m_timer.RemoveTimer("ModuleHeadPatShowTip");
			m_animator.ResetTrigger(Property);
			if (m_headPayArea.Value)
			{
				m_animator.SetTrigger(Close);
			}
			AzurWorld.scenarioManager.ScenarioStage.Play("caress");
		}
	}

	private void OnDragCompl()
	{
		if (!m_waitingRsp)
		{
			m_waitingRsp = true;
			m_draging = false;
			m_timer.RemoveTimer("ModuleHeadPatFailReset");
			AzurWorld.scenarioManager.Requester.ActivityGrowUpHeadPatReq(OnActivityGrowUpHeadPatRsp);
		}
	}

	private void OnActivityGrowUpHeadPatRsp(int errorCode, object msgData)
	{
		AzurWorld.scenarioManager.PushQiandaiClickStatisticPoint();
		m_animator.SetTrigger(Close);
		m_timer.AddTimerOnce("ModuleHeadPatCloseAnim", OnCloseAnimEnd, 0.2f);
	}

	private void OnCloseAnimEnd(float deltaTime)
	{
		AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateRaisingMainTrain);
	}

	public void ShowView()
	{
		m_headPayArea.Value = false;
		m_arrow.Value = false;
		m_waitingRsp = false;
		m_timer.RemoveTimer("ModuleHeadPatFailReset");
		m_timer.RemoveTimer("ModuleHeadPatShowTip");
		m_timer.AddTimerOnce("ModuleHeadPatShowTip", OnShowTipTimer, 1.3f);
	}
}
