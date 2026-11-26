using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeDungeonEndSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__succ;

	private uint? __pbn__integral;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "succ")]
	public uint succ
	{
		get
		{
			return __pbn__succ.GetValueOrDefault();
		}
		set
		{
			__pbn__succ = value;
		}
	}

	[ProtoMember(3, Name = "integral")]
	public uint integral
	{
		get
		{
			return __pbn__integral.GetValueOrDefault();
		}
		set
		{
			__pbn__integral = value;
		}
	}

	[ProtoMember(4, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(5, Name = "carps")]
	public uint[] carps { get; set; }

	[ProtoMember(6, Name = "dragons")]
	public uint[] dragons { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetSucc(uint succ)
	{
		if (!ProtoPoolBase.CheckDefault(succ))
		{
			this.succ = succ;
		}
	}

	public bool ShouldSerializeSucc()
	{
		return __pbn__succ.HasValue;
	}

	public void ResetSucc()
	{
		__pbn__succ = null;
	}

	public void SetIntegral(uint integral)
	{
		if (!ProtoPoolBase.CheckDefault(integral))
		{
			this.integral = integral;
		}
	}

	public bool ShouldSerializeIntegral()
	{
		return __pbn__integral.HasValue;
	}

	public void ResetIntegral()
	{
		__pbn__integral = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetSucc();
		ResetIntegral();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		carps = null;
		dragons = null;
	}
}
