using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainAssistantListItemUIController : UIControllerBase
{
	private int m_id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./DaysRemainGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRoot;

	[AutoBind("./DaysRemainGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./NameGroup/QualityGroup/QualityImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_assistantQualityImage;

	public event Action<int> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	public void Init()
	{
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_id = _1;
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(_1);
		m_titleText.SetTextSafely(configDataFengShenEffectGroupInfo.EffectName);
		m_descText.SetTextSafely(configDataFengShenEffectGroupInfo.EffectDesc);
		m_timeRoot.SetActiveSafely(_1: false);
		m_icon.sprite = UIUtility.GetHeadIconWithSkin(_1);
		if (m_assistantQualityImage != null)
		{
			UIUtility.SetRareImg(m_assistantQualityImage, configDataFengShenEffectGroupInfo.Rarity);
		}
	}

	public void SetSelect(int _1)
	{
		m_selectObj.SetActiveSafely(m_id == _1);
	}

	private void OnButtonClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_id);
		}
	}
}
