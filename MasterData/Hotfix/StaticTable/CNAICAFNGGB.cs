using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNAICAFNGGB : FNJFJGIKAEC, IMessage<CNAICAFNGGB>, IMessage, IEquatable<CNAICAFNGGB>, IDeepCloneable<CNAICAFNGGB>
{
	private static readonly MessageParser<CNAICAFNGGB> MMNJJHHIGGP = new MessageParser<CNAICAFNGGB>(() => new CNAICAFNGGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AEJPIFJDELC = 2;

	private LOGGGLGALLJ EFILLFFIGBM;

	public const int LKMFBFFEDAK = 3;

	private static readonly FieldCodec<uint> BLFAHEALEDJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JIBLHLBHOCC = new RepeatedField<uint>();

	public const int MDEBBNPGAJJ = 4;

	private uint KLOAJHMENFF;

	[DebuggerNonUserCode]
	public static MessageParser<CNAICAFNGGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CyclePlanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public LOGGGLGALLJ LMKGCGOMFOG
	{
		get
		{
			return EFILLFFIGBM;
		}
		set
		{
			EFILLFFIGBM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GICFPAGICGE => JIBLHLBHOCC;

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public LOGGGLGALLJ AFCHFMMGABJ => LMKGCGOMFOG;

	public RepeatedField<uint> AKLDKDNDKIP => GICFPAGICGE;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EFILLFFIGBM = (LOGGGLGALLJ)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
			case 26u:
				JIBLHLBHOCC.AddEntriesFrom(NJLELAOLJLP, BLFAHEALEDJ);
				break;
			case 32u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CNAICAFNGGB(CNAICAFNGGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EFILLFFIGBM = FAGMGGJEEDO.EFILLFFIGBM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC.Clone();
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNAICAFNGGB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LMKGCGOMFOG != LOGGGLGALLJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LMKGCGOMFOG);
		}
		num += JIBLHLBHOCC.CalculateSize(BLFAHEALEDJ);
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNAICAFNGGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LMKGCGOMFOG != LOGGGLGALLJ.None)
			{
				LMKGCGOMFOG = FAGMGGJEEDO.LMKGCGOMFOG;
			}
			JIBLHLBHOCC.Add(FAGMGGJEEDO.JIBLHLBHOCC);
			if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
			{
				MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(CNAICAFNGGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (LMKGCGOMFOG != FAGMGGJEEDO.LMKGCGOMFOG)
		{
			return false;
		}
		if (!JIBLHLBHOCC.Equals(FAGMGGJEEDO.JIBLHLBHOCC))
		{
			return false;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CNAICAFNGGB Clone()
	{
		return new CNAICAFNGGB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LMKGCGOMFOG != LOGGGLGALLJ.None)
		{
			num ^= LMKGCGOMFOG.GetHashCode();
		}
		num ^= JIBLHLBHOCC.GetHashCode();
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CNAICAFNGGB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LMKGCGOMFOG != LOGGGLGALLJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)LMKGCGOMFOG);
		}
		JIBLHLBHOCC.WriteTo(PIDKCNDGKEF, BLFAHEALEDJ);
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
	}
}
