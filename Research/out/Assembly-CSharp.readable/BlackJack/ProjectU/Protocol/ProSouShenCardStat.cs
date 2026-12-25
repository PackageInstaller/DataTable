using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardStat : IMessage<ProSouShenCardStat>, IMessage, IEquatable<ProSouShenCardStat>, IDeepCloneable<ProSouShenCardStat>
{
	private static readonly MessageParser<ProSouShenCardStat> _parser = new MessageParser<ProSouShenCardStat>(() => new ProSouShenCardStat());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int CardInstanceIdFieldNumber = 2;

	private int CardInstanceId_;

	public const int PlayedTurnFieldNumber = 3;

	private int PlayedTurn_;

	public const int CardIdFieldNumber = 4;

	private int CardId_;

	public const int CardTypeFieldNumber = 5;

	private int CardType_;

	public const int CharIdFieldNumber = 6;

	private int CharId_;

	public const int KilledTurnFieldNumber = 7;

	private int KilledTurn_;

	public const int ManaCostFieldNumber = 8;

	private int ManaCost_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardStat> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(194);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardInstanceId
	{
		get
		{
			return CardInstanceId_;
		}
		set
		{
			CardInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayedTurn
	{
		get
		{
			return PlayedTurn_;
		}
		set
		{
			PlayedTurn_ = value;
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
	public int CardType
	{
		get
		{
			return CardType_;
		}
		set
		{
			CardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KilledTurn
	{
		get
		{
			return KilledTurn_;
		}
		set
		{
			KilledTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ManaCost
	{
		get
		{
			return ManaCost_;
		}
		set
		{
			ManaCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardStat()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardStat(ProSouShenCardStat p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		CardInstanceId_ = p1.CardInstanceId_;
		PlayedTurn_ = p1.PlayedTurn_;
		CardId_ = p1.CardId_;
		CardType_ = p1.CardType_;
		CharId_ = p1.CharId_;
		KilledTurn_ = p1.KilledTurn_;
		ManaCost_ = p1.ManaCost_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardStat Clone()
	{
		return new ProSouShenCardStat(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenCardStat);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardStat p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (CardInstanceId != p1.CardInstanceId)
		{
			return false;
		}
		if (PlayedTurn != p1.PlayedTurn)
		{
			return false;
		}
		if (CardId != p1.CardId)
		{
			return false;
		}
		if (CardType != p1.CardType)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (KilledTurn != p1.KilledTurn)
		{
			return false;
		}
		if (ManaCost != p1.ManaCost)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (CardInstanceId != 0)
		{
			num ^= CardInstanceId.GetHashCode();
		}
		if (PlayedTurn != 0)
		{
			num ^= PlayedTurn.GetHashCode();
		}
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (CardType != 0)
		{
			num ^= CardType.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (KilledTurn != 0)
		{
			num ^= KilledTurn.GetHashCode();
		}
		if (ManaCost != 0)
		{
			num ^= ManaCost.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (CardInstanceId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardInstanceId);
		}
		if (PlayedTurn != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlayedTurn);
		}
		if (CardId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CardId);
		}
		if (CardType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CardType);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CharId);
		}
		if (KilledTurn != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(KilledTurn);
		}
		if (ManaCost != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ManaCost);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (CardInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardInstanceId);
		}
		if (PlayedTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayedTurn);
		}
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (CardType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardType);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (KilledTurn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KilledTurn);
		}
		if (ManaCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManaCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardStat p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.CardInstanceId != 0)
			{
				CardInstanceId = p1.CardInstanceId;
			}
			if (p1.PlayedTurn != 0)
			{
				PlayedTurn = p1.PlayedTurn;
			}
			if (p1.CardId != 0)
			{
				CardId = p1.CardId;
			}
			if (p1.CardType != 0)
			{
				CardType = p1.CardType;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.KilledTurn != 0)
			{
				KilledTurn = p1.KilledTurn;
			}
			if (p1.ManaCost != 0)
			{
				ManaCost = p1.ManaCost;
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				CardInstanceId = p1.ReadInt32();
				break;
			case 24u:
				PlayedTurn = p1.ReadInt32();
				break;
			case 32u:
				CardId = p1.ReadInt32();
				break;
			case 40u:
				CardType = p1.ReadInt32();
				break;
			case 48u:
				CharId = p1.ReadInt32();
				break;
			case 56u:
				KilledTurn = p1.ReadInt32();
				break;
			case 64u:
				ManaCost = p1.ReadInt32();
				break;
			}
		}
	}
}
