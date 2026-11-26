using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SceneShowcase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private string __pbn__name;

	private string __pbn__cover;

	private string __pbn__showData;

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

	[ProtoMember(3)]
	[DefaultValue("")]
	public string cover
	{
		get
		{
			return __pbn__cover ?? "";
		}
		set
		{
			__pbn__cover = value;
		}
	}

	[ProtoMember(4, Name = "show_data")]
	[DefaultValue("")]
	public string showData
	{
		get
		{
			return __pbn__showData ?? "";
		}
		set
		{
			__pbn__showData = value;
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

	public void SetCover(string cover)
	{
		if (!ProtoPoolBase.CheckDefault(cover))
		{
			this.cover = cover;
		}
	}

	public bool ShouldSerializeCover()
	{
		return __pbn__cover != null;
	}

	public void ResetCover()
	{
		__pbn__cover = null;
	}

	public void SetShowData(string showData)
	{
		if (!ProtoPoolBase.CheckDefault(showData))
		{
			this.showData = showData;
		}
	}

	public bool ShouldSerializeShowData()
	{
		return __pbn__showData != null;
	}

	public void ResetShowData()
	{
		__pbn__showData = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetName();
		ResetCover();
		ResetShowData();
	}
}
