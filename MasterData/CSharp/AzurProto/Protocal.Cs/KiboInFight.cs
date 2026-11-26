using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboInFight : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__kiboGuid;

	private bool? __pbn__inFight;

	private int? __pbn__angle;

	private bool? __pbn__isFirst;

	[ProtoMember(1, Name = "kibo_guid")]
	public ulong kiboGuid
	{
		get
		{
			return __pbn__kiboGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__kiboGuid = value;
		}
	}

	[ProtoMember(2, Name = "in_fight")]
	public bool inFight
	{
		get
		{
			return __pbn__inFight == true;
		}
		set
		{
			__pbn__inFight = value;
		}
	}

	[ProtoMember(3, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(4, Name = "angle")]
	public int angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	[ProtoMember(5, Name = "is_first")]
	public bool isFirst
	{
		get
		{
			return __pbn__isFirst == true;
		}
		set
		{
			__pbn__isFirst = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKiboGuid(ulong kiboGuid)
	{
		if (!ProtoPoolBase.CheckDefault(kiboGuid))
		{
			this.kiboGuid = kiboGuid;
		}
	}

	public bool ShouldSerializeKiboGuid()
	{
		return __pbn__kiboGuid.HasValue;
	}

	public void ResetKiboGuid()
	{
		__pbn__kiboGuid = null;
	}

	public void SetInFight(bool inFight)
	{
		if (!ProtoPoolBase.CheckDefault(inFight))
		{
			this.inFight = inFight;
		}
	}

	public bool ShouldSerializeInFight()
	{
		return __pbn__inFight.HasValue;
	}

	public void ResetInFight()
	{
		__pbn__inFight = null;
	}

	public void SetAngle(int angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
	}

	public void SetIsFirst(bool isFirst)
	{
		if (!ProtoPoolBase.CheckDefault(isFirst))
		{
			this.isFirst = isFirst;
		}
	}

	public bool ShouldSerializeIsFirst()
	{
		return __pbn__isFirst.HasValue;
	}

	public void ResetIsFirst()
	{
		__pbn__isFirst = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKiboGuid();
		ResetInFight();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAngle();
		ResetIsFirst();
	}
}
