using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class EnumOptions : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__allowAlias;

	private bool? __pbn__deprecated;

	[ProtoMember(2, Name = "allow_alias")]
	public bool allowAlias
	{
		get
		{
			return __pbn__allowAlias == true;
		}
		set
		{
			__pbn__allowAlias = value;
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

	[ProtoMember(999, Name = "uninterpreted_option")]
	public List<UninterpretedOption> uninterpretedOptions { get; } = new List<UninterpretedOption>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAllowAlias(bool allowAlias)
	{
		if (!ProtoPoolBase.CheckDefault(allowAlias))
		{
			this.allowAlias = allowAlias;
		}
	}

	public bool ShouldSerializeAllowAlias()
	{
		return __pbn__allowAlias.HasValue;
	}

	public void ResetAllowAlias()
	{
		__pbn__allowAlias = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAllowAlias();
		ResetDeprecated();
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
