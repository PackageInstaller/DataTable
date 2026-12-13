using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupAddCharAck : IMessage<SouShenCardGroupAddCharAck>, IMessage, IEquatable<SouShenCardGroupAddCharAck>, IDeepCloneable<SouShenCardGroupAddCharAck>
{
	private static readonly MessageParser<SouShenCardGroupAddCharAck> _parser = new MessageParser<SouShenCardGroupAddCharAck>(() => new SouShenCardGroupAddCharAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int CardIdFieldNumber = 3;

	private int CardId_;

	public const int ActiveSkillIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ActiveSkillIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ActiveSkillIds_ = new RepeatedField<int>();

	public const int PassiveSkillIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_PassiveSkillIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> PassiveSkillIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupAddCharAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardId
	{
		get
		{
			return CardId_;
		}
		set
		{
			CardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ActiveSkillIds => ActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkillIds => PassiveSkillIds_;

	[DebuggerNonUserCode]
	public SouShenCardGroupAddCharAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupAddCharAck(SouShenCardGroupAddCharAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GroupId_ = _1.GroupId_;
		CardId_ = _1.CardId_;
		ActiveSkillIds_ = _1.ActiveSkillIds_.Clone();
		PassiveSkillIds_ = _1.PassiveSkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupAddCharAck Clone()
	{
		return new SouShenCardGroupAddCharAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenCardGroupAddCharAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupAddCharAck _1)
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
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (CardId != _1.CardId)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(_1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(_1.PassiveSkillIds_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		num ^= ActiveSkillIds_.GetHashCode();
		num ^= PassiveSkillIds_.GetHashCode();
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
		if (GroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GroupId);
		}
		if (CardId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardId);
		}
		ActiveSkillIds_.WriteTo(_1, _repeated_ActiveSkillIds_codec);
		PassiveSkillIds_.WriteTo(_1, _repeated_PassiveSkillIds_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		num += ActiveSkillIds_.CalculateSize(_repeated_ActiveSkillIds_codec);
		num += PassiveSkillIds_.CalculateSize(_repeated_PassiveSkillIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenCardGroupAddCharAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.CardId != 0)
			{
				CardId = _1.CardId;
			}
			ActiveSkillIds_.Add(_1.ActiveSkillIds_);
			PassiveSkillIds_.Add(_1.PassiveSkillIds_);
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
				GroupId = _1.ReadInt32();
				break;
			case 24u:
				CardId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ActiveSkillIds_.AddEntriesFrom(_1, _repeated_ActiveSkillIds_codec);
				break;
			case 40u:
			case 42u:
				PassiveSkillIds_.AddEntriesFrom(_1, _repeated_PassiveSkillIds_codec);
				break;
			}
		}
	}
}
