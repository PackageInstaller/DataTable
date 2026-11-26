using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CatchPetTimes : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__catchColor;

	private uint? __pbn__catchTimes;

	private uint? __pbn__playerId;

	[ProtoMember(1, Name = "catch_color")]
	public uint catchColor
	{
		get
		{
			return __pbn__catchColor.GetValueOrDefault();
		}
		set
		{
			__pbn__catchColor = value;
		}
	}

	[ProtoMember(2, Name = "catch_times")]
	public uint catchTimes
	{
		get
		{
			return __pbn__catchTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__catchTimes = value;
		}
	}

	[ProtoMember(3, Name = "player_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCatchColor(uint catchColor)
	{
		if (!ProtoPoolBase.CheckDefault(catchColor))
		{
			this.catchColor = catchColor;
		}
	}

	public bool ShouldSerializeCatchColor()
	{
		return __pbn__catchColor.HasValue;
	}

	public void ResetCatchColor()
	{
		__pbn__catchColor = null;
	}

	public void SetCatchTimes(uint catchTimes)
	{
		if (!ProtoPoolBase.CheckDefault(catchTimes))
		{
			this.catchTimes = catchTimes;
		}
	}

	public bool ShouldSerializeCatchTimes()
	{
		return __pbn__catchTimes.HasValue;
	}

	public void ResetCatchTimes()
	{
		__pbn__catchTimes = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCatchColor();
		ResetCatchTimes();
		ResetPlayerId();
	}
}
