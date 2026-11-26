using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignTransfer : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__npcId;

	private bool? __pbn__confirm;

	[ProtoMember(1, Name = "npc_id")]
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

	[ProtoMember(2, Name = "confirm")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNpcId();
		ResetConfirm();
	}
}
