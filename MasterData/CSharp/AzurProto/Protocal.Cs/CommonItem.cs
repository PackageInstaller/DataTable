using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CommonItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemid;

	private uint? __pbn__itemnum;

	private uint? __pbn__deadtime;

	private uint? __pbn__itemtype;

	private ulong? __pbn__guid;

	private uint? __pbn__moreItemnum;

	private uint? __pbn__sortArg1;

	private uint? __pbn__sortArg2;

	private uint? __pbn__src;

	private bool? __pbn__firstGet;

	private bool? __pbn__fullResonance;

	[ProtoMember(1, Name = "itemid")]
	public uint itemid
	{
		get
		{
			return __pbn__itemid.GetValueOrDefault();
		}
		set
		{
			__pbn__itemid = value;
		}
	}

	[ProtoMember(2, Name = "itemnum")]
	public uint itemnum
	{
		get
		{
			return __pbn__itemnum.GetValueOrDefault();
		}
		set
		{
			__pbn__itemnum = value;
		}
	}

	[ProtoMember(3, Name = "deadtime")]
	public uint deadtime
	{
		get
		{
			return __pbn__deadtime.GetValueOrDefault();
		}
		set
		{
			__pbn__deadtime = value;
		}
	}

	[ProtoMember(4, Name = "exts")]
	public uint[] exts { get; set; }

	[ProtoMember(5, Name = "itemtype")]
	public uint itemtype
	{
		get
		{
			return __pbn__itemtype.GetValueOrDefault();
		}
		set
		{
			__pbn__itemtype = value;
		}
	}

	[ProtoMember(6, Name = "varitems")]
	public List<CommonItem> varitems { get; } = new List<CommonItem>();

	[ProtoMember(7, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(8, Name = "ext_context")]
	public List<ExtContext> extContexts { get; } = new List<ExtContext>();

	[ProtoMember(9, Name = "more_itemnum")]
	public uint moreItemnum
	{
		get
		{
			return __pbn__moreItemnum.GetValueOrDefault();
		}
		set
		{
			__pbn__moreItemnum = value;
		}
	}

	[ProtoMember(10, Name = "sort_arg1")]
	public uint sortArg1
	{
		get
		{
			return __pbn__sortArg1.GetValueOrDefault();
		}
		set
		{
			__pbn__sortArg1 = value;
		}
	}

	[ProtoMember(11, Name = "sort_arg2")]
	public uint sortArg2
	{
		get
		{
			return __pbn__sortArg2.GetValueOrDefault();
		}
		set
		{
			__pbn__sortArg2 = value;
		}
	}

	[ProtoMember(12, Name = "src")]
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

	[ProtoMember(13, Name = "first_get")]
	public bool firstGet
	{
		get
		{
			return __pbn__firstGet == true;
		}
		set
		{
			__pbn__firstGet = value;
		}
	}

	[ProtoMember(14, Name = "full_resonance")]
	public bool fullResonance
	{
		get
		{
			return __pbn__fullResonance == true;
		}
		set
		{
			__pbn__fullResonance = value;
		}
	}

	[ProtoMember(15, Name = "display_items")]
	public List<CommonItem> displayItems { get; } = new List<CommonItem>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetItemid(uint itemid)
	{
		if (!ProtoPoolBase.CheckDefault(itemid))
		{
			this.itemid = itemid;
		}
	}

	public bool ShouldSerializeItemid()
	{
		return __pbn__itemid.HasValue;
	}

	public void ResetItemid()
	{
		__pbn__itemid = null;
	}

	public void SetItemnum(uint itemnum)
	{
		if (!ProtoPoolBase.CheckDefault(itemnum))
		{
			this.itemnum = itemnum;
		}
	}

	public bool ShouldSerializeItemnum()
	{
		return __pbn__itemnum.HasValue;
	}

	public void ResetItemnum()
	{
		__pbn__itemnum = null;
	}

	public void SetDeadtime(uint deadtime)
	{
		if (!ProtoPoolBase.CheckDefault(deadtime))
		{
			this.deadtime = deadtime;
		}
	}

	public bool ShouldSerializeDeadtime()
	{
		return __pbn__deadtime.HasValue;
	}

	public void ResetDeadtime()
	{
		__pbn__deadtime = null;
	}

	public void SetItemtype(uint itemtype)
	{
		if (!ProtoPoolBase.CheckDefault(itemtype))
		{
			this.itemtype = itemtype;
		}
	}

	public bool ShouldSerializeItemtype()
	{
		return __pbn__itemtype.HasValue;
	}

	public void ResetItemtype()
	{
		__pbn__itemtype = null;
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetMoreItemnum(uint moreItemnum)
	{
		if (!ProtoPoolBase.CheckDefault(moreItemnum))
		{
			this.moreItemnum = moreItemnum;
		}
	}

	public bool ShouldSerializeMoreItemnum()
	{
		return __pbn__moreItemnum.HasValue;
	}

	public void ResetMoreItemnum()
	{
		__pbn__moreItemnum = null;
	}

	public void SetSortArg1(uint sortArg1)
	{
		if (!ProtoPoolBase.CheckDefault(sortArg1))
		{
			this.sortArg1 = sortArg1;
		}
	}

	public bool ShouldSerializeSortArg1()
	{
		return __pbn__sortArg1.HasValue;
	}

	public void ResetSortArg1()
	{
		__pbn__sortArg1 = null;
	}

	public void SetSortArg2(uint sortArg2)
	{
		if (!ProtoPoolBase.CheckDefault(sortArg2))
		{
			this.sortArg2 = sortArg2;
		}
	}

	public bool ShouldSerializeSortArg2()
	{
		return __pbn__sortArg2.HasValue;
	}

	public void ResetSortArg2()
	{
		__pbn__sortArg2 = null;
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

	public void SetFirstGet(bool firstGet)
	{
		if (!ProtoPoolBase.CheckDefault(firstGet))
		{
			this.firstGet = firstGet;
		}
	}

	public bool ShouldSerializeFirstGet()
	{
		return __pbn__firstGet.HasValue;
	}

	public void ResetFirstGet()
	{
		__pbn__firstGet = null;
	}

	public void SetFullResonance(bool fullResonance)
	{
		if (!ProtoPoolBase.CheckDefault(fullResonance))
		{
			this.fullResonance = fullResonance;
		}
	}

	public bool ShouldSerializeFullResonance()
	{
		return __pbn__fullResonance.HasValue;
	}

	public void ResetFullResonance()
	{
		__pbn__fullResonance = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemid();
		ResetItemnum();
		ResetDeadtime();
		exts = null;
		ResetItemtype();
		foreach (CommonItem varitem in varitems)
		{
			if (varitem != null)
			{
				ProtoFactory.Recycle(varitem);
			}
		}
		varitems.Clear();
		ResetGuid();
		foreach (ExtContext extContext in extContexts)
		{
			if (extContext != null)
			{
				ProtoFactory.Recycle(extContext);
			}
		}
		extContexts.Clear();
		ResetMoreItemnum();
		ResetSortArg1();
		ResetSortArg2();
		ResetSrc();
		ResetFirstGet();
		ResetFullResonance();
		foreach (CommonItem displayItem in displayItems)
		{
			if (displayItem != null)
			{
				ProtoFactory.Recycle(displayItem);
			}
		}
		displayItems.Clear();
	}
}
