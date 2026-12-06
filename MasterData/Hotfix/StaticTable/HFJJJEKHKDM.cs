using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HFJJJEKHKDM : FNJFJGIKAEC, IMessage<HFJJJEKHKDM>, IMessage, IEquatable<HFJJJEKHKDM>, IDeepCloneable<HFJJJEKHKDM>
{
	private static readonly MessageParser<HFJJJEKHKDM> MMNJJHHIGGP = new MessageParser<HFJJJEKHKDM>(() => new HFJJJEKHKDM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int JJPCGMOCPEN = 4;

	private string HHBILMIFPBH = "";

	public const int OEJGECFMCOE = 5;

	private uint ACOGPALPAFG;

	public const int NJMCGNPHPEB = 6;

	private string GFMHBNCAEHB = "";

	public const int CDCIICGFHAC = 7;

	private uint FLKBLCADFFD;

	[DebuggerNonUserCode]
	public static MessageParser<HFJJJEKHKDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameHocoldReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PBOAIIHLMIN
	{
		get
		{
			return ACOGPALPAFG;
		}
		set
		{
			ACOGPALPAFG = value;
		}
	}

	[DebuggerNonUserCode]
	public string JHIGLKHHPCI
	{
		get
		{
			return GFMHBNCAEHB;
		}
		set
		{
			GFMHBNCAEHB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ACCKFBHMHNN
	{
		get
		{
			return FLKBLCADFFD;
		}
		set
		{
			FLKBLCADFFD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public uint OLHOLPKHIEI => PBOAIIHLMIN;

	public string AFFOJMAEIAG => JHIGLKHHPCI;

	public uint OLAFMNFHOMM => ACCKFBHMHNN;

	[DebuggerNonUserCode]
	public void MergeFrom(HFJJJEKHKDM FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
		{
			PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
		}
		if (FAGMGGJEEDO.PBOAIIHLMIN != 0)
		{
			PBOAIIHLMIN = FAGMGGJEEDO.PBOAIIHLMIN;
		}
		if (FAGMGGJEEDO.JHIGLKHHPCI.Length != 0)
		{
			JHIGLKHHPCI = FAGMGGJEEDO.JHIGLKHHPCI;
		}
		if (FAGMGGJEEDO.ACCKFBHMHNN != 0)
		{
			ACCKFBHMHNN = FAGMGGJEEDO.ACCKFBHMHNN;
		}
	}

	[DebuggerNonUserCode]
	public HFJJJEKHKDM()
	{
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
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (PBOAIIHLMIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PBOAIIHLMIN);
		}
		if (JHIGLKHHPCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JHIGLKHHPCI);
		}
		if (ACCKFBHMHNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ACCKFBHMHNN);
		}
	}

	[DebuggerNonUserCode]
	public HFJJJEKHKDM Clone()
	{
		return new HFJJJEKHKDM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(HFJJJEKHKDM FAGMGGJEEDO)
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
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (PBOAIIHLMIN != FAGMGGJEEDO.PBOAIIHLMIN)
		{
			return false;
		}
		if (JHIGLKHHPCI != FAGMGGJEEDO.JHIGLKHHPCI)
		{
			return false;
		}
		if (ACCKFBHMHNN != FAGMGGJEEDO.ACCKFBHMHNN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFJJJEKHKDM);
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
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (PBOAIIHLMIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBOAIIHLMIN);
		}
		if (JHIGLKHHPCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHIGLKHHPCI);
		}
		if (ACCKFBHMHNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACCKFBHMHNN);
		}
		return num;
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
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				PBOAIIHLMIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				JHIGLKHHPCI = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				ACCKFBHMHNN = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (PBOAIIHLMIN != 0)
		{
			num ^= PBOAIIHLMIN.GetHashCode();
		}
		if (JHIGLKHHPCI.Length != 0)
		{
			num ^= JHIGLKHHPCI.GetHashCode();
		}
		if (ACCKFBHMHNN != 0)
		{
			num ^= ACCKFBHMHNN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HFJJJEKHKDM(HFJJJEKHKDM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		ACOGPALPAFG = FAGMGGJEEDO.ACOGPALPAFG;
		GFMHBNCAEHB = FAGMGGJEEDO.GFMHBNCAEHB;
		FLKBLCADFFD = FAGMGGJEEDO.FLKBLCADFFD;
	}
}
