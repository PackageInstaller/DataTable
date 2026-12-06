using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MIAIMAGMJID : FNJFJGIKAEC, IMessage<MIAIMAGMJID>, IMessage, IEquatable<MIAIMAGMJID>, IDeepCloneable<MIAIMAGMJID>
{
	private static readonly MessageParser<MIAIMAGMJID> MMNJJHHIGGP = new MessageParser<MIAIMAGMJID>(() => new MIAIMAGMJID());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int GCDPNIAGFDI = 4;

	private string OFPHJABODPE = "";

	public const int NJJKKGFHHHB = 5;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int EJBNJJJBCNN = 6;

	private uint CEBGBEEJJOD;

	public const int JDDGMCACINH = 7;

	private uint HFNPGBFPHLN;

	public const int NBFGKJIKNMN = 8;

	private bool OHLOCBFJNHA;

	public const int CCBOBJKIHAN = 9;

	private bool HMELEGPDAPJ;

	public const int HDNHGKJFNOL = 10;

	private uint PHJPKGBDBKD;

	public const int EDJPEIBPJBP = 11;

	private JPKBLHJDOAI PKOMGKEKBGB;

	[DebuggerNonUserCode]
	public static MessageParser<MIAIMAGMJID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerCardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEPGDNOECMM
	{
		get
		{
			return CEBGBEEJJOD;
		}
		set
		{
			CEBGBEEJJOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JNDKNLEHKDF
	{
		get
		{
			return HFNPGBFPHLN;
		}
		set
		{
			HFNPGBFPHLN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GLGAOEHNDPB
	{
		get
		{
			return OHLOCBFJNHA;
		}
		set
		{
			OHLOCBFJNHA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PGFBCNEONGP
	{
		get
		{
			return HMELEGPDAPJ;
		}
		set
		{
			HMELEGPDAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKCKMFIFDGD
	{
		get
		{
			return PHJPKGBDBKD;
		}
		set
		{
			PHJPKGBDBKD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BGLENAPENAE
	{
		get
		{
			return PKOMGKEKBGB;
		}
		set
		{
			PKOMGKEKBGB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public uint DJKLINDEHIN => FEPGDNOECMM;

	public uint KBGDPHJGCHI => JNDKNLEHKDF;

	public bool KOFHBELEBAE => GLGAOEHNDPB;

	public bool BDOACHPHOKE => PGFBCNEONGP;

	public uint PIBBACCGMAL => FKCKMFIFDGD;

	public JPKBLHJDOAI GFCMAHLLLCG => BGLENAPENAE;

	[DebuggerNonUserCode]
	public MIAIMAGMJID(MIAIMAGMJID FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		CEBGBEEJJOD = FAGMGGJEEDO.CEBGBEEJJOD;
		HFNPGBFPHLN = FAGMGGJEEDO.HFNPGBFPHLN;
		OHLOCBFJNHA = FAGMGGJEEDO.OHLOCBFJNHA;
		HMELEGPDAPJ = FAGMGGJEEDO.HMELEGPDAPJ;
		PHJPKGBDBKD = FAGMGGJEEDO.PHJPKGBDBKD;
		BGLENAPENAE = ((FAGMGGJEEDO.PKOMGKEKBGB != null) ? FAGMGGJEEDO.BGLENAPENAE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIAIMAGMJID FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
		{
			BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.FEPGDNOECMM != 0)
		{
			FEPGDNOECMM = FAGMGGJEEDO.FEPGDNOECMM;
		}
		if (FAGMGGJEEDO.JNDKNLEHKDF != 0)
		{
			JNDKNLEHKDF = FAGMGGJEEDO.JNDKNLEHKDF;
		}
		if (FAGMGGJEEDO.GLGAOEHNDPB)
		{
			GLGAOEHNDPB = FAGMGGJEEDO.GLGAOEHNDPB;
		}
		if (FAGMGGJEEDO.PGFBCNEONGP)
		{
			PGFBCNEONGP = FAGMGGJEEDO.PGFBCNEONGP;
		}
		if (FAGMGGJEEDO.FKCKMFIFDGD != 0)
		{
			FKCKMFIFDGD = FAGMGGJEEDO.FKCKMFIFDGD;
		}
		if (FAGMGGJEEDO.PKOMGKEKBGB != null)
		{
			if (PKOMGKEKBGB == null)
			{
				PKOMGKEKBGB = new JPKBLHJDOAI();
			}
			BGLENAPENAE.MergeFrom(FAGMGGJEEDO.BGLENAPENAE);
		}
	}

	[DebuggerNonUserCode]
	public MIAIMAGMJID Clone()
	{
		return new MIAIMAGMJID(this);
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
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (FEPGDNOECMM != 0)
		{
			num ^= FEPGDNOECMM.GetHashCode();
		}
		if (JNDKNLEHKDF != 0)
		{
			num ^= JNDKNLEHKDF.GetHashCode();
		}
		if (GLGAOEHNDPB)
		{
			num ^= GLGAOEHNDPB.GetHashCode();
		}
		if (PGFBCNEONGP)
		{
			num ^= PGFBCNEONGP.GetHashCode();
		}
		if (FKCKMFIFDGD != 0)
		{
			num ^= FKCKMFIFDGD.GetHashCode();
		}
		if (PKOMGKEKBGB != null)
		{
			num ^= BGLENAPENAE.GetHashCode();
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (FEPGDNOECMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FEPGDNOECMM);
		}
		if (JNDKNLEHKDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JNDKNLEHKDF);
		}
		if (GLGAOEHNDPB)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(GLGAOEHNDPB);
		}
		if (PGFBCNEONGP)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(PGFBCNEONGP);
		}
		if (FKCKMFIFDGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FKCKMFIFDGD);
		}
		if (PKOMGKEKBGB != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(BGLENAPENAE);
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (FEPGDNOECMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEPGDNOECMM);
		}
		if (JNDKNLEHKDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNDKNLEHKDF);
		}
		if (GLGAOEHNDPB)
		{
			num += 2;
		}
		if (PGFBCNEONGP)
		{
			num += 2;
		}
		if (FKCKMFIFDGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCKMFIFDGD);
		}
		if (PKOMGKEKBGB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BGLENAPENAE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 24u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 48u:
				FEPGDNOECMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JNDKNLEHKDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GLGAOEHNDPB = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				PGFBCNEONGP = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				FKCKMFIFDGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				if (PKOMGKEKBGB == null)
				{
					PKOMGKEKBGB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PKOMGKEKBGB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MIAIMAGMJID()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MIAIMAGMJID FAGMGGJEEDO)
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
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (FEPGDNOECMM != FAGMGGJEEDO.FEPGDNOECMM)
		{
			return false;
		}
		if (JNDKNLEHKDF != FAGMGGJEEDO.JNDKNLEHKDF)
		{
			return false;
		}
		if (GLGAOEHNDPB != FAGMGGJEEDO.GLGAOEHNDPB)
		{
			return false;
		}
		if (PGFBCNEONGP != FAGMGGJEEDO.PGFBCNEONGP)
		{
			return false;
		}
		if (FKCKMFIFDGD != FAGMGGJEEDO.FKCKMFIFDGD)
		{
			return false;
		}
		if (!object.Equals(BGLENAPENAE, FAGMGGJEEDO.BGLENAPENAE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIAIMAGMJID);
	}
}
