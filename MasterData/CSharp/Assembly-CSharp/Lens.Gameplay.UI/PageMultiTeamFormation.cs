using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageMultiTeamFormation")]
public class PageMultiTeamFormation : Page
{
	private ModuleCommonTop m_ModuleCommonTop;

	private ModuleMultiUIScene m_ModuleHeroShow;

	private readonly Dictionary<int, string> m_PosStringMap = new Dictionary<int, string>
	{
		{ 0, "pre_formation_ui_default/Model/Points/point_hero_1" },
		{ 1, "pre_formation_ui_default/Model/Points/point_hero_2" },
		{ 2, "pre_formation_ui_default/Model/Points/point_hero_3" }
	};

	private readonly Dictionary<int, string> m_PetStringMap = new Dictionary<int, string>
	{
		{ 0, "pre_formation_ui_default/Model/Points/point_pet_1" },
		{ 1, "pre_formation_ui_default/Model/Points/point_pet_2" },
		{ 2, "pre_formation_ui_default/Model/Points/point_pet_3" }
	};

	private List<MultiTeamData> m_MultiTeamList = new List<MultiTeamData>();

	public override void Created()
	{
		InitStaticModule();
		InitHero();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		m_ModuleCommonTop.SetClosePageName("PageMultiTeamFormation");
		m_ModuleCommonTop.ShowAnimation();
		VarList.Get().AddBool(value: true);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiFormationOpen);
	}

	public override void OnClose()
	{
		VarList.Get().AddBool(value: false);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiFormationClose);
		OnCloseCallback();
	}

	private void InitStaticModule()
	{
		m_ModuleCommonTop = AddModule<ModuleCommonTop, GameObject>(this, bind.GetComponent<RectTransform>("moduleCommonTop")?.gameObject);
		m_ModuleHeroShow = AddModule<ModuleMultiUIScene>(this);
		if (m_ModuleCommonTop == null)
		{
			MJLog.LogError("page PageMultiTeamFormation Can't find moduleCommonTop");
		}
		if (m_ModuleHeroShow == null)
		{
			MJLog.LogError("page PageMultiTeamFormation Can't find moduleHeroShow");
		}
	}

	private void ClearStaticModule()
	{
		m_ModuleCommonTop.Destroy();
		m_ModuleHeroShow.Destroy();
	}

	private void InitHero()
	{
		m_MultiTeamList.Clear();
		if (options is MultiTeamUIData multiTeamUIData)
		{
			for (int i = 0; i < multiTeamUIData.List.Count; i++)
			{
				m_MultiTeamList.Add(new MultiTeamData
				{
					HeroData = new MultiTeamNumberData
					{
						ID = multiTeamUIData.List.get_Item(i).HeroID,
						ClothingId = multiTeamUIData.List.get_Item(i).ClothingId,
						Position = new Vector3(0f, 0f, 0f),
						Root = m_PosStringMap.get_Item(i),
						clothesInfo = multiTeamUIData.List.get_Item(i).clothesInfo,
						wardrobe = multiTeamUIData.List.get_Item(i).wardrobe
					},
					PetData = new MultiTeamNumberData
					{
						ID = multiTeamUIData.List.get_Item(i).PetID,
						Position = new Vector3(0f, 0f, 0f),
						Root = m_PetStringMap.get_Item(i),
						Special = multiTeamUIData.List.get_Item(i).PetSpecial,
						StarColorId = multiTeamUIData.List.get_Item(i).PetStarColorId,
						Flash = multiTeamUIData.List.get_Item(i).IsFlash
					}
				});
			}
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_ModuleHeroShow.InitAndLoad("Program/UIScene/Standlone/Formations/pre_formation_ui_default.prefab", m_MultiTeamList, null);
		}
		else
		{
			m_ModuleHeroShow.InitAndLoad("Program/UIScene/Mobile/Formations/pre_formation_ui_default.prefab", m_MultiTeamList, null);
		}
	}
}
