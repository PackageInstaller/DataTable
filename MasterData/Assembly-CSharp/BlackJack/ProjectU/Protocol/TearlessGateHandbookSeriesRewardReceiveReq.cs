using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateHandbookSeriesRewardReceiveReq : IMessage<TearlessGateHandbookSeriesRewardReceiveReq>, IMessage, IEquatable<TearlessGateHandbookSeriesRewardReceiveReq>, IDeepCloneable<TearlessGateHandbookSeriesRewardReceiveReq>
{
	private static readonly MessageParser<TearlessGateHandbookSeriesRewardReceiveReq> _parser = new MessageParser<TearlessGateHandbookSeriesRewardReceiveReq>(() => new TearlessGateHandbookSeriesRewardReceiveReq());

	private UnknownFieldSet _unknownFields;

	public const int SeriesIdFieldNumber = 1;

	private int SeriesId_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateHandbookSeriesRewardReceiveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeriesId
	{
		get
		{
			return SeriesId_;
		}
		set
		{
			SeriesId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookSeriesRewardReceiveReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookSeriesRewardReceiveReq(TearlessGateHandbookSeriesRewardReceiveReq _1)
		: this()
	{
		SeriesId_ = _1.SeriesId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookSeriesRewardReceiveReq Clone()
	{
		return new TearlessGateHandbookSeriesRewardReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateHandbookSeriesRewardReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateHandbookSeriesRewardReceiveReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeriesId != _1.SeriesId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeriesId != 0)
		{
			num ^= SeriesId.GetHashCode();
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
		if (SeriesId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeriesId);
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
		if (SeriesId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeriesId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateHandbookSeriesRewardReceiveReq _1)
	{
		if (_1 != null)
		{
			if (_1.SeriesId != 0)
			{
				SeriesId = _1.SeriesId;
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
				SeriesId = _1.ReadInt32();
			}
		}
	}
}
