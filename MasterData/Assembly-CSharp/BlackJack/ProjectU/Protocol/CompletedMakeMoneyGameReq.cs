using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CompletedMakeMoneyGameReq : IMessage<CompletedMakeMoneyGameReq>, IMessage, IEquatable<CompletedMakeMoneyGameReq>, IDeepCloneable<CompletedMakeMoneyGameReq>
{
	private static readonly MessageParser<CompletedMakeMoneyGameReq> _parser = new MessageParser<CompletedMakeMoneyGameReq>(() => new CompletedMakeMoneyGameReq());

	private UnknownFieldSet _unknownFields;

	public const int Enemy2CountMapFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_Enemy2CountMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> Enemy2CountMap_ = new MapField<int, int>();

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int ScoreOffsetFieldNumber = 3;

	private int ScoreOffset_;

	[DebuggerNonUserCode]
	public static MessageParser<CompletedMakeMoneyGameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Enemy2CountMap => Enemy2CountMap_;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreOffset
	{
		get
		{
			return ScoreOffset_;
		}
		set
		{
			ScoreOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CompletedMakeMoneyGameReq()
	{
	}

	[DebuggerNonUserCode]
	public CompletedMakeMoneyGameReq(CompletedMakeMoneyGameReq _1)
		: this()
	{
		Enemy2CountMap_ = _1.Enemy2CountMap_.Clone();
		Score_ = _1.Score_;
		ScoreOffset_ = _1.ScoreOffset_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedMakeMoneyGameReq Clone()
	{
		return new CompletedMakeMoneyGameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CompletedMakeMoneyGameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedMakeMoneyGameReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Enemy2CountMap.Equals(_1.Enemy2CountMap))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (ScoreOffset != _1.ScoreOffset)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Enemy2CountMap.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (ScoreOffset != 0)
		{
			num ^= ScoreOffset.GetHashCode();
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
		Enemy2CountMap_.WriteTo(_1, _map_Enemy2CountMap_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		if (ScoreOffset != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ScoreOffset);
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
		num += Enemy2CountMap_.CalculateSize(_map_Enemy2CountMap_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (ScoreOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreOffset);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CompletedMakeMoneyGameReq _1)
	{
		if (_1 != null)
		{
			Enemy2CountMap_.Add(_1.Enemy2CountMap_);
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.ScoreOffset != 0)
			{
				ScoreOffset = _1.ScoreOffset;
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
			case 10u:
				Enemy2CountMap_.AddEntriesFrom(_1, _map_Enemy2CountMap_codec);
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			case 24u:
				ScoreOffset = _1.ReadInt32();
				break;
			}
		}
	}
}
