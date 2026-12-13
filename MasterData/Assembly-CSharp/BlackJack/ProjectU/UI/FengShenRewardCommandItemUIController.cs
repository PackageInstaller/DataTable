using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenRewardCommandItemUIController : UIControllerBase
{
	private FengShenTrainingInstructionInfo m_info;

	private int m_index;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./DaysRemainGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./DaysRemainGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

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
		m_descText.SetTextSafely(configDataFengShenTrainingInstructionInfo.Desc);
		if (_1.LifeTime != 0)
		{
			m_timeRoot.SetActiveSafely(_1: true);
			m_timeText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Common_Remain) + string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XFormat_X_Day), m_info.LifeTime));
		}
		else
		{
			m_timeRoot.SetActiveSafely(_1: false);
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

	private void OnButtonClick(UIControllerBase _1)
	{
		if (m_info != null && EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index);
		}
	}
}
