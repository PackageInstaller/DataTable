using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HotSpringStartGameAck : IMessage<HotSpringStartGameAck>, IMessage, IEquatable<HotSpringStartGameAck>, IDeepCloneable<HotSpringStartGameAck>
{
	private static readonly MessageParser<HotSpringStartGameAck> _parser = new MessageParser<HotSpringStartGameAck>(() => new HotSpringStartGameAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int StartRandomSeedFieldNumber = 3;

	private int StartRandomSeed_;

	public const int RandomRolesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RandomRoles_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> RandomRoles_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HotSpringStartGameAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartRandomSeed
	{
		get
		{
			return StartRandomSeed_;
		}
		set
		{
			StartRandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomRoles => RandomRoles_;

	[DebuggerNonUserCode]
	public HotSpringStartGameAck()
	{
	}

	[DebuggerNonUserCode]
	public HotSpringStartGameAck(HotSpringStartGameAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		StartRandomSeed_ = _1.StartRandomSeed_;
		RandomRoles_ = _1.RandomRoles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringStartGameAck Clone()
	{
		return new HotSpringStartGameAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HotSpringStartGameAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringStartGameAck _1)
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
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (StartRandomSeed != _1.StartRandomSeed)
		{
			return false;
		}
		if (!RandomRoles_.Equals(_1.RandomRoles_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (StartRandomSeed != 0)
		{
			num ^= StartRandomSeed.GetHashCode();
		}
		num ^= RandomRoles_.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (StartRandomSeed != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StartRandomSeed);
		}
		RandomRoles_.WriteTo(_1, _repeated_RandomRoles_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (StartRandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRandomSeed);
		}
		num += RandomRoles_.CalculateSize(_repeated_RandomRoles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HotSpringStartGameAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.StartRandomSeed != 0)
			{
				StartRandomSeed = _1.StartRandomSeed;
			}
			RandomRoles_.Add(_1.RandomRoles_);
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				StartRandomSeed = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RandomRoles_.AddEntriesFrom(_1, _repeated_RandomRoles_codec);
				break;
			}
		}
	}
}
