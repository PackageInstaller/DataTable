using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2CancelInviteReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__targetPlayer;

	[ProtoMember(1, Name = "target_player")]
	public uint targetPlayer
	{
		get
		{
			return __pbn__targetPlayer.GetValueOrDefault();
		}
		set
		{
			__pbn__targetPlayer = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetPlayer(uint targetPlayer)
	{
		if (!ProtoPoolBase.CheckDefault(targetPlayer))
		{
			this.targetPlayer = targetPlayer;
		}
	}

	public bool ShouldSerializeTargetPlayer()
	{
		return __pbn__targetPlayer.HasValue;
	}

	public void ResetTargetPlayer()
	{
		__pbn__targetPlayer = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetPlayer();
	}
}
