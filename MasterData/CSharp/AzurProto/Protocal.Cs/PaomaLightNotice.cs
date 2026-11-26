using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PaomaLightNotice : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__beginTime;

	private uint? __pbn__endTime;

	[ProtoMember(1, Name = "meta")]
	public List<NoticeMeta> metas { get; } = new List<NoticeMeta>();

	[ProtoMember(2, Name = "begin_time")]
	public uint beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	[ProtoMember(3, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBeginTime(uint beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NoticeMeta meta in metas)
		{
			if (meta != null)
			{
				ProtoFactory.Recycle(meta);
			}
		}
		metas.Clear();
		ResetBeginTime();
		ResetEndTime();
	}
}
