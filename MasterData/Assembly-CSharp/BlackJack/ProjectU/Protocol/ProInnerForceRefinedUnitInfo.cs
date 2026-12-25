using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProInnerForceRefinedUnitInfo : IMessage<ProInnerForceRefinedUnitInfo>, IMessage, IEquatable<ProInnerForceRefinedUnitInfo>, IDeepCloneable<ProInnerForceRefinedUnitInfo>
{
	private static readonly MessageParser<ProInnerForceRefinedUnitInfo> _parser = new MessageParser<ProInnerForceRefinedUnitInfo>(() => new ProInnerForceRefinedUnitInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int IsEmptyFieldNumber = 2;

	private bool IsEmpty_;

	public const int IdFieldNumber = 3;

	private int Id_;

	public const int IsLightFieldNumber = 4;

	private bool IsLight_;

	public const int SuccessPercentageFieldNumber = 5;

	private int SuccessPercentage_;

	[DebuggerNonUserCode]
	public static MessageParser<ProInnerForceRefinedUnitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(301);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEmpty
	{
		get
		{
			return IsEmpty_;
		}
		set
		{
			IsEmpty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLight
	{
		get
		{
			return IsLight_;
		}
		set
		{
			IsLight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuccessPercentage
	{
		get
		{
			return SuccessPercentage_;
		}
		set
		{
			SuccessPercentage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedUnitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedUnitInfo(ProInnerForceRefinedUnitInfo p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		IsEmpty_ = p1.IsEmpty_;
		Id_ = p1.Id_;
		IsLight_ = p1.IsLight_;
		SuccessPercentage_ = p1.SuccessPercentage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedUnitInfo Clone()
	{
		return new ProInnerForceRefinedUnitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProInnerForceRefinedUnitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInnerForceRefinedUnitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (IsEmpty != p1.IsEmpty)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (IsLight != p1.IsLight)
		{
			return false;
		}
		if (SuccessPercentage != p1.SuccessPercentage)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (IsEmpty)
		{
			num ^= IsEmpty.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsLight)
		{
			num ^= IsLight.GetHashCode();
		}
		if (SuccessPercentage != 0)
		{
			num ^= SuccessPercentage.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (SlotId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotId);
		}
		if (IsEmpty)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsEmpty);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Id);
		}
		if (IsLight)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsLight);
		}
		if (SuccessPercentage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SuccessPercentage);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (IsEmpty)
		{
			num += 2;
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsLight)
		{
			num += 2;
		}
		if (SuccessPercentage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessPercentage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProInnerForceRefinedUnitInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.IsEmpty)
			{
				IsEmpty = p1.IsEmpty;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.IsLight)
			{
				IsLight = p1.IsLight;
			}
			if (p1.SuccessPercentage != 0)
			{
				SuccessPercentage = p1.SuccessPercentage;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				SlotId = p1.ReadInt32();
				break;
			case 16u:
				IsEmpty = p1.ReadBool();
				break;
			case 24u:
				Id = p1.ReadInt32();
				break;
			case 32u:
				IsLight = p1.ReadBool();
				break;
			case 40u:
				SuccessPercentage = p1.ReadInt32();
				break;
			}
		}
	}
}
