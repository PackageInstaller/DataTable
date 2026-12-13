using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeBuildingFarm : HomeBuildingActorBase
{
	public HomeBuildingBubbleInfo m_bubleInfo;

	public float m_curCheckoutTime;

	private GameObject m_noGrassObj;

	private GameObject m_smallGrassObj;

	private GameObject m_bigGrassObj;

	public PlantHomeBuilding HomeBuilding => m_homeBuilding as PlantHomeBuilding;

	public FrameStatus FrameStatus { get; set; }

	protected override void OnInit()
	{
		FrameStatus = FrameStatus.Free;
		InitGrass();
		base.OnInit();
	}

	protected override void OnUnIt()
	{
		base.OnUnIt();
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_curCheckoutTime -= Time.deltaTime;
		if (m_curCheckoutTime <= 0f)
		{
			m_curCheckoutTime = 1f;
			UpdateGrassStatus();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected void InitGrass()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Building_ABS/Prefabs/JiaYuan01_Fields_Camp_01.prefab");
		if (asset != null)
		{
			m_noGrassObj = GameObjectInstanteUtil.Instantiate(asset, gameObject.transform, _1: false);
		}
		GameObject asset2 = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Building_ABS/Prefabs/JiaYuan01_Fields_Camp_01B.prefab");
		if (asset != null)
		{
			m_smallGrassObj = GameObjectInstanteUtil.Instantiate(asset2, gameObject.transform, _1: false);
		}
		GameObject asset3 = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Building_ABS/Prefabs/JiaYuan01_Fields_Camp_01C.prefab");
		if (asset != null)
		{
			m_bigGrassObj = GameObjectInstanteUtil.Instantiate(asset3, gameObject.transform, _1: false);
		}
		UpdateGrassStatus();
	}

	private void UpdateGrassStatus()
	{
		m_bubleInfo = HomeUtility.GetHomeBubbleByType(HomeBuildingType.HomeBuildingType_Plant);
		m_bigGrassObj.SetActiveSafely(_1: false);
		m_smallGrassObj.SetActiveSafely(_1: false);
		m_noGrassObj.SetActiveSafely(_1: false);
		if (m_homeBuilding.GetLevel() != 0)
		{
			if (m_bubleInfo.m_status == HomeBubbleStatus.Completed)
			{
				m_bigGrassObj.SetActiveSafely(_1: true);
			}
			else if (m_bubleInfo.m_status == HomeBubbleStatus.LevelUp)
			{
				m_smallGrassObj.SetActiveSafely(_1: true);
			}
			else
			{
				m_noGrassObj.SetActiveSafely(_1: true);
			}
		}
	}

	public List<PlantInfo> GetPlantInfos()
	{
		return HomeBuilding.GetPlants().ToList();
	}
}
