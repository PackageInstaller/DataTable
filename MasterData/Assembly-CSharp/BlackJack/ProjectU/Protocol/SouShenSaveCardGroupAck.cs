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
	public SouShenSaveCardGroupAck(SouShenSaveCardGroupAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GroupId_ = _1.GroupId_;
		CardId_ = _1.CardId_;
		AddCard_ = _1.AddCard_;
		IsMonsterRefiner_ = _1.IsMonsterRefiner_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSaveCardGroupAck Clone()
	{
		return new SouShenSaveCardGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenSaveCardGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSaveCardGroupAck _1)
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
		if (AddCard != _1.AddCard)
		{
			return false;
		}
		if (IsMonsterRefiner != _1.IsMonsterRefiner)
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
		if (AddCard)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(AddCard);
		}
		if (IsMonsterRefiner)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsMonsterRefiner);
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
	public void MergeFrom(SouShenSaveCardGroupAck _1)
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
			if (_1.AddCard)
			{
				AddCard = _1.AddCard;
			}
			if (_1.IsMonsterRefiner)
			{
				IsMonsterRefiner = _1.IsMonsterRefiner;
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
				GroupId = _1.ReadInt32();
				break;
			case 24u:
				CardId = _1.ReadInt32();
				break;
			case 32u:
				AddCard = _1.ReadBool();
				break;
			case 40u:
				IsMonsterRefiner = _1.ReadBool();
				break;
			}
		}
	}
}
