using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardTurnRecord : IMessage<ProSouShenCardTurnRecord>, IMessage, IEquatable<ProSouShenCardTurnRecord>, IDeepCloneable<ProSouShenCardTurnRecord>
{
	private static readonly MessageParser<ProSouShenCardTurnRecord> _parser = new MessageParser<ProSouShenCardTurnRecord>(() => new ProSouShenCardTurnRecord());

	private UnknownFieldSet _unknownFields;

	public const int TurnFieldNumber = 1;

	private int Turn_;

	public const int GetCardsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_GetCards_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> GetCards_ = new RepeatedField<int>();

	public const int PlayCardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PlayCards_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PlayCards_ = new RepeatedField<int>();

	public const int RemainManaFieldNumber = 4;

	private int RemainMana_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardTurnRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(355);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Turn
	{
		get
		{
			return Turn_;
		}
		set
		{
			Turn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GetCards => GetCards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PlayCards => PlayCards_;

	[DebuggerNonUserCode]
	public int RemainMana
	{
		get
		{
			return RemainMana_;
		}
		set
		{
			RemainMana_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardTurnRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardTurnRecord(ProSouShenCardTurnRecord p1)
		: this()
	{
		Turn_ = p1.Turn_;
		GetCards_ = p1.GetCards_.Clone();
		PlayCards_ = p1.PlayCards_.Clone();
		RemainMana_ = p1.RemainMana_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardTurnRecord Clone()
	{
		return new ProSouShenCardTurnRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenCardTurnRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardTurnRecord p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Turn != p1.Turn)
		{
			return false;
		}
		if (!GetCards_.Equals(p1.GetCards_))
		{
			return false;
		}
		if (!PlayCards_.Equals(p1.PlayCards_))
		{
			return false;
		}
		if (RemainMana != p1.RemainMana)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Turn != 0)
		{
			num ^= Turn.GetHashCode();
		}
		num ^= GetCards_.GetHashCode();
		num ^= PlayCards_.GetHashCode();
		if (RemainMana != 0)
		{
			num ^= RemainMana.GetHashCode();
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
		if (Turn != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Turn);
		}
		GetCards_.WriteTo(p1, _repeated_GetCards_codec);
		PlayCards_.WriteTo(p1, _repeated_PlayCards_codec);
		if (RemainMana != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RemainMana);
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
		if (Turn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Turn);
		}
		num += GetCards_.CalculateSize(_repeated_GetCards_codec);
		num += PlayCards_.CalculateSize(_repeated_PlayCards_codec);
		if (RemainMana != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainMana);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardTurnRecord p1)
	{
		if (p1 != null)
		{
			if (p1.Turn != 0)
			{
				Turn = p1.Turn;
			}
			GetCards_.Add(p1.GetCards_);
			PlayCards_.Add(p1.PlayCards_);
			if (p1.RemainMana != 0)
			{
				RemainMana = p1.RemainMana;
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
				Turn = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				GetCards_.AddEntriesFrom(p1, _repeated_GetCards_codec);
				break;
			case 24u:
			case 26u:
				PlayCards_.AddEntriesFrom(p1, _repeated_PlayCards_codec);
				break;
			case 32u:
				RemainMana = p1.ReadInt32();
				break;
			}
		}
	}
}
