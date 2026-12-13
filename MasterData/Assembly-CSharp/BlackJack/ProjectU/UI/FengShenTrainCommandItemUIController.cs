using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainCommandItemUIController : UIControllerBase
{
	private FengShenTrainingInstructionInfo m_info;

	private int m_index;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Info/ArrowGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_efficientRoot;

	[AutoBind("./Info/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propStateCtrl;

	[AutoBind("./Info/ArrowGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_efficientStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Info/PropertyGroup/PropText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_propNameText;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void InitItem(FengShenTrainingInstructionInfo _1, int _1)
	{
		m_info = _1;
		m_index = _1;
		if (m_info == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Id);
		m_image.sprite = AssetUtility.GetSprite(configDataFengShenTrainingInstructionInfo.Icon);
		m_titleText.SetTextSafely(configDataFengShenTrainingInstructionInfo.Name);
		if (configDataFengShenTrainingInstructionInfo.PropertyValueList.Count > 0)
		{
			m_propNameText.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(configDataFengShenTrainingInstructionInfo.PropertyValueList.get_Item(0).Key));
			switch (configDataFengShenTrainingInstructionInfo.PropertyValueList.get_Item(0).Key)
			{
			case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command:
				m_propStateCtrl.SetActiveSafely(_1: true);
				m_propStateCtrl.SetToUIStateExtra("Command");
				break;
			case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Intellect:
				m_propStateCtrl.SetActiveSafely(_1: true);
				m_propStateCtrl.SetToUIStateExtra("Intellect");
				break;
			case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Force:
				m_propStateCtrl.SetActiveSafely(_1: true);
				m_propStateCtrl.SetToUIStateExtra("Force");
				break;
			case FengShenTrainingPropertyType.FengShenTrainingPropertyType_Charm:
				m_propStateCtrl.SetActiveSafely(_1: true);
				m_propStateCtrl.SetToUIStateExtra("Charm");
				break;
			default:
				m_propStateCtrl.SetActiveSafely(_1: false);
				break;
			}
		}
		else
		{
			m_propNameText.SetTextSafely(string.Empty);
			m_propStateCtrl.SetActiveSafely(_1: false);
		}
	}

	public void UpdateItem()
	{
		if (m_info == null)
		{
			gameObject.SetActiveSafely(_1: false);
		}
		else
		{
			gameObject.SetActiveSafely(_1: true);
		}
	}

	public void UpdateEfficient(int _1)
	{
		m_efficientRoot.SetActiveSafely(_1 != 0);
		if (_1 != 0)
		{
			m_efficientStateCtrl.SetToUIStateExtra((_1 > 0) ? "Increase" : "Decrease");
		}
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (m_info != null && EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index);
		}
	}
}
