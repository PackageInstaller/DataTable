using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BossChallengeExFormationSetAck : IMessage<BossChallengeExFormationSetAck>, IMessage, IEquatable<BossChallengeExFormationSetAck>, IDeepCloneable<BossChallengeExFormationSetAck>
{
	private static readonly MessageParser<BossChallengeExFormationSetAck> _parser = new MessageParser<BossChallengeExFormationSetAck>(() => new BossChallengeExFormationSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int IsEquipFieldNumber = 3;

	private bool IsEquip_;

	public const int CharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	public const int IsResetFieldNumber = 5;

	private bool IsReset_;

	[DebuggerNonUserCode]
	public static MessageParser<BossChallengeExFormationSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BossChallengeExReflection.Descriptor.MessageTypes.get_Item(13);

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
	public bool IsEquip
	{
		get
		{
			return IsEquip_;
		}
		set
		{
			IsEquip_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public bool IsReset
	{
		get
		{
			return IsReset_;
		}
		set
		{
			IsReset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BossChallengeExFormationSetAck()
	{
	}

	[DebuggerNonUserCode]
	public BossChallengeExFormationSetAck(BossChallengeExFormationSetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		IsEquip_ = _1.IsEquip_;
		CharIds_ = _1.CharIds_.Clone();
		IsReset_ = _1.IsReset_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeExFormationSetAck Clone()
	{
		return new BossChallengeExFormationSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BossChallengeExFormationSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeExFormationSetAck _1)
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
		if (IsEquip != _1.IsEquip)
		{
			return false;
		}
		if (!CharIds_.Equals(_1.CharIds_))
		{
			return false;
		}
		if (IsReset != _1.IsReset)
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
		if (IsEquip)
		{
			num ^= IsEquip.GetHashCode();
		}
		num ^= CharIds_.GetHashCode();
		if (IsReset)
		{
			num ^= IsReset.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (IsEquip)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsEquip);
		}
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
		if (IsReset)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsReset);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsEquip)
		{
			num += 2;
		}
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (IsReset)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BossChallengeExFormationSetAck _1)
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
			if (_1.IsEquip)
			{
				IsEquip = _1.IsEquip;
			}
			CharIds_.Add(_1.CharIds_);
			if (_1.IsReset)
			{
				IsReset = _1.IsReset;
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				IsEquip = _1.ReadBool();
				break;
			case 32u:
			case 34u:
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
				break;
			case 40u:
				IsReset = _1.ReadBool();
				break;
			}
		}
	}
}
