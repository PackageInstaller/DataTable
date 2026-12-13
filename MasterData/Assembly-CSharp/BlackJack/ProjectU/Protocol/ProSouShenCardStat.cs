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
	public ProSouShenCardStat(ProSouShenCardStat _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		CardInstanceId_ = _1.CardInstanceId_;
		PlayedTurn_ = _1.PlayedTurn_;
		CardId_ = _1.CardId_;
		CardType_ = _1.CardType_;
		CharId_ = _1.CharId_;
		KilledTurn_ = _1.KilledTurn_;
		ManaCost_ = _1.ManaCost_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardStat Clone()
	{
		return new ProSouShenCardStat(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenCardStat);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardStat _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (CardInstanceId != _1.CardInstanceId)
		{
			return false;
		}
		if (PlayedTurn != _1.PlayedTurn)
		{
			return false;
		}
		if (CardId != _1.CardId)
		{
			return false;
		}
		if (CardType != _1.CardType)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (KilledTurn != _1.KilledTurn)
		{
			return false;
		}
		if (ManaCost != _1.ManaCost)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (CardInstanceId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardInstanceId);
		}
		if (PlayedTurn != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayedTurn);
		}
		if (CardId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CardId);
		}
		if (CardType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CardType);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CharId);
		}
		if (KilledTurn != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(KilledTurn);
		}
		if (ManaCost != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ManaCost);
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
	public void MergeFrom(ProSouShenCardStat _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.CardInstanceId != 0)
			{
				CardInstanceId = _1.CardInstanceId;
			}
			if (_1.PlayedTurn != 0)
			{
				PlayedTurn = _1.PlayedTurn;
			}
			if (_1.CardId != 0)
			{
				CardId = _1.CardId;
			}
			if (_1.CardType != 0)
			{
				CardType = _1.CardType;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.KilledTurn != 0)
			{
				KilledTurn = _1.KilledTurn;
			}
			if (_1.ManaCost != 0)
			{
				ManaCost = _1.ManaCost;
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
				CardInstanceId = _1.ReadInt32();
				break;
			case 24u:
				PlayedTurn = _1.ReadInt32();
				break;
			case 32u:
				CardId = _1.ReadInt32();
				break;
			case 40u:
				CardType = _1.ReadInt32();
				break;
			case 48u:
				CharId = _1.ReadInt32();
				break;
			case 56u:
				KilledTurn = _1.ReadInt32();
				break;
			case 64u:
				ManaCost = _1.ReadInt32();
				break;
			}
		}
	}
}
