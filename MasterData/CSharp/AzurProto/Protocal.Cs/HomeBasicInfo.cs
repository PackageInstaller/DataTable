using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBasicInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__home;

	private uint? __pbn__id;

	[ProtoMember(1, Name = "home")]
	public uint home
	{
		get
		{
			return __pbn__home.GetValueOrDefault();
		}
		set
		{
			__pbn__home = value;
		}
	}

	[ProtoMember(2, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHome(uint home)
	{
		if (!ProtoPoolBase.CheckDefault(home))
		{
			this.home = home;
		}
	}

	public bool ShouldSerializeHome()
	{
		return __pbn__home.HasValue;
	}

	public void ResetHome()
	{
		__pbn__home = null;
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHome();
		ResetId();
	}
}
