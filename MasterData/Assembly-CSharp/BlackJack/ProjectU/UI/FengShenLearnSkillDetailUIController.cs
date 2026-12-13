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
				m_skillDetailUIController.SetActiveSafely(_1: false);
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
				m_buffDetailUIController.SetActiveSafely(_1: false);
			}
			return m_buffDetailUIController;
		}
	}

	public void Init(GameObject _1)
	{
		if (!(null == _1))
		{
			GameObject gameObject = GameObjectUtility.CreateObject(_1, m_iconParentTrans);
			m_itemCtrl = GameObjectUtility.AddControllerToGameObject<FengShenLearnSkillItemUIController>(gameObject);
			m_itemCtrl.UpdateItemSelectState(-1);
			m_descText.OnLinkClick.AddListener(OnClickLinkText);
		}
	}

	public void UpdateDetail(int _1, int _1)
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(_1);
		if (configDataFengShenPracticeNodeInfo != null)
		{
			m_itemCtrl.UpdateSidePanelItem(_1, _1);
			if (FengShenGameUtil.IsLearnedPracticeNode(_1))
			{
				m_taskBtnCtrl.SetActiveSafely(_1: false);
			}
			else
			{
				int localTargetPracticeNodeId = FengShenGameUtil.GetLocalTargetPracticeNodeId();
				m_taskBtnCtrl.SetToUIStateExtra((localTargetPracticeNodeId == _1) ? "UnLock" : "Lock");
			}
			string contentText = ConfigDataUtils._0024kGb(configDataFengShenPracticeNodeInfo.DescStrKey);
			m_descText.SetContentText(contentText);
			if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId != 0)
			{
				ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(configDataFengShenPracticeNodeInfo.UnlockFaBaoId);
				SkillTypeEnum skillType = SBSectMechanismUIUtil.GetSkillType(skillInfoByFaBaoId.ID);
				SkillUIInfo skillUIInfo = new SkillUIInfo(skillInfoByFaBaoId.ID, skillType);
				m_typeText.text = skillUIInfo.m_typeValue;
				m_cdText.text = skillUIInfo.m_cdValue;
				m_selectRangeText.text = skillUIInfo.m_selectRangleValue;
				m_rangeText.text = skillUIInfo.m_rangeValue;
			}
			else
			{
				string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_FengShenPassiveSkillTip);
				m_typeText.text = text;
				string text2 = "-";
				m_cdText.text = text2;
				m_selectRangeText.text = text2;
				m_rangeText.text = text2;
			}
			switch (configDataFengShenPracticeNodeInfo.NeedTrainingProperty.Count)
			{
			case 0:
				m_understandDesc1.SetActiveSafely(_1: false);
				m_understandDesc2.SetActiveSafely(_1: false);
				m_understandDesc3.SetActiveSafely(_1: false);
				m_understandDesc4.SetActiveSafely(_1: false);
				break;
			case 1:
			{
				FengShenTrainingProperty fengShenTrainingProperty10 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				SetNeedTrainingProperty(fengShenTrainingProperty10, m_understandDesc1, m_understandValueText1);
				m_understandDesc2.SetActiveSafely(_1: false);
				m_understandDesc3.SetActiveSafely(_1: false);
				m_understandDesc4.SetActiveSafely(_1: false);
				break;
			}
			case 2:
			{
				FengShenTrainingProperty fengShenTrainingProperty8 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				FengShenTrainingProperty fengShenTrainingProperty9 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(1);
				SetNeedTrainingProperty(fengShenTrainingProperty8, m_understandDesc1, m_understandValueText1);
				SetNeedTrainingProperty(fengShenTrainingProperty9, m_understandDesc2, m_understandValueText2);
				m_understandDesc3.SetActiveSafely(_1: false);
				m_understandDesc4.SetActiveSafely(_1: false);
				break;
			}
			case 3:
			{
				FengShenTrainingProperty fengShenTrainingProperty5 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				FengShenTrainingProperty fengShenTrainingProperty6 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(1);
				FengShenTrainingProperty fengShenTrainingProperty7 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(2);
				SetNeedTrainingProperty(fengShenTrainingProperty5, m_understandDesc1, m_understandValueText1);
				SetNeedTrainingProperty(fengShenTrainingProperty6, m_understandDesc2, m_understandValueText2);
				SetNeedTrainingProperty(fengShenTrainingProperty7, m_understandDesc3, m_understandValueText3);
				m_understandDesc4.SetActiveSafely(_1: false);
				break;
			}
			case 4:
			{
				FengShenTrainingProperty fengShenTrainingProperty = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(0);
				FengShenTrainingProperty fengShenTrainingProperty2 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(1);
				FengShenTrainingProperty fengShenTrainingProperty3 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(2);
				FengShenTrainingProperty fengShenTrainingProperty4 = configDataFengShenPracticeNodeInfo.NeedTrainingProperty.get_Item(3);
				SetNeedTrainingProperty(fengShenTrainingProperty, m_understandDesc1, m_understandValueText1);
				SetNeedTrainingProperty(fengShenTrainingProperty2, m_understandDesc2, m_understandValueText2);
				SetNeedTrainingProperty(fengShenTrainingProperty3, m_understandDesc3, m_understandValueText3);
				SetNeedTrainingProperty(fengShenTrainingProperty4, m_understandDesc4, m_understandValueText4);
				break;
			}
			default:
				Debug.LogError("ConfigDataPracticeInfo.NeedTrainingProperty count out of scope of support.");
				break;
			}
			m_teamExpValueText.text = "+" + configDataFengShenPracticeNodeInfo.AddTeamExp;
			if (FengShenGameUtil.CanPracticeTargetNode(_1))
			{
				m_confirmCtrl.SetToUIStateExtra("Normal", true);
			}
			else if (FengShenGameUtil.IsLearnedPracticeNode(_1))
			{
				m_confirmCtrl.SetToUIStateExtra("UnLock", true);
			}
			else
			{
				m_confirmCtrl.SetToUIStateExtra("Gray", true);
			}
		}
	}

	private void SetNeedTrainingProperty(FengShenTrainingProperty _1, CommonUIStateController _1, Text _1)
	{
		_1.SetActiveSafely(_1: true);
		_1.SetToUIStateExtra(GetPropertyUIStateNameByType(_1.Type));
		_1.text = UIUtility.GetNumberStr(FengShenGameUtil.GetPropertyValueByType(_1.Type), _1.Value);
	}

	private string GetPropertyUIStateNameByType(FengShenTrainingPropertyType _1)
	{
		return _1 switch
		{
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command => "Wuli", 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect => "Minjie", 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force => "Jianren", 
			FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm => "Zhilue", 
			_ => string.Empty, 
		};
	}

	private void OnClickLinkText(string _1, string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			if (_1 == "skill")
			{
				SkillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, _1: false);
			}
			else if (_1 == "buff")
			{
				BuffDetailUIController.UpdateAndShow(result);
			}
		}
	}
}
