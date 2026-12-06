using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APCNMHNNPCK : FNJFJGIKAEC, IMessage<APCNMHNNPCK>, IMessage, IEquatable<APCNMHNNPCK>, IDeepCloneable<APCNMHNNPCK>
{
	private static readonly MessageParser<APCNMHNNPCK> MMNJJHHIGGP = new MessageParser<APCNMHNNPCK>(() => new APCNMHNNPCK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FFHJDAKKKIC = 2;

	private uint KJPONBJGLLL;

	public const int PNOCIIHCFNH = 3;

	private uint DLBEEGMHMLN;

	public const int GBDHDCOKKAH = 4;

	private uint HCOJDKJBFPP;

	public const int OGLAIJFCCMC = 5;

	private uint DKPKAHOMFFC;

	public const int KJDFIGMLJAD = 6;

	private static readonly MapField<uint, uint>.Codec ACPDCLJFEAK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LKEEGJDMIOJ = new MapField<uint, uint>();

	public const int DDFDBNDJAMA = 7;

	private uint AJKNLAIIMND;

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	public const int HCPKGEDEECD = 9;

	private uint DODMJKOCMNL;

	public const int LDEFFPKEJPF = 10;

	private JPKBLHJDOAI HHHDJJEHJAA;

	public const int FNIKGLJBINM = 11;

	private uint ANNPOJIIKJM;

	public const int DPLNDEADNID = 12;

	private JHCFGJPMEPJ KMMMKBNPNAI;

	public const int IPLBIMJHMNN = 13;

	private JPKBLHJDOAI ENEAIHKJFCJ;

	public const int NKHAEENHLIL = 14;

	private JHCFGJPMEPJ OPOIPPDNAAI;

	public const int CHDOHOGNPCF = 15;

	private string EIPBMPPCBML = "";

	[DebuggerNonUserCode]
	public static MessageParser<APCNMHNNPCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestPoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MONPJPOCBLD
	{
		get
		{
			return KJPONBJGLLL;
		}
		set
		{
			KJPONBJGLLL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JFJMLFNJJIF
	{
		get
		{
			return DLBEEGMHMLN;
		}
		set
		{
			DLBEEGMHMLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEHGMPEGIGK => LKEEGJDMIOJ;

	[DebuggerNonUserCode]
	public uint NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOLHGBDLGDJ
	{
		get
		{
			return DODMJKOCMNL;
		}
		set
		{
			DODMJKOCMNL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PNFAMLODCCC
	{
		get
		{
			return HHHDJJEHJAA;
		}
		set
		{
			HHHDJJEHJAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJFAPBMNDPB
	{
		get
		{
			return ANNPOJIIKJM;
		}
		set
		{
			ANNPOJIIKJM = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ DLJBAHAPEPH
	{
		get
		{
			return KMMMKBNPNAI;
		}
		set
		{
			KMMMKBNPNAI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ICNJCAACLLK
	{
		get
		{
			return ENEAIHKJFCJ;
		}
		set
		{
			ENEAIHKJFCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ FDCLACJBJDE
	{
		get
		{
			return OPOIPPDNAAI;
		}
		set
		{
			OPOIPPDNAAI = value;
		}
	}

	[DebuggerNonUserCode]
	public string EIBCBJCHNMN
	{
		get
		{
			return EIPBMPPCBML;
		}
		set
		{
			EIPBMPPCBML = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JPPHPFJBCGI => MONPJPOCBLD;

	public uint NAFGBCMLMKL => JFJMLFNJJIF;

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public uint JBCIIOFOBAC => BJJDGJBHGNC;

	public MapField<uint, uint> EBCBACLDIMF => GEHGMPEGIGK;

	public uint KOHNNDEHHJJ => NHGJFHDBOKM;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint EFLLHNCPKKH => MOLHGBDLGDJ;

	public JPKBLHJDOAI LPGGDAGEACI => PNFAMLODCCC;

	public uint OAPGFKHAMJG => LJFAPBMNDPB;

	public JHCFGJPMEPJ GECKOGPMLOJ => DLJBAHAPEPH;

	public JPKBLHJDOAI EOEGAAFJLHM => ICNJCAACLLK;

	public JHCFGJPMEPJ OHCAABFLBFJ => FDCLACJBJDE;

	public string HHGCHBFGACM => EIBCBJCHNMN;

	[DebuggerNonUserCode]
	public bool Equals(APCNMHNNPCK FAGMGGJEEDO)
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
		if (MONPJPOCBLD != FAGMGGJEEDO.MONPJPOCBLD)
		{
			return false;
		}
		if (JFJMLFNJJIF != FAGMGGJEEDO.JFJMLFNJJIF)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (!GEHGMPEGIGK.Equals(FAGMGGJEEDO.GEHGMPEGIGK))
		{
			return false;
		}
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (MOLHGBDLGDJ != FAGMGGJEEDO.MOLHGBDLGDJ)
		{
			return false;
		}
		if (!object.Equals(PNFAMLODCCC, FAGMGGJEEDO.PNFAMLODCCC))
		{
			return false;
		}
		if (LJFAPBMNDPB != FAGMGGJEEDO.LJFAPBMNDPB)
		{
			return false;
		}
		if (!object.Equals(DLJBAHAPEPH, FAGMGGJEEDO.DLJBAHAPEPH))
		{
			return false;
		}
		if (!object.Equals(ICNJCAACLLK, FAGMGGJEEDO.ICNJCAACLLK))
		{
			return false;
		}
		if (!object.Equals(FDCLACJBJDE, FAGMGGJEEDO.FDCLACJBJDE))
		{
			return false;
		}
		if (EIBCBJCHNMN != FAGMGGJEEDO.EIBCBJCHNMN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APCNMHNNPCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MONPJPOCBLD != 0)
		{
			MONPJPOCBLD = FAGMGGJEEDO.MONPJPOCBLD;
		}
		if (FAGMGGJEEDO.JFJMLFNJJIF != 0)
		{
			JFJMLFNJJIF = FAGMGGJEEDO.JFJMLFNJJIF;
		}
		if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
		{
			EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		LKEEGJDMIOJ.Add(FAGMGGJEEDO.LKEEGJDMIOJ);
		if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
		{
			NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.MOLHGBDLGDJ != 0)
		{
			MOLHGBDLGDJ = FAGMGGJEEDO.MOLHGBDLGDJ;
		}
		if (FAGMGGJEEDO.HHHDJJEHJAA != null)
		{
			if (HHHDJJEHJAA == null)
			{
				HHHDJJEHJAA = new JPKBLHJDOAI();
			}
			PNFAMLODCCC.MergeFrom(FAGMGGJEEDO.PNFAMLODCCC);
		}
		if (FAGMGGJEEDO.LJFAPBMNDPB != 0)
		{
			LJFAPBMNDPB = FAGMGGJEEDO.LJFAPBMNDPB;
		}
		if (FAGMGGJEEDO.KMMMKBNPNAI != null)
		{
			if (KMMMKBNPNAI == null)
			{
				KMMMKBNPNAI = new JHCFGJPMEPJ();
			}
			DLJBAHAPEPH.MergeFrom(FAGMGGJEEDO.DLJBAHAPEPH);
		}
		if (FAGMGGJEEDO.ENEAIHKJFCJ != null)
		{
			if (ENEAIHKJFCJ == null)
			{
				ENEAIHKJFCJ = new JPKBLHJDOAI();
			}
			ICNJCAACLLK.MergeFrom(FAGMGGJEEDO.ICNJCAACLLK);
		}
		if (FAGMGGJEEDO.OPOIPPDNAAI != null)
		{
			if (OPOIPPDNAAI == null)
			{
				OPOIPPDNAAI = new JHCFGJPMEPJ();
			}
			FDCLACJBJDE.MergeFrom(FAGMGGJEEDO.FDCLACJBJDE);
		}
		if (FAGMGGJEEDO.EIBCBJCHNMN.Length != 0)
		{
			EIBCBJCHNMN = FAGMGGJEEDO.EIBCBJCHNMN;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APCNMHNNPCK);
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
				MONPJPOCBLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JFJMLFNJJIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				LKEEGJDMIOJ.AddEntriesFrom(NJLELAOLJLP, ACPDCLJFEAK);
				break;
			case 56u:
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MOLHGBDLGDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (HHHDJJEHJAA == null)
				{
					HHHDJJEHJAA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HHHDJJEHJAA);
				break;
			case 88u:
				LJFAPBMNDPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (KMMMKBNPNAI == null)
				{
					KMMMKBNPNAI = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(KMMMKBNPNAI);
				break;
			case 106u:
				if (ENEAIHKJFCJ == null)
				{
					ENEAIHKJFCJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENEAIHKJFCJ);
				break;
			case 114u:
				if (OPOIPPDNAAI == null)
				{
					OPOIPPDNAAI = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OPOIPPDNAAI);
				break;
			case 122u:
				EIBCBJCHNMN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MONPJPOCBLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MONPJPOCBLD);
		}
		if (JFJMLFNJJIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JFJMLFNJJIF);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		LKEEGJDMIOJ.WriteTo(PIDKCNDGKEF, ACPDCLJFEAK);
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (MOLHGBDLGDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MOLHGBDLGDJ);
		}
		if (HHHDJJEHJAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(PNFAMLODCCC);
		}
		if (LJFAPBMNDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LJFAPBMNDPB);
		}
		if (KMMMKBNPNAI != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(DLJBAHAPEPH);
		}
		if (ENEAIHKJFCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(ICNJCAACLLK);
		}
		if (OPOIPPDNAAI != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(FDCLACJBJDE);
		}
		if (EIBCBJCHNMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(EIBCBJCHNMN);
		}
	}

	[DebuggerNonUserCode]
	public APCNMHNNPCK Clone()
	{
		return new APCNMHNNPCK(this);
	}

	[DebuggerNonUserCode]
	public APCNMHNNPCK(APCNMHNNPCK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KJPONBJGLLL = FAGMGGJEEDO.KJPONBJGLLL;
		DLBEEGMHMLN = FAGMGGJEEDO.DLBEEGMHMLN;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		LKEEGJDMIOJ = FAGMGGJEEDO.LKEEGJDMIOJ.Clone();
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		DODMJKOCMNL = FAGMGGJEEDO.DODMJKOCMNL;
		PNFAMLODCCC = ((FAGMGGJEEDO.HHHDJJEHJAA != null) ? FAGMGGJEEDO.PNFAMLODCCC.Clone() : null);
		ANNPOJIIKJM = FAGMGGJEEDO.ANNPOJIIKJM;
		DLJBAHAPEPH = ((FAGMGGJEEDO.KMMMKBNPNAI != null) ? FAGMGGJEEDO.DLJBAHAPEPH.Clone() : null);
		ICNJCAACLLK = ((FAGMGGJEEDO.ENEAIHKJFCJ != null) ? FAGMGGJEEDO.ICNJCAACLLK.Clone() : null);
		FDCLACJBJDE = ((FAGMGGJEEDO.OPOIPPDNAAI != null) ? FAGMGGJEEDO.FDCLACJBJDE.Clone() : null);
		EIPBMPPCBML = FAGMGGJEEDO.EIPBMPPCBML;
	}

	[DebuggerNonUserCode]
	public APCNMHNNPCK()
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
		if (MONPJPOCBLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MONPJPOCBLD);
		}
		if (JFJMLFNJJIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFJMLFNJJIF);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		num += LKEEGJDMIOJ.CalculateSize(ACPDCLJFEAK);
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (MOLHGBDLGDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOLHGBDLGDJ);
		}
		if (HHHDJJEHJAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PNFAMLODCCC);
		}
		if (LJFAPBMNDPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJFAPBMNDPB);
		}
		if (KMMMKBNPNAI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLJBAHAPEPH);
		}
		if (ENEAIHKJFCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICNJCAACLLK);
		}
		if (OPOIPPDNAAI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDCLACJBJDE);
		}
		if (EIBCBJCHNMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIBCBJCHNMN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MONPJPOCBLD != 0)
		{
			num ^= MONPJPOCBLD.GetHashCode();
		}
		if (JFJMLFNJJIF != 0)
		{
			num ^= JFJMLFNJJIF.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		num ^= GEHGMPEGIGK.GetHashCode();
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (MOLHGBDLGDJ != 0)
		{
			num ^= MOLHGBDLGDJ.GetHashCode();
		}
		if (HHHDJJEHJAA != null)
		{
			num ^= PNFAMLODCCC.GetHashCode();
		}
		if (LJFAPBMNDPB != 0)
		{
			num ^= LJFAPBMNDPB.GetHashCode();
		}
		if (KMMMKBNPNAI != null)
		{
			num ^= DLJBAHAPEPH.GetHashCode();
		}
		if (ENEAIHKJFCJ != null)
		{
			num ^= ICNJCAACLLK.GetHashCode();
		}
		if (OPOIPPDNAAI != null)
		{
			num ^= FDCLACJBJDE.GetHashCode();
		}
		if (EIBCBJCHNMN.Length != 0)
		{
			num ^= EIBCBJCHNMN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
