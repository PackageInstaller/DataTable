using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class MessageOptions : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__messageSetWireFormat;

	private bool? __pbn__noStandardDescriptorAccessor;

	private bool? __pbn__deprecated;

	private bool? __pbn__mapEntry;

	[ProtoMember(1, Name = "message_set_wire_format")]
	[DefaultValue(false)]
	public bool messageSetWireFormat
	{
		get
		{
			return __pbn__messageSetWireFormat == true;
		}
		set
		{
			__pbn__messageSetWireFormat = value;
		}
	}

	[ProtoMember(2, Name = "no_standard_descriptor_accessor")]
	[DefaultValue(false)]
	public bool noStandardDescriptorAccessor
	{
		get
		{
			return __pbn__noStandardDescriptorAccessor == true;
		}
		set
		{
			__pbn__noStandardDescriptorAccessor = value;
		}
	}

	[ProtoMember(3, Name = "deprecated")]
	[DefaultValue(false)]
	public bool deprecated
	{
		get
		{
			return __pbn__deprecated == true;
		}
		set
		{
			__pbn__deprecated = value;
		}
	}

	[ProtoMember(7, Name = "map_entry")]
	public bool mapEntry
	{
		get
		{
			return __pbn__mapEntry == true;
		}
		set
		{
			__pbn__mapEntry = value;
		}
	}

	[ProtoMember(999, Name = "uninterpreted_option")]
	public List<UninterpretedOption> uninterpretedOptions { get; } = new List<UninterpretedOption>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMessageSetWireFormat(bool messageSetWireFormat)
	{
		if (!ProtoPoolBase.CheckDefault(messageSetWireFormat))
		{
			this.messageSetWireFormat = messageSetWireFormat;
		}
	}

	public bool ShouldSerializeMessageSetWireFormat()
	{
		return __pbn__messageSetWireFormat.HasValue;
	}

	public void ResetMessageSetWireFormat()
	{
		__pbn__messageSetWireFormat = null;
	}

	public void SetNoStandardDescriptorAccessor(bool noStandardDescriptorAccessor)
	{
		if (!ProtoPoolBase.CheckDefault(noStandardDescriptorAccessor))
		{
			this.noStandardDescriptorAccessor = noStandardDescriptorAccessor;
		}
	}

	public bool ShouldSerializeNoStandardDescriptorAccessor()
	{
		return __pbn__noStandardDescriptorAccessor.HasValue;
	}

	public void ResetNoStandardDescriptorAccessor()
	{
		__pbn__noStandardDescriptorAccessor = null;
	}

	public void SetDeprecated(bool deprecated)
	{
		if (!ProtoPoolBase.CheckDefault(deprecated))
		{
			this.deprecated = deprecated;
		}
	}

	public bool ShouldSerializeDeprecated()
	{
		return __pbn__deprecated.HasValue;
	}

	public void ResetDeprecated()
	{
		__pbn__deprecated = null;
	}

	public void SetMapEntry(bool mapEntry)
	{
		if (!ProtoPoolBase.CheckDefault(mapEntry))
		{
			this.mapEntry = mapEntry;
		}
	}

	public bool ShouldSerializeMapEntry()
	{
		return __pbn__mapEntry.HasValue;
	}

	public void ResetMapEntry()
	{
		__pbn__mapEntry = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMessageSetWireFormat();
		ResetNoStandardDescriptorAccessor();
		ResetDeprecated();
		ResetMapEntry();
		foreach (UninterpretedOption uninterpretedOption in uninterpretedOptions)
		{
			if (uninterpretedOption != null)
			{
				ProtoFactory.Recycle(uninterpretedOption);
			}
		}
		uninterpretedOptions.Clear();
	}
}
