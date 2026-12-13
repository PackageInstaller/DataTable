using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2MissionItemUIController : RollScrollItem
{
	private int m_missionId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LeftGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ContentText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffDescText;

	[AutoBind("./ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionDescText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./FillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_processImage;

	[AutoBind("./LevelUpGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelRewardText;

	public int MissionId => m_missionId;

	public event Action<RollScrollItem> EventOnMissionItemClick;

	public void Init()
	{
		m_button.onClick.AddListener(OnMissionItemClick);
	}

	public void UpdateItem(int _1)
	{
		m_missionId = _1;
		ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(m_missionId);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(m_missionId);
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo?.EffectId ?? 0);
		if (configDataTearlessGateFacultyEffectInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataTearlessGateFacultyEffectInfo.Icon);
			m_image.SetNativeSize();
			m_nameText.text = ConfigDataUtils._0024MGb(configDataTearlessGateFacultyEffectInfo.NameStrKey);
			m_buffDescText.text = ConfigDataUtils._0024MGb(configDataTearlessGateFacultyEffectInfo.DescStrKey);
		}
		if (configDataMissionInfo != null)
		{
			m_missionDescText.text = ConfigDataUtils._0024MGb(configDataMissionInfo.DescStrKey);
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(configDataMissionInfo.ID);
			int num = configDataMissionInfo._0024tjb(0);
			int num2 = iLBGamePlayerProcessingMissionBase?._0024THe() ?? num;
			m_processText.text = $"{num2}/{num}";
			m_processImage.fillAmount = (float)num2 * 1f / (float)num;
			m_stateCtrl.SetToUIStateExtra((iLBGamePlayerProcessingMissionBase == null) ? "Activate" : "Inactivate");
		}
	}

	public override void SetSelectState(bool _1)
	{
	}

	private void OnMissionItemClick()
	{
		if (EventOnMissionItemClick != null)
		{
			EventOnMissionItemClick(this);
		}
	}
}
