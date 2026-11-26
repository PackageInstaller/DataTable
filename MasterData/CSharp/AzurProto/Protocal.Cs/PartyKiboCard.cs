using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PartyKiboCard : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__configId;

	private ulong? __pbn__cooldown;

	[ProtoMember(1, Name = "config_id")]
	public uint configId
	{
		get
		{
			return __pbn__configId.GetValueOrDefault();
		}
		set
		{
			__pbn__configId = value;
		}
	}

	[ProtoMember(2, Name = "cooldown")]
	public ulong cooldown
	{
		get
		{
			return __pbn__cooldown.GetValueOrDefault();
		}
		set
		{
			__pbn__cooldown = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetConfigId(uint configId)
	{
		if (!ProtoPoolBase.CheckDefault(configId))
		{
			this.configId = configId;
		}
	}

	public bool ShouldSerializeConfigId()
	{
		return __pbn__configId.HasValue;
	}

	public void ResetConfigId()
	{
		__pbn__configId = null;
	}

	public void SetCooldown(ulong cooldown)
	{
		if (!ProtoPoolBase.CheckDefault(cooldown))
		{
			this.cooldown = cooldown;
		}
	}

	public bool ShouldSerializeCooldown()
	{
		return __pbn__cooldown.HasValue;
	}

	public void ResetCooldown()
	{
		__pbn__cooldown = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetConfigId();
		ResetCooldown();
	}
}
