using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenTrainingExecInstructionInfo : IMessage<ProFengShenTrainingExecInstructionInfo>, IMessage, IEquatable<ProFengShenTrainingExecInstructionInfo>, IDeepCloneable<ProFengShenTrainingExecInstructionInfo>
{
	private static readonly MessageParser<ProFengShenTrainingExecInstructionInfo> _parser = new MessageParser<ProFengShenTrainingExecInstructionInfo>(() => new ProFengShenTrainingExecInstructionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	public const int IsTrainingEventFieldNumber = 3;

	private bool IsTrainingEvent_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenTrainingExecInstructionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTrainingEvent
	{
		get
		{
			return IsTrainingEvent_;
		}
		set
		{
			IsTrainingEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingExecInstructionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingExecInstructionInfo(ProFengShenTrainingExecInstructionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Index_ = p1.Index_;
		IsTrainingEvent_ = p1.IsTrainingEvent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingExecInstructionInfo Clone()
	{
		return new ProFengShenTrainingExecInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFengShenTrainingExecInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenTrainingExecInstructionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (IsTrainingEvent != p1.IsTrainingEvent)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (IsTrainingEvent)
		{
			num ^= IsTrainingEvent.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
		}
		if (IsTrainingEvent)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsTrainingEvent);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (IsTrainingEvent)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenTrainingExecInstructionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.IsTrainingEvent)
			{
				IsTrainingEvent = p1.IsTrainingEvent;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			case 24u:
				IsTrainingEvent = p1.ReadBool();
				break;
			}
		}
	}
}
