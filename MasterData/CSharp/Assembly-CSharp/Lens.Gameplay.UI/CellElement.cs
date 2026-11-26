using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellElement : UIModule
{
	private const string ON_CLICK_ICON = "on_click_icon";

	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string TXT_NUM = "txt_num";

	private const string IMG_FILL = "img_fill";

	private const string GO_RIGHTLINE = "go_rightline";

	private const string GO_IMGBG = "go_imgbg";

	private const string GO_DOWNLINE = "go_downline";

	private const string GO_MAXFILL = "go_maxfill";

	private const string GO_COMMONFILL = "go_commonfill";

	private LButtonBinderWrap<UnityAction> m_onClickIcon;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LImageBinderWrapFloat m_imgFill;

	private GameObjectBinderWrapBool m_goRightline;

	private GameObjectBinderWrapBool m_goImgbg;

	private GameObjectBinderWrapBool m_goDownline;

	private GameObjectBinderWrapBool m_goMaxfill;

	private GameObjectBinderWrapBool m_goCommonfill;

	private const string RECT_LINE_DOWN = "rectLineDown";

	private RectTransform m_rectLineDown;

	private int _index;

	private int _id;

	private Vector2 rightAnchorPosition = new Vector2(-11.4f, -57.7002f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectLineDown = bind.GetComponent<RectTransform>("rectLineDown");
		m_onClickIcon = new LButtonBinderWrap<UnityAction>("on_click_icon", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_imgFill = new LImageBinderWrapFloat("img_fill", bind);
		m_goRightline = new GameObjectBinderWrapBool("go_rightline", bind);
		m_goImgbg = new GameObjectBinderWrapBool("go_imgbg", bind);
		m_goDownline = new GameObjectBinderWrapBool("go_downline", bind);
		m_goMaxfill = new GameObjectBinderWrapBool("go_maxfill", bind);
		m_goCommonfill = new GameObjectBinderWrapBool("go_commonfill", bind);
	}

	public override void Created()
	{
		m_onClickIcon.Add = OnBtnClick;
	}

	public void Refresh(int index, int id)
	{
		_id = id;
		int num = LuaShitManager.L_PlayerStore.DoFunc<int, int>("getCurrencyNum", _id);
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(id, showErrorTips: false);
		m_txtName.Value = ((data.rowOffset != 0) ? data.name.value : string.Empty);
		m_imgIcon.Value = ResolveCurrencyIconPath((data.rowOffset != 0 && data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
		int num2 = LuaShitManager.L_PlayerStore.DoFunc<int, int>("getElementCurrencyMaxNum", _id);
		m_imgFill.Value = (float)num / (float)num2;
		if (num == num2)
		{
			m_goMaxfill.Value = true;
			m_goCommonfill.Value = false;
			m_txtNum.Value = $"<color=#EF5743><size=24>{num}</size>/{num2}</color>";
		}
		else
		{
			m_goMaxfill.Value = false;
			m_goCommonfill.Value = true;
			m_txtNum.Value = $"<size=24>{num}</size>/{num2}";
		}
		if (((index + 1) & 1) == 0)
		{
			m_goRightline.Value = false;
			m_rectLineDown.anchoredPosition = rightAnchorPosition;
			m_rectLineDown.rotation = Quaternion.Euler(0f, 180f, 0f);
		}
		else
		{
			m_goRightline.Value = true;
		}
		if ((index + 1) % 4 == 3 || (index + 1) % 4 == 0)
		{
			m_goImgbg.Value = true;
		}
		else
		{
			m_goImgbg.Value = false;
		}
	}

	public void HasLastElement(bool isLast)
	{
		m_goDownline.Value = !isLast;
	}

	private void OnBtnClick()
	{
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", 10, _id);
	}

	private static string ResolveCurrencyIconPath(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return string.Empty;
		}
		if (int.TryParse(raw, out var result))
		{
			LuaTable table = LuaShitManager.GetTable("L_Config");
			if (table == null)
			{
				return string.Empty;
			}
			return table.DoFunc<int, string>("getPathByHash", result);
		}
		return raw;
	}
}
