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
	public XiyouFacultyStudyReq(XiyouFacultyStudyReq p1)
		: this()
	{
		FacultyId_ = p1.FacultyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouFacultyStudyReq Clone()
	{
		return new XiyouFacultyStudyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouFacultyStudyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouFacultyStudyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (FacultyId != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(XiyouFacultyStudyReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				FacultyId = p1.ReadInt32();
			}
		}
	}
}
