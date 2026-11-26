using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeExchangeNewInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__nowEventId;

	private uint? __pbn__nextEventId;

	[ProtoMember(1)]
	public uint nowEventId
	{
		get
		{
			return __pbn__nowEventId.GetValueOrDefault();
		}
		set
		{
			__pbn__nowEventId = value;
		}
	}

	[ProtoMember(2)]
	public uint nextEventId
	{
		get
		{
			return __pbn__nextEventId.GetValueOrDefault();
		}
		set
		{
			__pbn__nextEventId = value;
		}
	}

	[ProtoMember(3, Name = "cinfo")]
	public List<ObjChangePerchent> cinfoes { get; } = new List<ObjChangePerchent>();

	[ProtoMember(4, Name = "tag")]
	public uint[] tags { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetNowEventId(uint nowEventId)
	{
		if (!ProtoPoolBase.CheckDefault(nowEventId))
		{
			this.nowEventId = nowEventId;
		}
	}

	public bool ShouldSerializeNowEventId()
	{
		return __pbn__nowEventId.HasValue;
	}

	public void ResetNowEventId()
	{
		__pbn__nowEventId = null;
	}

	public void SetNextEventId(uint nextEventId)
	{
		if (!ProtoPoolBase.CheckDefault(nextEventId))
		{
			this.nextEventId = nextEventId;
		}
	}

	public bool ShouldSerializeNextEventId()
	{
		return __pbn__nextEventId.HasValue;
	}

	public void ResetNextEventId()
	{
		__pbn__nextEventId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetNowEventId();
		ResetNextEventId();
		foreach (ObjChangePerchent cinfo in cinfoes)
		{
			if (cinfo != null)
			{
				ProtoFactory.Recycle(cinfo);
			}
		}
		cinfoes.Clear();
		tags = null;
	}
}
