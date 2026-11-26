using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatGetShieldList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__err;

	[ProtoMember(1, Name = "err")]
	public uint err
	{
		get
		{
			return __pbn__err.GetValueOrDefault();
		}
		set
		{
			__pbn__err = value;
		}
	}

	[ProtoMember(2, Name = "items")]
	public List<ChatShieldItem> items { get; } = new List<ChatShieldItem>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErr(uint err)
	{
		if (!ProtoPoolBase.CheckDefault(err))
		{
			this.err = err;
		}
	}

	public bool ShouldSerializeErr()
	{
		return __pbn__err.HasValue;
	}

	public void ResetErr()
	{
		__pbn__err = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErr();
		foreach (ChatShieldItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
	}
}
