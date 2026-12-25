using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenCardGroupAddCharReq : IMessage<SouShenCardGroupAddCharReq>, IMessage, IEquatable<SouShenCardGroupAddCharReq>, IDeepCloneable<SouShenCardGroupAddCharReq>
{
	private static readonly MessageParser<SouShenCardGroupAddCharReq> _parser = new MessageParser<SouShenCardGroupAddCharReq>(() => new SouShenCardGroupAddCharReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	public const int CardIdFieldNumber = 2;

	private int CardId_;

	public const int ActiveSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ActiveSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ActiveSkillIds_ = new RepeatedField<int>();

	public const int PassiveSkillIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_PassiveSkillIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> PassiveSkillIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SouShenCardGroupAddCharReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SouShenCardGroupAddCharReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupAddCharReq(SouShenCardGroupAddCharReq p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		CardId_ = p1.CardId_;
		ActiveSkillIds_ = p1.ActiveSkillIds_.Clone();
		PassiveSkillIds_ = p1.PassiveSkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenCardGroupAddCharReq Clone()
	{
		return new SouShenCardGroupAddCharReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenCardGroupAddCharReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenCardGroupAddCharReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (CardId != p1.CardId)
		{
			return false;
		}
		if (!ActiveSkillIds_.Equals(p1.ActiveSkillIds_))
		{
			return false;
		}
		if (!PassiveSkillIds_.Equals(p1.PassiveSkillIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GroupId);
		}
		if (CardId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardId);
		}
		ActiveSkillIds_.WriteTo(p1, _repeated_ActiveSkillIds_codec);
		PassiveSkillIds_.WriteTo(p1, _repeated_PassiveSkillIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
	public void MergeFrom(SouShenCardGroupAddCharReq p1)
	{
		if (p1 != null)
		{
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
			}
			ActiveSkillIds_.Add(p1.ActiveSkillIds_);
			PassiveSkillIds_.Add(p1.PassiveSkillIds_);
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
				GroupId = p1.ReadInt32();
				break;
			case 16u:
				CardId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ActiveSkillIds_.AddEntriesFrom(p1, _repeated_ActiveSkillIds_codec);
				break;
			case 32u:
			case 34u:
				PassiveSkillIds_.AddEntriesFrom(p1, _repeated_PassiveSkillIds_codec);
				break;
			}
		}
	}
}
