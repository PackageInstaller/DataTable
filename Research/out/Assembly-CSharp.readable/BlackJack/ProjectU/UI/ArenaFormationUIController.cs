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

	public override void EnableOrDisableButton(bool p1)
	{
		base.EnableOrDisableButton(p1);
		m_saveButton.interactable = p1;
		m_backButton.interactable = p1;
		m_battleTypeButton.interactable = p1;
	}

	public void UpdateBattleAssistInfo(int p1)
	{
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p1);
		if (configDataBattleAssistInfo != null)
		{
			m_battleBufRoot.SetActiveSafely(p2: true);
			m_mapNameText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.SceneNameStrKey);
			m_bufDescText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
		}
		else
		{
			m_battleBufRoot.SetActiveSafely(p2: false);
		}
	}

	protected override bool CheckCharacterValid(FormationStaticActor p1)
	{
		int characterId = p1.CharacterId;
		if (m_formationedActors.Exists((FormationStaticActor formationStaticActor) => formationStaticActor.IsSameActor(p1)))
		{
			return false;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
		if (configDataCharacterInfo == null)
		{
			return false;
		}
		if (!PropertyCheck(configDataCharacterInfo.ActorSign) || !CheckCareer(configDataCharacterInfo.Career) || !CheckRarity(p1.m_staticActor._0024aGC(), p1.CharacterId))
		{
			return false;
		}
		return true;
	}

	public override void UpdateFormationWinCondition(string p1)
	{
		m_conditionText.text = p1;
	}
}
