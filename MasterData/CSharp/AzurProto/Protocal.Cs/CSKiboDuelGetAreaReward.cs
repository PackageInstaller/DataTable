using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboDuelGetAreaReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__area;

	private uint? __pbn__lvl;

	[ProtoMember(1, Name = "area")]
	public uint area
	{
		get
		{
			return __pbn__area.GetValueOrDefault();
		}
		set
		{
			__pbn__area = value;
		}
	}

	[ProtoMember(2, Name = "lvl")]
	public uint lvl
	{
		get
		{
			return __pbn__lvl.GetValueOrDefault();
		}
		set
		{
			__pbn__lvl = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetArea(uint area)
	{
		if (!ProtoPoolBase.CheckDefault(area))
		{
			this.area = area;
		}
	}

	public bool ShouldSerializeArea()
	{
		return __pbn__area.HasValue;
	}

	public void ResetArea()
	{
		__pbn__area = null;
	}

	public void SetLvl(uint lvl)
	{
		if (!ProtoPoolBase.CheckDefault(lvl))
		{
			this.lvl = lvl;
		}
	}

	public bool ShouldSerializeLvl()
	{
		return __pbn__lvl.HasValue;
	}

	public void ResetLvl()
	{
		__pbn__lvl = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetArea();
		ResetLvl();
	}
}
