using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AELHBFOHMIA : FNJFJGIKAEC, IMessage<AELHBFOHMIA>, IMessage, IEquatable<AELHBFOHMIA>, IDeepCloneable<AELHBFOHMIA>
{
	private static readonly MessageParser<AELHBFOHMIA> MMNJJHHIGGP = new MessageParser<AELHBFOHMIA>(() => new AELHBFOHMIA());

	public const int BIMHMMKKKCK = 1;

	private uint CJHNGMECLOM;

	public const int LABAOGOIFGG = 2;

	private uint KJFHEAHKAEK;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 4;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int NPICKMIDNAI = 5;

	private uint ILBLNLOADML;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int FNHIBJININH = 7;

	private uint LEICGPPKLDO;

	public const int OBIJNEEFBCA = 8;

	private long JOOMKMPGJND;

	[DebuggerNonUserCode]
	public static MessageParser<AELHBFOHMIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameProtocolMainReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IMEGLDFKOOA
	{
		get
		{
			return CJHNGMECLOM;
		}
		set
		{
			CJHNGMECLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFDDFEOEFNE
	{
		get
		{
			return KJFHEAHKAEK;
		}
		set
		{
			KJFHEAHKAEK = value;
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
	public uint NKFCKCIHLJD
	{
		get
		{
			return ILBLNLOADML;
		}
		set
		{
			ILBLNLOADML = value;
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
	public uint IFAJEGGBCIN
	{
		get
		{
			return LEICGPPKLDO;
		}
		set
		{
			LEICGPPKLDO = value;
		}
	}

	[DebuggerNonUserCode]
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	public uint BNFMHENLBAC => IMEGLDFKOOA;

	public uint DCANLPFNPMH => PFDDFEOEFNE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint LPHCCKHCJCC => NKFCKCIHLJD;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint PKOMOJECBMG => IFAJEGGBCIN;

	public long AONOBFFFPFK => EAFGFACGJOP;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AELHBFOHMIA);
	}

	public override long GetID()
	{
		return IMEGLDFKOOA;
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
				IMEGLDFKOOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PFDDFEOEFNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 40u:
				NKFCKCIHLJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				IFAJEGGBCIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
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
	public int CalculateSize()
	{
		int num = 0;
		if (IMEGLDFKOOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMEGLDFKOOA);
		}
		if (PFDDFEOEFNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFDDFEOEFNE);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (NKFCKCIHLJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFCKCIHLJD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IFAJEGGBCIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAJEGGBCIN);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AELHBFOHMIA(AELHBFOHMIA FAGMGGJEEDO)
		: this()
	{
		CJHNGMECLOM = FAGMGGJEEDO.CJHNGMECLOM;
		KJFHEAHKAEK = FAGMGGJEEDO.KJFHEAHKAEK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		ILBLNLOADML = FAGMGGJEEDO.ILBLNLOADML;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LEICGPPKLDO = FAGMGGJEEDO.LEICGPPKLDO;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AELHBFOHMIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IMEGLDFKOOA != 0)
		{
			IMEGLDFKOOA = FAGMGGJEEDO.IMEGLDFKOOA;
		}
		if (FAGMGGJEEDO.PFDDFEOEFNE != 0)
		{
			PFDDFEOEFNE = FAGMGGJEEDO.PFDDFEOEFNE;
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
		if (FAGMGGJEEDO.NKFCKCIHLJD != 0)
		{
			NKFCKCIHLJD = FAGMGGJEEDO.NKFCKCIHLJD;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.IFAJEGGBCIN != 0)
		{
			IFAJEGGBCIN = FAGMGGJEEDO.IFAJEGGBCIN;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IMEGLDFKOOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IMEGLDFKOOA);
		}
		if (PFDDFEOEFNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFDDFEOEFNE);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (NKFCKCIHLJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NKFCKCIHLJD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IFAJEGGBCIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IFAJEGGBCIN);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AELHBFOHMIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IMEGLDFKOOA != FAGMGGJEEDO.IMEGLDFKOOA)
		{
			return false;
		}
		if (PFDDFEOEFNE != FAGMGGJEEDO.PFDDFEOEFNE)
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
		if (NKFCKCIHLJD != FAGMGGJEEDO.NKFCKCIHLJD)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IFAJEGGBCIN != FAGMGGJEEDO.IFAJEGGBCIN)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AELHBFOHMIA Clone()
	{
		return new AELHBFOHMIA(this);
	}

	[DebuggerNonUserCode]
	public AELHBFOHMIA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IMEGLDFKOOA != 0)
		{
			num ^= IMEGLDFKOOA.GetHashCode();
		}
		if (PFDDFEOEFNE != 0)
		{
			num ^= PFDDFEOEFNE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (NKFCKCIHLJD != 0)
		{
			num ^= NKFCKCIHLJD.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IFAJEGGBCIN != 0)
		{
			num ^= IFAJEGGBCIN.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		return num;
	}
}
