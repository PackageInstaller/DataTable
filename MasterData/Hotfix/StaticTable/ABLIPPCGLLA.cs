using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ABLIPPCGLLA : FNJFJGIKAEC, IMessage<ABLIPPCGLLA>, IMessage, IEquatable<ABLIPPCGLLA>, IDeepCloneable<ABLIPPCGLLA>
{
	private static readonly MessageParser<ABLIPPCGLLA> MMNJJHHIGGP = new MessageParser<ABLIPPCGLLA>(() => new ABLIPPCGLLA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PDIACCOECLD = 4;

	private string EKGCKLMOPGM = "";

	public const int HAMPKKNEJJN = 5;

	private string NBKKGNIBEBF = "";

	public const int JCBJNPOBPMP = 6;

	private static readonly FieldCodec<int> DDGCPHHOEEB = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> FPDOHAAEACJ = new RepeatedField<int>();

	public const int NPPDDGAOAMF = 7;

	private string CGEIGLLJIFB = "";

	public const int EOHEDGBLBHD = 8;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MHFOOOMLNEE = 9;

	private JPKBLHJDOAI OELFEJLCEMO;

	public const int EBNPCBKJACK = 10;

	private string LPIKAIPAMBN = "";

	public const int OLODCEAEPEL = 11;

	private JPKBLHJDOAI JAFJGLEGKNK;

	public const int NIEKAADMDDK = 12;

	private double JPIFFBEIPIB;

	public const int AFNICOJLGEH = 13;

	private uint LKNDGNBKFLE;

	public const int HOOFDPHCPOH = 14;

	private uint KCJKBIDAMEB;

	[DebuggerNonUserCode]
	public static MessageParser<ABLIPPCGLLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialoguePageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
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
	public string FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FOBAMNDJMAL
	{
		get
		{
			return NBKKGNIBEBF;
		}
		set
		{
			NBKKGNIBEBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> JINKPGKGOIF => FPDOHAAEACJ;

	[DebuggerNonUserCode]
	public string GLFBAIJINDF
	{
		get
		{
			return CGEIGLLJIFB;
		}
		set
		{
			CGEIGLLJIFB = ProtoPreconditions.CheckNotNull(value, "value");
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
	public JPKBLHJDOAI MCGAKGFHJEA
	{
		get
		{
			return OELFEJLCEMO;
		}
		set
		{
			OELFEJLCEMO = value;
		}
	}

	[DebuggerNonUserCode]
	public string GJMAMLHBFCK
	{
		get
		{
			return LPIKAIPAMBN;
		}
		set
		{
			LPIKAIPAMBN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLPBGMJNNC
	{
		get
		{
			return JAFJGLEGKNK;
		}
		set
		{
			JAFJGLEGKNK = value;
		}
	}

	[DebuggerNonUserCode]
	public double MHNLELMDLHI
	{
		get
		{
			return JPIFFBEIPIB;
		}
		set
		{
			JPIFFBEIPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MAFCOOCCNNC
	{
		get
		{
			return LKNDGNBKFLE;
		}
		set
		{
			LKNDGNBKFLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PNPHHKNBBDD
	{
		get
		{
			return KCJKBIDAMEB;
		}
		set
		{
			KCJKBIDAMEB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string AFMGAJCPLGL => FJFJHNBDGDA;

	public string BFLKPIDPGFC => FOBAMNDJMAL;

	public RepeatedField<int> DPPLNGGEECB => JINKPGKGOIF;

	public string JPIBOGGPEGP => GLFBAIJINDF;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI OOCDACDOOPE => MCGAKGFHJEA;

	public string OFGNFFHEDMM => GJMAMLHBFCK;

	public JPKBLHJDOAI KEFEAENICCH => GOLPBGMJNNC;

	public double LDFDKFBCNIF => MHNLELMDLHI;

	public uint JEILHDJCGGP => MAFCOOCCNNC;

	public uint CCKNHHLEHHK => PNPHHKNBBDD;

	[DebuggerNonUserCode]
	public ABLIPPCGLLA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ABLIPPCGLLA FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (FJFJHNBDGDA != FAGMGGJEEDO.FJFJHNBDGDA)
		{
			return false;
		}
		if (FOBAMNDJMAL != FAGMGGJEEDO.FOBAMNDJMAL)
		{
			return false;
		}
		if (!FPDOHAAEACJ.Equals(FAGMGGJEEDO.FPDOHAAEACJ))
		{
			return false;
		}
		if (GLFBAIJINDF != FAGMGGJEEDO.GLFBAIJINDF)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(MCGAKGFHJEA, FAGMGGJEEDO.MCGAKGFHJEA))
		{
			return false;
		}
		if (GJMAMLHBFCK != FAGMGGJEEDO.GJMAMLHBFCK)
		{
			return false;
		}
		if (!object.Equals(GOLPBGMJNNC, FAGMGGJEEDO.GOLPBGMJNNC))
		{
			return false;
		}
		if (MHNLELMDLHI != FAGMGGJEEDO.MHNLELMDLHI)
		{
			return false;
		}
		if (MAFCOOCCNNC != FAGMGGJEEDO.MAFCOOCCNNC)
		{
			return false;
		}
		if (PNPHHKNBBDD != FAGMGGJEEDO.PNPHHKNBBDD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ABLIPPCGLLA Clone()
	{
		return new ABLIPPCGLLA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FOBAMNDJMAL);
		}
		num += FPDOHAAEACJ.CalculateSize(DDGCPHHOEEB);
		if (GLFBAIJINDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GLFBAIJINDF);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCGAKGFHJEA);
		}
		if (GJMAMLHBFCK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GJMAMLHBFCK);
		}
		if (JAFJGLEGKNK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLPBGMJNNC);
		}
		if (MHNLELMDLHI != 0.0)
		{
			num += 9;
		}
		if (MAFCOOCCNNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAFCOOCCNNC);
		}
		if (PNPHHKNBBDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNPHHKNBBDD);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABLIPPCGLLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.FJFJHNBDGDA.Length != 0)
		{
			FJFJHNBDGDA = FAGMGGJEEDO.FJFJHNBDGDA;
		}
		if (FAGMGGJEEDO.FOBAMNDJMAL.Length != 0)
		{
			FOBAMNDJMAL = FAGMGGJEEDO.FOBAMNDJMAL;
		}
		FPDOHAAEACJ.Add(FAGMGGJEEDO.FPDOHAAEACJ);
		if (FAGMGGJEEDO.GLFBAIJINDF.Length != 0)
		{
			GLFBAIJINDF = FAGMGGJEEDO.GLFBAIJINDF;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.OELFEJLCEMO != null)
		{
			if (OELFEJLCEMO == null)
			{
				OELFEJLCEMO = new JPKBLHJDOAI();
			}
			MCGAKGFHJEA.MergeFrom(FAGMGGJEEDO.MCGAKGFHJEA);
		}
		if (FAGMGGJEEDO.GJMAMLHBFCK.Length != 0)
		{
			GJMAMLHBFCK = FAGMGGJEEDO.GJMAMLHBFCK;
		}
		if (FAGMGGJEEDO.JAFJGLEGKNK != null)
		{
			if (JAFJGLEGKNK == null)
			{
				JAFJGLEGKNK = new JPKBLHJDOAI();
			}
			GOLPBGMJNNC.MergeFrom(FAGMGGJEEDO.GOLPBGMJNNC);
		}
		if (FAGMGGJEEDO.MHNLELMDLHI != 0.0)
		{
			MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
		}
		if (FAGMGGJEEDO.MAFCOOCCNNC != 0)
		{
			MAFCOOCCNNC = FAGMGGJEEDO.MAFCOOCCNNC;
		}
		if (FAGMGGJEEDO.PNPHHKNBBDD != 0)
		{
			PNPHHKNBBDD = FAGMGGJEEDO.PNPHHKNBBDD;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			num ^= FOBAMNDJMAL.GetHashCode();
		}
		num ^= FPDOHAAEACJ.GetHashCode();
		if (GLFBAIJINDF.Length != 0)
		{
			num ^= GLFBAIJINDF.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (OELFEJLCEMO != null)
		{
			num ^= MCGAKGFHJEA.GetHashCode();
		}
		if (GJMAMLHBFCK.Length != 0)
		{
			num ^= GJMAMLHBFCK.GetHashCode();
		}
		if (JAFJGLEGKNK != null)
		{
			num ^= GOLPBGMJNNC.GetHashCode();
		}
		if (MHNLELMDLHI != 0.0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		if (MAFCOOCCNNC != 0)
		{
			num ^= MAFCOOCCNNC.GetHashCode();
		}
		if (PNPHHKNBBDD != 0)
		{
			num ^= PNPHHKNBBDD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FJFJHNBDGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FJFJHNBDGDA);
		}
		if (FOBAMNDJMAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FOBAMNDJMAL);
		}
		FPDOHAAEACJ.WriteTo(PIDKCNDGKEF, DDGCPHHOEEB);
		if (GLFBAIJINDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GLFBAIJINDF);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (OELFEJLCEMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MCGAKGFHJEA);
		}
		if (GJMAMLHBFCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(GJMAMLHBFCK);
		}
		if (JAFJGLEGKNK != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(GOLPBGMJNNC);
		}
		if (MHNLELMDLHI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(MHNLELMDLHI);
		}
		if (MAFCOOCCNNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MAFCOOCCNNC);
		}
		if (PNPHHKNBBDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(PNPHHKNBBDD);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ABLIPPCGLLA(ABLIPPCGLLA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EKGCKLMOPGM = FAGMGGJEEDO.EKGCKLMOPGM;
		NBKKGNIBEBF = FAGMGGJEEDO.NBKKGNIBEBF;
		FPDOHAAEACJ = FAGMGGJEEDO.FPDOHAAEACJ.Clone();
		CGEIGLLJIFB = FAGMGGJEEDO.CGEIGLLJIFB;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		MCGAKGFHJEA = ((FAGMGGJEEDO.OELFEJLCEMO != null) ? FAGMGGJEEDO.MCGAKGFHJEA.Clone() : null);
		LPIKAIPAMBN = FAGMGGJEEDO.LPIKAIPAMBN;
		GOLPBGMJNNC = ((FAGMGGJEEDO.JAFJGLEGKNK != null) ? FAGMGGJEEDO.GOLPBGMJNNC.Clone() : null);
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
		LKNDGNBKFLE = FAGMGGJEEDO.LKNDGNBKFLE;
		KCJKBIDAMEB = FAGMGGJEEDO.KCJKBIDAMEB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABLIPPCGLLA);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				FJFJHNBDGDA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				FOBAMNDJMAL = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				FPDOHAAEACJ.AddEntriesFrom(NJLELAOLJLP, DDGCPHHOEEB);
				break;
			case 58u:
				GLFBAIJINDF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 74u:
				if (OELFEJLCEMO == null)
				{
					OELFEJLCEMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OELFEJLCEMO);
				break;
			case 82u:
				GJMAMLHBFCK = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				if (JAFJGLEGKNK == null)
				{
					JAFJGLEGKNK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JAFJGLEGKNK);
				break;
			case 97u:
				MHNLELMDLHI = NJLELAOLJLP.ReadDouble();
				break;
			case 104u:
				MAFCOOCCNNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				PNPHHKNBBDD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
