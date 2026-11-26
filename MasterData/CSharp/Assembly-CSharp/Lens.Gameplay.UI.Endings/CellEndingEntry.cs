using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Endings;

public class CellEndingEntry : UIModule
{
	protected const string TXT_END_NAME = "txt_endName";

	protected const string GO_UN_LOCK = "go_unLock";

	protected const string IMG_END_RANK = "img_endRank";

	protected const string ON_CLICK_SHOW_ENDING_DETAIL = "onClick_showEndingDetail";

	protected const string IMG_END_ICON = "img_endIcon";

	protected const string GO_LOCK = "go_lock";

	protected const string IMG_END_ID = "img_endId";

	protected const string TXT_LOCK_CONDITION = "txt_lockCondition";

	protected const string GO_BOARD = "go_board";

	protected LTextMeshProUGUIBinderWrap<string> m_txtEndName;

	protected GameObjectBinderWrapBool m_goUnLock;

	protected LImageBinderWrap<string> m_imgEndRank;

	protected LButtonBinderWrap<UnityAction> m_onClickShowEndingDetail;

	protected LImageBinderWrap<string> m_imgEndIcon;

	protected GameObjectBinderWrapBool m_goLock;

	protected LImageBinderWrap<string> m_imgEndId;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockCondition;

	protected GameObjectBinderWrapBool m_goBoard;

	protected const string GO_UNLOCK_FX = "go_unlockFx";

	protected GameObjectBinderWrapBool m_goUnlockFx;

	protected const string ANIMATOR = "animator";

	protected Animator m_animator;

	protected const string CANVAS_UNLOCK = "canvas_unlock";

	protected CanvasGroup m_canvasUnlock;

	private int m_endingId = -1;

	private UnityAction<int> m_onShowEndingDetail;

	private PageScenarioEndingsCollection m_parent;

	private bool isLock;

	private int _index;

	private bool m_waitingUnlockAnim;

	private TimerComponent m_timer;

	private readonly int ANIMKEY_IN = Animator.StringToHash("in");

	private readonly int ANIMEKEY_UNLOCK = Animator.StringToHash("unlock");

	private readonly int ANIMEKEY_LOCKBOOL = Animator.StringToHash("isLock");

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator = bind.GetComponent<Animator>("animator");
		m_txtEndName = new LTextMeshProUGUIBinderWrap<string>("txt_endName", bind);
		m_goUnLock = new GameObjectBinderWrapBool("go_unLock", bind);
		m_imgEndRank = new LImageBinderWrap<string>("img_endRank", bind);
		m_onClickShowEndingDetail = new LButtonBinderWrap<UnityAction>("onClick_showEndingDetail", bind);
		m_imgEndIcon = new LImageBinderWrap<string>("img_endIcon", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_imgEndId = new LImageBinderWrap<string>("img_endId", bind);
		m_txtLockCondition = new LTextMeshProUGUIBinderWrap<string>("txt_lockCondition", bind);
		m_goBoard = new GameObjectBinderWrapBool("go_board", bind);
		m_goUnlockFx = new GameObjectBinderWrapBool("go_unlockFx", bind);
		m_canvasUnlock = bind.GetComponent<CanvasGroup>("canvas_unlock");
	}

	public override void Created()
	{
		m_onClickShowEndingDetail.Add = TryShowEndingDetail;
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public void InitializeData(EndBookSave inData, int index, UnityAction<int> onShowEndingDetail)
	{
		m_onShowEndingDetail = onShowEndingDetail;
		m_endingId = inData.Id;
		_index = index;
		isLock = inData.GetIsLock();
		TDGameEventsCulEnd data = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(m_endingId);
		if (data == null)
		{
			MJLog.LogError("CellEndingEntry::InitializeData: config not found, id:{0}", m_endingId);
			return;
		}
		if (data.systemId != inData.ActivityId)
		{
			MJLog.LogError("CellEndingEntry::InitializeData: activity mismatch, id:{0}", m_endingId);
			return;
		}
		string value = ((data.unlockDesc == null) ? "???" : data.unlockDesc.value);
		m_txtLockCondition.Value = value;
		m_imgEndId.Value = GetImgByIndex(inData.ActivityId, _index);
		if (isLock)
		{
			m_goLock.Value = true;
			m_goUnLock.Value = false;
			return;
		}
		m_txtEndName.Value = data.endingName.value;
		m_goLock.Value = false;
		m_goUnLock.Value = true;
		m_imgEndRank.Value = GetImgByLevel(inData.ActivityId, inData.GetRank());
		if (data.endingPic != null && data.endingPic.Length != 0)
		{
			m_imgEndIcon.Value = data.endingPic[1];
		}
	}

	public void TryShowEndingDetail()
	{
		if (m_endingId != -1 && !isLock && !m_waitingUnlockAnim)
		{
			m_onShowEndingDetail?.Invoke(m_endingId);
		}
	}

	private string GetImgByLevel(int activityId, int level)
	{
		TDGameEventsCulFinalrecord data = TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetData(activityId, level);
		if (data != null)
		{
			string[] resource = data.resource;
			if (resource != null && resource.Length != 0)
			{
				return resource[0];
			}
		}
		return level switch
		{
			1 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0e.PNG", 
			2 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0d.PNG", 
			3 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0c.PNG", 
			4 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0b.PNG", 
			5 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0a.PNG", 
			6 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0s.PNG", 
			7 => "UI/Icon/ScenarioIcon/tex_cul101010_trial_word_0ss.PNG", 
			_ => "", 
		};
	}

	private string GetImgByIndex(int activityId, int level)
	{
		if (activityId == 60001)
		{
			return level switch
			{
				0 => "UI/Atlas/Scenario/tex_cul101010_endcolltion yi.png", 
				1 => "UI/Atlas/Scenario/tex_cul101010_endcolltion er.png", 
				2 => "UI/Atlas/Scenario/tex_cul101010_endcolltion san.png", 
				3 => "UI/Atlas/Scenario/tex_cul101010_endcolltion si.png", 
				4 => "UI/Atlas/Scenario/tex_cul101010_endcolltion wu.png", 
				_ => "UI/Atlas/Scenario/tex_cul101010_endcolltion si.png", 
			};
		}
		return level switch
		{
			0 => "UI/Atlas/Scenario_Cul104001/tex_cul104001_transition_text_yi_01.png", 
			1 => "UI/Atlas/Scenario_Cul104001/tex_cul104001_transition_text_er_02.png", 
			2 => "UI/Atlas/Scenario_Cul104001/tex_cul104001_transition_text_san_03.png", 
			3 => "UI/Atlas/Scenario_Cul104001/tex_cul104001_transition_text_si_04.png", 
			4 => "UI/Atlas/Scenario_Cul104001/tex_cul104001_transition_text_wu_05.png", 
			_ => "UI/Atlas/Scenario_Cul104001/o.png", 
		};
	}

	public void SetUnlock(bool islock)
	{
		bool value = islock || isLock;
		m_animator.SetBool(ANIMEKEY_LOCKBOOL, value);
	}

	public void PrepareFX()
	{
		StopFX();
		m_animator.enabled = true;
	}

	public void StopFX()
	{
		if (m_timer != null)
		{
			m_timer.ClearTimer();
		}
		m_animator.ResetTrigger(ANIMKEY_IN);
		m_animator.ResetTrigger(ANIMEKEY_UNLOCK);
		m_animator.enabled = false;
		m_goUnlockFx.Value = false;
	}

	public void ShowFinalState()
	{
		m_waitingUnlockAnim = false;
		m_canvasUnlock.alpha = 1f;
		SetUnLockShowOrHide(!isLock);
		SetUnlock(isLock);
	}

	public void PrepareUnlockAnimState()
	{
		if (!isLock)
		{
			m_waitingUnlockAnim = true;
			m_canvasUnlock.alpha = 0f;
			m_goUnlockFx.Value = false;
			SetUnLockShowOrHide(show: false);
		}
	}

	public void ShowUnlockAndPlayAnim()
	{
		if (!isLock)
		{
			m_waitingUnlockAnim = false;
			m_canvasUnlock.alpha = 0f;
			SetUnLockShow(show: true);
			m_timer.ClearTimer();
			m_timer.AddTimerOnce((float d) =>
			{
				SetUnLockShowOrHide(show: true);
			}, 0.7f);
			PlayUnlockAnim();
		}
	}

	public void SetShowOrHide(bool show)
	{
		m_goBoard.Value = show;
	}

	public void SetUnLockShowOrHide(bool show)
	{
		m_goUnLock.Value = show;
		m_goLock.Value = !show;
	}

	public void SetLockShow(bool show)
	{
		m_goLock.Value = show;
	}

	public void SetUnLockShow(bool show)
	{
		m_goUnLock.Value = show;
	}

	public void PlayInAnim()
	{
		m_animator.SetTrigger(ANIMKEY_IN);
	}

	public void PlayUnlockAnim()
	{
		m_animator.SetTrigger(ANIMEKEY_UNLOCK);
		AudioManager.Play("Play_SFX_System_UI_Cul_104001_Memory_Light");
	}
}
