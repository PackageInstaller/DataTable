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
	public ProFengShenTrainingInstructionInfo(ProFengShenTrainingInstructionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		LifeTime_ = p1.LifeTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenTrainingInstructionInfo Clone()
	{
		return new ProFengShenTrainingInstructionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFengShenTrainingInstructionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenTrainingInstructionInfo p1)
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
		if (LifeTime != p1.LifeTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (LifeTime != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LifeTime);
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
	public void MergeFrom(ProFengShenTrainingInstructionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.LifeTime != 0)
			{
				LifeTime = p1.LifeTime;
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
				LifeTime = p1.ReadInt32();
				break;
			}
		}
	}
}
