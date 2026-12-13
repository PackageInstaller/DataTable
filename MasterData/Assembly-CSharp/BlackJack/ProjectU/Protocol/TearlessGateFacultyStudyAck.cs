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
	public TearlessGateFacultyStudyAck(TearlessGateFacultyStudyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FacultyId_ = _1.FacultyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateFacultyStudyAck Clone()
	{
		return new TearlessGateFacultyStudyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateFacultyStudyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateFacultyStudyAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (FacultyId != _1.FacultyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (FacultyId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FacultyId);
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
	public void MergeFrom(TearlessGateFacultyStudyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.FacultyId != 0)
			{
				FacultyId = _1.FacultyId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				FacultyId = _1.ReadInt32();
				break;
			}
		}
	}
}
