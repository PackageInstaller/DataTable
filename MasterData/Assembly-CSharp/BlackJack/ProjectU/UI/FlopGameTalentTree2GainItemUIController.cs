using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2GainItemUIController : RollScrollItem
{
	private int m_gainId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TopGroup/EnergyConsumeGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costText;

	[AutoBind("./DescriptionScrollView/Viewport/Content/DescriptionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./TopGroup/PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propertyStateCtrl;

	[AutoBind("./LeftIconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./LeftIconGroup/ActivateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activeObj;

	[AutoBind("./RemindText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockText;

	public int GainId => m_gainId;

	public event Action<RollScrollItem> EventOnGainItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_button.onClick.AddListener(OnGainItemClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		m_gainId = _1;
		ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoLevelEffectInfo(m_gainId);
		if (configDataTearlessGateFaBaoLevelEffectInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataTearlessGateFaBaoLevelEffectInfo.Icon);
			m_image.SetNativeSize();
			m_nameText.text = ConfigDataUtils._0024MGb(configDataTearlessGateFaBaoLevelEffectInfo.NameStrKey);
			m_descText.text = ConfigDataUtils._0024MGb(configDataTearlessGateFaBaoLevelEffectInfo.DescStrKey);
			ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(configDataTearlessGateFaBaoLevelEffectInfo.FaBaoId);
			m_costText.text = configDataTearlessGateFaBaoFacultyInfo.EnergyCost.ToString();
			int num = GameStaticVar.gamePlayer._0024WsD(configDataTearlessGateFaBaoLevelEffectInfo.FaBaoId)._0024sNC();
			m_stateCtrl.SetToUIStateExtra((num >= configDataTearlessGateFaBaoLevelEffectInfo.Level) ? "Normal" : "Grey");
			ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoLevelEffectInfo(_1);
			m_activeObj.SetActiveSafely(configDataTearlessGateFaBaoLevelEffectInfo2 != null && configDataTearlessGateFaBaoLevelEffectInfo2.Level == configDataTearlessGateFaBaoLevelEffectInfo.Level);
			CharacterUIUtility.ShowSign(configDataTearlessGateFaBaoFacultyInfo.ActorSign, m_propertyStateCtrl);
			m_unlockText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TearlessGateFaBaoLevelEffectLockTip), UIUtility.GetChineseNumbers(configDataTearlessGateFaBaoLevelEffectInfo.Level));
		}
	}

	public override void SetSelectState(bool _1)
	{
	}

	private void OnGainItemClick()
	{
		if (EventOnGainItemClick != null)
		{
			EventOnGainItemClick(this);
		}
	}
}
