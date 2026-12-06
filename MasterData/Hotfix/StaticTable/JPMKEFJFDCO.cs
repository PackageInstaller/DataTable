using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPMKEFJFDCO : FNJFJGIKAEC, IMessage<JPMKEFJFDCO>, IMessage, IEquatable<JPMKEFJFDCO>, IDeepCloneable<JPMKEFJFDCO>
{
	private static readonly MessageParser<JPMKEFJFDCO> MMNJJHHIGGP = new MessageParser<JPMKEFJFDCO>(() => new JPMKEFJFDCO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CKKJNFPOIEF = 2;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int MGFMIONGBGM = 3;

	private static readonly FieldCodec<uint> EKPHDIJDAIA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BLCHANJCOMD = new RepeatedField<uint>();

	public const int HKKKCBGPEBO = 4;

	private uint FEJJBALAEIF;

	public const int FJPIFIIGGKI = 5;

	private uint EFKCJDBHBFO;

	public const int FNKDDKGPJEL = 6;

	private uint AKBIGCNELEF;

	public const int LKGPCBMECIK = 7;

	private static readonly FieldCodec<uint> MBNEMDBELHC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> BCFMFJBJENC = new RepeatedField<uint>();

	public const int JCOIJCNEKML = 8;

	private bool AKBFNIFMNEL;

	public const int CFBEMHHDGJO = 9;

	private bool PFNKKFAEBLL;

	[DebuggerNonUserCode]
	public static MessageParser<JPMKEFJFDCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkTutorialGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> AMAINBNGKAK => DEMNKNDBLGH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GNCKHEGEBOF => BLCHANJCOMD;

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NBIFPAEECFE
	{
		get
		{
			return EFKCJDBHBFO;
		}
		set
		{
			EFKCJDBHBFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MEMPOFNAOKJ
	{
		get
		{
			return AKBIGCNELEF;
		}
		set
		{
			AKBIGCNELEF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KBOHHHCGPCA => BCFMFJBJENC;

	[DebuggerNonUserCode]
	public bool BJOCDONIKOC
	{
		get
		{
			return AKBFNIFMNEL;
		}
		set
		{
			AKBFNIFMNEL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OMLHGIEEFKI
	{
		get
		{
			return PFNKKFAEBLL;
		}
		set
		{
			PFNKKFAEBLL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public RepeatedField<uint> AGEFEIHNPDF => GNCKHEGEBOF;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint KABNCFELFCB => NBIFPAEECFE;

	public uint BENJNNMJKNG => MEMPOFNAOKJ;

	public RepeatedField<uint> FALLDMFEAMH => KBOHHHCGPCA;

	public bool DAIDMHIGMLB => BJOCDONIKOC;

	public bool IBPCHLMHDEG => OMLHGIEEFKI;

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
			case 18u:
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 24u:
			case 26u:
				BLCHANJCOMD.AddEntriesFrom(NJLELAOLJLP, EKPHDIJDAIA);
				break;
			case 32u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NBIFPAEECFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MEMPOFNAOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				BCFMFJBJENC.AddEntriesFrom(NJLELAOLJLP, MBNEMDBELHC);
				break;
			case 64u:
				BJOCDONIKOC = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				OMLHGIEEFKI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPMKEFJFDCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			DEMNKNDBLGH.Add(FAGMGGJEEDO.DEMNKNDBLGH);
			BLCHANJCOMD.Add(FAGMGGJEEDO.BLCHANJCOMD);
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.NBIFPAEECFE != 0)
			{
				NBIFPAEECFE = FAGMGGJEEDO.NBIFPAEECFE;
			}
			if (FAGMGGJEEDO.MEMPOFNAOKJ != 0)
			{
				MEMPOFNAOKJ = FAGMGGJEEDO.MEMPOFNAOKJ;
			}
			BCFMFJBJENC.Add(FAGMGGJEEDO.BCFMFJBJENC);
			if (FAGMGGJEEDO.BJOCDONIKOC)
			{
				BJOCDONIKOC = FAGMGGJEEDO.BJOCDONIKOC;
			}
			if (FAGMGGJEEDO.OMLHGIEEFKI)
			{
				OMLHGIEEFKI = FAGMGGJEEDO.OMLHGIEEFKI;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JPMKEFJFDCO FAGMGGJEEDO)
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
		if (!DEMNKNDBLGH.Equals(FAGMGGJEEDO.DEMNKNDBLGH))
		{
			return false;
		}
		if (!BLCHANJCOMD.Equals(FAGMGGJEEDO.BLCHANJCOMD))
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (NBIFPAEECFE != FAGMGGJEEDO.NBIFPAEECFE)
		{
			return false;
		}
		if (MEMPOFNAOKJ != FAGMGGJEEDO.MEMPOFNAOKJ)
		{
			return false;
		}
		if (!BCFMFJBJENC.Equals(FAGMGGJEEDO.BCFMFJBJENC))
		{
			return false;
		}
		if (BJOCDONIKOC != FAGMGGJEEDO.BJOCDONIKOC)
		{
			return false;
		}
		if (OMLHGIEEFKI != FAGMGGJEEDO.OMLHGIEEFKI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JPMKEFJFDCO(JPMKEFJFDCO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		BLCHANJCOMD = FAGMGGJEEDO.BLCHANJCOMD.Clone();
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		EFKCJDBHBFO = FAGMGGJEEDO.EFKCJDBHBFO;
		AKBIGCNELEF = FAGMGGJEEDO.AKBIGCNELEF;
		BCFMFJBJENC = FAGMGGJEEDO.BCFMFJBJENC.Clone();
		AKBFNIFMNEL = FAGMGGJEEDO.AKBFNIFMNEL;
		PFNKKFAEBLL = FAGMGGJEEDO.PFNKKFAEBLL;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= DEMNKNDBLGH.GetHashCode();
		num ^= BLCHANJCOMD.GetHashCode();
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (NBIFPAEECFE != 0)
		{
			num ^= NBIFPAEECFE.GetHashCode();
		}
		if (MEMPOFNAOKJ != 0)
		{
			num ^= MEMPOFNAOKJ.GetHashCode();
		}
		num ^= BCFMFJBJENC.GetHashCode();
		if (BJOCDONIKOC)
		{
			num ^= BJOCDONIKOC.GetHashCode();
		}
		if (OMLHGIEEFKI)
		{
			num ^= OMLHGIEEFKI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JPMKEFJFDCO Clone()
	{
		return new JPMKEFJFDCO(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JPMKEFJFDCO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += DEMNKNDBLGH.CalculateSize(PPBOGNKIBCN);
		num += BLCHANJCOMD.CalculateSize(EKPHDIJDAIA);
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBIFPAEECFE);
		}
		if (MEMPOFNAOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEMPOFNAOKJ);
		}
		num += BCFMFJBJENC.CalculateSize(MBNEMDBELHC);
		if (BJOCDONIKOC)
		{
			num += 2;
		}
		if (OMLHGIEEFKI)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPMKEFJFDCO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		BLCHANJCOMD.WriteTo(PIDKCNDGKEF, EKPHDIJDAIA);
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NBIFPAEECFE);
		}
		if (MEMPOFNAOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MEMPOFNAOKJ);
		}
		BCFMFJBJENC.WriteTo(PIDKCNDGKEF, MBNEMDBELHC);
		if (BJOCDONIKOC)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(BJOCDONIKOC);
		}
		if (OMLHGIEEFKI)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(OMLHGIEEFKI);
		}
	}
}
