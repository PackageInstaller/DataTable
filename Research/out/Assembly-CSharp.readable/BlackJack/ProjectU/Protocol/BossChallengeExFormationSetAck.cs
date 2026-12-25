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
	public BossChallengeExFormationSetAck(BossChallengeExFormationSetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelId_ = p1.LevelId_;
		IsEquip_ = p1.IsEquip_;
		CharIds_ = p1.CharIds_.Clone();
		IsReset_ = p1.IsReset_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeExFormationSetAck Clone()
	{
		return new BossChallengeExFormationSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BossChallengeExFormationSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeExFormationSetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (IsEquip != p1.IsEquip)
		{
			return false;
		}
		if (!CharIds_.Equals(p1.CharIds_))
		{
			return false;
		}
		if (IsReset != p1.IsReset)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		if (IsEquip)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsEquip);
		}
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
		if (IsReset)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsReset);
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
	public void MergeFrom(BossChallengeExFormationSetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.IsEquip)
			{
				IsEquip = p1.IsEquip;
			}
			CharIds_.Add(p1.CharIds_);
			if (p1.IsReset)
			{
				IsReset = p1.IsReset;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				LevelId = p1.ReadInt32();
				break;
			case 24u:
				IsEquip = p1.ReadBool();
				break;
			case 32u:
			case 34u:
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				break;
			case 40u:
				IsReset = p1.ReadBool();
				break;
			}
		}
	}
}
