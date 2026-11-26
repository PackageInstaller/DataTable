using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonMaterialType : UIModule
{
	protected const string IMG_BG = "img_bg";

	protected const string ON_CLICK = "on_click";

	protected const string TXT_DIFF = "txt_diff";

	protected const string IMG_ICON = "img_icon";

	protected const string ACTIVE_STAR_0 = "active_star_0";

	protected const string ACTIVE_STAR_1 = "active_star_1";

	protected const string ACTIVE_STAR_2 = "active_star_2";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected const string ACTIVE_ICON = "active_icon";

	protected const string TEXT_NAME = "text_name";

	protected const string ACTIVE_BOSS_ICON = "active_boss_icon";

	protected const string IMG_BOSS_ICON = "img_boss_icon";

	protected const string ACTIVE_TASK_TARGET = "active_task_target";

	protected const string IMG_TASK_TARGET = "img_task_target";

	protected const string COLOR_NAME = "color_name";

	protected const string TEXT_MISSION = "text_mission";

	protected const string ACTIVE_NORMAL_LINE = "active_normalLine";

	protected const string ACTIVE_COMPLETE_LINE = "active_completeLine";

	protected const string IMG_TASK_BG = "img_taskBg";

	protected const string ACTIVE_SELF = "active_self";

	protected LImageBinderWrap<string> m_imgBg;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDiff;

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeStar0;

	protected GameObjectBinderWrapBool m_activeStar1;

	protected GameObjectBinderWrapBool m_activeStar2;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected GameObjectBinderWrapBool m_activeIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_textName;

	protected GameObjectBinderWrapBool m_activeBossIcon;

	protected LImageBinderWrap<string> m_imgBossIcon;

	protected GameObjectBinderWrapBool m_activeTaskTarget;

	protected LImageBinderWrap<string> m_imgTaskTarget;

	protected LTextMeshProUGUIBinderWrapColor m_colorName;

	protected LTextMeshProUGUIBinderWrap<string> m_textMission;

	protected GameObjectBinderWrapBool m_activeNormalLine;

	protected GameObjectBinderWrapBool m_activeCompleteLine;

	protected LImageBinderWrap<string> m_imgTaskBg;

	protected CanvasGroupBinderWrapFloat m_activeSelf;

	protected const string TRAN_REWARD_UP = "tran_rewardUp";

	protected const string TRAN_REDDOT = "tran_reddot";

	protected const string IMAGE_BOSS_ICON = "image_bossIcon";

	protected const string TRAN_BG = "tran_bg";

	protected const string TRAN_CONTENT = "tran_content";

	protected const string GRADIENT_BOSS_ICON = "gradient_bossIcon";

	protected const string GRADIENT_DIFF = "gradient_diff";

	protected const string ANIMATOR = "animator";

	protected RectTransform m_tranRewardUp;

	protected RectTransform m_tranReddot;

	protected LImage m_imageBossIcon;

	protected RectTransform m_tranBg;

	protected RectTransform m_tranContent;

	protected LUIGradient m_gradientBossIcon;

	protected LUIGradient m_gradientDiff;

	protected Animator m_animator;

	private static Color s_TMPGradientTopColor = UColor.RGBA32toColor(255f, 251f, 232f);

	private GameObjectBinderWrapBool[] m_activeStars;

	private TDDungeonMaterialType m_typeConfig;

	private TDDungeonMaterial m_curMaterial;

	private bool m_unlockStateDirty;

	private bool m_select;

	private int m_index;

	private Action<int> m_onSelect;

	private ModuleRewardUp m_rewardUpModule;

	private readonly Dictionary<int, float> CellOffsetYMap = new Dictionary<int, float>
	{
		{ 0, 0f },
		{ 1, -77.1f },
		{ 2, 45.36f },
		{ 3, -47.27f }
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranRewardUp = bind.GetComponent<RectTransform>("tran_rewardUp");
		m_tranReddot = bind.GetComponent<RectTransform>("tran_reddot");
		m_imageBossIcon = bind.GetComponent<LImage>("image_bossIcon");
		m_tranBg = bind.GetComponent<RectTransform>("tran_bg");
		m_tranContent = bind.GetComponent<RectTransform>("tran_content");
		m_gradientBossIcon = bind.GetComponent<LUIGradient>("gradient_bossIcon");
		m_gradientDiff = bind.GetComponent<LUIGradient>("gradient_diff");
		m_animator = bind.GetComponent<Animator>("animator");
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_txtDiff = new LTextMeshProUGUIBinderWrap<string>("txt_diff", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeStar0 = new GameObjectBinderWrapBool("active_star_0", bind);
		m_activeStar1 = new GameObjectBinderWrapBool("active_star_1", bind);
		m_activeStar2 = new GameObjectBinderWrapBool("active_star_2", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_activeIcon = new GameObjectBinderWrapBool("active_icon", bind);
		m_textName = new LTextMeshProUGUIBinderWrap<string>("text_name", bind);
		m_activeBossIcon = new GameObjectBinderWrapBool("active_boss_icon", bind);
		m_imgBossIcon = new LImageBinderWrap<string>("img_boss_icon", bind);
		m_activeTaskTarget = new GameObjectBinderWrapBool("active_task_target", bind);
		m_imgTaskTarget = new LImageBinderWrap<string>("img_task_target", bind);
		m_colorName = new LTextMeshProUGUIBinderWrapColor("color_name", bind);
		m_textMission = new LTextMeshProUGUIBinderWrap<string>("text_mission", bind);
		m_activeNormalLine = new GameObjectBinderWrapBool("active_normalLine", bind);
		m_activeCompleteLine = new GameObjectBinderWrapBool("active_completeLine", bind);
		m_imgTaskBg = new LImageBinderWrap<string>("img_taskBg", bind);
		m_activeSelf = new CanvasGroupBinderWrapFloat("active_self", bind);
	}

	public override void Created()
	{
		m_rewardUpModule = AddModule<ModuleRewardUp, GameObject>(this, m_tranRewardUp.gameObject);
		m_onClick.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
		m_activeStars = new GameObjectBinderWrapBool[3] { m_activeStar0, m_activeStar1, m_activeStar2 };
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialTypeUnlock, _OnTypeUnlock);
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		_UnbindRedDot();
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialTypeUnlock, _OnTypeUnlock);
		base.OnClose();
	}

	public override void OnShow()
	{
		if (m_unlockStateDirty)
		{
			_RefreshLockState();
			m_unlockStateDirty = false;
		}
	}

	public void SetData(int typeId, int index, Action<int> onSelect, int jumpDungeonMatId = 0)
	{
		m_typeConfig = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(typeId);
		if (m_typeConfig == null)
		{
			return;
		}
		m_index = index;
		m_onSelect = onSelect;
		if (!_RefreshLockState())
		{
			m_tranRewardUp.gameObject.SetActive(value: false);
			List<int> dungeonMaterialList = AzurWorld.DungeonEntrustManager.GetDungeonMaterialList(m_typeConfig.tagId, typeId);
			if (dungeonMaterialList == null || dungeonMaterialList.Count <= 0)
			{
				return;
			}
			jumpDungeonMatId = dungeonMaterialList.get_Item(0);
		}
		else
		{
			jumpDungeonMatId = ((jumpDungeonMatId > 0) ? jumpDungeonMatId : AzurWorld.DungeonEntrustManager.GetMatTypeDefaultSelect(typeId));
			m_tranRewardUp.gameObject.SetActive(value: true);
			m_rewardUpModule.SetMaterialType(EGameEvent.DoubleDrop, typeId);
		}
		_RefreshTaskTarget();
		SetDungeonMaterial(jumpDungeonMatId);
		_BindRedDot();
	}

	public void SetSelect(bool select)
	{
		m_select = select;
		m_activeSelect.Value = select;
		if (select)
		{
			AzurWorld.DungeonEntrustManager.OnCheckDungeonMaterialType(m_typeConfig.id);
		}
	}

	public void SetOffsetY(int index)
	{
		int key = index % CellOffsetYMap.Count;
		m_tranContent.anchoredPosition = new Vector2(m_tranContent.anchoredPosition.x, CellOffsetYMap.get_Item(key));
	}

	public void SetDungeonMaterial(int dungeonMaterialId)
	{
		m_curMaterial = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
		if (!(m_curMaterial == null))
		{
			_RefreshCurDungeonMaterial();
		}
	}

	public void SetShow(bool show)
	{
		if (show)
		{
			m_activeSelf.Value = 1f;
			m_animator.Play("anim_cellDungeonMaterialType_open", 0, 0f);
		}
		else
		{
			m_activeSelf.Value = 0f;
		}
	}

	public bool Select()
	{
		return m_select;
	}

	private bool _RefreshLockState()
	{
		if (m_typeConfig == null)
		{
			return false;
		}
		bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(m_typeConfig.id, EDungeonMaterialConditionType.TypeUnlock);
		m_activeLock.Value = !flag;
		m_gradientBossIcon.enabled = !flag;
		return flag;
	}

	private void _RefreshCurDungeonMaterial()
	{
		if (!(m_curMaterial == null))
		{
			TDDungeonMaterialDiff data = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(m_curMaterial.diff);
			if (data != null)
			{
				m_txtDiff.Value = data.name;
			}
			string[] pic = m_curMaterial.pic;
			if (pic != null && pic.Length > 0 && !string.IsNullOrEmpty(m_curMaterial.pic[0]))
			{
				m_imgBg.Value = m_curMaterial.pic[0];
			}
			m_textName.Value = m_curMaterial.name.value;
			m_colorName.Value = UColor.HEXtoColor(m_curMaterial.nameColor);
			m_textMission.Value = m_curMaterial.artName;
			Color color = UColor.HEXtoColor(m_curMaterial.diffColor);
			Gradient gradient = new Gradient();
			GradientColorKey[] array = new GradientColorKey[3];
			array[0].color = s_TMPGradientTopColor;
			array[0].time = 0f;
			array[1].color = s_TMPGradientTopColor;
			array[1].time = 0.279f;
			array[2].color = color;
			array[2].time = 1f;
			gradient.colorKeys = array;
			m_gradientDiff.LinearGradient = gradient;
			_RefreshIcon();
			_RefreshStar();
		}
	}

	private void _RefreshIcon()
	{
		if (m_curMaterial == null)
		{
			return;
		}
		string[] bossIcon = m_curMaterial.bossIcon;
		if (bossIcon != null && bossIcon.Length > 0 && !string.IsNullOrEmpty(m_curMaterial.bossIcon[0]))
		{
			m_activeBossIcon.Value = true;
			m_activeIcon.Value = false;
			m_imgBossIcon.Value = m_curMaterial.bossIcon[0];
			m_imageBossIcon.SetNativeSize();
			return;
		}
		m_activeBossIcon.Value = false;
		bossIcon = m_curMaterial.icon;
		if (bossIcon != null && bossIcon.Length > 0 && !string.IsNullOrEmpty(m_curMaterial.icon[m_curMaterial.iconPath - 1]))
		{
			m_imgIcon.Value = m_curMaterial.icon[m_curMaterial.iconPath - 1];
			m_activeIcon.Value = true;
		}
		else
		{
			m_activeIcon.Value = false;
		}
	}

	private void _RefreshTaskTarget()
	{
		List<int> dungeonMaterialList = AzurWorld.DungeonEntrustManager.GetDungeonMaterialList(m_typeConfig.tagId, m_typeConfig.id);
		int num = 0;
		for (int i = 0; i < dungeonMaterialList.Count; i++)
		{
			if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialDiffUnlock(dungeonMaterialList.get_Item(i)))
			{
				num = PageDungeonMaterial.GetTaskTargetByDungeonMaterialId(dungeonMaterialList.get_Item(i));
				if (num > 0)
				{
					break;
				}
			}
		}
		if (num <= 0)
		{
			m_activeTaskTarget.Value = false;
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
		if (data != null)
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.type);
			m_activeTaskTarget.Value = true;
			m_imgTaskTarget.Value = data2.mapIcon[0];
			m_imgTaskBg.Value = data2.mapIconBg[0];
		}
	}

	private void _RefreshStar()
	{
		if (AzurWorld.DungeonEntrustManager.GetDungeonMaterialInfo(m_curMaterial.id) == null)
		{
			for (int i = 0; i < m_activeStars.Length; i++)
			{
				m_activeStars[i].Value = false;
			}
			m_activeNormalLine.Value = true;
			m_activeCompleteLine.Value = false;
			return;
		}
		int num = math.max(AzurWorld.DungeonEntrustManager.GetDungeonMaterialStarNum(m_curMaterial.id), 0);
		int num2 = math.min(num, m_activeStars.Length);
		m_activeNormalLine.Value = num2 != m_activeStars.Length;
		m_activeCompleteLine.Value = num2 == m_activeStars.Length;
		for (int j = 0; j < num2; j++)
		{
			m_activeStars[j].Value = true;
		}
		for (int k = num; k < m_activeStars.Length; k++)
		{
			m_activeStars[k].Value = false;
		}
	}

	private void _OnClick()
	{
		if (!m_select)
		{
			m_onSelect?.Invoke(m_index);
		}
	}

	private void _OnClickLock()
	{
		if (!(m_typeConfig == null))
		{
			AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(m_typeConfig.id, EDungeonMaterialConditionType.TypeUnlock);
		}
	}

	private void _OnTypeUnlock(EDungeonEntrustEvents type, VarList unlockType)
	{
		if (!(m_typeConfig == null) && m_typeConfig.id == unlockType.GetInt(0))
		{
			if (bShow)
			{
				_RefreshLockState();
			}
			else
			{
				m_unlockStateDirty = true;
			}
		}
	}

	private void _BindRedDot()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetDungeonMaterialTypeRedDotKey(m_typeConfig.id), m_tranReddot.gameObject);
	}

	private void _UnbindRedDot()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetDungeonMaterialTypeRedDotKey(m_typeConfig.id));
	}
}
