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
	public SwordCompetitionPointStartReq(SwordCompetitionPointStartReq _1)
		: this()
	{
		PointId_ = _1.PointId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionPointStartReq Clone()
	{
		return new SwordCompetitionPointStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SwordCompetitionPointStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionPointStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PointId != _1.PointId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PointId);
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
	public void MergeFrom(SwordCompetitionPointStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.PointId != 0)
			{
				PointId = _1.PointId;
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
				PointId = _1.ReadInt32();
			}
		}
	}
}
