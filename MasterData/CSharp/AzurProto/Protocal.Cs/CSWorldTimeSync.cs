using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldTimeSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__worldTime;

	[ProtoMember(1, Name = "world_time")]
	public uint worldTime
	{
		get
		{
			return __pbn__worldTime.GetValueOrDefault();
		}
		set
		{
			__pbn__worldTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetWorldTime(uint worldTime)
	{
		if (!ProtoPoolBase.CheckDefault(worldTime))
		{
			this.worldTime = worldTime;
		}
	}

	public bool ShouldSerializeWorldTime()
	{
		return __pbn__worldTime.HasValue;
	}

	public void ResetWorldTime()
	{
		__pbn__worldTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetWorldTime();
	}
}
