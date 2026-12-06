using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LECNNBLJJMF : FNJFJGIKAEC, IMessage<LECNNBLJJMF>, IMessage, IEquatable<LECNNBLJJMF>, IDeepCloneable<LECNNBLJJMF>
{
	private static readonly MessageParser<LECNNBLJJMF> MMNJJHHIGGP = new MessageParser<LECNNBLJJMF>(() => new LECNNBLJJMF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int KCGNHHNOHCP = 3;

	private uint DBFPFCEBMKK;

	public const int FBHJFMPKFJI = 4;

	private uint LECGHCBBJJC;

	public const int HAHJCKNALJB = 5;

	private JPKBLHJDOAI MLDGNPGHBOP;

	public const int JANOALKLIKI = 6;

	private static readonly MapField<uint, uint>.Codec HLMDOMPIALB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> BHEAGKNFPCG = new MapField<uint, uint>();

	public const int LKMFBFFEDAK = 7;

	private uint JIBLHLBHOCC;

	[DebuggerNonUserCode]
	public static MessageParser<LECNNBLJJMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EECBBJOOFAC
	{
		get
		{
			return DBFPFCEBMKK;
		}
		set
		{
			DBFPFCEBMKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ABLCKAODLNM
	{
		get
		{
			return MLDGNPGHBOP;
		}
		set
		{
			MLDGNPGHBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CEIIOPIIHJD => BHEAGKNFPCG;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint KLBPMFNKIEI => EECBBJOOFAC;

	public uint ONGNCEJOLOF => JJEIJPAPPME;

	public JPKBLHJDOAI OBDIMOACNBE => ABLCKAODLNM;

	public MapField<uint, uint> JAHLPONLOOI => CEIIOPIIHJD;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LECNNBLJJMF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (EECBBJOOFAC != 0)
		{
			num ^= EECBBJOOFAC.GetHashCode();
		}
		if (JJEIJPAPPME != 0)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (MLDGNPGHBOP != null)
		{
			num ^= ABLCKAODLNM.GetHashCode();
		}
		num ^= CEIIOPIIHJD.GetHashCode();
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EECBBJOOFAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JJEIJPAPPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (MLDGNPGHBOP == null)
				{
					MLDGNPGHBOP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MLDGNPGHBOP);
				break;
			case 50u:
				BHEAGKNFPCG.AddEntriesFrom(NJLELAOLJLP, HLMDOMPIALB);
				break;
			case 56u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LECNNBLJJMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.EECBBJOOFAC != 0)
		{
			EECBBJOOFAC = FAGMGGJEEDO.EECBBJOOFAC;
		}
		if (FAGMGGJEEDO.JJEIJPAPPME != 0)
		{
			JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
		}
		if (FAGMGGJEEDO.MLDGNPGHBOP != null)
		{
			if (MLDGNPGHBOP == null)
			{
				MLDGNPGHBOP = new JPKBLHJDOAI();
			}
			ABLCKAODLNM.MergeFrom(FAGMGGJEEDO.ABLCKAODLNM);
		}
		BHEAGKNFPCG.Add(FAGMGGJEEDO.BHEAGKNFPCG);
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LECNNBLJJMF Clone()
	{
		return new LECNNBLJJMF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (EECBBJOOFAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EECBBJOOFAC);
		}
		if (JJEIJPAPPME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJEIJPAPPME);
		}
		if (MLDGNPGHBOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABLCKAODLNM);
		}
		num += BHEAGKNFPCG.CalculateSize(HLMDOMPIALB);
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LECNNBLJJMF()
	{
	}

	[DebuggerNonUserCode]
	public LECNNBLJJMF(LECNNBLJJMF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		DBFPFCEBMKK = FAGMGGJEEDO.DBFPFCEBMKK;
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		ABLCKAODLNM = ((FAGMGGJEEDO.MLDGNPGHBOP != null) ? FAGMGGJEEDO.ABLCKAODLNM.Clone() : null);
		BHEAGKNFPCG = FAGMGGJEEDO.BHEAGKNFPCG.Clone();
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (EECBBJOOFAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EECBBJOOFAC);
		}
		if (JJEIJPAPPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JJEIJPAPPME);
		}
		if (MLDGNPGHBOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ABLCKAODLNM);
		}
		BHEAGKNFPCG.WriteTo(PIDKCNDGKEF, HLMDOMPIALB);
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LECNNBLJJMF FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (EECBBJOOFAC != FAGMGGJEEDO.EECBBJOOFAC)
		{
			return false;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (!object.Equals(ABLCKAODLNM, FAGMGGJEEDO.ABLCKAODLNM))
		{
			return false;
		}
		if (!CEIIOPIIHJD.Equals(FAGMGGJEEDO.CEIIOPIIHJD))
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		return true;
	}
}
