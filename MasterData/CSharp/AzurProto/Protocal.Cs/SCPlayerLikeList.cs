using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerLikeList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private WorldMapSceneType? __pbn__mapType;

	private uint? __pbn__lineId;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "like_player_ids")]
	public uint[] likePlayerIds { get; set; }

	[ProtoMember(3, Name = "map_type")]
	[DefaultValue(WorldMapSceneType.WmstWorld)]
	public WorldMapSceneType mapType
	{
		get
		{
			return __pbn__mapType ?? WorldMapSceneType.WmstWorld;
		}
		set
		{
			__pbn__mapType = value;
		}
	}

	[ProtoMember(4, Name = "line_id")]
	public uint lineId
	{
		get
		{
			return __pbn__lineId.GetValueOrDefault();
		}
		set
		{
			__pbn__lineId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetMapType(WorldMapSceneType mapType)
	{
		if (!ProtoPoolBase.CheckDefault(in mapType))
		{
			this.mapType = mapType;
		}
	}

	public bool ShouldSerializeMapType()
	{
		return __pbn__mapType.HasValue;
	}

	public void ResetMapType()
	{
		__pbn__mapType = null;
	}

	public void SetLineId(uint lineId)
	{
		if (!ProtoPoolBase.CheckDefault(lineId))
		{
			this.lineId = lineId;
		}
	}

	public bool ShouldSerializeLineId()
	{
		return __pbn__lineId.HasValue;
	}

	public void ResetLineId()
	{
		__pbn__lineId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		likePlayerIds = null;
		ResetMapType();
		ResetLineId();
	}
}
