using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSShortcutKeySet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ShortcutKeyType? __pbn__type;

	[ProtoMember(1, Name = "type")]
	[DefaultValue(ShortcutKeyType.SKTItem)]
	public ShortcutKeyType type
	{
		get
		{
			return __pbn__type ?? ShortcutKeyType.SKTItem;
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "item")]
	public ExchangeShortcutItem item { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(ShortcutKeyType type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		if (item != null)
		{
			ProtoFactory.Recycle(item);
			item = null;
		}
	}
}
