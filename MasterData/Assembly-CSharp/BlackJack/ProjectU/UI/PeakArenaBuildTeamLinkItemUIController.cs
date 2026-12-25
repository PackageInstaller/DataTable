using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBuildTeamLinkItemUIController : UIControllerBase
{
	private readonly List<PeakArenaBuildTeamSoulLinkedHeroUIController> m_linkedAttackHeroCtrls = new List<PeakArenaBuildTeamSoulLinkedHeroUIController>();

	private readonly List<PeakArenaBuildTeamSoulLinkedHeroUIController> m_linkedDefendHeroCtrls = new List<PeakArenaBuildTeamSoulLinkedHeroUIController>();

	private const int MaxLinkedHeroCount = 3;

	[AutoBind("./BigHeroItem/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("./BigHeroItem/HeadBgIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroBgIcon;

	[AutoBind("./BigHeroItem/BattleAssistIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_assistIconImage;

	[AutoBind("./BigHeroItem/LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroLevel;

	[AutoBind("./BigHeroItem/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyDummy;

	[AutoBind("./HeroItmDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy1;

	[AutoBind("./HeroItmDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy2;

	[AutoBind("./HeroItmDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy3;

	[AutoBind("./HeroItmDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy4;

	[AutoBind("./HeroItmDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy5;

	[AutoBind("./HeroItmDummy6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy6;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_linkedHeroItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[6] { m_heroItemDummy1, m_heroItemDummy2, m_heroItemDummy3, m_heroItemDummy4, m_heroItemDummy5, m_heroItemDummy6 };
		foreach (GameObject gameObject in array)
		{
			PeakArenaBuildTeamSoulLinkedHeroUIController peakArenaBuildTeamSoulLinkedHeroUIController = ((gameObject.transform.childCount != 0) ? gameObject.transform.GetComponentInChildren<PeakArenaBuildTeamSoulLinkedHeroUIController>() : GameObjectUtility.CloneGameObject(m_linkedHeroItem, gameObject.transform).AddPrefabController<PeakArenaBuildTeamSoulLinkedHeroUIController>());
			if (!(peakArenaBuildTeamSoulLinkedHeroUIController == null))
			{
				if (m_linkedAttackHeroCtrls.Count < 3)
				{
					m_linkedAttackHeroCtrls.Add(peakArenaBuildTeamSoulLinkedHeroUIController);
				}
				else if (m_linkedDefendHeroCtrls.Count < 3)
				{
					m_linkedDefendHeroCtrls.Add(peakArenaBuildTeamSoulLinkedHeroUIController);
				}
			}
		}
	}

	public void FillInfos(int p1, List<int> p2, List<int> p3)
	{
		StaticActor actor = Singleton<EquipSeparatorDataManager>.Instance.GetActor(p1);
		UIUtility.SetSmallHeadIcon(m_heroIcon, m_heroBgIcon, actor._0024IJC());
		ActorSignCareerCtrl.SetInfo(actor, m_propertyDummy.transform);
		m_heroLevel.SetTextSafely(actor._0024WgC().ToString());
		string text = string.Empty;
		int battleAssistByCharId = CharacterUtil.GetBattleAssistByCharId(p1);
		if (battleAssistByCharId != 0)
		{
			int p4 = battleAssistByCharId;
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(p4);
			if (!string.IsNullOrEmpty(configDataBattleAssistInfo.Icon))
			{
				text = configDataBattleAssistInfo.Icon;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_assistIconImage.SetSpriteSafely(AssetUtility.GetSprite(text));
			m_assistIconImage.SetActiveSafely(p2: true);
		}
		else
		{
			m_assistIconImage.SetActiveSafely(p2: false);
		}
		for (int i = 0; i < m_linkedAttackHeroCtrls.Count; i++)
		{
			int p5 = ((i < p2.Count) ? p2.get_Item(i) : 0);
			m_linkedAttackHeroCtrls.get_Item(i).FillInfo(p5);
		}
		for (int j = 0; j < m_linkedDefendHeroCtrls.Count; j++)
		{
			int p6 = ((j < p3.Count) ? p3.get_Item(j) : 0);
			m_linkedDefendHeroCtrls.get_Item(j).FillInfo(p6);
		}
	}
}
