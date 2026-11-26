using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerHomeInfoBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__blockingId;

	[ProtoMember(1, Name = "blocking_id")]
	public uint blockingId
	{
		get
		{
			return __pbn__blockingId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockingId = value;
		}
	}

	[ProtoMember(2, Name = "infos")]
	public List<HomeDecoration> infos { get; } = new List<HomeDecoration>();

	[ProtoMember(3, Name = "del_dinfos")]
	public uint[] delDinfos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBlockingId(uint blockingId)
	{
		if (!ProtoPoolBase.CheckDefault(blockingId))
		{
			this.blockingId = blockingId;
		}
	}

	public bool ShouldSerializeBlockingId()
	{
		return __pbn__blockingId.HasValue;
	}

	public void ResetBlockingId()
	{
		__pbn__blockingId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBlockingId();
		foreach (HomeDecoration info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
		delDinfos = null;
	}
}
