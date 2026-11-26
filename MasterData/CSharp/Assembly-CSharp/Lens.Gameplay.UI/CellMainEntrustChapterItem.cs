using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMainEntrustChapterItem : UIModule
{
	protected const string ACTIVE_ARROW = "active_arrow";

	protected const string IMG_TASK_TAG = "img_task_tag";

	protected const string TXT_SUB_NAME = "txt_sub_name";

	protected const string ACTIVE_STAR_0 = "active_star_0";

	protected const string ACTIVE_STAR_1 = "active_star_1";

	protected const string ACTIVE_STAR_2 = "active_star_2";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_REWARD_0 = "img_reward_0";

	protected const string IMG_REWARD_1 = "img_reward_1";

	protected const string ACTIVE_REWARD_0 = "active_reward_0";

	protected const string ACTIVE_REWARD_1 = "active_reward_1";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected const string ACTIVE_TASK_TAG = "active_task_tag";

	protected const string IMG_TASK_BG = "img_task_bg";

	protected const string ON_CLICK = "on_click";

	protected const string IMG_BG = "img_bg";

	protected const string COLOR_DECO = "color_deco";

	protected const string ACTIVE_ARROW_BG = "active_arrow_bg";

	protected GameObjectBinderWrapBool m_activeArrow;

	protected LImageBinderWrap<string> m_imgTaskTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubName;

	protected GameObjectBinderWrapBool m_activeStar0;

	protected GameObjectBinderWrapBool m_activeStar1;

	protected GameObjectBinderWrapBool m_activeStar2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgReward0;

	protected LImageBinderWrap<string> m_imgReward1;

	protected GameObjectBinderWrapBool m_activeReward0;

	protected GameObjectBinderWrapBool m_activeReward1;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected GameObjectBinderWrapBool m_activeTaskTag;

	protected LImageBinderWrap<string> m_imgTaskBg;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgBg;

	protected LTextMeshProUGUIBinderWrapColor m_colorDeco;

	protected GameObjectBinderWrapBool m_activeArrowBg;

	protected const string BTN_GAMEPAD_SUBMIT = "btn_gamepad_submit";

	protected const string BTN_ITEM = "btn_item";

	protected const string BTN_LOCK = "btn_lock";

	protected const string TRAN_TXT_NAME = "tran_txt_name";

	protected const string TMP_NAME = "tmp_name";

	protected const string TRAN_MODULE_REWARD_UP = "tran_moduleRewardUp";

	protected LButton m_btnGamepadSubmit;

	protected LButton m_btnItem;

	protected LButton m_btnLock;

	protected RectTransform m_tranTxtName;

	protected LTextMeshProUGUI m_tmpName;

	protected UIBinding m_tranModuleRewardUp;

	private const int MAX_STAR_NUM = 3;

	private const int MAX_NAME_WIDTH = 160;

	private const float TIMER_INTERVAL = 10f;

	private const float TWEEN_TIME = 5f;

	private ModuleRewardUp m_moduleRewardUp;

	private TDDungeonEntrust m_config;

	private int m_lockCondId;

	private bool m_condDirty;

	private GameObjectBinderWrapBool[] m_activeStars;

	private int m_timerId;

	private Tween m_nameTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnGamepadSubmit = bind.GetComponent<LButton>("btn_gamepad_submit");
		m_btnItem = bind.GetComponent<LButton>("btn_item");
		m_btnLock = bind.GetComponent<LButton>("btn_lock");
		m_tranTxtName = bind.GetComponent<RectTransform>("tran_txt_name");
		m_tmpName = bind.GetComponent<LTextMeshProUGUI>("tmp_name");
		m_tranModuleRewardUp = bind.GetComponent<UIBinding>("tran_moduleRewardUp");
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_imgTaskTag = new LImageBinderWrap<string>("img_task_tag", bind);
		m_txtSubName = new LTextMeshProUGUIBinderWrap<string>("txt_sub_name", bind);
		m_activeStar0 = new GameObjectBinderWrapBool("active_star_0", bind);
		m_activeStar1 = new GameObjectBinderWrapBool("active_star_1", bind);
		m_activeStar2 = new GameObjectBinderWrapBool("active_star_2", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgReward0 = new LImageBinderWrap<string>("img_reward_0", bind);
		m_imgReward1 = new LImageBinderWrap<string>("img_reward_1", bind);
		m_activeReward0 = new GameObjectBinderWrapBool("active_reward_0", bind);
		m_activeReward1 = new GameObjectBinderWrapBool("active_reward_1", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_activeTaskTag = new GameObjectBinderWrapBool("active_task_tag", bind);
		m_imgTaskBg = new LImageBinderWrap<string>("img_task_bg", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_colorDeco = new LTextMeshProUGUIBinderWrapColor("color_deco", bind);
		m_activeArrowBg = new GameObjectBinderWrapBool("active_arrow_bg", bind);
	}

	public override void Created()
	{
		m_moduleRewardUp = AddModule<ModuleRewardUp, GameObject>(this, m_tranModuleRewardUp.gameObject);
		m_onClick.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
		m_btnGamepadSubmit?.onClick.AddListener(_OnClickGamepadSubmit);
		m_btnGamepadSubmit?.onSelected.AddListener(_OnSelectGamepadSubmit);
		m_btnGamepadSubmit?.onDeselected.AddListener(_OnDeselectGamepadSubmit);
		m_activeStars = new GameObjectBinderWrapBool[3] { m_activeStar0, m_activeStar1, m_activeStar2 };
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		m_btnGamepadSubmit?.onClick.RemoveAllListeners();
		m_btnGamepadSubmit?.onSelected.RemoveAllListeners();
		m_btnGamepadSubmit?.onDeselected.RemoveAllListeners();
		if (m_lockCondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_lockCondId);
			m_lockCondId = 0;
		}
		_StopTimer();
		if (m_nameTween != null)
		{
			m_nameTween.Kill();
			m_tranTxtName = null;
		}
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		_Refresh();
		if (m_condDirty)
		{
			_RefreshLockState();
			m_condDirty = false;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		_StopTimer();
	}

	public void SetData(TDDungeonEntrust config, int targetTaskId)
	{
		if (config == null)
		{
			return;
		}
		m_config = config;
		m_activeTaskTag.Value = targetTaskId > 0;
		if (targetTaskId > 0)
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(targetTaskId);
			if (data != null)
			{
				TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.type);
				m_imgTaskTag.Value = data2.mapIcon[0];
				m_imgTaskBg.Value = data2.mapIconBg[0];
			}
		}
		_Refresh();
		_RefreshLockState();
		_RefreshConfigContent();
		m_moduleRewardUp?.SetMainStoryGroup(EGameEvent.DoubleDrop, m_config.groupId);
	}

	public void RefreshFirstIncomplete(bool bFirstIncomplete)
	{
		m_activeArrow.Value = bFirstIncomplete;
		m_activeArrowBg.Value = bFirstIncomplete;
	}

	private void _Refresh()
	{
		if (!(m_config == null))
		{
			_RefreshStar();
			_RefreshName();
		}
	}

	private void _RefreshLockState()
	{
		if (m_config == null)
		{
			return;
		}
		int count = m_config.taskUnlock.Count;
		for (int i = 0; i < count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(m_config.taskUnlock.get_Item(i)))
			{
				m_lockCondId = AzurWorld.ConditionMgr.CreateCond(m_config.taskUnlock.get_Item(i), _OnCondChange);
				m_activeLock.Value = true;
				return;
			}
		}
		m_activeLock.Value = false;
	}

	private void _RefreshConfigContent()
	{
		m_txtSubName.Value = m_config.subName;
		_RefreshName();
		_RefreshChapterConfig();
		List<RewardData> list = DataUtil.ParseSimpleRewardConfig(m_config.mainReward);
		m_activeReward0.Value = list.Count > 0;
		m_activeReward1.Value = list.Count > 1;
		if (list.Count > 0)
		{
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(list.get_Item(0).itemType, list.get_Item(0).itemId);
			m_imgReward0.Value = itemConfig.icon;
		}
		if (list.Count > 1)
		{
			ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(list.get_Item(1).itemType, list.get_Item(1).itemId);
			m_imgReward1.Value = itemConfig2.icon;
		}
	}

	private void _RefreshName()
	{
		string value = m_config.name.value;
		m_txtName.Value = value;
		float preferredWidth = m_tmpName.preferredWidth;
		_StopTimer();
		m_nameTween?.Kill();
		if (preferredWidth <= 160f)
		{
			m_tmpName.alignment = TextAlignmentOptions.Center;
			m_tranTxtName.anchoredPosition = Vector2.zero;
			return;
		}
		m_tmpName.alignment = TextAlignmentOptions.Left;
		m_tranTxtName.anchoredPosition = Vector2.zero;
		float targetX = 160f - preferredWidth - 20f;
		m_timerId = TimerMgr.instance.Repeat((float interval) =>
		{
			m_nameTween = m_tranTxtName.DOLocalMoveX(targetX, 5f).SetEase(Ease.Linear).OnComplete(() =>
			{
				m_tranTxtName.localPosition = Vector3.zero;
			});
		}, 10f);
	}

	private void _RefreshStar()
	{
		int num = math.min(3, AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(m_config.id));
		for (int i = 0; i < num; i++)
		{
			m_activeStars[i].Value = true;
		}
		for (int j = num; j < 3; j++)
		{
			m_activeStars[j].Value = false;
		}
	}

	private void _RefreshChapterConfig()
	{
		TDDungeonEntrustGroup data = TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetData(m_config.groupId);
		if (!(data == null))
		{
			m_imgBg.Value = data.dungeonPic[0];
			m_colorDeco.Value = UColor.HEXtoColor(data.textColor);
		}
	}

	private void _StopTimer()
	{
		if (m_timerId >= 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = -1;
		}
	}

	private void _OnClick()
	{
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond.ShowMsg(), isChangeSceneClear: true);
			}
			AzurWorld.ConditionMgr.Free(condId);
		}
		else
		{
			AzurWorld.ConditionMgr.Free(condId);
			PageMainEntrustDetailUIOptions pageMainEntrustDetailUIOptions = ClassManager.Get<PageMainEntrustDetailUIOptions>();
			pageMainEntrustDetailUIOptions.MainEntrustId = m_config.id;
			UIManager.Open<PageMainEntrustDetail>(pageMainEntrustDetailUIOptions);
		}
	}

	private void _OnClickLock()
	{
		if (m_lockCondId > 0 && !(m_config == null))
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(m_lockCondId)?.ShowMsg(), isChangeSceneClear: true);
		}
	}

	private void _OnClickGamepadSubmit()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_activeLock.Value)
			{
				m_btnLock?.PerformClick();
			}
			else
			{
				m_btnItem?.PerformClick();
			}
		}
	}

	private void _OnSelectGamepadSubmit()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_activeLock.Value)
			{
				m_btnLock?.OnPointerEnter(null);
			}
			else
			{
				m_btnItem?.OnPointerEnter(null);
			}
		}
	}

	private void _OnDeselectGamepadSubmit()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_activeLock.Value)
			{
				m_btnLock?.OnPointerExit(null);
			}
			else
			{
				m_btnItem?.OnPointerExit(null);
			}
		}
	}

	private void _OnCondChange(int condId)
	{
		if (condId == m_lockCondId && AzurWorld.ConditionMgr.GetCond(condId).CheckCond())
		{
			AzurWorld.ConditionMgr.Free(condId);
			m_lockCondId = 0;
			if (bShow)
			{
				_RefreshLockState();
			}
			else
			{
				m_condDirty = true;
			}
		}
	}
}
