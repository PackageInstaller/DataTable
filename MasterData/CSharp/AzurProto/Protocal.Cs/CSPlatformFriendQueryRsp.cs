using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlatformFriendQueryRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__page;

	[ProtoMember(1, Name = "friends")]
	public List<PlatformFriendInfo> friends { get; } = new List<PlatformFriendInfo>();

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlatformFriendInfo friend in friends)
		{
			if (friend != null)
			{
				ProtoFactory.Recycle(friend);
			}
		}
		friends.Clear();
		ResetPage();
	}
}
