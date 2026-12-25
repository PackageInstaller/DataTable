using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SwordCompetitionPointStartReq : IMessage<SwordCompetitionPointStartReq>, IMessage, IEquatable<SwordCompetitionPointStartReq>, IDeepCloneable<SwordCompetitionPointStartReq>
{
	private static readonly MessageParser<SwordCompetitionPointStartReq> _parser = new MessageParser<SwordCompetitionPointStartReq>(() => new SwordCompetitionPointStartReq());

	private UnknownFieldSet _unknownFields;

	public const int PointIdFieldNumber = 1;

	private int PointId_;

	[DebuggerNonUserCode]
	public static MessageParser<SwordCompetitionPointStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SwordCompetitionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PointId
	{
		get
		{
			return PointId_;
		}
		set
		{
			PointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SwordCompetitionPointStartReq()
	{
	}

	[DebuggerNonUserCode]
	public SwordCompetitionPointStartReq(SwordCompetitionPointStartReq p1)
		: this()
	{
		PointId_ = p1.PointId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionPointStartReq Clone()
	{
		return new SwordCompetitionPointStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SwordCompetitionPointStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionPointStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PointId != p1.PointId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PointId != 0)
		{
			num ^= PointId.GetHashCode();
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
		if (PointId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PointId);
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
		if (PointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PointId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SwordCompetitionPointStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.PointId != 0)
			{
				PointId = p1.PointId;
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
				PointId = p1.ReadInt32();
			}
		}
	}
}
