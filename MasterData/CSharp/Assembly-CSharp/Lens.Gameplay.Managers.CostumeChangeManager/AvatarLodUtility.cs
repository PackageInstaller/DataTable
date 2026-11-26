using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public static class AvatarLodUtility
{
	private static QualityAgent<AzurCharacterLodSettings> m_lodSetting;

	private static PartAsset.LodLv m_qualityMaxLod;

	private static int m_characterLodOffset;

	private static List<string> LOCK_LOD2_DEVICES;

	public static AzurCharacterLodSettings LodSetting
	{
		get
		{
			if (m_lodSetting == null)
			{
				m_lodSetting = AzurQuality.RegisterAgent<AzurCharacterLodSettings>("Character LOD");
			}
			return m_lodSetting.Data;
		}
	}

	public static PartAsset.LodLv QualityMaxLod
	{
		get
		{
			if ((int)LodSetting.CharacterLodOffset != m_characterLodOffset)
			{
				m_characterLodOffset = LodSetting.CharacterLodOffset;
				m_qualityMaxLod = (PartAsset.LodLv)Mathf.Clamp(m_characterLodOffset - 3, 0, 2);
			}
			return m_qualityMaxLod;
		}
	}

	public static int DeviceLodOffset { get; private set; }

	public static int OtherPlayerLodOffset { get; private set; }

	public static List<PartAsset.LodLv> LodLvs { get; private set; }

	public static bool LOCK_LOD2 { get; private set; }

	static AvatarLodUtility()
	{
		m_qualityMaxLod = PartAsset.LodLv.None;
		m_characterLodOffset = -1;
		LOCK_LOD2_DEVICES = new List<string> { "iphone13,4", "iphone13,3", "iphone,13", "iphone,12", "iphone,11", "iphone,10", "ipad8,5", "ipad8,9" };
		InitDeviceOffset();
		InitLockLod();
		InitLodLvs();
	}

	private static void InitLockLod()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			string item = SystemInfo.deviceModel.ToLower();
			if (LOCK_LOD2_DEVICES.Contains(item))
			{
				LOCK_LOD2 = true;
			}
		}
	}

	private static void InitDeviceOffset()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			DeviceLodOffset = 3;
		}
		else
		{
			DeviceLodOffset = 0;
		}
	}

	private static void InitLodLvs()
	{
		LodLvs = new List<PartAsset.LodLv>
		{
			PartAsset.LodLv.lod0,
			PartAsset.LodLv.lod1,
			PartAsset.LodLv.lod2
		};
	}

	public static void RefreshOtherPlayerOffset(int otherOffset)
	{
		if (otherOffset != OtherPlayerLodOffset)
		{
			OtherPlayerLodOffset = otherOffset;
			List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
			for (int i = 0; i < allAliveEntity.Count; i++)
			{
				allAliveEntity.get_Item(i).GetEntity<AliveEntity>().RefreshLod();
			}
		}
	}

	public static PartAsset.LodLv LodMapping(PartAsset.LodLv lod, bool isOffset)
	{
		if (isOffset && DeviceLodOffset > 0)
		{
			switch (lod)
			{
			case PartAsset.LodLv.extra:
				lod = PartAsset.LodLv.extramobile;
				break;
			case PartAsset.LodLv.lod0:
				lod = PartAsset.LodLv.lod3;
				break;
			case PartAsset.LodLv.lod1:
				lod = PartAsset.LodLv.lod4;
				break;
			case PartAsset.LodLv.lod2:
				lod = PartAsset.LodLv.lod5;
				break;
			}
		}
		return lod;
	}
}
