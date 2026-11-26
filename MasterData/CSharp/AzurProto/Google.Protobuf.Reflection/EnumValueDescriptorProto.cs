using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class EnumValueDescriptorProto : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__name;

	private int? __pbn__number;

	[ProtoMember(1, Name = "name")]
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

	[ProtoMember(2, Name = "number")]
	public int number
	{
		get
		{
			return __pbn__number.GetValueOrDefault();
		}
		set
		{
			__pbn__number = value;
		}
	}

	[ProtoMember(3, Name = "options")]
	public EnumValueOptions options { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetNumber(int number)
	{
		if (!ProtoPoolBase.CheckDefault(number))
		{
			this.number = number;
		}
	}

	public bool ShouldSerializeNumber()
	{
		return __pbn__number.HasValue;
	}

	public void ResetNumber()
	{
		__pbn__number = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetName();
		ResetNumber();
		if (options != null)
		{
			ProtoFactory.Recycle(options);
			options = null;
		}
	}
}
