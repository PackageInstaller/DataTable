using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSEnterMapPreReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__mapId;

	private uint? __pbn__lineId;

	private string __pbn__fromGate;

	private bool? __pbn__reLine;

	[ProtoMember(1)]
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

	[ProtoMember(2, Name = "map_id")]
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

	[ProtoMember(3, Name = "line_id")]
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

	[ProtoMember(4, Name = "from_gate")]
	[DefaultValue("")]
	public string fromGate
	{
		get
		{
			return __pbn__fromGate ?? "";
		}
		set
		{
			__pbn__fromGate = value;
		}
	}

	[ProtoMember(5, Name = "re_line")]
	public bool reLine
	{
		get
		{
			return __pbn__reLine == true;
		}
		set
		{
			__pbn__reLine = value;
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

	public void SetFromGate(string fromGate)
	{
		if (!ProtoPoolBase.CheckDefault(fromGate))
		{
			this.fromGate = fromGate;
		}
	}

	public bool ShouldSerializeFromGate()
	{
		return __pbn__fromGate != null;
	}

	public void ResetFromGate()
	{
		__pbn__fromGate = null;
	}

	public void SetReLine(bool reLine)
	{
		if (!ProtoPoolBase.CheckDefault(reLine))
		{
			this.reLine = reLine;
		}
	}

	public bool ShouldSerializeReLine()
	{
		return __pbn__reLine.HasValue;
	}

	public void ResetReLine()
	{
		__pbn__reLine = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetMapId();
		ResetLineId();
		ResetFromGate();
		ResetReLine();
	}
}
