using System;
using Lens.Framework;
using Lens.Gameplay.UI;
using ProtoBuf;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

[ProtoContract]
public class JengaArchiveInfo : PlayableArchiveInfoBase, IPlayableArchivePersistence, IPlayableArchiveInfo, IClass, IStoreData<PlayableSaveData>
{
	public int placedCount;

	public ulong perfectFlags;

	public int loopEffectCount;

	public int[] sculptureSpawnerIds;

	public Vector3[] sculptureLocalPositions;

	public override int infoVersion => 2;

	public override EArchiveInfoType infoType => EArchiveInfoType.PuzzleJenga;

	[ProtoMember(1)]
	public int currentVersion
	{
		get
		{
			return infoVersion;
		}
		set
		{
		}
	}

	[ProtoMember(2)]
	public int protoPlacedCount
	{
		get
		{
			return placedCount;
		}
		set
		{
			placedCount = value;
		}
	}

	[ProtoMember(3)]
	public ulong protoPerfectFlags
	{
		get
		{
			return perfectFlags;
		}
		set
		{
			perfectFlags = value;
		}
	}

	[ProtoMember(4)]
	public int protoLoopEffectCount
	{
		get
		{
			return loopEffectCount;
		}
		set
		{
			loopEffectCount = value;
		}
	}

	[ProtoMember(5)]
	public int[] protoSculptureSpawnerIds
	{
		get
		{
			int validPlacedCount = GetValidPlacedCount();
			if (validPlacedCount == 0)
			{
				return null;
			}
			if (sculptureSpawnerIds == null || sculptureSpawnerIds.Length < validPlacedCount)
			{
				return null;
			}
			int[] array = new int[validPlacedCount];
			Array.Copy(sculptureSpawnerIds, array, validPlacedCount);
			return array;
		}
		set
		{
			sculptureSpawnerIds = value;
		}
	}

	[ProtoMember(6)]
	public float[] protoSculptureLocalPositionValues
	{
		get
		{
			int validPlacedCount = GetValidPlacedCount();
			if (validPlacedCount == 0)
			{
				return null;
			}
			if (sculptureLocalPositions == null || sculptureLocalPositions.Length < validPlacedCount)
			{
				return null;
			}
			float[] array = new float[validPlacedCount * 3];
			for (int i = 0; i < validPlacedCount; i++)
			{
				Vector3 vector = sculptureLocalPositions[i];
				int num = i * 3;
				array[num] = vector.x;
				array[num + 1] = vector.y;
				array[num + 2] = vector.z;
			}
			return array;
		}
		set
		{
			if (value == null || value.Length == 0)
			{
				sculptureLocalPositions = null;
				return;
			}
			int num = value.Length / 3;
			sculptureLocalPositions = new Vector3[num];
			for (int i = 0; i < num; i++)
			{
				int num2 = i * 3;
				sculptureLocalPositions[i] = new Vector3(value[num2], value[num2 + 1], value[num2 + 2]);
			}
		}
	}

	protected void OnDecode(in byte[] bytes)
	{
		Reset();
		PlayableArchivePersistenceSerializer.Decode(this, in bytes);
	}

	public override void OnReset()
	{
		Reset();
		base.OnReset();
	}

	private void Reset()
	{
		placedCount = 0;
		perfectFlags = 0uL;
		loopEffectCount = 0;
		sculptureSpawnerIds = null;
		sculptureLocalPositions = null;
	}

	private int GetValidPlacedCount()
	{
		if (placedCount <= 0)
		{
			return 0;
		}
		return placedCount;
	}
}
