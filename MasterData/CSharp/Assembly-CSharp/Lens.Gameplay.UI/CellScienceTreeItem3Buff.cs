using System.Collections.Generic;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using SoftMasking;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScienceTreeItem3Buff : CellScienceTreeItemBase
{
	private struct StatusConfig
	{
		public string bgPath;
	}

	protected const string RECOMMAND_ACTIVE = "recommandActive";

	protected const string BTN_CLICK = "btnClick";

	protected const string LEARNED_ACTIVE = "learnedActive";

	protected const string SELECTED_ACTIVE = "selectedActive";

	protected GameObjectBinderWrapBool m_recommandActive;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected GameObjectBinderWrapBool m_learnedActive;

	protected GameObjectBinderWrapBool m_selectedActive;

	protected const string BG = "bg";

	protected const string ICON_ACTIVE = "icon_active";

	protected const string LOCK_ICON = "lock_Icon";

	protected const string UNLOCK_ICON = "unlock_Icon";

	protected const string TXT_NAME = "txt_name";

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string IMG_SELECTED = "img_selected";

	protected const string IMG_SELECTED1 = "img_selected1";

	protected const string IMG_SELECTED2 = "img_selected2";

	protected const string IMG_TEXT_DEC = "imgTextDec";

	protected const string CONOR_ICON_ACTIVE = "conor_icon_active";

	protected const string CONOR_ICON_LOCK = "conor_icon_lock";

	protected const string CONOR_ICON_UNLOCK = "conor_icon_unlock";

	protected const string MASK_ICON = "mask_Icon";

	protected const string ANIMATOR = "animator";

	protected LImage m_bg;

	protected LImage m_iconActive;

	protected LImage m_lockIcon;

	protected LImage m_unlockIcon;

	protected LTextMeshProUGUI m_txtName;

	protected LDynamicReddot m_reddotNormal;

	protected LImage m_imgSelected;

	protected LImage m_imgSelected1;

	protected LImage m_imgSelected2;

	protected LImage m_imgTextDec;

	protected LImage m_conorIconActive;

	protected LImage m_conorIconLock;

	protected LImage m_conorIconUnlock;

	protected SoftMask m_maskIcon;

	protected Animator m_animator;

	private const string SfxUnlock = "Play_SFX_System_UI_Tech_Unlock";

	private const string SfxOpen = "Play_SFX_System_UI_Tech_Open";

	private const string SfxChildOpen = "Play_SFX_System_UI_Tech_Unlock_Lock";

	private static readonly Dictionary<TechnologyNodeStatus, StatusConfig> statusConfigs = new Dictionary<TechnologyNodeStatus, StatusConfig>
	{
		{
			TechnologyNodeStatus.Closed,
			new StatusConfig
			{
				bgPath = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_15.png"
			}
		},
		{
			TechnologyNodeStatus.Locked,
			new StatusConfig
			{
				bgPath = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_15.png"
			}
		},
		{
			TechnologyNodeStatus.Activatable,
			new StatusConfig
			{
				bgPath = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_14.png"
			}
		},
		{
			TechnologyNodeStatus.CanUpgrade,
			new StatusConfig
			{
				bgPath = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_14.png"
			}
		},
		{
			TechnologyNodeStatus.MaxLevel,
			new StatusConfig
			{
				bgPath = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_14.png"
			}
		}
	};

	private static readonly string[] TypeBgs = new string[3] { "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_16.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_18.png", "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg_17.png" };

	public override void BindComponent()
	{
		base.BindComponent();
		m_bg = bind.GetComponent<LImage>("bg");
		m_iconActive = bind.GetComponent<LImage>("icon_active");
		m_lockIcon = bind.GetComponent<LImage>("lock_Icon");
		m_unlockIcon = bind.GetComponent<LImage>("unlock_Icon");
		m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_reddotNormal = bind.GetComponent<LDynamicReddot>("reddotNormal");
		m_imgSelected = bind.GetComponent<LImage>("img_selected");
		m_imgSelected1 = bind.GetComponent<LImage>("img_selected1");
		m_imgSelected2 = bind.GetComponent<LImage>("img_selected2");
		m_imgTextDec = bind.GetComponent<LImage>("imgTextDec");
		m_conorIconActive = bind.GetComponent<LImage>("conor_icon_active");
		m_conorIconLock = bind.GetComponent<LImage>("conor_icon_lock");
		m_conorIconUnlock = bind.GetComponent<LImage>("conor_icon_unlock");
		m_maskIcon = bind.GetComponent<SoftMask>("mask_Icon");
		m_animator = bind.GetComponent<Animator>("animator");
		m_recommandActive = new GameObjectBinderWrapBool("recommandActive", bind);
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
		AzurWorld.RedDotMgr.BindRedDotRenderer($"HomeTechnologyTreeNode_{data.techTreeId}", m_reddotNormal.gameObject);
	}

	public override void Refresh()
	{
		if (bind != null && techTreeId > 0)
		{
			PageHomeScienceMain pageHomeScienceMain = parent as PageHomeScienceMain;
			TDHomeTechnologyTree tDHomeTechnologyTree = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
			TechnologyStore store = TechnologyStore.GetStore();
			TechnologyNodeStatus technologyNodeStatus = ((data.IsNode1Lock || pageHomeScienceMain.LockNodes.Contains(techTreeId) || (m_topData != null && !store.getTechnologyInfo(m_topData.techTreeId).isOpened)) ? TechnologyNodeStatus.Closed : store.GetTechnologyNodeStatus(techTreeId));
			m_txtName.text = tDHomeTechnologyTree.name.value;
			switch (technologyNodeStatus)
			{
			case TechnologyNodeStatus.Closed:
			case TechnologyNodeStatus.Locked:
				m_txtName.color = CellScienceTreeItemBase.DisableColorValue;
				break;
			case TechnologyNodeStatus.Activatable:
			case TechnologyNodeStatus.CanUpgrade:
				m_txtName.color = CellScienceTreeItemBase.CanLevelupColorValue;
				break;
			case TechnologyNodeStatus.MaxLevel:
				m_bg.LoadSprite(TypeBgs[tDHomeTechnologyTree.category - 1]);
				m_txtName.color = CellScienceTreeItemBase.TypeColorValues[tDHomeTechnologyTree.category - 1];
				break;
			}
			bool flag = (m_topData == null || store.getTechnologyInfo(m_topData.techTreeId).isOpened) && needLevel <= AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
			bool flag2 = (pageHomeScienceMain != null && pageHomeScienceMain.IsRecommendTechTree(techTreeId) && !data.IsNode1Lock) & flag;
			if (_lastRecommandValue && flag2 == _lastRecommandValue)
			{
				m_recommandActive.Value = true;
			}
			else
			{
				m_recommandActive.Value = flag2 && technologyNodeStatus != TechnologyNodeStatus.Closed;
			}
			_lastRecommandValue = m_recommandActive.Value;
			switch (technologyNodeStatus)
			{
			case TechnologyNodeStatus.Closed:
			case TechnologyNodeStatus.Locked:
				m_lockIcon.LoadSprite(tDHomeTechnologyTree.icon.GetValueOrDefault(0));
				m_conorIconLock.LoadSprite(tDHomeTechnologyTree.markIcon.GetValueOrDefault(0));
				SetAnimatorState(m_animator, (!flag) ? (-1) : 0, "Play_SFX_System_UI_Tech_Unlock_Lock");
				break;
			case TechnologyNodeStatus.Activatable:
			case TechnologyNodeStatus.CanUpgrade:
				m_unlockIcon.LoadSprite(tDHomeTechnologyTree.icon.GetValueOrDefault(0));
				m_conorIconUnlock.LoadSprite(tDHomeTechnologyTree.markIcon.GetValueOrDefault(0));
				SetAnimatorState(m_animator, 1, "Play_SFX_System_UI_Tech_Unlock");
				break;
			case TechnologyNodeStatus.MaxLevel:
				m_iconActive.LoadSprite(tDHomeTechnologyTree.icon.GetValueOrDefault(0));
				m_conorIconActive.LoadSprite(tDHomeTechnologyTree.markIcon.GetValueOrDefault(0));
				m_imgTextDec.color = CellScienceTreeItemBase.TypeDecTxtColorValues[tDHomeTechnologyTree.category - 1];
				SetAnimatorState(m_animator, 2, null, "Play_SFX_System_UI_Tech_Open");
				break;
			}
			Color selectImgColorValue = GetSelectImgColorValue(technologyNodeStatus, tDHomeTechnologyTree.category);
			m_imgSelected.color = selectImgColorValue;
			m_imgSelected1.color = selectImgColorValue;
			m_imgSelected2.color = selectImgColorValue;
			m_selectedActive.Value = pageHomeScienceMain.SelectedTechTreeId.HasValue && pageHomeScienceMain.SelectedTechTreeId.Value == techTreeId;
		}
	}

	public override void OnSelect(int techTreeId)
	{
		m_selectedActive.Value = base.techTreeId == techTreeId;
	}
}
