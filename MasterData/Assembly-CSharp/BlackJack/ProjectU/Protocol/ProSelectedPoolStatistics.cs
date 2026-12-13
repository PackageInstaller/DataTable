using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSelectedPoolStatistics : IMessage<ProSelectedPoolStatistics>, IMessage, IEquatable<ProSelectedPoolStatistics>, IDeepCloneable<ProSelectedPoolStatistics>
{
	private static readonly MessageParser<ProSelectedPoolStatistics> _parser = new MessageParser<ProSelectedPoolStatistics>(() => new ProSelectedPoolStatistics());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int TotalTimesFieldNumber = 2;

	private int TotalTimes_;

	public const int GroupId2TimesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_GroupId2Times_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GroupId2Times_ = new RepeatedField<int>();

	public const int CardItemsId2TimesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CardItemsId2Times_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CardItemsId2Times_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSelectedPoolStatistics> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalTimes
	{
		get
		{
			return TotalTimes_;
		}
		set
		{
			TotalTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GroupId2Times => GroupId2Times_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CardItemsId2Times => CardItemsId2Times_;

	[DebuggerNonUserCode]
	public ProSelectedPoolStatistics()
	{
	}

	[DebuggerNonUserCode]
	public ProSelectedPoolStatistics(ProSelectedPoolStatistics _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		TotalTimes_ = _1.TotalTimes_;
		GroupId2Times_ = _1.GroupId2Times_.Clone();
		CardItemsId2Times_ = _1.CardItemsId2Times_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectedPoolStatistics Clone()
	{
		return new ProSelectedPoolStatistics(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSelectedPoolStatistics);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectedPoolStatistics _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (TotalTimes != _1.TotalTimes)
		{
			return false;
		}
		if (!GroupId2Times_.Equals(_1.GroupId2Times_))
		{
			return false;
		}
		if (!CardItemsId2Times_.Equals(_1.CardItemsId2Times_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (TotalTimes != 0)
		{
			num ^= TotalTimes.GetHashCode();
		}
		num ^= GroupId2Times_.GetHashCode();
		num ^= CardItemsId2Times_.GetHashCode();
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
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		if (TotalTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TotalTimes);
		}
		GroupId2Times_.WriteTo(_1, _repeated_GroupId2Times_codec);
		CardItemsId2Times_.WriteTo(_1, _repeated_CardItemsId2Times_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (TotalTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTimes);
		}
		num += GroupId2Times_.CalculateSize(_repeated_GroupId2Times_codec);
		num += CardItemsId2Times_.CalculateSize(_repeated_CardItemsId2Times_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSelectedPoolStatistics _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.TotalTimes != 0)
			{
				TotalTimes = _1.TotalTimes;
			}
			GroupId2Times_.Add(_1.GroupId2Times_);
			CardItemsId2Times_.Add(_1.CardItemsId2Times_);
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
				PoolId = _1.ReadInt32();
				break;
			case 16u:
				TotalTimes = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				GroupId2Times_.AddEntriesFrom(_1, _repeated_GroupId2Times_codec);
				break;
			case 32u:
			case 34u:
				CardItemsId2Times_.AddEntriesFrom(_1, _repeated_CardItemsId2Times_codec);
				break;
			}
		}
	}
}
