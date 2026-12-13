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
	public ProFengShenTrainingExecInstructionInfo(ProFengShenTrainingExecInstructionInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Index_ = _1.Index_;
		IsTrainingEvent_ = _1.IsTrainingEvent_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingExecInstructionInfo Clone()
	{
		return new ProFengShenTrainingExecInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFengShenTrainingExecInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenTrainingExecInstructionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (IsTrainingEvent != _1.IsTrainingEvent)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
		}
		if (IsTrainingEvent)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsTrainingEvent);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProFengShenTrainingExecInstructionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.IsTrainingEvent)
			{
				IsTrainingEvent = _1.IsTrainingEvent;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			case 24u:
				IsTrainingEvent = _1.ReadBool();
				break;
			}
		}
	}
}
