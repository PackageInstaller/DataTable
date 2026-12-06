using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGLKIEKFGIE : FNJFJGIKAEC, IMessage<MGLKIEKFGIE>, IMessage, IEquatable<MGLKIEKFGIE>, IDeepCloneable<MGLKIEKFGIE>
{
	private static readonly MessageParser<MGLKIEKFGIE> MMNJJHHIGGP = new MessageParser<MGLKIEKFGIE>(() => new MGLKIEKFGIE());

	public const int GMNHGABNBEF = 1;

	private uint EAEMBLJMOIH;

	public const int HIMPMFHIGOA = 2;

	private static readonly FieldCodec<uint> MMCGEBDHAFF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> EEPJEONBCLO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MGLKIEKFGIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyBattleSkillReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BCLPJLOHLBP
	{
		get
		{
			return EAEMBLJMOIH;
		}
		set
		{
			EAEMBLJMOIH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MEHKCJEJPLI => EEPJEONBCLO;

	[DebuggerNonUserCode]
	public MGLKIEKFGIE(MGLKIEKFGIE FAGMGGJEEDO)
		: this()
	{
		EAEMBLJMOIH = FAGMGGJEEDO.EAEMBLJMOIH;
		EEPJEONBCLO = FAGMGGJEEDO.EEPJEONBCLO.Clone();
	}

	[DebuggerNonUserCode]
	public MGLKIEKFGIE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BCLPJLOHLBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCLPJLOHLBP);
		}
		return num + EEPJEONBCLO.CalculateSize(MMCGEBDHAFF);
	}

	[DebuggerNonUserCode]
	public MGLKIEKFGIE Clone()
	{
		return new MGLKIEKFGIE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCLPJLOHLBP != 0)
		{
			num ^= BCLPJLOHLBP.GetHashCode();
		}
		return num ^ EEPJEONBCLO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(MGLKIEKFGIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCLPJLOHLBP != FAGMGGJEEDO.BCLPJLOHLBP)
		{
			return false;
		}
		if (!EEPJEONBCLO.Equals(FAGMGGJEEDO.EEPJEONBCLO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGLKIEKFGIE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BCLPJLOHLBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				EEPJEONBCLO.AddEntriesFrom(NJLELAOLJLP, MMCGEBDHAFF);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BCLPJLOHLBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGLKIEKFGIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCLPJLOHLBP != 0)
			{
				BCLPJLOHLBP = FAGMGGJEEDO.BCLPJLOHLBP;
			}
			EEPJEONBCLO.Add(FAGMGGJEEDO.EEPJEONBCLO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BCLPJLOHLBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BCLPJLOHLBP);
		}
		EEPJEONBCLO.WriteTo(PIDKCNDGKEF, MMCGEBDHAFF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
