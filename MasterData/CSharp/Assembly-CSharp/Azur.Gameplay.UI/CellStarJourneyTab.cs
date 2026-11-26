using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class CellStarJourneyTab : UIModule
{
	protected const string CELL_TAB = "cellTab";

	protected const string TXTTITLE = "txttitle";

	protected const string IMG_OFF = "img_off";

	protected const string IMG_ON = "img_on";

	protected const string TXT_TITLE_ON = "txt_titleOn";

	protected const string ANCHORED_POSITION_REDDOT_NORMAL = "anchoredPosition_reddotNormal";

	protected const string ANCHORED_POSITION_REDDOT_NEW = "anchoredPosition_reddotNew";

	protected LTabItemBinderWrapInt m_cellTab;

	protected LTextMeshProUGUIBinderWrap<string> m_txttitle;

	protected LImageBinderWrap<string> m_imgOff;

	protected LImageBinderWrap<string> m_imgOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitleOn;

	protected RectTransformBinderWrapVector2 m_anchoredPositionReddotNormal;

	protected RectTransformBinderWrapVector2 m_anchoredPositionReddotNew;

	protected const string M_REDDOT_NORMAL = "m_reddotNormal";

	protected const string M_REDDOT_NEW = "m_reddotNew";

	protected const string LAYOUT_ELEMENT = "layoutElement";

	protected const string IMG_BG_OFF = "imgBgOff";

	protected const string IMG_BG_ON = "imgBgOn";

	protected const string TMP_TITLE_ON = "tmp_titleOn";

	protected RectTransform m_mReddotNormal;

	protected RectTransform m_mReddotNew;

	protected LayoutElement m_layoutElement;

	protected LImage m_imgBgOff;

	protected LImage m_imgBgOn;

	protected LTextMeshProUGUI m_tmpTitleOn;

	private int tabId = -1;

	private readonly int NormalPreferredHeight = 150;

	private readonly int RequiredPreferredHeight = 168;

	private readonly Dictionary<int, Color> TabOutlineColors = new Dictionary<int, Color>
	{
		[1] = new Color32(145, 62, 56, 153).toColor(),
		[2] = new Color32(139, 91, 40, 153).toColor(),
		[3] = new Color32(103, 111, 59, 153).toColor(),
		[4] = new Color32(62, 101, 128, 153).toColor(),
		[5] = new Color32(75, 59, 121, 153).toColor(),
		[6] = new Color32(55, 107, 102, 153).toColor(),
		[7] = new Color32(135, 74, 97, 153).toColor()
	};

	private readonly Vector2 anchorPositionReddotNormal = new Vector2(137.6f, 52.2f);

	private readonly Vector2 anchorPositionRedNewNormal = new Vector2(151.6f, 51.8f);

	private readonly Vector2 anchorPositionReddotRequried = new Vector2(137.6f, 67.3f);

	private readonly Vector2 anchorPositionRedNewRequried = new Vector2(151.6f, 63.2f);

	private string cacheNormalRedDotStr;

	private string cacheNewRedDotStr;

	public override void BindComponent()
	{
		base.BindComponent();
		m_mReddotNormal = bind.GetComponent<RectTransform>("m_reddotNormal");
		m_mReddotNew = bind.GetComponent<RectTransform>("m_reddotNew");
		m_layoutElement = bind.GetComponent<LayoutElement>("layoutElement");
		m_imgBgOff = bind.GetComponent<LImage>("imgBgOff");
		m_imgBgOn = bind.GetComponent<LImage>("imgBgOn");
		m_tmpTitleOn = bind.GetComponent<LTextMeshProUGUI>("tmp_titleOn");
		m_cellTab = new LTabItemBinderWrapInt("cellTab", bind);
		m_txttitle = new LTextMeshProUGUIBinderWrap<string>("txttitle", bind);
		m_imgOff = new LImageBinderWrap<string>("img_off", bind);
		m_imgOn = new LImageBinderWrap<string>("img_on", bind);
		m_txtTitleOn = new LTextMeshProUGUIBinderWrap<string>("txt_titleOn", bind);
		m_anchoredPositionReddotNormal = new RectTransformBinderWrapVector2("anchoredPosition_reddotNormal", bind);
		m_anchoredPositionReddotNew = new RectTransformBinderWrapVector2("anchoredPosition_reddotNew", bind);
	}

	public override void Created()
	{
	}

	public void InitData(int _tabId)
	{
		m_cellTab.Value = _tabId;
		tabId = _tabId;
		if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(_tabId))
		{
			TDJourneyTab data = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(_tabId);
			m_txttitle.Value = data.name.value;
			m_txtTitleOn.Value = data.name.value;
			m_imgOff.Value = data.tabIconNotSelect[0];
			m_imgOn.Value = data.tabIconSelect[0];
		}
		else
		{
			MJLog.LogError("tabId:{0} \ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffdjourney_tab\ufffd\ufffd\ufffd\ufffd", _tabId, ELogModule.Journey);
		}
		InitRequired(TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(_tabId).isRequired == 1);
		UpdateRedDots();
		RefreshVisible();
	}

	private void InitRequired(bool isRequired)
	{
		if (isRequired)
		{
			m_layoutElement.preferredHeight = RequiredPreferredHeight;
		}
		else
		{
			m_layoutElement.preferredHeight = NormalPreferredHeight;
		}
		m_imgBgOff.SetNativeSize();
		m_imgBgOn.SetNativeSize();
		m_anchoredPositionReddotNew.Value = (isRequired ? anchorPositionRedNewRequried : anchorPositionRedNewNormal);
		m_anchoredPositionReddotNormal.Value = (isRequired ? anchorPositionReddotRequried : anchorPositionReddotNormal);
	}

	private void RefreshVisible()
	{
		string color = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabId).color;
		m_tmpTitleOn.style.outlineColor = ((TryParseTabOutlineColor(color, out var color2) || TabOutlineColors.TryGetValue(tabId, out color2)) ? color2 : Color.white);
		m_tmpTitleOn.RefreshStyle();
	}

	private static bool TryParseTabOutlineColor(string colorStr, out Color color)
	{
		if (ColorUtility.TryParseHtmlString(colorStr, out color))
		{
			color.a = 0.6f;
			return true;
		}
		color = Color.white;
		return false;
	}

	private void UpdateRedDots()
	{
		TDJourneyTab data = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabId);
		if (tabId > 0)
		{
			cacheNormalRedDotStr = StoreManager.GetStore<JourneyStore>().GetJourneyTabRedDotNameByTabId(tabId);
			AzurWorld.RedDotMgr.BindRedDotRenderer(cacheNormalRedDotStr, new RedDotRenderConfig(m_mReddotNormal.gameObject));
			if (data.isRequired != 1)
			{
				cacheNewRedDotStr = StoreManager.GetStore<JourneyStore>().GetJourneyTabRedDotNameByTabId(tabId, isNewRedDot: true);
				AzurWorld.RedDotMgr.BindRedDotRenderer(cacheNewRedDotStr, new RedDotRenderConfig(m_mReddotNew.gameObject));
			}
		}
		if (data.isRequired == 1)
		{
			m_mReddotNew.gameObject.SetActive(value: false);
		}
	}

	private void RemoveRedDots()
	{
		if (cacheNormalRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(cacheNormalRedDotStr);
		}
		if (cacheNewRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(cacheNewRedDotStr);
		}
		cacheNormalRedDotStr = null;
		cacheNewRedDotStr = null;
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveRedDots();
	}
}
