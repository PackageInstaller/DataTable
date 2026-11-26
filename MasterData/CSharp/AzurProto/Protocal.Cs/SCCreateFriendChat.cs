using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCCreateFriendChat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__upgrade;

	[ProtoMember(1, Name = "upgrade")]
	public uint upgrade
	{
		get
		{
			return __pbn__upgrade.GetValueOrDefault();
		}
		set
		{
			__pbn__upgrade = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUpgrade(uint upgrade)
	{
		if (!ProtoPoolBase.CheckDefault(upgrade))
		{
			this.upgrade = upgrade;
		}
	}

	public bool ShouldSerializeUpgrade()
	{
		return __pbn__upgrade.HasValue;
	}

	public void ResetUpgrade()
	{
		__pbn__upgrade = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUpgrade();
	}
}
