using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAnnivStatQuery : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__dimension;

	private uint? __pbn__page;

	private uint? __pbn__pageSize;

	[ProtoMember(1, Name = "dimension")]
	[DefaultValue("")]
	public string dimension
	{
		get
		{
			return __pbn__dimension ?? "";
		}
		set
		{
			__pbn__dimension = value;
		}
	}

	[ProtoMember(2, Name = "page")]
	public uint page
	{
		get
		{
			return __pbn__page.GetValueOrDefault();
		}
		set
		{
			__pbn__page = value;
		}
	}

	[ProtoMember(3, Name = "page_size")]
	public uint pageSize
	{
		get
		{
			return __pbn__pageSize.GetValueOrDefault();
		}
		set
		{
			__pbn__pageSize = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDimension(string dimension)
	{
		if (!ProtoPoolBase.CheckDefault(dimension))
		{
			this.dimension = dimension;
		}
	}

	public bool ShouldSerializeDimension()
	{
		return __pbn__dimension != null;
	}

	public void ResetDimension()
	{
		__pbn__dimension = null;
	}

	public void SetPage(uint page)
	{
		if (!ProtoPoolBase.CheckDefault(page))
		{
			this.page = page;
		}
	}

	public bool ShouldSerializePage()
	{
		return __pbn__page.HasValue;
	}

	public void ResetPage()
	{
		__pbn__page = null;
	}

	public void SetPageSize(uint pageSize)
	{
		if (!ProtoPoolBase.CheckDefault(pageSize))
		{
			this.pageSize = pageSize;
		}
	}

	public bool ShouldSerializePageSize()
	{
		return __pbn__pageSize.HasValue;
	}

	public void ResetPageSize()
	{
		__pbn__pageSize = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDimension();
		ResetPage();
		ResetPageSize();
	}
}
