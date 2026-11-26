using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultipleRoulette : UIModule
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

	private EMultipleRouletteFunc eFunc;

	private GameObject obj_ban;

	private UIDarkenSafeHelper m_darkenSafeHelper;

	private bool isUnlock;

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
		m_onClickSelect.Add = ClickSelected;
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		m_onClickSelect.Remove = ClickSelected;
	}

	public void InitCell(EMultipleRouletteFunc _eFunc, string funcName, string funcIcon)
	{
		eFunc = _eFunc;
		m_goEmpty.Value = false;
		if (eFunc == EMultipleRouletteFunc.None)
		{
			m_goNormal.Value = false;
		}
		else
		{
			m_goNormal.Value = true;
			m_txtName.Value = funcName;
			m_imgIcon.Value = funcIcon;
		}
		isUnlock = true;
		if (eFunc == EMultipleRouletteFunc.PetBattle)
		{
			SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
			isUnlock = store.GetSystemIsOpen(1015) && store.GetSystemIsOpen(1010);
		}
		obj_ban.SetActive(!isUnlock);
	}

	private void ClickSelected()
	{
		if (eFunc == EMultipleRouletteFunc.PetBattle && !isUnlock)
		{
			string value = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1015).lockTips.value;
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
		}
		else
		{
			MultipleRouletteArgs multipleRouletteArgs = ClassManager.Get<MultipleRouletteArgs>();
			multipleRouletteArgs.eFunc = eFunc;
			Emit(EMultipleRoulette.ClickSelected, (BaseModuleEventArgs)multipleRouletteArgs);
		}
	}

	public void ControllerSelected()
	{
		ClickSelected();
	}
}
