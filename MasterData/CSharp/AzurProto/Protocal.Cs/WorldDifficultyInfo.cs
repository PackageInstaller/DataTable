using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldDifficultyInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__difficulty;

	[ProtoMember(1, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(2, Name = "difficulty")]
	public uint difficulty
	{
		get
		{
			return __pbn__difficulty.GetValueOrDefault();
		}
		set
		{
			__pbn__difficulty = value;
		}
	}

	[ProtoMember(3, Name = "redpoints_info")]
	public List<WorldDifficultyRedPoint> redpointsInfoes { get; } = new List<WorldDifficultyRedPoint>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetDifficulty(uint difficulty)
	{
		if (!ProtoPoolBase.CheckDefault(difficulty))
		{
			this.difficulty = difficulty;
		}
	}

	public bool ShouldSerializeDifficulty()
	{
		return __pbn__difficulty.HasValue;
	}

	public void ResetDifficulty()
	{
		__pbn__difficulty = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetDifficulty();
		foreach (WorldDifficultyRedPoint redpointsInfo in redpointsInfoes)
		{
			if (redpointsInfo != null)
			{
				ProtoFactory.Recycle(redpointsInfo);
			}
		}
		redpointsInfoes.Clear();
	}
}
