using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellTaskDetail : UIModule
{
	protected const string TASK_BTN_OBJ = "taskBtnObj";

	protected const string ON_CLICK_OPEN_BIG_MAP = "on_clickOpenBigMap";

	protected const string TASK_TRACE = "taskTrace";

	protected const string TRACE_LIMIT = "traceLimit";

	protected const string ACTIVE_TRACE_LIMIT = "activeTraceLimit";

	protected const string COLOR_TASK_TRACE_ICON = "color_taskTraceIcon";

	protected const string ALPHA_ROOT = "alpha_root";

	protected const string ACTIVE_DETAILS = "activeDetails";

	protected const string ACTIVE_WAIT_BAR = "activeWaitBar";

	protected const string IMAGE_WAIT_BAR = "imageWaitBar";

	protected const string ACTIVE_GO = "active_go";

	protected const string TASK_DETAILS = "taskDetails";

	protected GameObjectBinderWrapBool m_taskBtnObj;

	protected LButtonBinderWrap<UnityAction> m_onClickOpenBigMap;

	protected LTextMeshProUGUIBinderWrap<string> m_taskTrace;

	protected LTextMeshProUGUIBinderWrap<string> m_traceLimit;

	protected GameObjectBinderWrapBool m_activeTraceLimit;

	protected LImageBinderWrapColor m_colorTaskTraceIcon;

	protected CanvasGroupBinderWrapFloat m_alphaRoot;

	protected GameObjectBinderWrapBool m_activeDetails;

	protected GameObjectBinderWrapBool m_activeWaitBar;

	protected LImageBinderWrapFloat m_imageWaitBar;

	protected GameObjectBinderWrapBool m_activeGo;

	protected LTextMeshProUGUIBinderWrap<string> m_taskDetails;

	protected const string PART_SHORT_KEY_CONTENT = "partShortKeyContent";

	protected const string LAYOUT_ROOT = "layout_root";

	protected const string BTN_TEXT_TARGET = "btn_TextTarget";

	protected const string RECT_HIT_PANEL = "rect_HitPanel";

	protected const string RECT_INFO_PANEL = "rect_InfoPanel";

	protected const string BTN_TEXT_TRACE = "btn_textTrace";

	protected const string TXT_TEXT_TRACE = "txt_textTrace";

	protected const string TXT_TEXT_TARGET = "txt_textTarget";

	protected const string TRANS_TRACE = "transTrace";

	protected const string TRANS_TEXT_TARGET = "transTextTarget";

	protected const string TRANS_TRACE_BTN = "transTraceBtn";

	protected const string ANIMATION = "animation";

	protected const string TRANS_CONTENT = "transContent";

	protected const string TRANS_TRACE_LIMIT = "transTraceLimit";

	protected const string FX = "fx";

	protected const string TRANS_LIMIT_TEXT = "transLimitText";

	protected const string PART_SHORT_KEY = "partShortKey";

	protected RectTransform m_partShortKeyContent;

	protected RectTransform m_layoutRoot;

	protected LButton m_btnTextTarget;

	protected RectTransform m_rectHitPanel;

	protected RectTransform m_rectInfoPanel;

	protected LButton m_btnTextTrace;

	protected LTextMeshProUGUI m_txtTextTrace;

	protected LTextMeshProUGUI m_txtTextTarget;

	protected RectTransform m_transTrace;

	protected RectTransform m_transTextTarget;

	protected RectTransform m_transTraceBtn;

	protected Animation m_animation;

	protected RectTransform m_transContent;

	protected RectTransform m_transTraceLimit;

	protected RectTransform m_fx;

	protected RectTransform m_transLimitText;

	protected RectTransform m_partShortKey;

	private static readonly Vector2 ContentAnchoredPosition = new Vector2(0f, -10f);

	private CellTaskDetailData m_data;

	private GameObject m_activeDetailsParent;

	private bool m_cutKey;

	private GameObject m_cutKeyObj;

	private float m_defaultContentHeight;

	private int m_delayRefreshSizeTimerId = -1;

	private float m_lastRebuiltContentHeight = -1f;

	public const string FirstAnimNew = "anim_taskitem_detail_new_in";

	private bool m_partShortKeyShowCache;

	public int jumpId { get; private set; }

	public bool showTaskBtnObj { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_partShortKeyContent = bind.GetComponent<RectTransform>("partShortKeyContent");
		m_layoutRoot = bind.GetComponent<RectTransform>("layout_root");
		m_btnTextTarget = bind.GetComponent<LButton>("btn_TextTarget");
		m_rectHitPanel = bind.GetComponent<RectTransform>("rect_HitPanel");
		m_rectInfoPanel = bind.GetComponent<RectTransform>("rect_InfoPanel");
		m_btnTextTrace = bind.GetComponent<LButton>("btn_textTrace");
		m_txtTextTrace = bind.GetComponent<LTextMeshProUGUI>("txt_textTrace");
		m_txtTextTarget = bind.GetComponent<LTextMeshProUGUI>("txt_textTarget");
		m_transTrace = bind.GetComponent<RectTransform>("transTrace");
		m_transTextTarget = bind.GetComponent<RectTransform>("transTextTarget");
		m_transTraceBtn = bind.GetComponent<RectTransform>("transTraceBtn");
		m_animation = bind.GetComponent<Animation>("animation");
		m_transContent = bind.GetComponent<RectTransform>("transContent");
		m_transTraceLimit = bind.GetComponent<RectTransform>("transTraceLimit");
		m_fx = bind.GetComponent<RectTransform>("fx");
		m_transLimitText = bind.GetComponent<RectTransform>("transLimitText");
		m_partShortKey = bind.GetComponent<RectTransform>("partShortKey");
		m_taskBtnObj = new GameObjectBinderWrapBool("taskBtnObj", bind);
		m_onClickOpenBigMap = new LButtonBinderWrap<UnityAction>("on_clickOpenBigMap", bind);
		m_taskTrace = new LTextMeshProUGUIBinderWrap<string>("taskTrace", bind);
		m_traceLimit = new LTextMeshProUGUIBinderWrap<string>("traceLimit", bind);
		m_activeTraceLimit = new GameObjectBinderWrapBool("activeTraceLimit", bind);
		m_colorTaskTraceIcon = new LImageBinderWrapColor("color_taskTraceIcon", bind);
		m_alphaRoot = new CanvasGroupBinderWrapFloat("alpha_root", bind);
		m_activeDetails = new GameObjectBinderWrapBool("activeDetails", bind);
		m_activeWaitBar = new GameObjectBinderWrapBool("activeWaitBar", bind);
		m_imageWaitBar = new LImageBinderWrapFloat("imageWaitBar", bind);
		m_activeGo = new GameObjectBinderWrapBool("active_go", bind);
		m_taskDetails = new LTextMeshProUGUIBinderWrap<string>("taskDetails", bind);
	}

	public override void Created()
	{
		if (m_activeDetails.bindData.obj is GameObject gameObject)
		{
			m_activeDetailsParent = gameObject.transform.parent?.gameObject;
		}
		m_onClickOpenBigMap.Add = OnClick;
		int anchorType = LuaShitManager.LuaConst.Get<LuaTable>("AnchorType")?.Get<int>("Middle") ?? 0;
		RectTransform rect = (showTaskBtnObj ? m_rectHitPanel : m_rectInfoPanel);
		AzurWorld.LeftHudFocusMgr?.InitSubmitKey(this, anchorType, rect);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_txtTextTarget != null)
		{
			m_txtTextTarget.OnPreRenderText += RefreshTargetSubmitKeyPosition;
		}
		ApplyData();
		if (m_btnTextTrace != null)
		{
			m_btnTextTrace.onSelected.AddListener(OnSelected);
			m_btnTextTrace.onDeselected.AddListener(OnDeselected);
			m_btnTextTrace.onClick.AddListener(OnTextTraceClick);
		}
		if (m_btnTextTarget != null)
		{
			m_btnTextTarget.onSelected.AddListener(OnSelected);
			m_btnTextTarget.onDeselected.AddListener(OnDeselected);
			m_btnTextTarget.onClick.AddListener(OnTextTraceClick);
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (m_partShortKeyContent != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainTaskToMap", 5, m_partShortKeyContent.transform as RectTransform, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	public override void OnClose()
	{
		if (m_txtTextTarget != null)
		{
			m_txtTextTarget.OnPreRenderText -= RefreshTargetSubmitKeyPosition;
		}
		base.OnClose();
		HideCutKey();
		StopDelayRefreshSize();
		if (m_btnTextTrace != null)
		{
			m_btnTextTrace.onClick.RemoveListener(OnTextTraceClick);
			m_btnTextTrace.onSelected.RemoveListener(OnSelected);
			m_btnTextTrace.onDeselected.RemoveListener(OnDeselected);
		}
		if (m_btnTextTarget != null)
		{
			m_btnTextTarget.onClick.RemoveListener(OnTextTraceClick);
			m_btnTextTarget.onSelected.RemoveListener(OnSelected);
			m_btnTextTarget.onDeselected.RemoveListener(OnDeselected);
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.LeftHudFocusMgr?.ClearAllKey(this);
		if (m_partShortKeyContent != null)
		{
			LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		}
	}

	public void SetDataContent(CellTaskDetailData data, int index, bool playAnim = false)
	{
		m_data = ((data != null) ? data : new CellTaskDetailData());
		SampleFirstFrame("anim_taskitem_detail_new_in");
		ApplyData(playAnim);
		int anchorType = LuaShitManager.LuaConst.Get<LuaTable>("AnchorType")?.Get<int>("Middle") ?? 0;
		RectTransform rect = (showTaskBtnObj ? m_rectHitPanel : m_rectInfoPanel);
		AzurWorld.LeftHudFocusMgr?.InitSubmitKey(this, anchorType, rect);
		Refresh();
		RefreshSubmitKeyVisibility();
		DelayRefreshContentHeight();
		if (playAnim)
		{
			PlayAnim("anim_taskitem_detail_new_in");
		}
	}

	public void Refresh()
	{
		RefreshContentHeight();
	}

	public bool CanShowCutKey()
	{
		if (m_data != null && !m_data.isNoTaskPlaceholder)
		{
			if (!m_data.taskBtnObj)
			{
				return IsTimeLoopTaskNode();
			}
			return true;
		}
		return false;
	}

	public void ShowCutKey()
	{
		if (!m_cutKey)
		{
			m_cutKey = true;
			InputManager.AddLeftInsertKeyListener(EInputKeyType.ETaskToMap, ShortCutClick);
			ShowWhenNewTaskHide();
		}
	}

	public void HideCutKey()
	{
		HideWhenNewTaskShow();
		if (m_cutKey)
		{
			m_cutKey = false;
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ETaskToMap, ShortCutClick);
		}
	}

	public void HideWhenNewTaskShow()
	{
		if (m_partShortKey != null)
		{
			m_partShortKeyShowCache = false;
			if (m_partShortKey.gameObject.activeSelf)
			{
				m_partShortKey.gameObject.SetActive(value: false);
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_transTraceBtn);
			}
		}
	}

	public void ShowWhenNewTaskHide()
	{
		if (m_partShortKey != null)
		{
			m_partShortKeyShowCache = true;
			bool flag = !InputManager.IsEnableGamePad;
			if (m_partShortKey.gameObject.activeSelf != flag)
			{
				m_partShortKey.gameObject.SetActive(flag);
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_transTraceBtn);
			}
		}
	}

	public void StopAnim()
	{
		m_animation?.Stop();
	}

	public void PlayAnim(string name)
	{
		if (!(m_animation == null) && !string.IsNullOrEmpty(name))
		{
			m_animation.Play(name);
		}
	}

	public void SampleFirstFrame(string name)
	{
		if (m_animation == null || string.IsNullOrEmpty(name))
		{
			return;
		}
		AnimationState animationState = m_animation.get_Item(name);
		if (animationState == null)
		{
			return;
		}
		m_animation.enabled = true;
		m_animation.Stop();
		foreach (AnimationState item in m_animation)
		{
			item.enabled = false;
			item.weight = 0f;
			item.time = 0f;
		}
		animationState.enabled = true;
		animationState.weight = 1f;
		animationState.time = 0f;
		m_animation.Sample();
		animationState.enabled = false;
		animationState.weight = 0f;
		animationState.time = 0f;
		m_animation.Stop();
	}

	public Animation GetAnimationComponent()
	{
		return m_animation;
	}

	public void RefreshWaitBar(float deltaValue)
	{
		m_imageWaitBar.Value = deltaValue;
	}

	public int GetIndex()
	{
		if (m_data == null)
		{
			return -1;
		}
		return m_data.index;
	}

	public string GetStringDesc()
	{
		return m_taskTrace.Value;
	}

	public string GetTaskDetailsText()
	{
		return m_taskDetails.Value;
	}

	private void ApplyData(bool playAnim = false)
	{
		StopAnim();
		if (m_data != null)
		{
			CellTaskDetailData data = m_data;
			bool flag = IsTimeLoopTaskNode();
			bool flag2 = data.taskBtnObj | flag;
			if (!CanShowCutKey())
			{
				HideWhenNewTaskShow();
			}
			m_activeGo.Value = data.active_go;
			m_activeDetails.Value = data.activeDetails;
			if (m_activeDetailsParent != null)
			{
				m_activeDetailsParent.SetActive(!data.hideDetailsParent);
			}
			m_taskDetails.Value = data.taskDetails ?? string.Empty;
			string text = (flag ? TDWordsTable.Get("ui_task_goto_changetime") : (data.taskTrace ?? string.Empty));
			m_taskTrace.Value = text;
			m_traceLimit.Value = data.traceLimit ?? string.Empty;
			m_taskBtnObj.Value = flag2;
			m_activeTraceLimit.Value = data.activeTraceLimit;
			m_txtTextTarget.alpha = (data.isSecondary ? 0.7f : 1f);
			m_activeWaitBar.Value = data.activeWaitBar;
			if (!playAnim)
			{
				m_alphaRoot.Value = 1f;
			}
			jumpId = data.jumpId;
			showTaskBtnObj = flag2;
			if (flag2)
			{
				string text2 = (data.isSecondary ? "#BCF6DE" : "#FFD013");
				if (ColorUtility.TryParseHtmlString(text2, out var color))
				{
					m_colorTaskTraceIcon.Value = color;
				}
				m_taskTrace.Value = WrapColorText(text, text2);
			}
		}
		if (m_txtTextTrace != null)
		{
			m_txtTextTrace.fontSize = (AppConfigManager.IsPcPlatformForUI ? 22 : 22);
		}
		if (m_txtTextTarget != null)
		{
			m_txtTextTarget.fontSize = (AppConfigManager.IsPcPlatformForUI ? 24 : 24);
		}
		if (m_transContent != null)
		{
			m_transContent.anchoredPosition = ContentAnchoredPosition;
		}
	}

	private void ShortCutClick(bool isPress)
	{
		OnClick();
	}

	private void OnClick()
	{
		if (parent is CellTaskItem cellTaskItem)
		{
			PageTask.OpenTaskJumpTarget(cellTaskItem.GetCurrentTaskId(), null, isScreenShortcutTrigger: true);
		}
	}

	private bool IsTimeLoopTaskNode()
	{
		if (parent is CellTaskItem cellTaskItem)
		{
			return PageTask.IsTimeLoopTaskNode(cellTaskItem.GetCurrentTaskId(), cellTaskItem.GetCurrentNodeId());
		}
		return false;
	}

	private void OnTextTraceClick()
	{
		if (InputManager.IsEnableGamePad)
		{
			AzurWorld.LeftHudFocusMgr?.UnFocusTaskHUD();
			OnClick();
		}
	}

	private void OnSelected()
	{
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show: true);
		RefreshContentHeight();
		if (parent is CellTaskItem cellTaskItem)
		{
			cellTaskItem.RefreshSize();
		}
	}

	private void RefreshSubmitKeyVisibility()
	{
		GetNavigationSelectable(out var selectable);
		bool show = selectable != null && selectable.isActiveAndEnabled && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == selectable.gameObject;
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show);
	}

	private void OnDeselected()
	{
		AzurWorld.LeftHudFocusMgr?.SetSubmitKey(this, show: false);
		RefreshContentHeight();
		if (parent is CellTaskItem cellTaskItem)
		{
			cellTaskItem.RefreshSize();
		}
	}

	public void GetNavigationSelectable(out LSelectable selectable)
	{
		selectable = (showTaskBtnObj ? m_btnTextTrace : m_btnTextTarget);
	}

	private void RefreshContentHeight(bool skipParentNotifyIfUnchanged = false)
	{
		if (m_transContent != null)
		{
			ForceRebuildLayout(m_transContent);
		}
		OnRefreshSize();
		if (parent is CellTaskItem { IsBatchingSizeRefresh: not false } cellTaskItem)
		{
			cellTaskItem.QueueDetailTextMeshRefresh();
		}
		else
		{
			RefreshTextMeshAfterLayout();
		}
	}

	internal void RefreshTextMeshAfterLayout()
	{
		if (m_txtTextTarget != null && m_txtTextTarget.isAwake && m_txtTextTarget.isActiveAndEnabled)
		{
			m_txtTextTarget.ForceMeshUpdate();
		}
	}

	private void RefreshTargetSubmitKeyPosition(TMP_TextInfo textInfo)
	{
		if (showTaskBtnObj || m_rectInfoPanel == null || m_rectInfoPanel.parent == null || m_txtTextTarget == null || textInfo == null)
		{
			return;
		}
		for (int num = textInfo.characterCount - 1; num >= 0; num--)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[num];
			if (tMP_CharacterInfo.isVisible)
			{
				TMP_LineInfo tMP_LineInfo = textInfo.lineInfo[tMP_CharacterInfo.lineNumber];
				Vector3 position = new Vector3(tMP_LineInfo.lineExtents.max.x, (tMP_LineInfo.ascender + tMP_LineInfo.descender) * 0.5f, 0f);
				Vector3 localPosition = m_rectInfoPanel.parent.InverseTransformPoint(m_txtTextTarget.rectTransform.TransformPoint(position));
				localPosition.z = m_rectInfoPanel.localPosition.z;
				m_rectInfoPanel.localPosition = localPosition;
				break;
			}
		}
	}

	private static void ForceRebuildLayout(RectTransform rectTransform)
	{
		if (rectTransform != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		}
	}

	private void DelayRefreshContentHeight()
	{
		StopDelayRefreshSize();
		m_delayRefreshSizeTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_delayRefreshSizeTimerId = -1;
			RefreshContentHeight(skipParentNotifyIfUnchanged: true);
		}, 0.01f, "CellTaskDetailDelayRefreshSize");
	}

	private void StopDelayRefreshSize()
	{
		if (m_delayRefreshSizeTimerId > 0)
		{
			TimerMgr.instance.Stop(m_delayRefreshSizeTimerId);
			m_delayRefreshSizeTimerId = -1;
		}
	}

	private float GetDefaultContentHeight()
	{
		if (m_defaultContentHeight > 0f)
		{
			return m_defaultContentHeight;
		}
		if (gameObject != null)
		{
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if ((object)component != null)
			{
				m_defaultContentHeight = Mathf.Max(component.sizeDelta.y, component.rect.height);
			}
		}
		if (m_defaultContentHeight <= 0f)
		{
			m_defaultContentHeight = 47.4299f;
		}
		return m_defaultContentHeight;
	}

	private void OnRefreshSize()
	{
		m_data?.refreshParentSizeCb?.Invoke();
	}

	private static string WrapColorText(string text, string htmlColor)
	{
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return "<color=" + htmlColor + ">" + text + "</color>";
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		bool active = m_partShortKeyShowCache && !InputManager.IsEnableGamePad && AppConfigManager.IsPcPlatformForUI;
		m_partShortKey.gameObject.SetActive(active);
	}

	public void ForceShow()
	{
		m_activeGo.Value = true;
	}
}
