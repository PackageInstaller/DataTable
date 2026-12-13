using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenTrainingInstructionInfo : IMessage<ProFengShenTrainingInstructionInfo>, IMessage, IEquatable<ProFengShenTrainingInstructionInfo>, IDeepCloneable<ProFengShenTrainingInstructionInfo>
{
	private static readonly MessageParser<ProFengShenTrainingInstructionInfo> _parser = new MessageParser<ProFengShenTrainingInstructionInfo>(() => new ProFengShenTrainingInstructionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LifeTimeFieldNumber = 2;

	private int LifeTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenTrainingInstructionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int LifeTime
	{
		get
		{
			return LifeTime_;
		}
		set
		{
			LifeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingInstructionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingInstructionInfo(ProFengShenTrainingInstructionInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		LifeTime_ = _1.LifeTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingInstructionInfo Clone()
	{
		return new ProFengShenTrainingInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFengShenTrainingInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenTrainingInstructionInfo _1)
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
		if (LifeTime != _1.LifeTime)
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
		if (LifeTime != 0)
		{
			num ^= LifeTime.GetHashCode();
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
		if (LifeTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LifeTime);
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
		if (LifeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifeTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenTrainingInstructionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.LifeTime != 0)
			{
				LifeTime = _1.LifeTime;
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
				LifeTime = _1.ReadInt32();
				break;
			}
		}
	}
}
