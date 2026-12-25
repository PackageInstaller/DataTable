using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSaveCardGroupAck : IMessage<SouShenSaveCardGroupAck>, IMessage, IEquatable<SouShenSaveCardGroupAck>, IDeepCloneable<SouShenSaveCardGroupAck>
{
	private static readonly MessageParser<SouShenSaveCardGroupAck> _parser = new MessageParser<SouShenSaveCardGroupAck>(() => new SouShenSaveCardGroupAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int CardIdFieldNumber = 3;

	private int CardId_;

	public const int AddCardFieldNumber = 4;

	private bool AddCard_;

	public const int IsMonsterRefinerFieldNumber = 5;

	private bool IsMonsterRefiner_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSaveCardGroupAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(11);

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
	public bool AddCard
	{
		get
		{
			return AddCard_;
		}
		set
		{
			AddCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsMonsterRefiner
	{
		get
		{
			return IsMonsterRefiner_;
		}
		set
		{
			IsMonsterRefiner_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenSaveCardGroupAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSaveCardGroupAck(SouShenSaveCardGroupAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GroupId_ = p1.GroupId_;
		CardId_ = p1.CardId_;
		AddCard_ = p1.AddCard_;
		IsMonsterRefiner_ = p1.IsMonsterRefiner_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSaveCardGroupAck Clone()
	{
		return new SouShenSaveCardGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenSaveCardGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSaveCardGroupAck p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (CardId != p1.CardId)
		{
			return false;
		}
		if (AddCard != p1.AddCard)
		{
			return false;
		}
		if (IsMonsterRefiner != p1.IsMonsterRefiner)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (AddCard)
		{
			num ^= AddCard.GetHashCode();
		}
		if (IsMonsterRefiner)
		{
			num ^= IsMonsterRefiner.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupId);
		}
		if (CardId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardId);
		}
		if (AddCard)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(AddCard);
		}
		if (IsMonsterRefiner)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsMonsterRefiner);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (AddCard)
		{
			num += 2;
		}
		if (IsMonsterRefiner)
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
	public void MergeFrom(SouShenSaveCardGroupAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
			}
			if (p1.AddCard)
			{
				AddCard = p1.AddCard;
			}
			if (p1.IsMonsterRefiner)
			{
				IsMonsterRefiner = p1.IsMonsterRefiner;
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
				GroupId = p1.ReadInt32();
				break;
			case 24u:
				CardId = p1.ReadInt32();
				break;
			case 32u:
				AddCard = p1.ReadBool();
				break;
			case 40u:
				IsMonsterRefiner = p1.ReadBool();
				break;
			}
		}
	}
}
