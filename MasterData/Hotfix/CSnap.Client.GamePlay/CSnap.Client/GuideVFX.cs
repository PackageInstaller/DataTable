using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class GuideVFX
{
	private static World s_world;

	private static uint s_uId = 1000000u;

	public uint uId;

	public long vfxIndex;

	private static List<GuideVFX> s_listGuideVFX = new List<GuideVFX>();

	public static void Init(World world)
	{
		s_world = world;
	}

	public static GuideVFX Spawn(uint uId, int vfxId, Vector3 pos)
	{
		GuideVFX guideVFX = Spawn(uId);
		if (guideVFX != null)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = vfxId;
			oneObject.Position = pos.ToFloat3();
			oneObject.Rotation = Vector3.zero.ToQuaternion();
			oneObject.Scale = Vector3.one.ToFloat3();
			guideVFX.vfxIndex = VFXUtils.SpawnVFX(s_world, oneObject);
			return guideVFX;
		}
		return null;
	}

	public static GuideVFX Spawn(uint uId, int vfxId, uint entityId)
	{
		GuideVFX guideVFX = Spawn(uId);
		if (guideVFX != null)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = vfxId;
			oneObject.ReceiverEntityId = entityId;
			oneObject.Rotation = Vector3.zero.ToQuaternion();
			oneObject.Scale = Vector3.one.ToFloat3();
			guideVFX.vfxIndex = VFXUtils.SpawnVFX(s_world, oneObject);
			return guideVFX;
		}
		return null;
	}

	private static GuideVFX Spawn(uint uId)
	{
		if (s_world != null)
		{
			GuideVFX guideVFX = GenericPool<GuideVFX>.Get();
			if (uId == 0)
			{
				guideVFX.uId = ++s_uId;
			}
			else
			{
				s_uId = uId;
				guideVFX.uId = uId;
			}
			s_listGuideVFX.Add(guideVFX);
			return guideVFX;
		}
		return null;
	}

	public static void DeSwpan(uint uId)
	{
		for (int num = s_listGuideVFX.Count - 1; num >= 0; num--)
		{
			GuideVFX guideVFX = s_listGuideVFX.get_Item(num);
			if (guideVFX.uId == uId)
			{
				if (s_world != null)
				{
					VFXUtils.DeSpawnVFX(s_world, guideVFX.vfxIndex);
				}
				GenericPool<GuideVFX>.Release(guideVFX);
				s_listGuideVFX.RemoveAt(num);
			}
		}
	}

	public static void RecycleAll()
	{
		foreach (GuideVFX item in s_listGuideVFX)
		{
			if (s_world != null)
			{
				VFXUtils.DeSpawnVFX(s_world, item.vfxIndex);
			}
			GenericPool<GuideVFX>.Release(item);
		}
		s_listGuideVFX.Clear();
	}
}
