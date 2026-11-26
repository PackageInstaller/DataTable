using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchTeamLimitData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__src;

	private uint? __pbn__lv;

	[ProtoMember(1, Name = "src")]
	public uint src
	{
		get
		{
			return __pbn__src.GetValueOrDefault();
		}
		set
		{
			__pbn__src = value;
		}
	}

	[ProtoMember(2, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSrc(uint src)
	{
		if (!ProtoPoolBase.CheckDefault(src))
		{
			this.src = src;
		}
	}

	public bool ShouldSerializeSrc()
	{
		return __pbn__src.HasValue;
	}

	public void ResetSrc()
	{
		__pbn__src = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSrc();
		ResetLv();
	}
}
