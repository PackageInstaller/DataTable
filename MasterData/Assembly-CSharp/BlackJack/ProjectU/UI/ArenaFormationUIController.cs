using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaFormationUIController : FormationUIControllerBase
{
	[AutoBind("./TopInfo/BattleWinConditionRoot/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_conditionText;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_backButton;

	[AutoBind("./BottomRoot/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_saveButton;

	[AutoBind("./Margin/BattleTypeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_battleTypeButton;

	[AutoBind("./Components/ArenaBattleBufRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_battleBufRoot;

	[AutoBind("./Components/ArenaBattleBufRoot/MapName/MapNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mapNameText;

	[AutoBind("./Components/ArenaBattleBufRoot/Item/BufDescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bufDescText;

	public override void EnableOrDisableButton(bool _1)
	{
		base.EnableOrDisableButton(_1);
		m_saveButton.interactable = _1;
		m_backButton.interactable = _1;
		m_battleTypeButton.interactable = _1;
	}

	public void UpdateBattleAssistInfo(int _1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(_1);
		if (configDataBattleAssistInfo != null)
		{
			m_battleBufRoot.SetActiveSafely(_1: true);
			m_mapNameText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.SceneNameStrKey);
			m_bufDescText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey);
		}
		else
		{
			m_battleBufRoot.SetActiveSafely(_1: false);
		}
	}

	protected override bool CheckCharacterValid(FormationStaticActor _1)
	{
		int characterId = _1.CharacterId;
		if (m_formationedActors.Exists((FormationStaticActor formationStaticActor) => formationStaticActor.IsSameActor(_1)))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (!PropertyCheck(configDataCharacterInfo.ActorSign) || !CheckCareer(configDataCharacterInfo.Career) || !CheckRarity(_1.m_staticActor._0024EFC(), _1.CharacterId))
		{
			return false;
		}
		return true;
	}

	public override void UpdateFormationWinCondition(string _1)
	{
		m_conditionText.text = _1;
	}
}
