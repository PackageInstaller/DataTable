using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IFHGDIKDEGJ : FNJFJGIKAEC, IMessage<IFHGDIKDEGJ>, IMessage, IEquatable<IFHGDIKDEGJ>, IDeepCloneable<IFHGDIKDEGJ>
{
	private static readonly MessageParser<IFHGDIKDEGJ> MMNJJHHIGGP = new MessageParser<IFHGDIKDEGJ>(() => new IFHGDIKDEGJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int BKJENNJDMGE = 4;

	private uint INFKIHNDNEH;

	public const int NGPAJKKGMKN = 5;

	private uint PAAAFDCHCJJ;

	public const int DOJHGJDIOPE = 6;

	private uint HIPAGHDILGI;

	public const int OJPOKMLCMLO = 7;

	private string NAFJOMHONJM = "";

	public const int BOJACCNEELN = 8;

	private uint MFHOLLGFCAB;

	public const int CCBNAFCODNB = 9;

	private uint EAGHOAJIIFB;

	public const int PGPJGKNGCPH = 10;

	private uint CEDNBBAGNKF;

	public const int MFMMJNENPME = 11;

	private uint IOMFPDFKIJB;

	public const int ONMOAAHLCIE = 12;

	private uint HELHBBECKDJ;

	[DebuggerNonUserCode]
	public static MessageParser<IFHGDIKDEGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABCDILNIIID
	{
		get
		{
			return INFKIHNDNEH;
		}
		set
		{
			INFKIHNDNEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKFPPADFNOP
	{
		get
		{
			return PAAAFDCHCJJ;
		}
		set
		{
			PAAAFDCHCJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLAOHFKOBNC
	{
		get
		{
			return HIPAGHDILGI;
		}
		set
		{
			HIPAGHDILGI = value;
		}
	}

	[DebuggerNonUserCode]
	public string GHHJIAHIHAH
	{
		get
		{
			return NAFJOMHONJM;
		}
		set
		{
			NAFJOMHONJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FJNPPHMFCJG
	{
		get
		{
			return MFHOLLGFCAB;
		}
		set
		{
			MFHOLLGFCAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKJCHNFBBJH
	{
		get
		{
			return CEDNBBAGNKF;
		}
		set
		{
			CEDNBBAGNKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKIICHCEBDO
	{
		get
		{
			return IOMFPDFKIJB;
		}
		set
		{
			IOMFPDFKIJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIBKEJFONMD
	{
		get
		{
			return HELHBBECKDJ;
		}
		set
		{
			HELHBBECKDJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint ENDBPGBOKFL => ABCDILNIIID;

	public uint KGGMGNODPBD => FKFPPADFNOP;

	public uint HEOMBCLODDG => PLAOHFKOBNC;

	public string KIDAIPDFKDP => GHHJIAHIHAH;

	public uint MCPDFAIGCJO => FJNPPHMFCJG;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint LAKPLEBJDHM => HKJCHNFBBJH;

	public uint IFKMFJIJJOI => MKIICHCEBDO;

	public uint GDCIKGNGGJE => MIBKEJFONMD;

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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (ABCDILNIIID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABCDILNIIID);
		}
		if (FKFPPADFNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKFPPADFNOP);
		}
		if (PLAOHFKOBNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLAOHFKOBNC);
		}
		if (GHHJIAHIHAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHHJIAHIHAH);
		}
		if (FJNPPHMFCJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJNPPHMFCJG);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (HKJCHNFBBJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKJCHNFBBJH);
		}
		if (MKIICHCEBDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKIICHCEBDO);
		}
		if (MIBKEJFONMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIBKEJFONMD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IFHGDIKDEGJ()
	{
	}

	[DebuggerNonUserCode]
	public IFHGDIKDEGJ(IFHGDIKDEGJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		INFKIHNDNEH = FAGMGGJEEDO.INFKIHNDNEH;
		PAAAFDCHCJJ = FAGMGGJEEDO.PAAAFDCHCJJ;
		HIPAGHDILGI = FAGMGGJEEDO.HIPAGHDILGI;
		NAFJOMHONJM = FAGMGGJEEDO.NAFJOMHONJM;
		MFHOLLGFCAB = FAGMGGJEEDO.MFHOLLGFCAB;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		CEDNBBAGNKF = FAGMGGJEEDO.CEDNBBAGNKF;
		IOMFPDFKIJB = FAGMGGJEEDO.IOMFPDFKIJB;
		HELHBBECKDJ = FAGMGGJEEDO.HELHBBECKDJ;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (ABCDILNIIID != 0)
		{
			num ^= ABCDILNIIID.GetHashCode();
		}
		if (FKFPPADFNOP != 0)
		{
			num ^= FKFPPADFNOP.GetHashCode();
		}
		if (PLAOHFKOBNC != 0)
		{
			num ^= PLAOHFKOBNC.GetHashCode();
		}
		if (GHHJIAHIHAH.Length != 0)
		{
			num ^= GHHJIAHIHAH.GetHashCode();
		}
		if (FJNPPHMFCJG != 0)
		{
			num ^= FJNPPHMFCJG.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (HKJCHNFBBJH != 0)
		{
			num ^= HKJCHNFBBJH.GetHashCode();
		}
		if (MKIICHCEBDO != 0)
		{
			num ^= MKIICHCEBDO.GetHashCode();
		}
		if (MIBKEJFONMD != 0)
		{
			num ^= MIBKEJFONMD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(IFHGDIKDEGJ FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (ABCDILNIIID != FAGMGGJEEDO.ABCDILNIIID)
		{
			return false;
		}
		if (FKFPPADFNOP != FAGMGGJEEDO.FKFPPADFNOP)
		{
			return false;
		}
		if (PLAOHFKOBNC != FAGMGGJEEDO.PLAOHFKOBNC)
		{
			return false;
		}
		if (GHHJIAHIHAH != FAGMGGJEEDO.GHHJIAHIHAH)
		{
			return false;
		}
		if (FJNPPHMFCJG != FAGMGGJEEDO.FJNPPHMFCJG)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (HKJCHNFBBJH != FAGMGGJEEDO.HKJCHNFBBJH)
		{
			return false;
		}
		if (MKIICHCEBDO != FAGMGGJEEDO.MKIICHCEBDO)
		{
			return false;
		}
		if (MIBKEJFONMD != FAGMGGJEEDO.MIBKEJFONMD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (ABCDILNIIID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ABCDILNIIID);
		}
		if (FKFPPADFNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FKFPPADFNOP);
		}
		if (PLAOHFKOBNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PLAOHFKOBNC);
		}
		if (GHHJIAHIHAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GHHJIAHIHAH);
		}
		if (FJNPPHMFCJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FJNPPHMFCJG);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (HKJCHNFBBJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HKJCHNFBBJH);
		}
		if (MKIICHCEBDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MKIICHCEBDO);
		}
		if (MIBKEJFONMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MIBKEJFONMD);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 32u:
				ABCDILNIIID = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FKFPPADFNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PLAOHFKOBNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				GHHJIAHIHAH = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				FJNPPHMFCJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HKJCHNFBBJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MKIICHCEBDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				MIBKEJFONMD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IFHGDIKDEGJ Clone()
	{
		return new IFHGDIKDEGJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFHGDIKDEGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.ABCDILNIIID != 0)
		{
			ABCDILNIIID = FAGMGGJEEDO.ABCDILNIIID;
		}
		if (FAGMGGJEEDO.FKFPPADFNOP != 0)
		{
			FKFPPADFNOP = FAGMGGJEEDO.FKFPPADFNOP;
		}
		if (FAGMGGJEEDO.PLAOHFKOBNC != 0)
		{
			PLAOHFKOBNC = FAGMGGJEEDO.PLAOHFKOBNC;
		}
		if (FAGMGGJEEDO.GHHJIAHIHAH.Length != 0)
		{
			GHHJIAHIHAH = FAGMGGJEEDO.GHHJIAHIHAH;
		}
		if (FAGMGGJEEDO.FJNPPHMFCJG != 0)
		{
			FJNPPHMFCJG = FAGMGGJEEDO.FJNPPHMFCJG;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.HKJCHNFBBJH != 0)
		{
			HKJCHNFBBJH = FAGMGGJEEDO.HKJCHNFBBJH;
		}
		if (FAGMGGJEEDO.MKIICHCEBDO != 0)
		{
			MKIICHCEBDO = FAGMGGJEEDO.MKIICHCEBDO;
		}
		if (FAGMGGJEEDO.MIBKEJFONMD != 0)
		{
			MIBKEJFONMD = FAGMGGJEEDO.MIBKEJFONMD;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFHGDIKDEGJ);
	}
}
