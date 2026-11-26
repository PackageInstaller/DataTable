using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCComposeRuneRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__equip;

	[ProtoMember(1, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(2, Name = "equip")]
	public bool equip
	{
		get
		{
			return __pbn__equip == true;
		}
		set
		{
			__pbn__equip = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEquip(bool equip)
	{
		if (!ProtoPoolBase.CheckDefault(equip))
		{
			this.equip = equip;
		}
	}

	public bool ShouldSerializeEquip()
	{
		return __pbn__equip.HasValue;
	}

	public void ResetEquip()
	{
		__pbn__equip = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		ResetEquip();
	}
}
