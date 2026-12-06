using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNNAFKHAFPD : FNJFJGIKAEC, IMessage<BNNAFKHAFPD>, IMessage, IEquatable<BNNAFKHAFPD>, IDeepCloneable<BNNAFKHAFPD>
{
	private static readonly MessageParser<BNNAFKHAFPD> MMNJJHHIGGP = new MessageParser<BNNAFKHAFPD>(() => new BNNAFKHAFPD());

	public const int LFBILMPALBN = 1;

	private uint ICFHDNMLEML;

	public const int HIMPMFHIGOA = 2;

	private static readonly FieldCodec<uint> MMCGEBDHAFF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> EEPJEONBCLO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BNNAFKHAFPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ECBPLDLFECG
	{
		get
		{
			return ICFHDNMLEML;
		}
		set
		{
			ICFHDNMLEML = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MEHKCJEJPLI => EEPJEONBCLO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ECBPLDLFECG != 0)
		{
			num ^= ECBPLDLFECG.GetHashCode();
		}
		return num ^ EEPJEONBCLO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ECBPLDLFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECBPLDLFECG);
		}
		return num + EEPJEONBCLO.CalculateSize(MMCGEBDHAFF);
	}

	public override long GetID()
	{
		return ECBPLDLFECG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNNAFKHAFPD);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNNAFKHAFPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ECBPLDLFECG != FAGMGGJEEDO.ECBPLDLFECG)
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
	public BNNAFKHAFPD()
	{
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
				ECBPLDLFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				EEPJEONBCLO.AddEntriesFrom(NJLELAOLJLP, MMCGEBDHAFF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ECBPLDLFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ECBPLDLFECG);
		}
		EEPJEONBCLO.WriteTo(PIDKCNDGKEF, MMCGEBDHAFF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BNNAFKHAFPD(BNNAFKHAFPD FAGMGGJEEDO)
		: this()
	{
		ICFHDNMLEML = FAGMGGJEEDO.ICFHDNMLEML;
		EEPJEONBCLO = FAGMGGJEEDO.EEPJEONBCLO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNNAFKHAFPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ECBPLDLFECG != 0)
			{
				ECBPLDLFECG = FAGMGGJEEDO.ECBPLDLFECG;
			}
			EEPJEONBCLO.Add(FAGMGGJEEDO.EEPJEONBCLO);
		}
	}

	[DebuggerNonUserCode]
	public BNNAFKHAFPD Clone()
	{
		return new BNNAFKHAFPD(this);
	}
}
