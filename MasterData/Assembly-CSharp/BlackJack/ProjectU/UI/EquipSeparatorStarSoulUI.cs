using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorStarSoulUI : UIControllerBase
{
	public StaticActor m_staticActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./DescribeGroup/TopicText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topicText;

	[AutoBind("./DescribeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_destext;

	[AutoBind("./DescribeGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_changeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void RefreshUI(StaticActor _1)
	{
		try
		{
			m_staticActor = _1;
			CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024DNC().LastOrDefault();
			if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level <= 0)
			{
				m_mainUIState.SetToUIStateExtra("None");
				return;
			}
			int num = m_staticActor._0024gNC();
			CharacterStargazingStepInfo characterStargazingStepInfo2 = m_staticActor._0024fNC(num);
			if (characterStargazingStepInfo2 == null)
			{
				m_mainUIState.SetToUIStateExtra("None");
				return;
			}
			m_mainUIState.SetToUIStateExtra("Normal");
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(characterStargazingStepInfo2.StepId);
			if (configDataCharacterStargazingStepInfo == null)
			{
				return;
			}
			m_iconImage.sprite = AssetUtility.GetSprite(configDataCharacterStargazingStepInfo.Icon);
			m_topicText.text = configDataCharacterStargazingStepInfo.Name;
			if (characterStargazingStepInfo2.Level == 0)
			{
				m_destext.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotUnlocked));
				return;
			}
			ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = m_staticActor._0024TKd(configDataCharacterStargazingStepInfo.ID, characterStargazingStepInfo2.Level);
			if (configDataCharacterStargazingLevelInfo != null)
			{
				m_destext.SetTextSafely(ConfigDataUtils._0024MGb(configDataCharacterStargazingLevelInfo.Descript2StrKey));
			}
			m_changeButton.SetActiveSafely(_1: true);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
