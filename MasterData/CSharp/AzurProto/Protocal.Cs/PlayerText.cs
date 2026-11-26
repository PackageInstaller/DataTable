using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerText : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private string __pbn__text;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "text")]
	[DefaultValue("")]
	public string text
	{
		get
		{
			return __pbn__text ?? "";
		}
		set
		{
			__pbn__text = value;
		}
	}

	[ProtoMember(3, Name = "args")]
	public ulong[] args { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetText(string text)
	{
		if (!ProtoPoolBase.CheckDefault(text))
		{
			this.text = text;
		}
	}

	public bool ShouldSerializeText()
	{
		return __pbn__text != null;
	}

	public void ResetText()
	{
		__pbn__text = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetText();
		args = null;
	}
}
