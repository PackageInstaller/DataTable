using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AAANIBKCFLG : FNJFJGIKAEC, IMessage<AAANIBKCFLG>, IMessage, IEquatable<AAANIBKCFLG>, IDeepCloneable<AAANIBKCFLG>
{
	private static readonly MessageParser<AAANIBKCFLG> MMNJJHHIGGP = new MessageParser<AAANIBKCFLG>(() => new AAANIBKCFLG());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int IGAGNKGOAJO = 3;

	private static readonly FieldCodec<uint> MKNFFOFAJKE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> NDKAIFKAAFO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AAANIBKCFLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageAdditionalMapReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NIGKAKJPCEH => NDKAIFKAAFO;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public RepeatedField<uint> NBFHKGFCKLL => NIGKAKJPCEH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAANIBKCFLG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AAANIBKCFLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			NDKAIFKAAFO.Add(FAGMGGJEEDO.NDKAIFKAAFO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		NDKAIFKAAFO.WriteTo(PIDKCNDGKEF, MKNFFOFAJKE);
	}

	[DebuggerNonUserCode]
	public AAANIBKCFLG Clone()
	{
		return new AAANIBKCFLG(this);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				NDKAIFKAAFO.AddEntriesFrom(NJLELAOLJLP, MKNFFOFAJKE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		return num + NDKAIFKAAFO.CalculateSize(MKNFFOFAJKE);
	}

	[DebuggerNonUserCode]
	public bool Equals(AAANIBKCFLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!NDKAIFKAAFO.Equals(FAGMGGJEEDO.NDKAIFKAAFO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		return num ^ NDKAIFKAAFO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AAANIBKCFLG()
	{
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public AAANIBKCFLG(AAANIBKCFLG FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		NDKAIFKAAFO = FAGMGGJEEDO.NDKAIFKAAFO.Clone();
	}
}
