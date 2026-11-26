using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSocialRoulette : UIModule
{
	private const string GO_EMPTY = "go_empty";

	private const string TXT_INDEX = "txt_index";

	private const string GO_NORMAL = "go_normal";

	private const string IMG_ICON = "img_icon";

	private const string ON_CLICK_SELECT = "onClick_select";

	private const string TXT_NAME = "txt_name";

	private GameObjectBinderWrapBool m_goEmpty;

	private LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	private GameObjectBinderWrapBool m_goNormal;

	private LImageBinderWrap<string> m_imgIcon;

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private const string RECT_BTN = "rectBtn";

	private RectTransform m_rectBtn;

	private int index;

	private int type;

	private uint id;

	private GameObject obj_ban;

	private UIDarkenSafeHelper m_darkenSafeHelper;

	public uint ID => id;

	public int Index => index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_rectBtn = bind.GetComponent<RectTransform>("rectBtn");
	}

	public override void Created()
	{
		obj_ban = bind.GetComponent<RectTransform>("obj_ban")?.gameObject;
		m_darkenSafeHelper = bind.GetComponent<UIDarkenSafeHelper>("darkenSafeHelper");
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		m_onClickSelect.Remove = ClickSelected;
	}

	public void SetForbidden(HashSet<int> forbiddenType)
	{
		if (forbiddenType.Contains(type))
		{
			obj_ban?.SetActive(value: true);
			m_darkenSafeHelper?.SetGray();
		}
	}

	public void InitCell(bool isInit, int _index)
	{
		m_txtIndex.Value = (_index + 1).ToString();
		index = _index + 1;
		id = StoreManager.GetStore<SocialRouletteStore>().GetSocialRouletteWheelByIndex(index).id;
		if (isInit)
		{
			m_onClickSelect.Remove = ClickSelected;
			m_onClickSelect.Add = ClickSelected;
		}
		RefreshEmotion();
	}

	private void RefreshEmotion()
	{
		if (id != 0)
		{
			m_goNormal.Value = true;
			m_goEmpty.Value = false;
			TDSocialWheel data = TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetData((int)id);
			type = data.type;
			m_txtName.Value = data.name.value;
			m_imgIcon.Value = ((data.icon.Length != 0) ? data.icon[0] : "");
		}
		else
		{
			m_goEmpty.Value = true;
			m_goNormal.Value = false;
		}
	}

	public uint GetId()
	{
		return id;
	}

	private void ClickSelected()
	{
		SocialRouletteArgs socialRouletteArgs = ClassManager.Get<SocialRouletteArgs>();
		socialRouletteArgs.index = (uint)index;
		socialRouletteArgs.type = type;
		socialRouletteArgs.id = id;
		Emit(ESocialRoulette.ClickSelected, (BaseModuleEventArgs)socialRouletteArgs);
	}

	public void ControllerSelected()
	{
		ClickSelected();
	}

	public void EquipSelected()
	{
		SocialRouletteArgs socialRouletteArgs = ClassManager.Get<SocialRouletteArgs>();
		socialRouletteArgs.id = id;
		socialRouletteArgs.type = type;
		Emit(ESocialRoulette.ClickEquip, (BaseModuleEventArgs)socialRouletteArgs);
	}

	public bool CompareRaycastGo(GameObject go)
	{
		int childCount = m_rectBtn.childCount;
		for (int i = 0; i < childCount; i++)
		{
			if (go == m_rectBtn.GetChild(i).gameObject)
			{
				return true;
			}
		}
		return false;
	}

	private void OnBtnLongClick()
	{
	}
}
