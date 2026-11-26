using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCServerDamageModeSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isServerDamage;

	[ProtoMember(1, Name = "is_server_damage")]
	public bool isServerDamage
	{
		get
		{
			return __pbn__isServerDamage == true;
		}
		set
		{
			__pbn__isServerDamage = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsServerDamage(bool isServerDamage)
	{
		if (!ProtoPoolBase.CheckDefault(isServerDamage))
		{
			this.isServerDamage = isServerDamage;
		}
	}

	public bool ShouldSerializeIsServerDamage()
	{
		return __pbn__isServerDamage.HasValue;
	}

	public void ResetIsServerDamage()
	{
		__pbn__isServerDamage = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsServerDamage();
	}
}
