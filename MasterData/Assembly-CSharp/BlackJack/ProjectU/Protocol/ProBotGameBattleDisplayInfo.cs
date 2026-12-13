using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameBattleDisplayInfo : IMessage<ProBotGameBattleDisplayInfo>, IMessage, IEquatable<ProBotGameBattleDisplayInfo>, IDeepCloneable<ProBotGameBattleDisplayInfo>
{
	private static readonly MessageParser<ProBotGameBattleDisplayInfo> _parser = new MessageParser<ProBotGameBattleDisplayInfo>(() => new ProBotGameBattleDisplayInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharInfosFieldNumber = 1;

	private static readonly FieldCodec<ProBotGameBattleDisplayCharInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(10u, ProBotGameBattleDisplayCharInfo.Parser);

	private readonly RepeatedField<ProBotGameBattleDisplayCharInfo> CharInfos_ = new RepeatedField<ProBotGameBattleDisplayCharInfo>();

	public const int TotalDamageFieldNumber = 2;

	private int TotalDamage_;

	public const int TotalBeDamagedFieldNumber = 3;

	private int TotalBeDamaged_;

	public const int TotalHealFieldNumber = 4;

	private int TotalHeal_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameBattleDisplayInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBotGameBattleDisplayCharInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public int TotalDamage
	{
		get
		{
			return TotalDamage_;
		}
		set
		{
			TotalDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalBeDamaged
	{
		get
		{
			return TotalBeDamaged_;
		}
		set
		{
			TotalBeDamaged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalHeal
	{
		get
		{
			return TotalHeal_;
		}
		set
		{
			TotalHeal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo(ProBotGameBattleDisplayInfo _1)
		: this()
	{
		CharInfos_ = _1.CharInfos_.Clone();
		TotalDamage_ = _1.TotalDamage_;
		TotalBeDamaged_ = _1.TotalBeDamaged_;
		TotalHeal_ = _1.TotalHeal_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo Clone()
	{
		return new ProBotGameBattleDisplayInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameBattleDisplayInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameBattleDisplayInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharInfos_.Equals(_1.CharInfos_))
		{
			return false;
		}
		if (TotalDamage != _1.TotalDamage)
		{
			return false;
		}
		if (TotalBeDamaged != _1.TotalBeDamaged)
		{
			return false;
		}
		if (TotalHeal != _1.TotalHeal)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharInfos_.GetHashCode();
		if (TotalDamage != 0)
		{
			num ^= TotalDamage.GetHashCode();
		}
		if (TotalBeDamaged != 0)
		{
			num ^= TotalBeDamaged.GetHashCode();
		}
		if (TotalHeal != 0)
		{
			num ^= TotalHeal.GetHashCode();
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
		CharInfos_.WriteTo(_1, _repeated_CharInfos_codec);
		if (TotalDamage != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TotalDamage);
		}
		if (TotalBeDamaged != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TotalBeDamaged);
		}
		if (TotalHeal != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalHeal);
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
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (TotalDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDamage);
		}
		if (TotalBeDamaged != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBeDamaged);
		}
		if (TotalHeal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalHeal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameBattleDisplayInfo _1)
	{
		if (_1 != null)
		{
			CharInfos_.Add(_1.CharInfos_);
			if (_1.TotalDamage != 0)
			{
				TotalDamage = _1.TotalDamage;
			}
			if (_1.TotalBeDamaged != 0)
			{
				TotalBeDamaged = _1.TotalBeDamaged;
			}
			if (_1.TotalHeal != 0)
			{
				TotalHeal = _1.TotalHeal;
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
			case 10u:
				CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
				break;
			case 16u:
				TotalDamage = _1.ReadInt32();
				break;
			case 24u:
				TotalBeDamaged = _1.ReadInt32();
				break;
			case 32u:
				TotalHeal = _1.ReadInt32();
				break;
			}
		}
	}
}
