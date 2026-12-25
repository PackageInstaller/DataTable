using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateFacultyStudyAck : IMessage<TearlessGateFacultyStudyAck>, IMessage, IEquatable<TearlessGateFacultyStudyAck>, IDeepCloneable<TearlessGateFacultyStudyAck>
{
	private static readonly MessageParser<TearlessGateFacultyStudyAck> _parser = new MessageParser<TearlessGateFacultyStudyAck>(() => new TearlessGateFacultyStudyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FacultyIdFieldNumber = 2;

	private int FacultyId_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateFacultyStudyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(56);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FacultyId
	{
		get
		{
			return FacultyId_;
		}
		set
		{
			FacultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateFacultyStudyAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateFacultyStudyAck(TearlessGateFacultyStudyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FacultyId_ = p1.FacultyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateFacultyStudyAck Clone()
	{
		return new TearlessGateFacultyStudyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateFacultyStudyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateFacultyStudyAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (FacultyId != p1.FacultyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (FacultyId != 0)
		{
			num ^= FacultyId.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (FacultyId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FacultyId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (FacultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FacultyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateFacultyStudyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FacultyId != 0)
			{
				FacultyId = p1.FacultyId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				FacultyId = p1.ReadInt32();
				break;
			}
		}
	}
}
