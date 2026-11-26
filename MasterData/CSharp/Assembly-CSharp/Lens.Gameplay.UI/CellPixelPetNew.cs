using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPixelPetNew : UILuaModule
{
	private const string EMPTY = "empty";

	private const string CONTENT = "content";

	private const string GRADE_GROUP = "gradeGroup";

	private const string GRADE_VALUE = "gradeValue";

	private const string GRADE_ICON = "gradeIcon";

	private const string MASTER_GROUP = "masterGroup";

	private const string MASTER_ICON = "masterIcon";

	private const string ON_CLICK = "onClick";

	private const string FRAME_BG = "frameBg";

	private const string MODULE_PIXEL_ICON = "module_pixelIcon";

	private const string SELECTED = "selected";

	private const string EMPTY_SELECT = "emptySelect";

	private const string ON_POINT_ENTER_SLOT = "onPointEnter_slot";

	private const string ON_POINT_EXIT_SLOT = "onPointExit_slot";

	private const string ON_POINT_ENTER_EXCHANGE = "onPointEnter_exchange";

	private const string ON_POINT_EXIT_EXCHANGE = "onPointExit_exchange";

	private const string ON_POINT_ENTER_CONTENT = "onPointEnter_content";

	private const string ON_POINT_EXIT_CONTENT = "onPointExit_content";

	private const string HUNGER_ICON_COLOR = "hungerIconColor";

	private const string RELEASE_TAG_ACTIVE = "releaseTagActive";

	private const string PET_STATUS_ACTIVE = "petStatusActive";

	private const string LIST_PET_LABORS = "list_petLabors";

	private const string ACTIVE_PET_LABOR_LIST = "active_petLaborList";

	private const string ACTIVE_EDIT = "activeEdit";

	private const string PET_LOCK_ACTIVE = "petLockActive";

	private const string DROP_ITEM = "dropItem";

	private GameObjectBinderWrapBool m_empty;

	private GameObjectBinderWrapBool m_content;

	private GameObjectBinderWrapBool m_gradeGroup;

	private LDynamicChildBinderWrap<string> m_gradeValue;

	private LDynamicChildBinderWrap<string> m_gradeIcon;

	private GameObjectBinderWrapBool m_masterGroup;

	private LImageBinderWrap<string> m_masterIcon;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LImageBinderWrap<string> m_frameBg;

	private UIBindingBinderWrap<ModulePetPixelIconNew> m_modulePixelIcon;

	private GameObjectBinderWrapBool m_selected;

	private GameObjectBinderWrapBool m_emptySelect;

	private LButtonBinderWrap<UnityAction> m_onPointEnterSlot;

	private LButtonBinderWrap<UnityAction> m_onPointExitSlot;

	private LButtonBinderWrap<UnityAction> m_onPointEnterExchange;

	private LButtonBinderWrap<UnityAction> m_onPointExitExchange;

	private LButtonBinderWrap<UnityAction> m_onPointEnterContent;

	private LButtonBinderWrap<UnityAction> m_onPointExitContent;

	private LDynamicChildBinderWrapColor m_hungerIconColor;

	private GameObjectBinderWrapBool m_releaseTagActive;

	private GameObjectBinderWrapBool m_petStatusActive;

	private LListBinderModuleWrap<CellPixelPetLaborNew> m_listPetLabors;

	private GameObjectBinderWrapBool m_activePetLaborList;

	private GameObjectBinderWrapBool m_activeEdit;

	private GameObjectBinderWrapBool m_petLockActive;

	private GameObjectBinderWrapBool m_dropItem;

	private const string IMAGE_HEAD = "ImageHead";

	private const string IMAGE_HEAD_MOBILE = "ImageHeadMobile";

	private const string BTN_IMG_CONTENT = "btn_img_content";

	private const string IMG_EMPTY = "img_empty";

	private const string REDDOT_NEW = "reddotNew";

	private const string REDDOT_GENE = "reddotGene";

	private RectTransform m_imageHead;

	private RectTransform m_imageHeadMobile;

	private RectTransform m_btnImgContent;

	private RectTransform m_imgEmpty;

	private RectTransform m_reddotNew;

	private RectTransform m_reddotGene;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imageHead = bind.GetComponent<RectTransform>("ImageHead");
		m_imageHeadMobile = bind.GetComponent<RectTransform>("ImageHeadMobile");
		m_btnImgContent = bind.GetComponent<RectTransform>("btn_img_content");
		m_imgEmpty = bind.GetComponent<RectTransform>("img_empty");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_reddotGene = bind.GetComponent<RectTransform>("reddotGene");
		m_empty = new GameObjectBinderWrapBool("empty", bind);
		m_content = new GameObjectBinderWrapBool("content", bind);
		m_gradeGroup = new GameObjectBinderWrapBool("gradeGroup", bind);
		m_gradeValue = new LDynamicChildBinderWrap<string>("gradeValue", bind);
		m_gradeIcon = new LDynamicChildBinderWrap<string>("gradeIcon", bind);
		m_masterGroup = new GameObjectBinderWrapBool("masterGroup", bind);
		m_masterIcon = new LImageBinderWrap<string>("masterIcon", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_frameBg = new LImageBinderWrap<string>("frameBg", bind);
		m_modulePixelIcon = new UIBindingBinderWrap<ModulePetPixelIconNew>("module_pixelIcon", bind, this);
		m_selected = new GameObjectBinderWrapBool("selected", bind);
		m_emptySelect = new GameObjectBinderWrapBool("emptySelect", bind);
		m_onPointEnterSlot = new LButtonBinderWrap<UnityAction>("onPointEnter_slot", bind);
		m_onPointExitSlot = new LButtonBinderWrap<UnityAction>("onPointExit_slot", bind);
		m_onPointEnterExchange = new LButtonBinderWrap<UnityAction>("onPointEnter_exchange", bind);
		m_onPointExitExchange = new LButtonBinderWrap<UnityAction>("onPointExit_exchange", bind);
		m_onPointEnterContent = new LButtonBinderWrap<UnityAction>("onPointEnter_content", bind);
		m_onPointExitContent = new LButtonBinderWrap<UnityAction>("onPointExit_content", bind);
		m_hungerIconColor = new LDynamicChildBinderWrapColor("hungerIconColor", bind);
		m_releaseTagActive = new GameObjectBinderWrapBool("releaseTagActive", bind);
		m_petStatusActive = new GameObjectBinderWrapBool("petStatusActive", bind);
		m_listPetLabors = new LListBinderModuleWrap<CellPixelPetLaborNew>("list_petLabors", bind, this);
		m_activePetLaborList = new GameObjectBinderWrapBool("active_petLaborList", bind);
		m_activeEdit = new GameObjectBinderWrapBool("activeEdit", bind);
		m_petLockActive = new GameObjectBinderWrapBool("petLockActive", bind);
		m_dropItem = new GameObjectBinderWrapBool("dropItem", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePixelIcon.Dispose();
		m_listPetLabors.Dispose();
	}

	public override void Created()
	{
	}

	public void RefreshUI(ulong guid)
	{
	}
}
