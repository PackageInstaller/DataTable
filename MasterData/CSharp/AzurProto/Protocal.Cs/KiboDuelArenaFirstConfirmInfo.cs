using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelArenaFirstConfirmInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private bool? __pbn__isConfirm;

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

	[ProtoMember(2)]
	public bool isConfirm
	{
		get
		{
			return __pbn__isConfirm == true;
		}
		set
		{
			__pbn__isConfirm = value;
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

	public void SetIsConfirm(bool isConfirm)
	{
		if (!ProtoPoolBase.CheckDefault(isConfirm))
		{
			this.isConfirm = isConfirm;
		}
	}

	public bool ShouldSerializeIsConfirm()
	{
		return __pbn__isConfirm.HasValue;
	}

	public void ResetIsConfirm()
	{
		__pbn__isConfirm = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetIsConfirm();
	}
}
