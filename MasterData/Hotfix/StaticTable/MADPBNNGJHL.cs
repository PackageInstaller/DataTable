using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MADPBNNGJHL : FNJFJGIKAEC, IMessage<MADPBNNGJHL>, IMessage, IEquatable<MADPBNNGJHL>, IDeepCloneable<MADPBNNGJHL>
{
	private static readonly MessageParser<MADPBNNGJHL> MMNJJHHIGGP = new MessageParser<MADPBNNGJHL>(() => new MADPBNNGJHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int BNNLFCPOFCP = 3;

	private static readonly FieldCodec<uint> JLBLBHJKABN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FBFLADECPPI = new RepeatedField<uint>();

	public const int PPOJAAIGJIF = 4;

	private static readonly FieldCodec<uint> CAJBMMNDEFA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> FMNDONKDHIH = new RepeatedField<uint>();

	public const int GLHONFEJBBL = 5;

	private JHCFGJPMEPJ NOPFMDLNNMH;

	public const int NAMLFPOBGJI = 6;

	private JHCFGJPMEPJ KAKHODMGIMN;

	public const int CBNHHFFBNAF = 7;

	private JHCFGJPMEPJ FOIPNALGODJ;

	public const int MMIFKHEDEMN = 8;

	private uint ANDJEOKFLIM;

	public const int GGOECJMOCLC = 9;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int POEHEIADFKL = 10;

	private JPKBLHJDOAI EAOJMAAMDBI;

	public const int EOHEDGBLBHD = 11;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int HBGOFNHFGNK = 12;

	private string IJLNFFBALJC = "";

	public const int DGNCCFGNMJC = 13;

	private uint BMGIKCOFEKA;

	public const int BNBIFCDFCHB = 14;

	private uint AIAMMJACCME;

	[DebuggerNonUserCode]
	public static MessageParser<MADPBNNGJHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildSupplyCReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> DHPFLLCDLOO => FBFLADECPPI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBCIIOBDHCN => FMNDONKDHIH;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ AGDPHGOIHJB
	{
		get
		{
			return NOPFMDLNNMH;
		}
		set
		{
			NOPFMDLNNMH = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ HLKMMKKOKMF
	{
		get
		{
			return KAKHODMGIMN;
		}
		set
		{
			KAKHODMGIMN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GDAIMHDNFAB
	{
		get
		{
			return FOIPNALGODJ;
		}
		set
		{
			FOIPNALGODJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIFOEEDKKJG
	{
		get
		{
			return ANDJEOKFLIM;
		}
		set
		{
			ANDJEOKFLIM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JIGEFNHJBBE
	{
		get
		{
			return EAOJMAAMDBI;
		}
		set
		{
			EAOJMAAMDBI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JLHACHPPNMD
	{
		get
		{
			return BMGIKCOFEKA;
		}
		set
		{
			BMGIKCOFEKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMMIDOMAAOA
	{
		get
		{
			return AIAMMJACCME;
		}
		set
		{
			AIAMMJACCME = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> KCMAHNIPDAA => DHPFLLCDLOO;

	public RepeatedField<uint> CHKEHNEJAJE => CBCIIOBDHCN;

	public JHCFGJPMEPJ FDOIOMELPJK => AGDPHGOIHJB;

	public JHCFGJPMEPJ KNAPPOIOCJC => HLKMMKKOKMF;

	public JHCFGJPMEPJ BEHIDLJNABC => GDAIMHDNFAB;

	public uint AFBCAAPGAIL => CIFOEEDKKJG;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI FEJNILNCPEL => JIGEFNHJBBE;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint IMJMMNPMIEH => JLHACHPPNMD;

	public uint HOODCNOPKON => CMMIDOMAAOA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		FBFLADECPPI.WriteTo(PIDKCNDGKEF, JLBLBHJKABN);
		FMNDONKDHIH.WriteTo(PIDKCNDGKEF, CAJBMMNDEFA);
		if (NOPFMDLNNMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(AGDPHGOIHJB);
		}
		if (KAKHODMGIMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HLKMMKKOKMF);
		}
		if (FOIPNALGODJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GDAIMHDNFAB);
		}
		if (CIFOEEDKKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIFOEEDKKJG);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (EAOJMAAMDBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(JIGEFNHJBBE);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (JLHACHPPNMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(JLHACHPPNMD);
		}
		if (CMMIDOMAAOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(CMMIDOMAAOA);
		}
	}

	[DebuggerNonUserCode]
	public MADPBNNGJHL Clone()
	{
		return new MADPBNNGJHL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MADPBNNGJHL FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!FBFLADECPPI.Equals(FAGMGGJEEDO.FBFLADECPPI))
		{
			return false;
		}
		if (!FMNDONKDHIH.Equals(FAGMGGJEEDO.FMNDONKDHIH))
		{
			return false;
		}
		if (!object.Equals(AGDPHGOIHJB, FAGMGGJEEDO.AGDPHGOIHJB))
		{
			return false;
		}
		if (!object.Equals(HLKMMKKOKMF, FAGMGGJEEDO.HLKMMKKOKMF))
		{
			return false;
		}
		if (!object.Equals(GDAIMHDNFAB, FAGMGGJEEDO.GDAIMHDNFAB))
		{
			return false;
		}
		if (CIFOEEDKKJG != FAGMGGJEEDO.CIFOEEDKKJG)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(JIGEFNHJBBE, FAGMGGJEEDO.JIGEFNHJBBE))
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (JLHACHPPNMD != FAGMGGJEEDO.JLHACHPPNMD)
		{
			return false;
		}
		if (CMMIDOMAAOA != FAGMGGJEEDO.CMMIDOMAAOA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= FBFLADECPPI.GetHashCode();
		num ^= FMNDONKDHIH.GetHashCode();
		if (NOPFMDLNNMH != null)
		{
			num ^= AGDPHGOIHJB.GetHashCode();
		}
		if (KAKHODMGIMN != null)
		{
			num ^= HLKMMKKOKMF.GetHashCode();
		}
		if (FOIPNALGODJ != null)
		{
			num ^= GDAIMHDNFAB.GetHashCode();
		}
		if (CIFOEEDKKJG != 0)
		{
			num ^= CIFOEEDKKJG.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (EAOJMAAMDBI != null)
		{
			num ^= JIGEFNHJBBE.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (JLHACHPPNMD != 0)
		{
			num ^= JLHACHPPNMD.GetHashCode();
		}
		if (CMMIDOMAAOA != 0)
		{
			num ^= CMMIDOMAAOA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MADPBNNGJHL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MADPBNNGJHL);
	}

	[DebuggerNonUserCode]
	public MADPBNNGJHL(MADPBNNGJHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FBFLADECPPI = FAGMGGJEEDO.FBFLADECPPI.Clone();
		FMNDONKDHIH = FAGMGGJEEDO.FMNDONKDHIH.Clone();
		AGDPHGOIHJB = ((FAGMGGJEEDO.NOPFMDLNNMH != null) ? FAGMGGJEEDO.AGDPHGOIHJB.Clone() : null);
		HLKMMKKOKMF = ((FAGMGGJEEDO.KAKHODMGIMN != null) ? FAGMGGJEEDO.HLKMMKKOKMF.Clone() : null);
		GDAIMHDNFAB = ((FAGMGGJEEDO.FOIPNALGODJ != null) ? FAGMGGJEEDO.GDAIMHDNFAB.Clone() : null);
		ANDJEOKFLIM = FAGMGGJEEDO.ANDJEOKFLIM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JIGEFNHJBBE = ((FAGMGGJEEDO.EAOJMAAMDBI != null) ? FAGMGGJEEDO.JIGEFNHJBBE.Clone() : null);
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		BMGIKCOFEKA = FAGMGGJEEDO.BMGIKCOFEKA;
		AIAMMJACCME = FAGMGGJEEDO.AIAMMJACCME;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MADPBNNGJHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		FBFLADECPPI.Add(FAGMGGJEEDO.FBFLADECPPI);
		FMNDONKDHIH.Add(FAGMGGJEEDO.FMNDONKDHIH);
		if (FAGMGGJEEDO.NOPFMDLNNMH != null)
		{
			if (NOPFMDLNNMH == null)
			{
				NOPFMDLNNMH = new JHCFGJPMEPJ();
			}
			AGDPHGOIHJB.MergeFrom(FAGMGGJEEDO.AGDPHGOIHJB);
		}
		if (FAGMGGJEEDO.KAKHODMGIMN != null)
		{
			if (KAKHODMGIMN == null)
			{
				KAKHODMGIMN = new JHCFGJPMEPJ();
			}
			HLKMMKKOKMF.MergeFrom(FAGMGGJEEDO.HLKMMKKOKMF);
		}
		if (FAGMGGJEEDO.FOIPNALGODJ != null)
		{
			if (FOIPNALGODJ == null)
			{
				FOIPNALGODJ = new JHCFGJPMEPJ();
			}
			GDAIMHDNFAB.MergeFrom(FAGMGGJEEDO.GDAIMHDNFAB);
		}
		if (FAGMGGJEEDO.CIFOEEDKKJG != 0)
		{
			CIFOEEDKKJG = FAGMGGJEEDO.CIFOEEDKKJG;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.EAOJMAAMDBI != null)
		{
			if (EAOJMAAMDBI == null)
			{
				EAOJMAAMDBI = new JPKBLHJDOAI();
			}
			JIGEFNHJBBE.MergeFrom(FAGMGGJEEDO.JIGEFNHJBBE);
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.JLHACHPPNMD != 0)
		{
			JLHACHPPNMD = FAGMGGJEEDO.JLHACHPPNMD;
		}
		if (FAGMGGJEEDO.CMMIDOMAAOA != 0)
		{
			CMMIDOMAAOA = FAGMGGJEEDO.CMMIDOMAAOA;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FBFLADECPPI.AddEntriesFrom(NJLELAOLJLP, JLBLBHJKABN);
				break;
			case 32u:
			case 34u:
				FMNDONKDHIH.AddEntriesFrom(NJLELAOLJLP, CAJBMMNDEFA);
				break;
			case 42u:
				if (NOPFMDLNNMH == null)
				{
					NOPFMDLNNMH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NOPFMDLNNMH);
				break;
			case 50u:
				if (KAKHODMGIMN == null)
				{
					KAKHODMGIMN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(KAKHODMGIMN);
				break;
			case 58u:
				if (FOIPNALGODJ == null)
				{
					FOIPNALGODJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FOIPNALGODJ);
				break;
			case 64u:
				CIFOEEDKKJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 82u:
				if (EAOJMAAMDBI == null)
				{
					EAOJMAAMDBI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAOJMAAMDBI);
				break;
			case 90u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 98u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 104u:
				JLHACHPPNMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				CMMIDOMAAOA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += FBFLADECPPI.CalculateSize(JLBLBHJKABN);
		num += FMNDONKDHIH.CalculateSize(CAJBMMNDEFA);
		if (NOPFMDLNNMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AGDPHGOIHJB);
		}
		if (KAKHODMGIMN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLKMMKKOKMF);
		}
		if (FOIPNALGODJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDAIMHDNFAB);
		}
		if (CIFOEEDKKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIFOEEDKKJG);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (EAOJMAAMDBI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIGEFNHJBBE);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (JLHACHPPNMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLHACHPPNMD);
		}
		if (CMMIDOMAAOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMMIDOMAAOA);
		}
		return num;
	}
}
