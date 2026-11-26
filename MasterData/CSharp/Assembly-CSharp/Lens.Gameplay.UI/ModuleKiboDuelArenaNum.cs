using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleKiboDuelArenaNum : UIModule
{
	protected const string ACTIVE_ROOT = "active_root";

	protected const string TXT_CUR_NUM = "txt_curNum";

	protected const string TXT_MAX_NUM = "txt_maxNum";

	protected const string COLOR_CUR_NUM = "color_curNum";

	protected GameObjectBinderWrapBool m_activeRoot;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaxNum;

	protected LTextMeshProUGUIBinderWrapColor m_colorCurNum;

	private static readonly Color s_normalColor = ParseHtmlColor("#FFFFFF");

	private static readonly Color s_overLimitColor = ParseHtmlColor("#ca5252");

	private int m_maxNum;

	private int m_curNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_txtCurNum = new LTextMeshProUGUIBinderWrap<string>("txt_curNum", bind);
		m_txtMaxNum = new LTextMeshProUGUIBinderWrap<string>("txt_maxNum", bind);
		m_colorCurNum = new LTextMeshProUGUIBinderWrapColor("color_curNum", bind);
	}

	public override void Created()
	{
		m_activeRoot.Value = false;
	}

	public void InitModule()
	{
		m_maxNum = TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_COST_LIMIT").intVal;
		m_activeRoot.Value = true;
		m_curNum = 0;
	}

	public void SetCurNum(int num)
	{
		m_curNum = num;
		RefreshView();
	}

	public int GetCurNum()
	{
		return m_curNum;
	}

	public void SetActive(bool active)
	{
		m_activeRoot.Value = active;
		if (active)
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		m_txtCurNum.Value = m_curNum.ToString();
		m_colorCurNum.Value = ((m_curNum > m_maxNum) ? s_overLimitColor : s_normalColor);
		m_txtMaxNum.Value = "/" + m_maxNum;
	}

	private static Color ParseHtmlColor(string hex)
	{
		ColorUtility.TryParseHtmlString(hex, out var color);
		return color;
	}
}
