using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TechnologyTypeList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__point;

	private uint? __pbn__totalPoint;

	private uint? __pbn__level;

	[ProtoMember(1, Name = "list")]
	public List<TechnologyTypeInfo> lists { get; } = new List<TechnologyTypeInfo>();

	[ProtoMember(2, Name = "point")]
	public uint point
	{
		get
		{
			return __pbn__point.GetValueOrDefault();
		}
		set
		{
			__pbn__point = value;
		}
	}

	[ProtoMember(3)]
	public uint totalPoint
	{
		get
		{
			return __pbn__totalPoint.GetValueOrDefault();
		}
		set
		{
			__pbn__totalPoint = value;
		}
	}

	[ProtoMember(4, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPoint(uint point)
	{
		if (!ProtoPoolBase.CheckDefault(point))
		{
			this.point = point;
		}
	}

	public bool ShouldSerializePoint()
	{
		return __pbn__point.HasValue;
	}

	public void ResetPoint()
	{
		__pbn__point = null;
	}

	public void SetTotalPoint(uint totalPoint)
	{
		if (!ProtoPoolBase.CheckDefault(totalPoint))
		{
			this.totalPoint = totalPoint;
		}
	}

	public bool ShouldSerializeTotalPoint()
	{
		return __pbn__totalPoint.HasValue;
	}

	public void ResetTotalPoint()
	{
		__pbn__totalPoint = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (TechnologyTypeInfo list in lists)
		{
			if (list != null)
			{
				ProtoFactory.Recycle(list);
			}
		}
		lists.Clear();
		ResetPoint();
		ResetTotalPoint();
		ResetLevel();
	}
}
