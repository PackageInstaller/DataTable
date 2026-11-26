using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignTransferConfirm : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__confirm;

	private uint? __pbn__npcId;

	[ProtoMember(1, Name = "confirm")]
	public bool confirm
	{
		get
		{
			return __pbn__confirm == true;
		}
		set
		{
			__pbn__confirm = value;
		}
	}

	[ProtoMember(2, Name = "npc_id")]
	public uint npcId
	{
		get
		{
			return __pbn__npcId.GetValueOrDefault();
		}
		set
		{
			__pbn__npcId = value;
		}
	}

	[ProtoMember(3, Name = "player_id")]
	public uint[] playerIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetConfirm(bool confirm)
	{
		if (!ProtoPoolBase.CheckDefault(confirm))
		{
			this.confirm = confirm;
		}
	}

	public bool ShouldSerializeConfirm()
	{
		return __pbn__confirm.HasValue;
	}

	public void ResetConfirm()
	{
		__pbn__confirm = null;
	}

	public void SetNpcId(uint npcId)
	{
		if (!ProtoPoolBase.CheckDefault(npcId))
		{
			this.npcId = npcId;
		}
	}

	public bool ShouldSerializeNpcId()
	{
		return __pbn__npcId.HasValue;
	}

	public void ResetNpcId()
	{
		__pbn__npcId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetConfirm();
		ResetNpcId();
		playerIds = null;
	}
}
