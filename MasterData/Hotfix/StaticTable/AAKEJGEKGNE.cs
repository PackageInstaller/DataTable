using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AAKEJGEKGNE : FNJFJGIKAEC, IMessage<AAKEJGEKGNE>, IMessage, IEquatable<AAKEJGEKGNE>, IDeepCloneable<AAKEJGEKGNE>
{
	private static readonly MessageParser<AAKEJGEKGNE> MMNJJHHIGGP = new MessageParser<AAKEJGEKGNE>(() => new AAKEJGEKGNE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDFDBNDJAMA = 2;

	private uint AJKNLAIIMND;

	public const int PHANKOBDPID = 3;

	private uint KLBIBMJONMI;

	public const int OMNLKGPJJFL = 4;

	private string GCCIPMAMIAI = "";

	public const int IJCDNONAHIK = 5;

	private string OIOBHMJNBOD = "";

	public const int OGFCDKEMDIJ = 6;

	private string CNELILDLBFE = "";

	public const int KIFLBKPBPFK = 7;

	private string DIHABIHNDNF = "";

	public const int JEFOEAFEFNC = 8;

	private string OPKAAPGCKLD = "";

	[DebuggerNonUserCode]
	public static MessageParser<AAKEJGEKGNE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTypeIconReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PNJFNFMIEAA
	{
		get
		{
			return KLBIBMJONMI;
		}
		set
		{
			KLBIBMJONMI = value;
		}
	}

	[DebuggerNonUserCode]
	public string HDKLCLOHANB
	{
		get
		{
			return GCCIPMAMIAI;
		}
		set
		{
			GCCIPMAMIAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNBMIIKHALC
	{
		get
		{
			return OIOBHMJNBOD;
		}
		set
		{
			OIOBHMJNBOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GFOBEINDBIP
	{
		get
		{
			return CNELILDLBFE;
		}
		set
		{
			CNELILDLBFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BHHKDGLKAKG
	{
		get
		{
			return DIHABIHNDNF;
		}
		set
		{
			DIHABIHNDNF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BBNGAJEBFHD
	{
		get
		{
			return OPKAAPGCKLD;
		}
		set
		{
			OPKAAPGCKLD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOHNNDEHHJJ => NHGJFHDBOKM;

	public uint EJJAABKPMMN => PNJFNFMIEAA;

	public string OPGDGNOOOCH => HDKLCLOHANB;

	public string PMCLGKAOJCN => KNBMIIKHALC;

	public string KGEGBMIBGFD => GFOBEINDBIP;

	public string CHECKDADFPP => BHHKDGLKAKG;

	public string APOEHNJKFHL => BBNGAJEBFHD;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (PNJFNFMIEAA != 0)
		{
			num ^= PNJFNFMIEAA.GetHashCode();
		}
		if (HDKLCLOHANB.Length != 0)
		{
			num ^= HDKLCLOHANB.GetHashCode();
		}
		if (KNBMIIKHALC.Length != 0)
		{
			num ^= KNBMIIKHALC.GetHashCode();
		}
		if (GFOBEINDBIP.Length != 0)
		{
			num ^= GFOBEINDBIP.GetHashCode();
		}
		if (BHHKDGLKAKG.Length != 0)
		{
			num ^= BHHKDGLKAKG.GetHashCode();
		}
		if (BBNGAJEBFHD.Length != 0)
		{
			num ^= BBNGAJEBFHD.GetHashCode();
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
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (PNJFNFMIEAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PNJFNFMIEAA);
		}
		if (HDKLCLOHANB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HDKLCLOHANB);
		}
		if (KNBMIIKHALC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KNBMIIKHALC);
		}
		if (GFOBEINDBIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GFOBEINDBIP);
		}
		if (BHHKDGLKAKG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BHHKDGLKAKG);
		}
		if (BBNGAJEBFHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BBNGAJEBFHD);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AAKEJGEKGNE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAKEJGEKGNE);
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
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PNJFNFMIEAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				HDKLCLOHANB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KNBMIIKHALC = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GFOBEINDBIP = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				BHHKDGLKAKG = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				BBNGAJEBFHD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AAKEJGEKGNE Clone()
	{
		return new AAKEJGEKGNE(this);
	}

	[DebuggerNonUserCode]
	public AAKEJGEKGNE(AAKEJGEKGNE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		KLBIBMJONMI = FAGMGGJEEDO.KLBIBMJONMI;
		GCCIPMAMIAI = FAGMGGJEEDO.GCCIPMAMIAI;
		OIOBHMJNBOD = FAGMGGJEEDO.OIOBHMJNBOD;
		CNELILDLBFE = FAGMGGJEEDO.CNELILDLBFE;
		DIHABIHNDNF = FAGMGGJEEDO.DIHABIHNDNF;
		OPKAAPGCKLD = FAGMGGJEEDO.OPKAAPGCKLD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AAKEJGEKGNE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
			{
				NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
			}
			if (FAGMGGJEEDO.PNJFNFMIEAA != 0)
			{
				PNJFNFMIEAA = FAGMGGJEEDO.PNJFNFMIEAA;
			}
			if (FAGMGGJEEDO.HDKLCLOHANB.Length != 0)
			{
				HDKLCLOHANB = FAGMGGJEEDO.HDKLCLOHANB;
			}
			if (FAGMGGJEEDO.KNBMIIKHALC.Length != 0)
			{
				KNBMIIKHALC = FAGMGGJEEDO.KNBMIIKHALC;
			}
			if (FAGMGGJEEDO.GFOBEINDBIP.Length != 0)
			{
				GFOBEINDBIP = FAGMGGJEEDO.GFOBEINDBIP;
			}
			if (FAGMGGJEEDO.BHHKDGLKAKG.Length != 0)
			{
				BHHKDGLKAKG = FAGMGGJEEDO.BHHKDGLKAKG;
			}
			if (FAGMGGJEEDO.BBNGAJEBFHD.Length != 0)
			{
				BBNGAJEBFHD = FAGMGGJEEDO.BBNGAJEBFHD;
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (PNJFNFMIEAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNJFNFMIEAA);
		}
		if (HDKLCLOHANB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HDKLCLOHANB);
		}
		if (KNBMIIKHALC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNBMIIKHALC);
		}
		if (GFOBEINDBIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GFOBEINDBIP);
		}
		if (BHHKDGLKAKG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHHKDGLKAKG);
		}
		if (BBNGAJEBFHD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBNGAJEBFHD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AAKEJGEKGNE FAGMGGJEEDO)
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
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (PNJFNFMIEAA != FAGMGGJEEDO.PNJFNFMIEAA)
		{
			return false;
		}
		if (HDKLCLOHANB != FAGMGGJEEDO.HDKLCLOHANB)
		{
			return false;
		}
		if (KNBMIIKHALC != FAGMGGJEEDO.KNBMIIKHALC)
		{
			return false;
		}
		if (GFOBEINDBIP != FAGMGGJEEDO.GFOBEINDBIP)
		{
			return false;
		}
		if (BHHKDGLKAKG != FAGMGGJEEDO.BHHKDGLKAKG)
		{
			return false;
		}
		if (BBNGAJEBFHD != FAGMGGJEEDO.BBNGAJEBFHD)
		{
			return false;
		}
		return true;
	}
}
