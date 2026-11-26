using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class MethodOptions : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum IdempotencyLevel
	{
		[ProtoEnum(Name = "IDEMPOTENCY_UNKNOWN")]
		IdempotencyUnknown,
		[ProtoEnum(Name = "NO_SIDE_EFFECTS")]
		NoSideEffects,
		[ProtoEnum(Name = "IDEMPOTENT")]
		Idempotent
	}

	private IExtension __pbn__extensionData;

	private bool? __pbn__deprecated;

	private IdempotencyLevel? __pbn__idempotency_level;

	[ProtoMember(33, Name = "deprecated")]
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

	[ProtoMember(34)]
	[DefaultValue(IdempotencyLevel.IdempotencyUnknown)]
	public IdempotencyLevel idempotency_level
	{
		get
		{
			return __pbn__idempotency_level.GetValueOrDefault();
		}
		set
		{
			__pbn__idempotency_level = value;
		}
	}

	[ProtoMember(999, Name = "uninterpreted_option")]
	public List<UninterpretedOption> uninterpretedOptions { get; } = new List<UninterpretedOption>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetIdempotency_level(IdempotencyLevel idempotency_level)
	{
		if (!ProtoPoolBase.CheckDefault(in idempotency_level))
		{
			this.idempotency_level = idempotency_level;
		}
	}

	public bool ShouldSerializeIdempotency_level()
	{
		return __pbn__idempotency_level.HasValue;
	}

	public void ResetIdempotency_level()
	{
		__pbn__idempotency_level = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDeprecated();
		ResetIdempotency_level();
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
