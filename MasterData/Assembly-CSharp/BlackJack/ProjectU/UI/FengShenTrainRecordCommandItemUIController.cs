using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainRecordCommandItemUIController : UIControllerBase
{
	private GameObjectPoolIns m_propItemPool = new GameObjectPoolIns();

	private readonly List<FengShenTrainingPropertyType> m_allPropContainsTypeList = new List<FengShenTrainingPropertyType>
	{
		FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command,
		FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm,
		FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force,
		FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect
	};

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TitleGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./TitleGroup/PropertyGroup/NormalIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_titleIcon;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Layout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRoot;

	[AutoBind("./Layout/NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItemObj;

	public void Init()
	{
		m_propItemPool.Setup(m_propItemObj, m_propRoot);
		m_propItemObj.SetActiveSafely(p2: false);
	}

	public void UpdatePropItem(int p1, List<FengShenTrainingPropertyInfo> p2, bool p3 = true)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
		m_propRoot.SetActiveSafely(configDataFengShenTrainingInstructionInfo.PropertyValueList != null && configDataFengShenTrainingInstructionInfo.PropertyValueList.Count > 0);
		m_titleText.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
		m_descText.SetTextSafely(configDataFengShenTrainingInstructionInfo.RecordDesc);
		m_titleIcon.sprite = AssetUtility.GetSprite(configDataFengShenTrainingInstructionInfo.RecordIcon);
		m_titleStateCtrl.SetToUIStateExtra("Normal");
		m_propItemPool.Deactive();
		bool flag = true;
		int num = int.MaxValue;
		foreach (FengShenTrainingPropertyType type in m_allPropContainsTypeList)
		{
			if (p2.Find((FengShenTrainingPropertyInfo fengShenTrainingPropertyInfo) => fengShenTrainingPropertyInfo.Key == type) == null)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			foreach (FengShenTrainingPropertyInfo item in p2)
			{
				if (m_allPropContainsTypeList.Contains(item.Key) && num > item.Value)
				{
					num = item.Value;
				}
			}
			CreatePropItem(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Unknow, num);
		}
		foreach (FengShenTrainingPropertyInfo item2 in p2)
		{
			if (item2.Key == FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale)
			{
				if (item2.Value >= 0)
				{
					CreatePropItem(item2.Key, item2.Value);
				}
			}
			else if (!flag)
			{
				CreatePropItem(item2.Key, item2.Value);
			}
			else if (item2.Value - num > 0)
			{
				CreatePropItem(item2.Key, item2.Value - num);
			}
		}
		if (configDataFengShenTrainingInstructionInfo.PropertyValueList != null && configDataFengShenTrainingInstructionInfo.PropertyValueList.Count > 0)
		{
			foreach (FengShenTrainingPropertyInfo propValue in configDataFengShenTrainingInstructionInfo.PropertyValueList)
			{
				if (p2.Find((FengShenTrainingPropertyInfo fengShenTrainingPropertyInfo) => fengShenTrainingPropertyInfo.Key == propValue.Key) == null)
				{
					CreatePropItem(propValue.Key, 0);
				}
			}
		}
		m_stateCtrl.SetToUIStateExtra("Show", p3);
	}

	private void CreatePropItem(FengShenTrainingPropertyType p1, int p2)
	{
		bool p3 = false;
		GameObject gameObject = m_propItemPool.Allocate(out p3);
		Text component = gameObject.transform.Find("Text").GetComponent<Text>();
		Text component2 = gameObject.transform.Find("NumText").GetComponent<Text>();
		component.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(p1));
		component2.SetTextSafely((p2 >= 0) ? $"+{p2}" : p2.ToString());
		component.color = ((p2 >= 0) ? new Color(176f, 255f, 38f) : new Color(236f, 20f, 16f));
	}

	public void UpdateEndItem(bool p1 = true)
	{
		m_propRoot.SetActiveSafely(p2: false);
		m_titleText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_FengShenTrainRecordRestTip));
		m_descText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_FengShenTrainRecordRestDescTip));
		m_titleStateCtrl.SetToUIStateExtra("TrainningComplete");
		m_stateCtrl.SetToUIStateExtra("Show", p1);
	}
}
