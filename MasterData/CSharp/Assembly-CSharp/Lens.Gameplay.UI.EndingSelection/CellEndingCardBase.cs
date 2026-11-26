using System;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.EndingSelection;

public class CellEndingCardBase : UIModule
{
	protected enum ECardCtrState
	{
		Select,
		Unselect,
		Lock
	}

	protected const string ON_CLICK_BTN_SELECT_ENDING = "onClick_btn_selectEnding";

	protected const string GO_SELECT = "go_select";

	protected const string GO_UN_SELECT = "go_unSelect";

	protected const string GO_LOCK = "go_lock";

	protected const string IMG_INDEX = "img_index";

	protected const string COLOR_INDEX = "color_index";

	protected const string POS_INDEX = "pos_index";

	protected const string GO_FINISH = "go_finish";

	protected const string REDDOT = "reddot";

	protected LButtonBinderWrap<UnityAction> m_onClickBtnSelectEnding;

	protected GameObjectBinderWrapBool m_goSelect;

	protected GameObjectBinderWrapBool m_goUnSelect;

	protected GameObjectBinderWrapBool m_goLock;

	protected LImageBinderWrap<string> m_imgIndex;

	protected LImageBinderWrapColor m_colorIndex;

	protected RectTransformBinderWrapVector2 m_posIndex;

	protected GameObjectBinderWrapBool m_goFinish;

	protected GameObjectBinderWrapBool m_reddot;

	protected const string ANIMATION = "animation";

	protected Animation m_animation;

	private ECardCtrState m_cardCtrState;

	private int m_unlockTimerHandle;

	private bool m_isLock;

	private bool m_isSelected;

	private Action<CellEndingCardBase> m_onUnlockItemClick;

	private TDGameEventsCulEnd _endingConfig;

	private bool _isFinished;

	public int EndingID { get; private set; }

	public bool IsLock => m_isLock;

	public bool IsFinished => _isFinished;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_onClickBtnSelectEnding = new LButtonBinderWrap<UnityAction>("onClick_btn_selectEnding", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_goUnSelect = new GameObjectBinderWrapBool("go_unSelect", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_imgIndex = new LImageBinderWrap<string>("img_index", bind);
		m_colorIndex = new LImageBinderWrapColor("color_index", bind);
		m_posIndex = new RectTransformBinderWrapVector2("pos_index", bind);
		m_goFinish = new GameObjectBinderWrapBool("go_finish", bind);
		m_reddot = new GameObjectBinderWrapBool("reddot", bind);
	}

	public override void Created()
	{
		m_onClickBtnSelectEnding.Add = OnBtnClick;
	}

	public override void Destroy()
	{
		if (m_unlockTimerHandle != 0)
		{
			TimerMgr.instance.Stop(m_unlockTimerHandle);
			m_unlockTimerHandle = 0;
		}
		base.Destroy();
	}

	protected virtual void SetStatus(ECardCtrState state)
	{
	}

	public void InitializeData(int endingId, Action<CellEndingCardBase> onUnlockItemClick)
	{
		EndingID = endingId;
		m_onUnlockItemClick = onUnlockItemClick;
		EndBookSave endBookData = AzurWorld.scenarioManager.GlobalData.GetEndBookData(AzurWorld.scenarioManager.RuntimeData.ActivityID, endingId);
		if (endBookData != null)
		{
			_isFinished = endBookData.State == GrowUpEndStateType.GrowupEndComplete;
		}
		_endingConfig = TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetData(EndingID);
		if (_endingConfig == null)
		{
			MJLog.LogError("配置查找失败{0}", EndingID);
			return;
		}
		m_isLock = !AzurWorld.scenarioManager.ConditionChecker.Check(_endingConfig.condition);
		if (!m_isLock)
		{
			m_goFinish.Value = _isFinished;
			m_reddot.Value = !_isFinished;
			string key = ZString.Format("{0}_Scenario_Ending_Unlock_{1}_{2}", AzurWorld.playerMgr.myPlayerId, AzurWorld.scenarioManager.RuntimeData.ActivityID, EndingID);
			if (!PlayerPrefsUtility.GetBool(key))
			{
				SetStatus(ECardCtrState.Lock);
				m_animation.Play(GetUnlockAnim());
				m_unlockTimerHandle = TimerMgr.instance.Once((float _) =>
				{
					SetStatus(ECardCtrState.Unselect);
					m_unlockTimerHandle = 0;
				}, 1.5f);
				PlayerPrefsUtility.SetBool(key, state: true);
			}
			else
			{
				SetStatus(ECardCtrState.Unselect);
			}
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_End_Unlock");
		}
		else
		{
			SetStatus(ECardCtrState.Lock);
			m_reddot.Value = false;
			m_goFinish.Value = false;
		}
	}

	private void SetCardSelectionStatus(bool isSelected)
	{
		if (m_unlockTimerHandle != 0)
		{
			TimerMgr.instance.Stop(m_unlockTimerHandle);
			m_animation?.Stop();
		}
		bool flag = isSelected != m_isSelected;
		m_isSelected = isSelected;
		m_cardCtrState = ((!isSelected) ? ECardCtrState.Unselect : ECardCtrState.Select);
		if (m_isLock)
		{
			m_cardCtrState = ECardCtrState.Lock;
		}
		SetStatus(m_cardCtrState);
		if (flag)
		{
			if (isSelected)
			{
				m_animation?.Stop();
				m_animation?.Play(GetSelectedAnim());
			}
			else
			{
				m_animation?.Stop();
				m_animation?.Play(GetDeselectAnim());
			}
		}
	}

	private void OnBtnClick()
	{
		if (IsLock)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(_endingConfig.unlockDesc.value);
		}
		else
		{
			m_onUnlockItemClick?.Invoke(this);
		}
	}

	public void Selected(bool b)
	{
		SetCardSelectionStatus(b);
	}

	protected virtual string GetUnlockAnim()
	{
		return "anim_ScenarioEndingSelection_unlock";
	}

	protected virtual string GetSelectedAnim()
	{
		return "anim_EndingSelection_select";
	}

	protected virtual string GetDeselectAnim()
	{
		return "anim_EndingSelection_changeNormal";
	}
}
