using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenLearnSkillDetailUIController : UIControllerBase
{
	private const string PropertyUIState_Command = "Wuli";

	private const string PropertyUIState_Intellect = "Minjie";

	private const string PropertyUIState_Force = "Jianren";

	private const string PropertyUIState_Charm = "Zhilue";

	private const string LearnBtnUIState_CanLearn = "Normal";

	private const string LearnBtnUIState_CantLearn = "Gray";

	private const string LearnBtnUIState_AlreadyLearned = "UnLock";

	private BattleSkillDescItemUIController m_skillDetailUIController;

	private BuffDescItemUIController m_buffDetailUIController;

	[AutoBind("./Detail/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_taskBtnCtrl;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmCtrl;

	[AutoBind("./Detail/IconItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconParentTrans;

	[AutoBind("./Detail/SkillEffect/DescView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	[AutoBind("./Detail/UnderstandGroup/Desc1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_understandDesc1;

	[AutoBind("./Detail/UnderstandGroup/Desc1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_understandValueText1;

	[AutoBind("./Detail/UnderstandGroup/Desc2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_understandDesc2;

	[AutoBind("./Detail/UnderstandGroup/Desc2/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_understandValueText2;

	[AutoBind("./Detail/UnderstandGroup/Desc3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_understandDesc3;

	[AutoBind("./Detail/UnderstandGroup/Desc3/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_understandValueText3;

	[AutoBind("./Detail/UnderstandGroup/Desc4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_understandDesc4;

	[AutoBind("./Detail/UnderstandGroup/Desc4/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_understandValueText4;

	[AutoBind("./Detail/RewardGroup/Desc/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamExpValueText;

	[AutoBind("./Detail/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	[AutoBind("./Detail/InfoGroup/Dispersed/DispersedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdText;

	[AutoBind("./Detail/InfoGroup/Spread/SpreadText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectRangeText;

	[AutoBind("./Detail/InfoGroup/Steal/StealText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeText;

	public FengShenLearnSkillItemUIController m_itemCtrl { get; private set; }

	private BattleSkillDescItemUIController SkillDetailUIController
	{
		get
		{
			if (m_skillDetailUIController == null)
			{
				m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_iconParentTrans.parent.transform);
				m_skillDetailUIController.SetActiveSafely(p2: false);
			}
			return m_skillDetailUIController;
		}
	}

	private BuffDescItemUIController BuffDetailUIController
	{
		get
		{
			if (m_buffDetailUIController == null)
			{
				m_buffDetailUIController = BuffDescItemUIController.Create(m_iconParentTrans.parent.transform);
				m_buffDetailUIController.SetActiveSafely(p2: false);
			}
			return m_buffDetailUIController;
		}
	}

	public void Init(GameObject p1)
	{
		if (!(null == p1))
		{
			GameObject p2 = GameObjectUtility.CreateObject(p1, m_iconParentTrans);
			m_itemCtrl = GameObjectUtility.AddControllerToGameObject<FengShenLearnSkillItemUIController>(p2);
			m_itemCtrl.UpdateItemSelectState(-1);
			m_descText.OnLinkClick.AddListener(OnClickLinkText);
		}
	}

	public void UpdateDetail(int p1, int p2)
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(p1);
		if (configDataFengShenPracticeNodeInfo != null)
		{
			m_itemCtrl.UpdateSidePanelItem(p1, p2);
			if (FengShenGameUtil.IsLearnedPracticeNode(p1))
			{
				m_taskBtnCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				int localTargetPracticeNodeId = FengShenGameUtil.GetLocalTargetPracticeNodeId();
				m_taskBtnCtrl.SetToUIStateExtra((localTargetPracticeNodeId == p1) ? "UnLock" : "Lock");
			}
			string contentText = ConfigDataUtils._0024Shb(configDataFengShenPracticeNodeInfo.DescStrKey);
			m_descText.SetContentText(contentText);
			if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId != 0)
			{
				ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(configDataFengShenPracticeNodeInfo.UnlockFaBaoId);
				SkillUIInfo skillUIInfo = new SkillUIInfo(p2: SBSectMechanismUIUtil.GetSkillType(skillInfoByFaBaoId.ID), p1: skillInfoByFaBaoId.ID);
				m_typeText.text = skillUIInfo.m_typeValue;
				m_cdText.text = skillUIInfo.m_cdValue;
				m_selectRangeText.text = skillUIInfo.m_selectRangleValue;
				m_rangeText.text = skillUIInfo.m_rangeValue;
			}
			else
			{
				string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_FengShenPassiveSkillTip);
				m_typeText.text = text;
				string text2 = "-";
				m_cdText.text = text2;
				m_selectRangeText.text = text2;
				m_rangeText.text = text2;
			}
			switch (configDataFengShenPracticeNodeInfo.NeedTrainingProperty.Count)
			{
			case 0:
				m_understandDesc1.SetActiveSafely(p2: false);
				m_understandDesc2.SetActiveSafely(p2: false);
				m_understandDesc3.SetActiveSafely(p2: false);
				m_understandDesc4.SetActiveSafely(p2: false);
				break;
			case 1:
			{
				FengShenTrainingProperty p12 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				SetNeedTrainingProperty(p12, m_understandDesc1, m_understandValueText1);
				m_understandDesc2.SetActiveSafely(p2: false);
				m_understandDesc3.SetActiveSafely(p2: false);
				m_understandDesc4.SetActiveSafely(p2: false);
				break;
			}
			case 2:
			{
				FengShenTrainingProperty p10 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				FengShenTrainingProperty p11 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(1);
				SetNeedTrainingProperty(p10, m_understandDesc1, m_understandValueText1);
				SetNeedTrainingProperty(p11, m_understandDesc2, m_understandValueText2);
				m_understandDesc3.SetActiveSafely(p2: false);
				m_understandDesc4.SetActiveSafely(p2: false);
				break;
			}
			case 3:
			{
				FengShenTrainingProperty p7 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				FengShenTrainingProperty p8 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(1);
				FengShenTrainingProperty p9 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(2);
				SetNeedTrainingProperty(p7, m_understandDesc1, m_understandValueText1);
				SetNeedTrainingProperty(p8, m_understandDesc2, m_understandValueText2);
				SetNeedTrainingProperty(p9, m_understandDesc3, m_understandValueText3);
				m_understandDesc4.SetActiveSafely(p2: false);
				break;
			}
			case 4:
			{
				FengShenTrainingProperty p3 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				FengShenTrainingProperty p4 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(1);
				FengShenTrainingProperty p5 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(2);
				FengShenTrainingProperty p6 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(3);
				SetNeedTrainingProperty(p3, m_understandDesc1, m_understandValueText1);
				SetNeedTrainingProperty(p4, m_understandDesc2, m_understandValueText2);
				SetNeedTrainingProperty(p5, m_understandDesc3, m_understandValueText3);
				SetNeedTrainingProperty(p6, m_understandDesc4, m_understandValueText4);
				break;
			}
			default:
				Debug.LogError("ConfigDataPracticeInfo.NeedTrainingProperty count out of scope of support.");
				break;
			}
			m_teamExpValueText.text = "+" + configDataFengShenPracticeNodeInfo.AddTeamExp;
			if (FengShenGameUtil.CanPracticeTargetNode(p1))
			{
				m_confirmCtrl.SetToUIStateExtra("Normal", p2: true);
			}
			else if (FengShenGameUtil.IsLearnedPracticeNode(p1))
			{
				m_confirmCtrl.SetToUIStateExtra("UnLock", p2: true);
			}
			else
			{
				m_confirmCtrl.SetToUIStateExtra("Gray", p2: true);
			}
		}
	}

	private void SetNeedTrainingProperty(FengShenTrainingProperty p1, CommonUIStateController p2, Text p3)
	{
		p2.SetActiveSafely(p2: true);
		p2.SetToUIStateExtra(GetPropertyUIStateNameByType(p1.Type));
		p3.text = UIUtility.GetNumberStr(FengShenGameUtil.GetPropertyValueByType(p1.Type), p1.Value);
	}

	private string GetPropertyUIStateNameByType(FengShenTrainingPropertyType p1)
	{
		return p1 switch
		{
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command => "Wuli", 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect => "Minjie", 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force => "Jianren", 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm => "Zhilue", 
			_ => string.Empty, 
		};
	}

	private void OnClickLinkText(string p1, string p2)
	{
		if (int.TryParse(p2, out var result))
		{
			if (p1 == "skill")
			{
				SkillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, p3: false);
			}
			else if (p1 == "buff")
			{
				BuffDetailUIController.UpdateAndShow(result);
			}
		}
	}
}
