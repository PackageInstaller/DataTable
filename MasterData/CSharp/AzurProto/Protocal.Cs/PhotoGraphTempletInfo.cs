using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PhotoGraphTempletInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private string __pbn__name;

	private byte[] __pbn__url;

	private string __pbn__arg;

	[ProtoMember(1, Name = "id")]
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

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "url")]
	public byte[] url
	{
		get
		{
			return __pbn__url;
		}
		set
		{
			__pbn__url = value;
		}
	}

	[ProtoMember(4, Name = "arg")]
	[DefaultValue("")]
	public string arg
	{
		get
		{
			return __pbn__arg ?? "";
		}
		set
		{
			__pbn__arg = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetUrl(byte[] url)
	{
		if (!ProtoPoolBase.CheckDefault(url))
		{
			this.url = url;
		}
	}

	public bool ShouldSerializeUrl()
	{
		return __pbn__url != null;
	}

	public void ResetUrl()
	{
		__pbn__url = null;
	}

	public void SetArg(string arg)
	{
		if (!ProtoPoolBase.CheckDefault(arg))
		{
			this.arg = arg;
		}
	}

	public bool ShouldSerializeArg()
	{
		return __pbn__arg != null;
	}

	public void ResetArg()
	{
		__pbn__arg = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetName();
		ResetUrl();
		ResetArg();
	}
}
