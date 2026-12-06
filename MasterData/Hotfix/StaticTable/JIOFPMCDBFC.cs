using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JIOFPMCDBFC : FNJFJGIKAEC, IMessage<JIOFPMCDBFC>, IMessage, IEquatable<JIOFPMCDBFC>, IDeepCloneable<JIOFPMCDBFC>
{
	private static readonly MessageParser<JIOFPMCDBFC> MMNJJHHIGGP = new MessageParser<JIOFPMCDBFC>(() => new JIOFPMCDBFC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MIOENIJNIGK = 2;

	private string BCHLBDDAAAK = "";

	public const int GMIJBHMMJPH = 3;

	private uint JCBGFDPAJJD;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int BPBMDKKIOGI = 5;

	private string KPDECIFLAIF = "";

	public const int KHJLDEGMBPK = 6;

	private uint NONADLJIBJH;

	public const int MBKDANLEPDK = 7;

	private uint GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public static MessageParser<JIOFPMCDBFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterAvgCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LOODGNLKIJB
	{
		get
		{
			return BCHLBDDAAAK;
		}
		set
		{
			BCHLBDDAAAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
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
	public string ELBLBLEOAMO
	{
		get
		{
			return KPDECIFLAIF;
		}
		set
		{
			KPDECIFLAIF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string ABIGFFAGJOP => LOODGNLKIJB;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string PGNDMJFOAJE => ELBLBLEOAMO;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public JIOFPMCDBFC()
	{
	}

	[DebuggerNonUserCode]
	public JIOFPMCDBFC(JIOFPMCDBFC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCHLBDDAAAK = FAGMGGJEEDO.BCHLBDDAAAK;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KPDECIFLAIF = FAGMGGJEEDO.KPDECIFLAIF;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
	}

	[DebuggerNonUserCode]
	public JIOFPMCDBFC Clone()
	{
		return new JIOFPMCDBFC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LOODGNLKIJB.Length != 0)
		{
			num ^= LOODGNLKIJB.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (ELBLBLEOAMO.Length != 0)
		{
			num ^= ELBLBLEOAMO.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIOFPMCDBFC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LOODGNLKIJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LOODGNLKIJB);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (ELBLBLEOAMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ELBLBLEOAMO);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JIOFPMCDBFC FAGMGGJEEDO)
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
		if (LOODGNLKIJB != FAGMGGJEEDO.LOODGNLKIJB)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (ELBLBLEOAMO != FAGMGGJEEDO.ELBLBLEOAMO)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return true;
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
		if (LOODGNLKIJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LOODGNLKIJB);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (ELBLBLEOAMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ELBLBLEOAMO);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIOFPMCDBFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LOODGNLKIJB.Length != 0)
		{
			LOODGNLKIJB = FAGMGGJEEDO.LOODGNLKIJB;
		}
		if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
		{
			DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.ELBLBLEOAMO.Length != 0)
		{
			ELBLBLEOAMO = FAGMGGJEEDO.ELBLBLEOAMO;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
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
				LOODGNLKIJB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				ELBLBLEOAMO = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
