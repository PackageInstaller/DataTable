using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlatformFriendQueryReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__page;

	private uint? __pbn__source;

	[ProtoMember(1, Name = "platform_account_ids")]
	public List<string> platformAccountIds { get; } = new List<string>();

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

	[ProtoMember(3, Name = "source")]
	public uint source
	{
		get
		{
			return __pbn__source.GetValueOrDefault();
		}
		set
		{
			__pbn__source = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetSource(uint source)
	{
		if (!ProtoPoolBase.CheckDefault(source))
		{
			this.source = source;
		}
	}

	public bool ShouldSerializeSource()
	{
		return __pbn__source.HasValue;
	}

	public void ResetSource()
	{
		__pbn__source = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		platformAccountIds.Clear();
		ResetPage();
		ResetSource();
	}
}
