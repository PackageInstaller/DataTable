using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellGameActReDungeonRankTab : UIModule
{
	private const string TAB_ID = "tab_Id";

	private const string TXT_NAME = "txt_name";

	private const string TXT_NUM = "txt_num";

	private const string COLOR_NAME = "color_name";

	private const string COLOR_DOT = "color_dot";

	private const string COLOR_NUM = "color_num";

	private LTabItemBinderWrapInt m_tabId;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LTextMeshProUGUIBinderWrapColor m_colorName;

	private LTextMeshProUGUIBinderWrapColor m_colorDot;

	private LTextMeshProUGUIBinderWrapColor m_colorNum;

	protected const string CELL_ANIMATOR = "animator";

	protected Animator m_cellAnimator;

	private readonly Color isOnColor = new Color(69f / 255f, 56f / 255f, 49f / 255f);

	private readonly Color isOffColor = new Color(139f / 255f, 115f / 255f, 101f / 255f);

	private bool m_isOn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabId = new LTabItemBinderWrapInt("tab_Id", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_colorName = new LTextMeshProUGUIBinderWrapColor("color_name", bind);
		m_colorDot = new LTextMeshProUGUIBinderWrapColor("color_dot", bind);
		m_colorNum = new LTextMeshProUGUIBinderWrapColor("color_num", bind);
		m_cellAnimator = bind.GetComponent<Animator>("animator");
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void OnRefresh(int index, int id, int curIndex)
	{
		m_tabId.Value = index;
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(id);
		m_txtName.Value = data.normalName.value;
		m_txtNum.Value = AzurWorld.DungeonEntrustManager.IntToRoman(index + 1);
		m_isOn = index == curIndex;
		if (m_isOn)
		{
			m_cellAnimator.Play("anim_ActRedungeonRank_cellLevelTab_show", 1, 1f);
		}
		else
		{
			m_cellAnimator.Play("anim_ActRedungeonRank_cellLevelTab_hide", 1, 1f);
		}
		m_cellAnimator.Update(0f);
	}

	public void OnTabSelected(int tabIndex)
	{
		bool flag = m_tabId.Value == tabIndex;
		if (m_isOn != flag)
		{
			if (flag)
			{
				m_cellAnimator.Play("anim_ActRedungeonRank_cellLevelTab_show");
			}
			else
			{
				m_cellAnimator.Play("anim_ActRedungeonRank_cellLevelTab_hide");
			}
		}
		m_colorName.Value = (flag ? isOnColor : isOffColor);
		m_colorDot.Value = (flag ? isOnColor : isOffColor);
		m_colorNum.Value = (flag ? isOnColor : isOffColor);
		m_isOn = flag;
	}
}
