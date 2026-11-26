using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScienceTreeItem3Product : CellScienceTreeItemBase
{
	protected const string BTN_CLICK = "btnClick";

	protected const string LEARNED_ACTIVE = "learnedActive";

	protected const string SELECTED_ACTIVE = "selectedActive";

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected GameObjectBinderWrapBool m_learnedActive;

	protected GameObjectBinderWrapBool m_selectedActive;

	protected const string BG = "bg";

	protected const string ICON_LOCK = "icon_lock";

	protected const string ICON_UNLOCK = "icon_unlock";

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_SELECTED = "img_selected";

	protected const string IMG_SELECTED1 = "img_selected1";

	protected const string IMG_SELECTED2 = "img_selected2";

	protected const string CONOR_ICON_LOCK = "conor_icon_lock";

	protected const string CONOR_ICON_UNLOCK = "conor_icon_unlock";

	protected const string ANIMATOR = "animator";

	protected LImage m_bg;

	protected LImage m_iconLock;

	protected LImage m_iconUnlock;

	protected LDynamicReddot m_reddotNormal;

	protected LTextMeshProUGUI m_txtName;

	protected LImage m_imgSelected;

	protected LImage m_imgSelected1;

	protected LImage m_imgSelected2;

	protected LImage m_conorIconLock;

	protected LImage m_conorIconUnlock;

	protected Animator m_animator;

	private const string SfxChildOpen = "Play_SFX_System_UI_Tech_Menu_Feature_Child_Open";

	private new static readonly string[] TypeBgColors = new string[3] { "#dcc6b8", "#cecfa8", "#c3d3df" };

	public override void BindComponent()
	{
		base.BindComponent();
		m_bg = bind.GetComponent<LImage>("bg");
		m_iconLock = bind.GetComponent<LImage>("icon_lock");
		m_iconUnlock = bind.GetComponent<LImage>("icon_unlock");
		m_reddotNormal = bind.GetComponent<LDynamicReddot>("reddotNormal");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_imgSelected = bind.GetComponent<LImage>("img_selected");
		m_imgSelected1 = bind.GetComponent<LImage>("img_selected1");
		m_imgSelected2 = bind.GetComponent<LImage>("img_selected2");
		m_conorIconLock = bind.GetComponent<LImage>("conor_icon_lock");
		m_conorIconUnlock = bind.GetComponent<LImage>("conor_icon_unlock");
		m_animator = bind.GetComponent<Animator>("animator");
		m_btnClick = new LButtonBinderWrap<UnityAction>("btnClick", bind);
		m_learnedActive = new GameObjectBinderWrapBool("learnedActive", bind);
		m_selectedActive = new GameObjectBinderWrapBool("selectedActive", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnClick;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void Refresh(CellScienceTreeItemData data)
	{
		SetData(data);
		Refresh();
	}

	public override void Refresh()
	{
		if (bind == null || techTreeId <= 0)
		{
			return;
		}
		PageHomeScienceMain pageHomeScienceMain = parent as PageHomeScienceMain;
		TDHomeTechnologyTree tDHomeTechnologyTree = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
		TDHomeTechnology tDHomeTechnology = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(TechnologyStore.GetStore().GetTechnologyTplId(techTreeId, 1));
		if (tDHomeTechnology.newTechnologyProduct == null || tDHomeTechnology.newTechnologyProduct.Count == 0)
		{
			gameObject.ActiveTrans(isActive: false);
			return;
		}
		TechnologyStore store = TechnologyStore.GetStore();
		TechnologyNodeStatus technologyNodeStatus = ((data.IsNode1Lock || pageHomeScienceMain.LockNodes.Contains(techTreeId)) ? TechnologyNodeStatus.Closed : store.GetTechnologyNodeStatus(techTreeId));
		m_txtName.text = tDHomeTechnologyTree.name.value;
		m_bg.color = CellScienceTreeItemBase.TypeBgColorValues[tDHomeTechnologyTree.category - 1];
		switch (technologyNodeStatus)
		{
		case TechnologyNodeStatus.Closed:
		case TechnologyNodeStatus.Locked:
		case TechnologyNodeStatus.Activatable:
		case TechnologyNodeStatus.CanUpgrade:
			m_txtName.color = CellScienceTreeItemBase.LockedTypeColorValues[tDHomeTechnologyTree.category - 1];
			break;
		case TechnologyNodeStatus.MaxLevel:
			m_txtName.color = CellScienceTreeItemBase.TypeColorValues[tDHomeTechnologyTree.category - 1];
			break;
		}
		switch (technologyNodeStatus)
		{
		case TechnologyNodeStatus.Closed:
		case TechnologyNodeStatus.Locked:
			SetAnimatorState(m_animator, 0);
			m_iconLock.LoadSprite(tDHomeTechnologyTree.icon.GetValueOrDefault(0));
			m_conorIconLock.LoadSprite(tDHomeTechnologyTree.markIcon.GetValueOrDefault(0));
			break;
		case TechnologyNodeStatus.Activatable:
		case TechnologyNodeStatus.CanUpgrade:
		case TechnologyNodeStatus.MaxLevel:
			SetAnimatorState(m_animator, 1, "Play_SFX_System_UI_Tech_Menu_Feature_Child_Open");
			m_iconUnlock.LoadSprite(tDHomeTechnologyTree.icon.GetValueOrDefault(0));
			m_conorIconUnlock.LoadSprite(tDHomeTechnologyTree.markIcon.GetValueOrDefault(0));
			break;
		}
		Color selectImgColorValue = GetSelectImgColorValue(technologyNodeStatus, tDHomeTechnologyTree.category);
		m_imgSelected.color = selectImgColorValue;
		m_imgSelected1.color = selectImgColorValue;
		m_imgSelected2.color = selectImgColorValue;
		m_selectedActive.Value = pageHomeScienceMain.SelectedTechTreeId.HasValue && pageHomeScienceMain.SelectedTechTreeId.Value == techTreeId;
	}

	public override void OnSelect(int techTreeId)
	{
		m_selectedActive.Value = base.techTreeId == techTreeId;
	}
}
