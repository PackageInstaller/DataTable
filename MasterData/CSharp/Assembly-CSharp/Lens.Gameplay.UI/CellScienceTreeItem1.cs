using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScienceTreeItem1 : CellScienceTreeItemBase
{
	protected const string BTN_CLICK = "btnClick";

	protected const string CONDITIONS = "conditions";

	protected const string CONDITIONS_ACTIVE = "conditionsActive";

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LListBinderModuleWrap<CellScienceConditon> m_conditions;

	protected GameObjectBinderWrapBool m_conditionsActive;

	protected const string LOCK_ICON = "lock_icon";

	protected const string UNLOCK_ICON = "unlock_icon";

	protected const string LOCK = "lock";

	protected const string MAT_REPLACER = "matReplacer";

	protected const string TXT_NAME = "txt_Name";

	protected const string TXT_DEC = "txt_Dec";

	protected const string ANIMATOR = "animator";

	protected LImage m_lockIcon;

	protected LImage m_unlockIcon;

	protected RectTransform m_lock;

	protected LImageMaterialReplacer m_matReplacer;

	protected LTextMeshProUGUI m_txtName;

	protected LTextMeshProUGUI m_txtDec;

	protected Animator m_animator;

	private const string DefaltBg = "Assets/ResourcesAssets/UI/Texture/HomeScience/tex_home_technology02_img_04.png";

	private const string SfxParentOpen = "Play_SFX_System_UI_Tech_Menu_Feature_parent_Open";

	private TDHomeTechnology nextTechTpl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_lockIcon = bind.GetComponent<LImage>("lock_icon");
		m_unlockIcon = bind.GetComponent<LImage>("unlock_icon");
		m_lock = bind.GetComponent<RectTransform>("lock");
		m_matReplacer = bind.GetComponent<LImageMaterialReplacer>("matReplacer");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_Name");
		m_txtDec = bind.GetComponent<LTextMeshProUGUI>("txt_Dec");
		m_animator = bind.GetComponent<Animator>("animator");
		m_btnClick = new LButtonBinderWrap<UnityAction>("btnClick", bind);
		m_conditions = new LListBinderModuleWrap<CellScienceConditon>("conditions", bind, this);
		m_conditionsActive = new GameObjectBinderWrapBool("conditionsActive", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_conditions.Dispose();
	}

	public override void Created()
	{
		m_conditions.SetOnAddAction(OnConditionListAdd);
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
		TDHomeTechnologyTree tDHomeTechnologyTree = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
		if (data.type == PageHomeScienceMain.TechTreeNodeType.Tire1Left)
		{
			m_unlockIcon.LoadSprite("Assets/ResourcesAssets/UI/Texture/HomeScience/tex_home_technology02_img_04.png", isAtlas: false);
			SetAnimatorState(m_animator, 1, "Play_SFX_System_UI_Tech_Menu_Feature_parent_Open");
			m_conditionsActive.Value = false;
			m_lock.gameObject.ActiveTrans(isActive: false);
			m_txtName.gameObject.ActiveTrans(isActive: false);
			m_txtDec.gameObject.ActiveTrans(isActive: false);
			return;
		}
		m_txtName.gameObject.ActiveTrans(isActive: true);
		m_txtDec.gameObject.ActiveTrans(isActive: true);
		m_txtName.text = tDHomeTechnologyTree.name.value;
		if (data.level == 0 || !data.isOpened)
		{
			SetAnimatorState(m_animator, 0);
			m_lockIcon.LoadSprite(tDHomeTechnologyTree.icon.SafeGetDataSlient(1), isAtlas: false);
			TechnologyStore store = TechnologyStore.GetStore();
			m_conditionsActive.Value = true;
			int technologyTplId = store.GetTechnologyTplId(techTreeId, 1);
			if (technologyTplId > 0)
			{
				TDHomeTechnology tDHomeTechnology = (nextTechTpl = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId));
				if (tDHomeTechnology.unlockCondi1 != null)
				{
					m_conditions.Count = tDHomeTechnology.unlockCondi1.Count;
				}
			}
			else
			{
				m_conditions.Count = 0;
			}
		}
		else
		{
			SetAnimatorState(m_animator, 1, "Play_SFX_System_UI_Tech_Menu_Feature_parent_Open");
			m_unlockIcon.LoadSprite(tDHomeTechnologyTree.icon.SafeGetDataSlient(1), isAtlas: false);
			m_conditionsActive.Value = false;
		}
	}

	private void OnConditionListAdd(GameObject go, int index, bool isAnim, CellScienceConditon cell)
	{
		cell.SetData(nextTechTpl.unlockCondi1.get_Item(index));
	}

	protected override void OnClick()
	{
	}
}
