using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleKiBoSkillDesc : UIModule
{
	private const string ON_CLICK_LEFT = "onClick_left";

	private const string ON_CLICK_RIGHT = "onClick_right";

	private const string TXT_SKILL_NAME = "txt_skillName";

	private const string TXT_SKILL_LEVEL = "txt_skillLevel";

	private const string TXT_SKILL_DESC = "txt_skillDesc";

	private const string IMG_SKILL_ICON = "img_skillIcon";

	private const string LIST_PERSET_TIP_IMGS = "list_persetTipImgs";

	private const string TXT_FEATURE_NAME = "txt_featureName";

	private const string ACTIVE_SKILL = "active_skill";

	private const string ACTIVE_FEATURE = "active_feature";

	private const string COLOR_LEFT_DESATURATE = "color_leftDesaturate";

	private const string COLOR_RIGHT_DESATURATE = "color_rightDesaturate";

	private const string ON_DRAG_BEGIN = "onDragBegin";

	private const string ON_DRAG_END = "onDragEnd";

	private LButtonBinderWrap<UnityAction> m_onClickLeft;

	private LButtonBinderWrap<UnityAction> m_onClickRight;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillName;

	private LTextMeshProUGUIBinderWrapFloat m_txtSkillLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillDesc;

	private LImageBinderWrap<string> m_imgSkillIcon;

	private LListBinderModuleWrap<CellTeamPresetTip> m_listPersetTipImgs;

	private LTextMeshProUGUIBinderWrap<string> m_txtFeatureName;

	private GameObjectBinderWrapBool m_activeSkill;

	private GameObjectBinderWrapBool m_activeFeature;

	private LTextMeshProUGUIBinderWrapColor m_colorLeftDesaturate;

	private LTextMeshProUGUIBinderWrapColor m_colorRightDesaturate;

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBegin;

	private LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragEnd;

	private const string DRAG_RECT = "dragRect";

	private const string DESC_LAYOUT = "descLayout";

	private RectTransform m_dragRect;

	private VerticalLayoutGroup m_descLayout;

	private int curIndex;

	private int previousType = 1;

	private int nextType = 2;

	private List<PetSkillInfo> skillList;

	private Vector2 beginPos;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dragRect = bind.GetComponent<RectTransform>("dragRect");
		m_descLayout = bind.GetComponent<VerticalLayoutGroup>("descLayout");
		m_onClickLeft = new LButtonBinderWrap<UnityAction>("onClick_left", bind);
		m_onClickRight = new LButtonBinderWrap<UnityAction>("onClick_right", bind);
		m_txtSkillName = new LTextMeshProUGUIBinderWrap<string>("txt_skillName", bind);
		m_txtSkillLevel = new LTextMeshProUGUIBinderWrapFloat("txt_skillLevel", bind);
		m_txtSkillDesc = new LTextMeshProUGUIBinderWrap<string>("txt_skillDesc", bind);
		m_imgSkillIcon = new LImageBinderWrap<string>("img_skillIcon", bind);
		m_listPersetTipImgs = new LListBinderModuleWrap<CellTeamPresetTip>("list_persetTipImgs", bind, this);
		m_txtFeatureName = new LTextMeshProUGUIBinderWrap<string>("txt_featureName", bind);
		m_activeSkill = new GameObjectBinderWrapBool("active_skill", bind);
		m_activeFeature = new GameObjectBinderWrapBool("active_feature", bind);
		m_colorLeftDesaturate = new LTextMeshProUGUIBinderWrapColor("color_leftDesaturate", bind);
		m_colorRightDesaturate = new LTextMeshProUGUIBinderWrapColor("color_rightDesaturate", bind);
		m_onDragBegin = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragBegin", bind);
		m_onDragEnd = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragEnd", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPersetTipImgs.Dispose();
	}

	public override void Created()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.SkillInfoSwicth, OnSkillInfoSwitch);
		m_onClickLeft.Add = OnClickLeft;
		m_onClickRight.Add = OnClickRight;
		m_onDragBegin.Add = OnDragBegin;
		m_onDragEnd.Add = OnDragEnd;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.SkillInfoSwicth, OnSkillInfoSwitch);
	}

	private void OnSkillInfoSwitch(EKiboDuelEvent e, VarList v)
	{
	}

	private void OnClickLeft()
	{
	}

	private void OnClickRight()
	{
	}

	private void DealSwitch(bool isAdd)
	{
	}

	private void RefreshSelected()
	{
		if (curIndex <= skillList.Count - 1)
		{
			PetSkillInfo petSkillInfo = skillList.get_Item(curIndex);
			int skillId = petSkillInfo.skillId;
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
			string value = data.name.value;
			string skillDescribe = TDSkillLevelTable.GetSkillDescribe(TDSkillLevelTable.GetSkillLevel(skillId, petSkillInfo.skillLevel));
			if (petSkillInfo.isSkill)
			{
				m_activeFeature.Value = false;
				m_activeSkill.Value = true;
				m_txtSkillName.Value = value;
				m_txtSkillLevel.Value = petSkillInfo.skillLevel;
				m_descLayout.padding.left = 105;
				m_imgSkillIcon.Value = data.icon[0];
			}
			if (petSkillInfo.isFeature)
			{
				m_activeFeature.Value = true;
				m_activeSkill.Value = false;
				m_txtFeatureName.Value = value;
				m_descLayout.padding.left = 78;
			}
			m_txtSkillDesc.Value = skillDescribe;
		}
	}

	public void InitModule(List<PetSkillInfo> data)
	{
		curIndex = 0;
		skillList = data;
		InitSkillList(data);
	}

	private void InitSkillList(List<PetSkillInfo> data)
	{
		m_listPersetTipImgs.Count = data.Count;
		RefreshSelected();
	}

	private void OnDragBegin(Vector2 screenPos)
	{
	}

	private void OnDragEnd(Vector2 screenPos)
	{
	}
}
