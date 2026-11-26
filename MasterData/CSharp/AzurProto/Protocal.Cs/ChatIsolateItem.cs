using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChatIsolateItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private string __pbn__lang;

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

	[ProtoMember(2, Name = "lang")]
	[DefaultValue("")]
	public string lang
	{
		get
		{
			return __pbn__lang ?? "";
		}
		set
		{
			__pbn__lang = value;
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

	public void SetLang(string lang)
	{
		if (!ProtoPoolBase.CheckDefault(lang))
		{
			this.lang = lang;
		}
	}

	public bool ShouldSerializeLang()
	{
		return __pbn__lang != null;
	}

	public void ResetLang()
	{
		__pbn__lang = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetLang();
	}
}
