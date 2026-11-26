using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellGameActivityItem : UIModule
{
	protected const string ACT_NAME = "act_name";

	protected const string ACT_NAME_SELECTED = "act_name_selected";

	protected const string IMG_TYPE = "img_type";

	protected const string IMG_CHOOSE_HEAD = "img_choose_head";

	protected const string IMG_CHOOSE_BG = "img_choose_bg";

	protected const string ACTIVE_PLACEHOLDER = "active_placeholder";

	protected const string GO_NORMAL_COMPLETED = "go_normal_completed";

	protected const string BTN_CLICK_ACT = "btn_click_act";

	protected const string POS_REDDOT = "pos_reddot";

	protected const string ACT_CHOOSE_BG = "act_choose_bg";

	protected const string COLOR_IMG = "color_img";

	private LTextMeshProUGUIBinderWrap<string> m_txtActName;

	private LTextMeshProUGUIBinderWrap<string> m_txtActNameSelected;

	private LImageBinderWrap<string> m_imgType;

	private LImageBinderWrap<string> m_imgChooseHead;

	private LImageBinderWrap<string> m_imgChooseBg;

	private GameObjectBinderWrapBool m_activePlaceholder;

	private GameObjectBinderWrapBool m_goNormalCompleted;

	private LButtonBinderWrap<UnityAction> m_onClickAct;

	private RectTransformBinderWrapVector2 m_posReddot;

	private GameObjectBinderWrapBool m_activeChooseBg;

	protected LImageBinderWrapColor m_colorImg;

	private const string REDDOT_NORMAL_SELECT = "reddotNormalSelect";

	private const string TXT_LAYOUT_ELEMENT = "txtLayoutElement";

	private const string TXT_CONTENT_SIZE_FITTER = "txtContentSizeFitter";

	private const string TMP = "TMP";

	private const string SELECTED_TMP = "selectedTMP";

	private const string LAYOUT_ELEMENT = "layoutElement";

	private const string ANIMATOR_CELL = "cellAnimator";

	private const string REDDOT_NEW = "reddotNew";

	private RectTransform m_reddotNormalSelect;

	private LayoutElement m_txtLayoutElement;

	private ContentSizeFitter m_txtContentSizeFitter;

	private LTextMeshProUGUI m_TMP;

	private LTextMeshProUGUI m_selectedTMP;

	private LayoutElement m_layoutElement;

	private Animator m_cellAnimator;

	private RectTransform m_reddotNew;

	private int m_actId;

	private Action<int> m_onClickActivity;

	private bool m_isChoose;

	private string reddotName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtActName = new LTextMeshProUGUIBinderWrap<string>("act_name", bind);
		m_txtActNameSelected = new LTextMeshProUGUIBinderWrap<string>("act_name_selected", bind);
		m_imgType = new LImageBinderWrap<string>("img_type", bind);
		m_imgChooseHead = new LImageBinderWrap<string>("img_choose_head", bind);
		m_imgChooseBg = new LImageBinderWrap<string>("img_choose_bg", bind);
		m_activePlaceholder = new GameObjectBinderWrapBool("active_placeholder", bind);
		m_goNormalCompleted = new GameObjectBinderWrapBool("go_normal_completed", bind);
		m_onClickAct = new LButtonBinderWrap<UnityAction>("btn_click_act", bind);
		m_posReddot = new RectTransformBinderWrapVector2("pos_reddot", bind);
		m_activeChooseBg = new GameObjectBinderWrapBool("act_choose_bg", bind);
		m_reddotNormalSelect = bind.GetComponent<RectTransform>("reddotNormalSelect");
		m_txtLayoutElement = bind.GetComponent<LayoutElement>("txtLayoutElement");
		m_txtContentSizeFitter = bind.GetComponent<ContentSizeFitter>("txtContentSizeFitter");
		m_TMP = bind.GetComponent<LTextMeshProUGUI>("TMP");
		m_selectedTMP = bind.GetComponent<LTextMeshProUGUI>("selectedTMP");
		m_layoutElement = bind.GetComponent<LayoutElement>("layoutElement");
		m_cellAnimator = bind.GetComponent<Animator>("cellAnimator");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_colorImg = new LImageBinderWrapColor("color_img", bind);
	}

	public override void Created()
	{
		m_onClickAct.Add = OnClickActivity;
	}

	public override void OnClose()
	{
		m_onClickAct.Remove = OnClickActivity;
		if (reddotName != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(reddotName);
			reddotName = null;
		}
		base.OnClose();
	}

	public int GetActId()
	{
		return m_actId;
	}

	public void OnRefresh(int actId, int index, bool isChoose, string textColor, string textOutlineColor, string decorateImgColor, Action<int> onClickActivity)
	{
		m_actId = actId;
		m_onClickActivity = onClickActivity;
		if (!ColorUtility.TryParseHtmlString(textColor, out var color))
		{
			color = new Color(0f, 0f, 0f, 1f);
		}
		if (!ColorUtility.TryParseHtmlString(textOutlineColor, out var color2))
		{
			color2 = new Color(0f, 0f, 0f, 1f);
		}
		m_selectedTMP.color = color;
		m_selectedTMP.style.outlineColor = color2;
		m_selectedTMP.RefreshStyle();
		if (!ColorUtility.TryParseHtmlString(decorateImgColor, out var color3))
		{
			color3 = new Color(1f, 1f, 1f, 1f);
		}
		m_colorImg.Value = color3;
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		string activityName = GetActivityName(data);
		m_txtActName.Value = activityName;
		m_txtActNameSelected.Value = activityName;
		if (data.tabBg != null && data.tabBg.Length != 0)
		{
			m_imgChooseBg.Value = data.tabBg[0];
		}
		if (data.tabImg != null && data.tabImg.Length != 0)
		{
			m_imgChooseHead.Value = data.tabImg[0];
		}
		if (data.typeIcon != null && data.typeIcon.Length != 0)
		{
			m_imgType.Value = data.typeIcon[0];
		}
		CheckTMPLayout(activityName);
		RefreshCompleted();
		RefreshSelectedState(isChoose, isAnim: false);
		RefreshRedDot();
	}

	private string GetActivityName(TDGameEvents tdGameEvent)
	{
		if (tdGameEvent.type == 90 && tdGameEvent.endTaskId > 0)
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(tdGameEvent.endTaskId);
			if (data != null)
			{
				return data.name.value;
			}
		}
		return tdGameEvent.name.value;
	}

	private void RefreshCompleted()
	{
		bool value = true;
		if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out var gameEventData))
		{
			value = gameEventData.IsActivityCompleted();
		}
		m_goNormalCompleted.Value = value;
	}

	public void OnChange(bool isChoose)
	{
		RefreshSelectedState(isChoose, isAnim: true);
		RefreshRedDot();
		RefreshCompleted();
	}

	public void CheckTMPLayout(string name)
	{
		int num = 16;
		int num2 = 10;
		int length = name.Length;
		m_txtContentSizeFitter.enabled = false;
		m_txtLayoutElement.ignoreLayout = false;
		m_activePlaceholder.Value = false;
		if (length <= num2)
		{
			m_txtContentSizeFitter.enabled = false;
			m_txtLayoutElement.ignoreLayout = false;
			m_activePlaceholder.Value = false;
			return;
		}
		if (length <= num)
		{
			m_activePlaceholder.Value = true;
			m_txtLayoutElement.ignoreLayout = true;
			m_txtContentSizeFitter.enabled = true;
			return;
		}
		num = 18;
		m_txtContentSizeFitter.enabled = false;
		m_TMP.autoSizeTextContainer = true;
		if (length > num)
		{
			m_TMP.text = m_TMP.text.Substring(0, 18) + "...";
		}
	}

	private void RefreshSelectedState(bool isChoose, bool isAnim)
	{
		bool flag = false;
		if (m_isChoose != isChoose)
		{
			flag = true;
		}
		m_isChoose = isChoose;
		if (m_actId <= 0)
		{
			return;
		}
		m_cellAnimator.SetBool("Choose", m_isChoose);
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		GetActivityName(data);
		if (!isAnim)
		{
			if (flag)
			{
				if (isChoose)
				{
					m_cellAnimator.Play("choose_init", 1, 0f);
				}
				else
				{
					m_cellAnimator.Play("normal_init", 1, 0f);
				}
			}
			m_cellAnimator.Update(0f);
			m_activeChooseBg.Value = false;
			m_activeChooseBg.Value = true;
		}
		if (m_isChoose)
		{
			m_txtLayoutElement.preferredHeight = 145.7f;
		}
		else
		{
			m_txtLayoutElement.preferredHeight = 115.5912f;
		}
	}

	private void OnClickActivity()
	{
		m_onClickActivity?.Invoke(m_actId);
	}

	private void RefreshRedDot()
	{
		bool flag = false;
		if (!AzurWorld.RedDotMgr.HaveNew($"GameAct_New_{m_actId}"))
		{
			flag = true;
		}
		if (!flag && StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out var gameEventData))
		{
			flag = gameEventData.GetRedState() || gameEventData.GetPtShopRedState();
		}
		if (flag)
		{
			m_reddotNew.gameObject.SetActive(value: true);
			if (!m_isChoose)
			{
				m_posReddot.Value = new Vector2(-77f, -43f);
			}
			else
			{
				m_posReddot.Value = new Vector2(20f, -19f);
			}
		}
		else
		{
			m_reddotNew.gameObject.SetActive(value: false);
		}
	}
}
