using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHOACECHAHK : FNJFJGIKAEC, IMessage<FHOACECHAHK>, IMessage, IEquatable<FHOACECHAHK>, IDeepCloneable<FHOACECHAHK>
{
	private static readonly MessageParser<FHOACECHAHK> MMNJJHHIGGP = new MessageParser<FHOACECHAHK>(() => new FHOACECHAHK());

	public const int JBEJHFCMLMN = 1;

	private uint MJCDHJFGGIO;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int EAKKBPOFHGC = 4;

	private double PMPKADOCHNP;

	public const int HLJILGNNCIF = 5;

	private uint FGCMIBLMMIG;

	public const int PEAKGDAHKMA = 6;

	private string AGCPHLGKPFC = "";

	public const int EAKBMGOHAKA = 7;

	private string NPNDNBFJODI = "";

	public const int BMMLDOHNBCD = 8;

	private string MBHBPALBPAE = "";

	public const int FJMLBAOMJHO = 9;

	private string GHAHANFEJFB = "";

	public const int FDCKPDJBMFL = 10;

	private uint LPNDPOJPNJO;

	public const int GDDFLGOPMCP = 11;

	private static readonly FieldCodec<double> HADKNBPNFFM = FieldCodec.ForDouble(90u);

	private readonly RepeatedField<double> GANDIBOAFFL = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<FHOACECHAHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageGridReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public double EIDIBPDDAPG
	{
		get
		{
			return PMPKADOCHNP;
		}
		set
		{
			PMPKADOCHNP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOHDBMNJOFI
	{
		get
		{
			return FGCMIBLMMIG;
		}
		set
		{
			FGCMIBLMMIG = value;
		}
	}

	[DebuggerNonUserCode]
	public string MPBJCGNEAGC
	{
		get
		{
			return AGCPHLGKPFC;
		}
		set
		{
			AGCPHLGKPFC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string COCCPKBGNII
	{
		get
		{
			return NPNDNBFJODI;
		}
		set
		{
			NPNDNBFJODI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NNFJPIDLJLO
	{
		get
		{
			return MBHBPALBPAE;
		}
		set
		{
			MBHBPALBPAE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MBEMOOPJLCH
	{
		get
		{
			return GHAHANFEJFB;
		}
		set
		{
			GHAHANFEJFB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KCEAIEALGNN
	{
		get
		{
			return LPNDPOJPNJO;
		}
		set
		{
			LPNDPOJPNJO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> PGFACAPIBJA => GANDIBOAFFL;

	public uint EBPECFDFKJL => MEGFONCMLPG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public double KLCPEBDGJAM => EIDIBPDDAPG;

	public uint JIEHNAOJDNK => AOHDBMNJOFI;

	public string FNJJFDFFOBJ => MPBJCGNEAGC;

	public string LIBGECAHNJH => COCCPKBGNII;

	public string OBLHPDBDNFB => NNFJPIDLJLO;

	public string NHBDCLMFCNL => MBEMOOPJLCH;

	public uint PMLFIGBDDCP => KCEAIEALGNN;

	public RepeatedField<double> BNHEPMKMBNK => PGFACAPIBJA;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FHOACECHAHK Clone()
	{
		return new FHOACECHAHK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGFONCMLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEGFONCMLPG);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (EIDIBPDDAPG != 0.0)
		{
			num += 9;
		}
		if (AOHDBMNJOFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOHDBMNJOFI);
		}
		if (MPBJCGNEAGC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MPBJCGNEAGC);
		}
		if (COCCPKBGNII.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(COCCPKBGNII);
		}
		if (NNFJPIDLJLO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NNFJPIDLJLO);
		}
		if (MBEMOOPJLCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBEMOOPJLCH);
		}
		if (KCEAIEALGNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCEAIEALGNN);
		}
		return num + GANDIBOAFFL.CalculateSize(HADKNBPNFFM);
	}

	[DebuggerNonUserCode]
	public FHOACECHAHK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHOACECHAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEGFONCMLPG != 0)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.EIDIBPDDAPG != 0.0)
			{
				EIDIBPDDAPG = FAGMGGJEEDO.EIDIBPDDAPG;
			}
			if (FAGMGGJEEDO.AOHDBMNJOFI != 0)
			{
				AOHDBMNJOFI = FAGMGGJEEDO.AOHDBMNJOFI;
			}
			if (FAGMGGJEEDO.MPBJCGNEAGC.Length != 0)
			{
				MPBJCGNEAGC = FAGMGGJEEDO.MPBJCGNEAGC;
			}
			if (FAGMGGJEEDO.COCCPKBGNII.Length != 0)
			{
				COCCPKBGNII = FAGMGGJEEDO.COCCPKBGNII;
			}
			if (FAGMGGJEEDO.NNFJPIDLJLO.Length != 0)
			{
				NNFJPIDLJLO = FAGMGGJEEDO.NNFJPIDLJLO;
			}
			if (FAGMGGJEEDO.MBEMOOPJLCH.Length != 0)
			{
				MBEMOOPJLCH = FAGMGGJEEDO.MBEMOOPJLCH;
			}
			if (FAGMGGJEEDO.KCEAIEALGNN != 0)
			{
				KCEAIEALGNN = FAGMGGJEEDO.KCEAIEALGNN;
			}
			GANDIBOAFFL.Add(FAGMGGJEEDO.GANDIBOAFFL);
		}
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
				MEGFONCMLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 33u:
				EIDIBPDDAPG = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				AOHDBMNJOFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				MPBJCGNEAGC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				COCCPKBGNII = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				NNFJPIDLJLO = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				MBEMOOPJLCH = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				KCEAIEALGNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 89u:
			case 90u:
				GANDIBOAFFL.AddEntriesFrom(NJLELAOLJLP, HADKNBPNFFM);
				break;
			}
		}
	}

	public override long GetID()
	{
		return MEGFONCMLPG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEGFONCMLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MEGFONCMLPG);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (EIDIBPDDAPG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(EIDIBPDDAPG);
		}
		if (AOHDBMNJOFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AOHDBMNJOFI);
		}
		if (MPBJCGNEAGC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MPBJCGNEAGC);
		}
		if (COCCPKBGNII.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(COCCPKBGNII);
		}
		if (NNFJPIDLJLO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NNFJPIDLJLO);
		}
		if (MBEMOOPJLCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(MBEMOOPJLCH);
		}
		if (KCEAIEALGNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KCEAIEALGNN);
		}
		GANDIBOAFFL.WriteTo(PIDKCNDGKEF, HADKNBPNFFM);
	}

	[DebuggerNonUserCode]
	public FHOACECHAHK(FHOACECHAHK FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PMPKADOCHNP = FAGMGGJEEDO.PMPKADOCHNP;
		FGCMIBLMMIG = FAGMGGJEEDO.FGCMIBLMMIG;
		AGCPHLGKPFC = FAGMGGJEEDO.AGCPHLGKPFC;
		NPNDNBFJODI = FAGMGGJEEDO.NPNDNBFJODI;
		MBHBPALBPAE = FAGMGGJEEDO.MBHBPALBPAE;
		GHAHANFEJFB = FAGMGGJEEDO.GHAHANFEJFB;
		LPNDPOJPNJO = FAGMGGJEEDO.LPNDPOJPNJO;
		GANDIBOAFFL = FAGMGGJEEDO.GANDIBOAFFL.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FHOACECHAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (EIDIBPDDAPG != FAGMGGJEEDO.EIDIBPDDAPG)
		{
			return false;
		}
		if (AOHDBMNJOFI != FAGMGGJEEDO.AOHDBMNJOFI)
		{
			return false;
		}
		if (MPBJCGNEAGC != FAGMGGJEEDO.MPBJCGNEAGC)
		{
			return false;
		}
		if (COCCPKBGNII != FAGMGGJEEDO.COCCPKBGNII)
		{
			return false;
		}
		if (NNFJPIDLJLO != FAGMGGJEEDO.NNFJPIDLJLO)
		{
			return false;
		}
		if (MBEMOOPJLCH != FAGMGGJEEDO.MBEMOOPJLCH)
		{
			return false;
		}
		if (KCEAIEALGNN != FAGMGGJEEDO.KCEAIEALGNN)
		{
			return false;
		}
		if (!GANDIBOAFFL.Equals(FAGMGGJEEDO.GANDIBOAFFL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHOACECHAHK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EIDIBPDDAPG != 0.0)
		{
			num ^= EIDIBPDDAPG.GetHashCode();
		}
		if (AOHDBMNJOFI != 0)
		{
			num ^= AOHDBMNJOFI.GetHashCode();
		}
		if (MPBJCGNEAGC.Length != 0)
		{
			num ^= MPBJCGNEAGC.GetHashCode();
		}
		if (COCCPKBGNII.Length != 0)
		{
			num ^= COCCPKBGNII.GetHashCode();
		}
		if (NNFJPIDLJLO.Length != 0)
		{
			num ^= NNFJPIDLJLO.GetHashCode();
		}
		if (MBEMOOPJLCH.Length != 0)
		{
			num ^= MBEMOOPJLCH.GetHashCode();
		}
		if (KCEAIEALGNN != 0)
		{
			num ^= KCEAIEALGNN.GetHashCode();
		}
		return num ^ GANDIBOAFFL.GetHashCode();
	}
}
