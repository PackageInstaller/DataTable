using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleButtonSingle : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string TXT_NAME_EN = "txt_nameEn";

	private const string TXT_NUM = "txt_num";

	private const string TXT_NUM_OLD = "txt_numOld";

	private const string IMG_ICON = "img_icon";

	private const string ACTIVE_IMG_ICON = "active_img_icon";

	private const string ACTIVE_NODE_COST = "active_node_cost";

	private const string ACTIVE_BG = "activeBg";

	private const string TXT_ALPHA = "txt_alpha";

	private const string BTN_INTERACTABLE = "btn_interactable";

	private const string ON_CLICK = "onClick";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameEn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtNumOld;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_activeImgIcon;

	private GameObjectBinderWrapBool m_activeNodeCost;

	private GameObjectBinderWrapBool m_activeBg;

	private CanvasGroupBinderWrapFloat m_txtAlpha;

	private LButtonBinderWrapBool m_btnInteractable;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private Action m_callback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameEn = new LTextMeshProUGUIBinderWrap<string>("txt_nameEn", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_txtNumOld = new LTextMeshProUGUIBinderWrap<string>("txt_numOld", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeImgIcon = new GameObjectBinderWrapBool("active_img_icon", bind);
		m_activeNodeCost = new GameObjectBinderWrapBool("active_node_cost", bind);
		m_activeBg = new GameObjectBinderWrapBool("activeBg", bind);
		m_txtAlpha = new CanvasGroupBinderWrapFloat("txt_alpha", bind);
		m_btnInteractable = new LButtonBinderWrapBool("btn_interactable", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	private void OnClick()
	{
		m_callback?.Invoke();
	}

	public void SetData(string txtName, Action callback, ModuleButtonSingleParams _params = null)
	{
		if (_params == null)
		{
			_params = new ModuleButtonSingleParams();
		}
		if (!string.IsNullOrEmpty(_params.nameTxtColor))
		{
			txtName = WrapColor(txtName, _params.nameTxtColor);
		}
		m_txtName.Value = txtName ?? string.Empty;
		m_txtNameEn.Value = GetDecorateEnglish(txtName) ?? "DEFAULT";
		m_callback = callback;
		if (_params.txtNum == 0)
		{
			m_activeNodeCost.Value = false;
			m_activeImgIcon.Value = false;
			m_txtNum.Value = string.Empty;
		}
		else
		{
			m_activeNodeCost.Value = _params.active_node_cost ?? true;
			if ((!_params.showIcon) ?? false)
			{
				m_activeImgIcon.Value = false;
			}
			else
			{
				m_activeImgIcon.Value = true;
				if (_params.itemType.HasValue && _params.itemId.HasValue)
				{
					LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", _params.itemType.Value, _params.itemId.Value);
					if (luaTable != null)
					{
						string text = luaTable.Get<string>("smallIcon");
						string text2 = luaTable.Get<string>("icon");
						m_imgIcon.Value = (string.IsNullOrEmpty(text) ? text2 : text);
					}
				}
			}
			string text3 = ConvertTxtNumToString(_params.txtNum);
			if (_params.itemType.HasValue && _params.itemId.HasValue && LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", _params.itemType.Value, _params.itemId.Value) < _params.txtNum)
			{
				text3 = WrapColor(text3, "#FFA6A6");
			}
			m_txtNum.Value = text3;
		}
		if (_params.activeBg.HasValue)
		{
			m_activeBg.Value = _params.activeBg.Value;
		}
		if (_params.nameTxtAlpha.HasValue)
		{
			m_txtAlpha.Value = _params.nameTxtAlpha.Value;
		}
		m_btnInteractable.Value = _params.btnInteractable ?? true;
	}

	public void SetData(string txtName, Action callback, LuaTable paramTable)
	{
		ModuleButtonSingleParams moduleButtonSingleParams = new ModuleButtonSingleParams();
		if (paramTable != null)
		{
			if (paramTable.ContainsKey("txtNum"))
			{
				moduleButtonSingleParams.txtNum = paramTable.Get<int>("txtNum");
			}
			if (paramTable.ContainsKey("itemId"))
			{
				moduleButtonSingleParams.itemId = paramTable.Get<int>("itemId");
			}
			if (paramTable.ContainsKey("itemType"))
			{
				moduleButtonSingleParams.itemType = paramTable.Get<int>("itemType");
			}
			if (paramTable.ContainsKey("showIcon"))
			{
				moduleButtonSingleParams.showIcon = paramTable.Get<bool>("showIcon");
			}
			if (paramTable.ContainsKey("active_node_cost"))
			{
				moduleButtonSingleParams.active_node_cost = paramTable.Get<bool>("active_node_cost");
			}
			if (paramTable.ContainsKey("activeBg"))
			{
				moduleButtonSingleParams.activeBg = paramTable.Get<bool>("activeBg");
			}
			if (paramTable.ContainsKey("nameTxtColor"))
			{
				moduleButtonSingleParams.nameTxtColor = paramTable.Get<string>("nameTxtColor");
			}
			if (paramTable.ContainsKey("nameTxtAlpha"))
			{
				moduleButtonSingleParams.nameTxtAlpha = (float)paramTable.Get<double>("nameTxtAlpha");
			}
			if (paramTable.ContainsKey("btnInteractable"))
			{
				moduleButtonSingleParams.btnInteractable = paramTable.Get<bool>("btnInteractable");
			}
		}
		SetData(txtName, callback, moduleButtonSingleParams);
	}

	private static string ConvertTxtNumToString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}

	private static string WrapColor(string text, string colorHex)
	{
		if (text == null)
		{
			text = string.Empty;
		}
		if (string.IsNullOrEmpty(colorHex))
		{
			return text;
		}
		return "<color=" + colorHex + ">" + text + "</color>";
	}

	private static string GetDecorateEnglish(string txtName)
	{
		return null;
	}
}
