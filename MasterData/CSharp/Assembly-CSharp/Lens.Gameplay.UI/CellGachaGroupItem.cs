using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGachaGroupItem : UIModule, IUpdateSystem
{
	protected const string TXT_NAME = "txt_name";

	protected const string TAB_ITEM_ID = "tab_itemId";

	protected const string TXT_MARK = "txt_mark";

	protected const string ON_CLICK_TAB = "onClick_tab";

	protected const string IMG_NORMAL = "img_normal";

	protected const string IMG_SELECT_BG = "img_selectBg";

	protected const string IMG_SELECT = "img_select";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTabItemBinderWrapInt m_tabItemId;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMark;

	protected LTabItemBinderWrap<UnityAction> m_onClickTab;

	protected LImageBinderWrap<string> m_imgNormal;

	protected LImageBinderWrap<string> m_imgSelectBg;

	protected LImageBinderWrap<string> m_imgSelect;

	protected const string REDDOT_NEW = "reddotNew";

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string CELL_GACHA_TAB_ITEM = "cellGachaTabItem";

	protected const string ANIMATOR = "animator";

	protected const string CTRL = "ctrl";

	protected RectTransform m_reddotNew;

	protected RectTransform m_reddotNormal;

	protected RectTransform m_cellGachaTabItem;

	protected Animator m_animator;

	protected LUIStateController m_ctrl;

	private double m_startTime;

	private double m_endTime;

	private TDGacha m_data;

	private bool countTime;

	private LTabItem tabItem;

	private bool preOpenState;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_cellGachaTabItem = bind.GetComponent<RectTransform>("cellGachaTabItem");
		m_animator = bind.GetComponent<Animator>("animator");
		m_ctrl = bind.GetComponent<LUIStateController>("ctrl");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_tabItemId = new LTabItemBinderWrapInt("tab_itemId", bind);
		m_txtMark = new LTextMeshProUGUIBinderWrap<string>("txt_mark", bind);
		m_onClickTab = new LTabItemBinderWrap<UnityAction>("onClick_tab", bind);
		m_imgNormal = new LImageBinderWrap<string>("img_normal", bind);
		m_imgSelectBg = new LImageBinderWrap<string>("img_selectBg", bind);
		m_imgSelect = new LImageBinderWrap<string>("img_select", bind);
	}

	public override void Created()
	{
		m_onClickTab.Add = OnClickTab;
		tabItem = m_cellGachaTabItem.GetComponent<LTabItem>();
		m_animator.keepAnimatorStateOnDisable = true;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_onClickTab.Remove = OnClickTab;
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"GachaPoolNew_{m_data.gachaId}");
		AzurWorld.RedDotMgr.UnBindRedDotRenderer($"GachaChoose_{m_data.gachaId}");
	}

	public void SetData(TDGacha data, int index, LTabGroup tabGroup)
	{
		tabItem.Group = tabGroup;
		preOpenState = false;
		countTime = true;
		m_data = data;
		m_txtName.Value = data.gachaName.value;
		m_tabItemId.Value = index;
		TDGachaType data2 = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(data.gachaType);
		if (data2 != null)
		{
			m_txtMark.Value = data2.mark.value;
		}
		GameUtil.GetTimelimitById(data.timelimit, out var startTime, out var endTime);
		m_startTime = startTime;
		m_endTime = endTime;
		AzurWorld.RedDotMgr.BindRedDotRenderer($"GachaPoolNew_{data.gachaId}", m_reddotNew.gameObject);
		if (data.selfChoose != 0)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer($"GachaChoose_{data.gachaId}", m_reddotNormal.gameObject);
		}
		else
		{
			m_reddotNormal.gameObject.SetActive(value: false);
		}
		string format = "Assets/ResourcesAssets/UI/Texture/GachaBg/GachaRoleTab/tex_gacha_tag{0}_{1}.png";
		m_imgNormal.Value = string.Format(format, data.gachaId, "off");
		m_imgSelect.Value = string.Format(format, data.gachaId, "on");
		m_imgSelectBg.Value = string.Format(format, data.gachaId, "on_bg");
		m_ctrl.SetToUIState(data.gachaId.ToString());
		(m_txtName.bindData.obj as LTextMeshProUGUI).RefreshStyle();
	}

	public void Reset()
	{
		countTime = false;
	}

	private void OnClickTab()
	{
	}

	public void OnUpdate(float time)
	{
		if (countTime && m_data != null)
		{
			bool flag = TimeUtility.NowServer >= m_startTime && TimeUtility.NowServer <= m_endTime;
			gameObject.SetActive(flag);
			if (preOpenState && !flag)
			{
				EventAdapter<EGachaEvent>.instance.DispatchEvent(EGachaEvent.OnGachaPoolClosed, VarList.Get() < m_data.gachaId);
			}
			preOpenState = flag;
		}
	}

	public void SetChooseAnimation(bool choose)
	{
		m_animator.SetBool("Choose", choose);
	}
}
