using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChangeMatchTeamTargetRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__errorCode;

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

	[ProtoMember(2, Name = "error_code")]
	public uint errorCode
	{
		get
		{
			return __pbn__errorCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errorCode = value;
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

	public void SetErrorCode(uint errorCode)
	{
		if (!ProtoPoolBase.CheckDefault(errorCode))
		{
			this.errorCode = errorCode;
		}
	}

	public bool ShouldSerializeErrorCode()
	{
		return __pbn__errorCode.HasValue;
	}

	public void ResetErrorCode()
	{
		__pbn__errorCode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetErrorCode();
	}
}
