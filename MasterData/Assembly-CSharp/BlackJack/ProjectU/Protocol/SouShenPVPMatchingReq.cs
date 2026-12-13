using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenPVPMatchingReq : IMessage<SouShenPVPMatchingReq>, IMessage, IEquatable<SouShenPVPMatchingReq>, IDeepCloneable<SouShenPVPMatchingReq>
{
	private static readonly MessageParser<SouShenPVPMatchingReq> _parser = new MessageParser<SouShenPVPMatchingReq>(() => new SouShenPVPMatchingReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int CardGroupIdFieldNumber = 2;

	private int CardGroupId_;

	public const int PreCardGroupIdFieldNumber = 3;

	private int PreCardGroupId_;

	public const int AlterEffectIdFieldNumber = 4;

	private int AlterEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenPVPMatchingReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(58);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardGroupId
	{
		get
		{
			return CardGroupId_;
		}
		set
		{
			CardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreCardGroupId
	{
		get
		{
			return PreCardGroupId_;
		}
		set
		{
			PreCardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AlterEffectId
	{
		get
		{
			return AlterEffectId_;
		}
		set
		{
			AlterEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingReq(SouShenPVPMatchingReq _1)
		: this()
	{
		BattleType_ = _1.BattleType_;
		CardGroupId_ = _1.CardGroupId_;
		PreCardGroupId_ = _1.PreCardGroupId_;
		AlterEffectId_ = _1.AlterEffectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenPVPMatchingReq Clone()
	{
		return new SouShenPVPMatchingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenPVPMatchingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenPVPMatchingReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (CardGroupId != _1.CardGroupId)
		{
			return false;
		}
		if (PreCardGroupId != _1.PreCardGroupId)
		{
			return false;
		}
		if (AlterEffectId != _1.AlterEffectId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (CardGroupId != 0)
		{
			num ^= CardGroupId.GetHashCode();
		}
		if (PreCardGroupId != 0)
		{
			num ^= PreCardGroupId.GetHashCode();
		}
		if (AlterEffectId != 0)
		{
			num ^= AlterEffectId.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BattleType);
		}
		if (CardGroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardGroupId);
		}
		if (PreCardGroupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreCardGroupId);
		}
		if (AlterEffectId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AlterEffectId);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (CardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupId);
		}
		if (PreCardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreCardGroupId);
		}
		if (AlterEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlterEffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenPVPMatchingReq _1)
	{
		if (_1 != null)
		{
			if (_1.BattleType != 0)
			{
				BattleType = _1.BattleType;
			}
			if (_1.CardGroupId != 0)
			{
				CardGroupId = _1.CardGroupId;
			}
			if (_1.PreCardGroupId != 0)
			{
				PreCardGroupId = _1.PreCardGroupId;
			}
			if (_1.AlterEffectId != 0)
			{
				AlterEffectId = _1.AlterEffectId;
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
				BattleType = _1.ReadInt32();
				break;
			case 16u:
				CardGroupId = _1.ReadInt32();
				break;
			case 24u:
				PreCardGroupId = _1.ReadInt32();
				break;
			case 32u:
				AlterEffectId = _1.ReadInt32();
				break;
			}
		}
	}
}
