using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class LendSuccInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lendTime;

	[ProtoMember(1, Name = "lend_time")]
	public uint lendTime
	{
		get
		{
			return __pbn__lendTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lendTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLendTime(uint lendTime)
	{
		if (!ProtoPoolBase.CheckDefault(lendTime))
		{
			this.lendTime = lendTime;
		}
	}

	public bool ShouldSerializeLendTime()
	{
		return __pbn__lendTime.HasValue;
	}

	public void ResetLendTime()
	{
		__pbn__lendTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLendTime();
	}
}
