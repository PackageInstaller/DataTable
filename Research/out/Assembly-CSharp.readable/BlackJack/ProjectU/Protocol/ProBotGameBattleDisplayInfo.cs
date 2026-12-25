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
	public ProBotGameBattleDisplayInfo(ProBotGameBattleDisplayInfo p1)
		: this()
	{
		CharInfos_ = p1.CharInfos_.Clone();
		TotalDamage_ = p1.TotalDamage_;
		TotalBeDamaged_ = p1.TotalBeDamaged_;
		TotalHeal_ = p1.TotalHeal_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayInfo Clone()
	{
		return new ProBotGameBattleDisplayInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameBattleDisplayInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameBattleDisplayInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (TotalDamage != p1.TotalDamage)
		{
			return false;
		}
		if (TotalBeDamaged != p1.TotalBeDamaged)
		{
			return false;
		}
		if (TotalHeal != p1.TotalHeal)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		if (TotalDamage != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TotalDamage);
		}
		if (TotalBeDamaged != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TotalBeDamaged);
		}
		if (TotalHeal != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TotalHeal);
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
	public void MergeFrom(ProBotGameBattleDisplayInfo p1)
	{
		if (p1 != null)
		{
			CharInfos_.Add(p1.CharInfos_);
			if (p1.TotalDamage != 0)
			{
				TotalDamage = p1.TotalDamage;
			}
			if (p1.TotalBeDamaged != 0)
			{
				TotalBeDamaged = p1.TotalBeDamaged;
			}
			if (p1.TotalHeal != 0)
			{
				TotalHeal = p1.TotalHeal;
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
			case 10u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 16u:
				TotalDamage = p1.ReadInt32();
				break;
			case 24u:
				TotalBeDamaged = p1.ReadInt32();
				break;
			case 32u:
				TotalHeal = p1.ReadInt32();
				break;
			}
		}
	}
}
