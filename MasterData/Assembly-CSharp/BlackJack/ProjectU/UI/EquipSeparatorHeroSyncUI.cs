using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorHeroSyncUI : UIControllerBase
{
	public StaticActor m_separatorStaticActor;

	public EquipSeparatorType m_equipSeparatorType;

	public StaticActor m_outSideStaticActor;

	public EquipSeparatorHeroSyncSinglePanelUI m_panelLeft;

	public EquipSeparatorHeroSyncSinglePanelUI m_panelRight;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGBtn;

	[AutoBind("./Detail/PanelL", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelL;

	[AutoBind("./Detail/PanelR", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelR;

	[AutoBind("./Detail/HeroicSpiritSyncButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroicSpiritSyncButton;

	[AutoBind("./Detail/SkillDummyL", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillDummyL;

	[AutoBind("./Detail/SkillDummyR", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillDummyR;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroicSpiritSynchronizationPanel.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_panelLeft = GameObjectUtility.AddControllerToGameObject<EquipSeparatorHeroSyncSinglePanelUI>(m_panelL);
		m_panelRight = GameObjectUtility.AddControllerToGameObject<EquipSeparatorHeroSyncSinglePanelUI>(m_panelR);
	}

	public void RefreshUI(StaticActor _1, EquipSeparatorType _1)
	{
		m_separatorStaticActor = _1;
		m_equipSeparatorType = _1;
		m_outSideStaticActor = GameStaticVar.gamePlayer._0024qmD(m_separatorStaticActor._0024MIC()) as StaticActor;
		m_panelLeft.RefreshUI(m_outSideStaticActor, m_skillDummyL, CharacterDetailDataType.Normal);
		m_panelRight.RefreshUI(m_separatorStaticActor, m_skillDummyR, CharacterDetailDataType.EquipSeparator);
	}
}
