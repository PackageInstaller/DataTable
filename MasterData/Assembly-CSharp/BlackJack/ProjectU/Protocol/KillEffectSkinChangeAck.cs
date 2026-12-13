using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class KillEffectSkinChangeAck : IMessage<KillEffectSkinChangeAck>, IMessage, IEquatable<KillEffectSkinChangeAck>, IDeepCloneable<KillEffectSkinChangeAck>
{
	private static readonly MessageParser<KillEffectSkinChangeAck> _parser = new MessageParser<KillEffectSkinChangeAck>(() => new KillEffectSkinChangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int KillEffectIdFieldNumber = 3;

	private int KillEffectId_;

	public const int IsEquipFieldNumber = 4;

	private bool IsEquip_;

	public const int DisplacedCharIdFieldNumber = 5;

	private int DisplacedCharId_;

	[DebuggerNonUserCode]
	public static MessageParser<KillEffectSkinChangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(43);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillEffectId
	{
		get
		{
			return KillEffectId_;
		}
		set
		{
			KillEffectId_ = value;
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
	public int DisplacedCharId
	{
		get
		{
			return DisplacedCharId_;
		}
		set
		{
			DisplacedCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public KillEffectSkinChangeAck()
	{
	}

	[DebuggerNonUserCode]
	public KillEffectSkinChangeAck(KillEffectSkinChangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		KillEffectId_ = _1.KillEffectId_;
		IsEquip_ = _1.IsEquip_;
		DisplacedCharId_ = _1.DisplacedCharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public KillEffectSkinChangeAck Clone()
	{
		return new KillEffectSkinChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as KillEffectSkinChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(KillEffectSkinChangeAck _1)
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
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (KillEffectId != _1.KillEffectId)
		{
			return false;
		}
		if (IsEquip != _1.IsEquip)
		{
			return false;
		}
		if (DisplacedCharId != _1.DisplacedCharId)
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (KillEffectId != 0)
		{
			num ^= KillEffectId.GetHashCode();
		}
		if (IsEquip)
		{
			num ^= IsEquip.GetHashCode();
		}
		if (DisplacedCharId != 0)
		{
			num ^= DisplacedCharId.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharacterId);
		}
		if (KillEffectId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(KillEffectId);
		}
		if (IsEquip)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsEquip);
		}
		if (DisplacedCharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DisplacedCharId);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (KillEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEffectId);
		}
		if (IsEquip)
		{
			num += 2;
		}
		if (DisplacedCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisplacedCharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KillEffectSkinChangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.KillEffectId != 0)
			{
				KillEffectId = _1.KillEffectId;
			}
			if (_1.IsEquip)
			{
				IsEquip = _1.IsEquip;
			}
			if (_1.DisplacedCharId != 0)
			{
				DisplacedCharId = _1.DisplacedCharId;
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
				CharacterId = _1.ReadInt32();
				break;
			case 24u:
				KillEffectId = _1.ReadInt32();
				break;
			case 32u:
				IsEquip = _1.ReadBool();
				break;
			case 40u:
				DisplacedCharId = _1.ReadInt32();
				break;
			}
		}
	}
}
