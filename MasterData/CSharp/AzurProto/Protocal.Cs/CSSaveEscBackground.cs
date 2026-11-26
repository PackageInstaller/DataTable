using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSaveEscBackground : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private EscBgTabType? __pbn__tabType;

	private EscBgPlayType? __pbn__playType;

	[ProtoMember(1, Name = "tab_type")]
	[DefaultValue(EscBgTabType.EscBgTabTypeInvalid)]
	public EscBgTabType tabType
	{
		get
		{
			return __pbn__tabType.GetValueOrDefault();
		}
		set
		{
			__pbn__tabType = value;
		}
	}

	[ProtoMember(2, Name = "play_type")]
	[DefaultValue(EscBgPlayType.EscBgPlayTypeInvalid)]
	public EscBgPlayType playType
	{
		get
		{
			return __pbn__playType.GetValueOrDefault();
		}
		set
		{
			__pbn__playType = value;
		}
	}

	[ProtoMember(3, Name = "slots")]
	public List<EscBackgroundSlotInfo> slots { get; } = new List<EscBackgroundSlotInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTabType(EscBgTabType tabType)
	{
		if (!ProtoPoolBase.CheckDefault(in tabType))
		{
			this.tabType = tabType;
		}
	}

	public bool ShouldSerializeTabType()
	{
		return __pbn__tabType.HasValue;
	}

	public void ResetTabType()
	{
		__pbn__tabType = null;
	}

	public void SetPlayType(EscBgPlayType playType)
	{
		if (!ProtoPoolBase.CheckDefault(in playType))
		{
			this.playType = playType;
		}
	}

	public bool ShouldSerializePlayType()
	{
		return __pbn__playType.HasValue;
	}

	public void ResetPlayType()
	{
		__pbn__playType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTabType();
		ResetPlayType();
		foreach (EscBackgroundSlotInfo slot in slots)
		{
			if (slot != null)
			{
				ProtoFactory.Recycle(slot);
			}
		}
		slots.Clear();
	}
}
