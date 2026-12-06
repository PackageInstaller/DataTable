using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBDMFLALOEH : FNJFJGIKAEC, IMessage<OBDMFLALOEH>, IMessage, IEquatable<OBDMFLALOEH>, IDeepCloneable<OBDMFLALOEH>
{
	private static readonly MessageParser<OBDMFLALOEH> MMNJJHHIGGP = new MessageParser<OBDMFLALOEH>(() => new OBDMFLALOEH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFGOOIGPMIF = 2;

	private static readonly FieldCodec<uint> KPGMJHGMBBP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JICBKICBPIK = new RepeatedField<uint>();

	public const int CKKJNFPOIEF = 3;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int MGFMIONGBGM = 4;

	private static readonly FieldCodec<uint> EKPHDIJDAIA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BLCHANJCOMD = new RepeatedField<uint>();

	public const int HKKKCBGPEBO = 5;

	private uint FEJJBALAEIF;

	public const int FJPIFIIGGKI = 6;

	private uint EFKCJDBHBFO;

	public const int KJHBGDILBAP = 7;

	private uint ECNGOEAFOEC;

	public const int KOCOFDFBNIE = 8;

	private static readonly FieldCodec<string> KIILKAAOGPN = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> LCINOJIALLG = new RepeatedField<string>();

	public const int FNKDDKGPJEL = 9;

	private uint AKBIGCNELEF;

	public const int NGKDOMEHNGE = 10;

	private static readonly FieldCodec<uint> NHFFGBKPIOA = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> FMHNHLHKJGL = new RepeatedField<uint>();

	public const int LKGPCBMECIK = 11;

	private static readonly FieldCodec<uint> MBNEMDBELHC = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> BCFMFJBJENC = new RepeatedField<uint>();

	public const int NBMNLFBGPIL = 12;

	private static readonly FieldCodec<uint> PIGBCIOAGPB = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> NFAMEGCIPJA = new RepeatedField<uint>();

	public const int HEIJDHJFIOK = 13;

	private bool MDIPMHKJHOL;

	public const int ILEEAMFBAAP = 14;

	private bool HMFFCPBCOJD;

	public const int HPJDJOBNOPP = 15;

	private static readonly FieldCodec<uint> COFIHEDCABN = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> GJEKGAPBGDN = new RepeatedField<uint>();

	public const int DHJJIKDONBJ = 16;

	private static readonly FieldCodec<uint> EIINMADLFJD = FieldCodec.ForUInt32(130u);

	private readonly RepeatedField<uint> ODCGGHGDEKI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OBDMFLALOEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemTutorialGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> ADDKIGDKKCA => JICBKICBPIK;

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
	public uint JBALMEAODIK
	{
		get
		{
			return ECNGOEAFOEC;
		}
		set
		{
			ECNGOEAFOEC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> CJNPPOFJELK => LCINOJIALLG;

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
	public RepeatedField<uint> CMCHPFCFCNG => FMHNHLHKJGL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KBOHHHCGPCA => BCFMFJBJENC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EHHLFNNMBJB => NFAMEGCIPJA;

	[DebuggerNonUserCode]
	public bool OGKBFBIPNHA
	{
		get
		{
			return MDIPMHKJHOL;
		}
		set
		{
			MDIPMHKJHOL = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HCKGDODNIEA
	{
		get
		{
			return HMFFCPBCOJD;
		}
		set
		{
			HMFFCPBCOJD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FGLKGHFLMJI => GJEKGAPBGDN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AJDEJEAPHEK => ODCGGHGDEKI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> IPGDKBBHHFL => ADDKIGDKKCA;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public RepeatedField<uint> AGEFEIHNPDF => GNCKHEGEBOF;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint KABNCFELFCB => NBIFPAEECFE;

	public uint CCPAKCDCOGK => JBALMEAODIK;

	public RepeatedField<string> GHLHHEBMMLF => CJNPPOFJELK;

	public uint BENJNNMJKNG => MEMPOFNAOKJ;

	public RepeatedField<uint> LFJHLFKGBLG => CMCHPFCFCNG;

	public RepeatedField<uint> FALLDMFEAMH => KBOHHHCGPCA;

	public RepeatedField<uint> COJFDOLLBJK => EHHLFNNMBJB;

	public bool ELNMBEAJDIH => OGKBFBIPNHA;

	public bool KHFANCPCPFE => HCKGDODNIEA;

	public RepeatedField<uint> CNIJGDLNLKK => FGLKGHFLMJI;

	public RepeatedField<uint> PCJBIFGDDLO => AJDEJEAPHEK;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JICBKICBPIK.WriteTo(PIDKCNDGKEF, KPGMJHGMBBP);
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		BLCHANJCOMD.WriteTo(PIDKCNDGKEF, EKPHDIJDAIA);
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (NBIFPAEECFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NBIFPAEECFE);
		}
		if (JBALMEAODIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JBALMEAODIK);
		}
		LCINOJIALLG.WriteTo(PIDKCNDGKEF, KIILKAAOGPN);
		if (MEMPOFNAOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MEMPOFNAOKJ);
		}
		FMHNHLHKJGL.WriteTo(PIDKCNDGKEF, NHFFGBKPIOA);
		BCFMFJBJENC.WriteTo(PIDKCNDGKEF, MBNEMDBELHC);
		NFAMEGCIPJA.WriteTo(PIDKCNDGKEF, PIGBCIOAGPB);
		if (OGKBFBIPNHA)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(OGKBFBIPNHA);
		}
		if (HCKGDODNIEA)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(HCKGDODNIEA);
		}
		GJEKGAPBGDN.WriteTo(PIDKCNDGKEF, COFIHEDCABN);
		ODCGGHGDEKI.WriteTo(PIDKCNDGKEF, EIINMADLFJD);
	}

	[DebuggerNonUserCode]
	public OBDMFLALOEH Clone()
	{
		return new OBDMFLALOEH(this);
	}

	[DebuggerNonUserCode]
	public OBDMFLALOEH(OBDMFLALOEH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JICBKICBPIK = FAGMGGJEEDO.JICBKICBPIK.Clone();
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		BLCHANJCOMD = FAGMGGJEEDO.BLCHANJCOMD.Clone();
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		EFKCJDBHBFO = FAGMGGJEEDO.EFKCJDBHBFO;
		ECNGOEAFOEC = FAGMGGJEEDO.ECNGOEAFOEC;
		LCINOJIALLG = FAGMGGJEEDO.LCINOJIALLG.Clone();
		AKBIGCNELEF = FAGMGGJEEDO.AKBIGCNELEF;
		FMHNHLHKJGL = FAGMGGJEEDO.FMHNHLHKJGL.Clone();
		BCFMFJBJENC = FAGMGGJEEDO.BCFMFJBJENC.Clone();
		NFAMEGCIPJA = FAGMGGJEEDO.NFAMEGCIPJA.Clone();
		MDIPMHKJHOL = FAGMGGJEEDO.MDIPMHKJHOL;
		HMFFCPBCOJD = FAGMGGJEEDO.HMFFCPBCOJD;
		GJEKGAPBGDN = FAGMGGJEEDO.GJEKGAPBGDN.Clone();
		ODCGGHGDEKI = FAGMGGJEEDO.ODCGGHGDEKI.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= JICBKICBPIK.GetHashCode();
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
		if (JBALMEAODIK != 0)
		{
			num ^= JBALMEAODIK.GetHashCode();
		}
		num ^= LCINOJIALLG.GetHashCode();
		if (MEMPOFNAOKJ != 0)
		{
			num ^= MEMPOFNAOKJ.GetHashCode();
		}
		num ^= FMHNHLHKJGL.GetHashCode();
		num ^= BCFMFJBJENC.GetHashCode();
		num ^= NFAMEGCIPJA.GetHashCode();
		if (OGKBFBIPNHA)
		{
			num ^= OGKBFBIPNHA.GetHashCode();
		}
		if (HCKGDODNIEA)
		{
			num ^= HCKGDODNIEA.GetHashCode();
		}
		num ^= GJEKGAPBGDN.GetHashCode();
		return num ^ ODCGGHGDEKI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += JICBKICBPIK.CalculateSize(KPGMJHGMBBP);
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
		if (JBALMEAODIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBALMEAODIK);
		}
		num += LCINOJIALLG.CalculateSize(KIILKAAOGPN);
		if (MEMPOFNAOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEMPOFNAOKJ);
		}
		num += FMHNHLHKJGL.CalculateSize(NHFFGBKPIOA);
		num += BCFMFJBJENC.CalculateSize(MBNEMDBELHC);
		num += NFAMEGCIPJA.CalculateSize(PIGBCIOAGPB);
		if (OGKBFBIPNHA)
		{
			num += 2;
		}
		if (HCKGDODNIEA)
		{
			num += 2;
		}
		num += GJEKGAPBGDN.CalculateSize(COFIHEDCABN);
		return num + ODCGGHGDEKI.CalculateSize(EIINMADLFJD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBDMFLALOEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JICBKICBPIK.Add(FAGMGGJEEDO.JICBKICBPIK);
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
			if (FAGMGGJEEDO.JBALMEAODIK != 0)
			{
				JBALMEAODIK = FAGMGGJEEDO.JBALMEAODIK;
			}
			LCINOJIALLG.Add(FAGMGGJEEDO.LCINOJIALLG);
			if (FAGMGGJEEDO.MEMPOFNAOKJ != 0)
			{
				MEMPOFNAOKJ = FAGMGGJEEDO.MEMPOFNAOKJ;
			}
			FMHNHLHKJGL.Add(FAGMGGJEEDO.FMHNHLHKJGL);
			BCFMFJBJENC.Add(FAGMGGJEEDO.BCFMFJBJENC);
			NFAMEGCIPJA.Add(FAGMGGJEEDO.NFAMEGCIPJA);
			if (FAGMGGJEEDO.OGKBFBIPNHA)
			{
				OGKBFBIPNHA = FAGMGGJEEDO.OGKBFBIPNHA;
			}
			if (FAGMGGJEEDO.HCKGDODNIEA)
			{
				HCKGDODNIEA = FAGMGGJEEDO.HCKGDODNIEA;
			}
			GJEKGAPBGDN.Add(FAGMGGJEEDO.GJEKGAPBGDN);
			ODCGGHGDEKI.Add(FAGMGGJEEDO.ODCGGHGDEKI);
		}
	}

	[DebuggerNonUserCode]
	public OBDMFLALOEH()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JICBKICBPIK.AddEntriesFrom(NJLELAOLJLP, KPGMJHGMBBP);
				break;
			case 24u:
			case 26u:
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 32u:
			case 34u:
				BLCHANJCOMD.AddEntriesFrom(NJLELAOLJLP, EKPHDIJDAIA);
				break;
			case 40u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NBIFPAEECFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JBALMEAODIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				LCINOJIALLG.AddEntriesFrom(NJLELAOLJLP, KIILKAAOGPN);
				break;
			case 72u:
				MEMPOFNAOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				FMHNHLHKJGL.AddEntriesFrom(NJLELAOLJLP, NHFFGBKPIOA);
				break;
			case 88u:
			case 90u:
				BCFMFJBJENC.AddEntriesFrom(NJLELAOLJLP, MBNEMDBELHC);
				break;
			case 96u:
			case 98u:
				NFAMEGCIPJA.AddEntriesFrom(NJLELAOLJLP, PIGBCIOAGPB);
				break;
			case 104u:
				OGKBFBIPNHA = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				HCKGDODNIEA = NJLELAOLJLP.ReadBool();
				break;
			case 120u:
			case 122u:
				GJEKGAPBGDN.AddEntriesFrom(NJLELAOLJLP, COFIHEDCABN);
				break;
			case 128u:
			case 130u:
				ODCGGHGDEKI.AddEntriesFrom(NJLELAOLJLP, EIINMADLFJD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OBDMFLALOEH FAGMGGJEEDO)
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
		if (!JICBKICBPIK.Equals(FAGMGGJEEDO.JICBKICBPIK))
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
		if (JBALMEAODIK != FAGMGGJEEDO.JBALMEAODIK)
		{
			return false;
		}
		if (!LCINOJIALLG.Equals(FAGMGGJEEDO.LCINOJIALLG))
		{
			return false;
		}
		if (MEMPOFNAOKJ != FAGMGGJEEDO.MEMPOFNAOKJ)
		{
			return false;
		}
		if (!FMHNHLHKJGL.Equals(FAGMGGJEEDO.FMHNHLHKJGL))
		{
			return false;
		}
		if (!BCFMFJBJENC.Equals(FAGMGGJEEDO.BCFMFJBJENC))
		{
			return false;
		}
		if (!NFAMEGCIPJA.Equals(FAGMGGJEEDO.NFAMEGCIPJA))
		{
			return false;
		}
		if (OGKBFBIPNHA != FAGMGGJEEDO.OGKBFBIPNHA)
		{
			return false;
		}
		if (HCKGDODNIEA != FAGMGGJEEDO.HCKGDODNIEA)
		{
			return false;
		}
		if (!GJEKGAPBGDN.Equals(FAGMGGJEEDO.GJEKGAPBGDN))
		{
			return false;
		}
		if (!ODCGGHGDEKI.Equals(FAGMGGJEEDO.ODCGGHGDEKI))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBDMFLALOEH);
	}
}
