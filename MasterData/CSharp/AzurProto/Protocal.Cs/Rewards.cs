using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Rewards : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__src;

	private uint? __pbn__seq;

	[ProtoMember(1)]
	public List<CommonItem> rewards { get; } = new List<CommonItem>();

	[ProtoMember(2, Name = "src")]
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

	[ProtoMember(3, Name = "seq")]
	public uint seq
	{
		get
		{
			return __pbn__seq.GetValueOrDefault();
		}
		set
		{
			__pbn__seq = value;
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

	public void SetSeq(uint seq)
	{
		if (!ProtoPoolBase.CheckDefault(seq))
		{
			this.seq = seq;
		}
	}

	public bool ShouldSerializeSeq()
	{
		return __pbn__seq.HasValue;
	}

	public void ResetSeq()
	{
		__pbn__seq = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CommonItem reward in rewards)
		{
			if (reward != null)
			{
				ProtoFactory.Recycle(reward);
			}
		}
		rewards.Clear();
		ResetSrc();
		ResetSeq();
	}
}
