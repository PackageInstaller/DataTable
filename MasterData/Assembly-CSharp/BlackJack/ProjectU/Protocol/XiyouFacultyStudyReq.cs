using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouFacultyStudyReq : IMessage<XiyouFacultyStudyReq>, IMessage, IEquatable<XiyouFacultyStudyReq>, IDeepCloneable<XiyouFacultyStudyReq>
{
	private static readonly MessageParser<XiyouFacultyStudyReq> _parser = new MessageParser<XiyouFacultyStudyReq>(() => new XiyouFacultyStudyReq());

	private UnknownFieldSet _unknownFields;

	public const int FacultyIdFieldNumber = 1;

	private int FacultyId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouFacultyStudyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public XiyouFacultyStudyReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouFacultyStudyReq(XiyouFacultyStudyReq _1)
		: this()
	{
		FacultyId_ = _1.FacultyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouFacultyStudyReq Clone()
	{
		return new XiyouFacultyStudyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouFacultyStudyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouFacultyStudyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (FacultyId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(XiyouFacultyStudyReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				FacultyId = _1.ReadInt32();
			}
		}
	}
}
