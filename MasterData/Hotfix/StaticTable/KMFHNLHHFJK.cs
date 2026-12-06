using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KMFHNLHHFJK : FNJFJGIKAEC, IMessage<KMFHNLHHFJK>, IMessage, IEquatable<KMFHNLHHFJK>, IDeepCloneable<KMFHNLHHFJK>
{
	private static readonly MessageParser<KMFHNLHHFJK> MMNJJHHIGGP = new MessageParser<KMFHNLHHFJK>(() => new KMFHNLHHFJK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int MJBPGLNIDBN = 4;

	private string BNDDDMMHJMO = "";

	public const int NJJKKGFHHHB = 5;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int EJBNJJJBCNN = 6;

	private bool CEBGBEEJJOD;

	public const int BNBJPNEDLKD = 7;

	private bool DNLPJJOMKAB;

	public const int FHFFKACOPEI = 8;

	private string JJNIFALOBBE = "";

	public const int DHPKLMFGHHO = 9;

	private string POHEMMIEJKH = "";

	[DebuggerNonUserCode]
	public static MessageParser<KMFHNLHHFJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsKillEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PFGOIOFMADL
	{
		get
		{
			return BNDDDMMHJMO;
		}
		set
		{
			BNDDDMMHJMO = ProtoPreconditions.CheckNotNull(value, "value");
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
	public bool FEPGDNOECMM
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
	public bool HPIFEMHEEMJ
	{
		get
		{
			return DNLPJJOMKAB;
		}
		set
		{
			DNLPJJOMKAB = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHKPNICICFJ
	{
		get
		{
			return JJNIFALOBBE;
		}
		set
		{
			JJNIFALOBBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LHCLOPBKFLN
	{
		get
		{
			return POHEMMIEJKH;
		}
		set
		{
			POHEMMIEJKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string HKFPGJNHKPJ => PFGOIOFMADL;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public bool DJKLINDEHIN => FEPGDNOECMM;

	public bool BGCNNINBNOJ => HPIFEMHEEMJ;

	public string MLBCNIFLDOB => BHKPNICICFJ;

	public string PMGNHJPHHKA => LHCLOPBKFLN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KMFHNLHHFJK(KMFHNLHHFJK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		BNDDDMMHJMO = FAGMGGJEEDO.BNDDDMMHJMO;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		CEBGBEEJJOD = FAGMGGJEEDO.CEBGBEEJJOD;
		DNLPJJOMKAB = FAGMGGJEEDO.DNLPJJOMKAB;
		JJNIFALOBBE = FAGMGGJEEDO.JJNIFALOBBE;
		POHEMMIEJKH = FAGMGGJEEDO.POHEMMIEJKH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMFHNLHHFJK);
	}

	[DebuggerNonUserCode]
	public KMFHNLHHFJK Clone()
	{
		return new KMFHNLHHFJK(this);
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
		if (PFGOIOFMADL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PFGOIOFMADL);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (FEPGDNOECMM)
		{
			num += 2;
		}
		if (HPIFEMHEEMJ)
		{
			num += 2;
		}
		if (BHKPNICICFJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHKPNICICFJ);
		}
		if (LHCLOPBKFLN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHCLOPBKFLN);
		}
		return num;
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
				PFGOIOFMADL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 48u:
				FEPGDNOECMM = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				HPIFEMHEEMJ = NJLELAOLJLP.ReadBool();
				break;
			case 66u:
				BHKPNICICFJ = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				LHCLOPBKFLN = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (PFGOIOFMADL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PFGOIOFMADL);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (FEPGDNOECMM)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(FEPGDNOECMM);
		}
		if (HPIFEMHEEMJ)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(HPIFEMHEEMJ);
		}
		if (BHKPNICICFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BHKPNICICFJ);
		}
		if (LHCLOPBKFLN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(LHCLOPBKFLN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KMFHNLHHFJK FAGMGGJEEDO)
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
		if (PFGOIOFMADL != FAGMGGJEEDO.PFGOIOFMADL)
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
		if (HPIFEMHEEMJ != FAGMGGJEEDO.HPIFEMHEEMJ)
		{
			return false;
		}
		if (BHKPNICICFJ != FAGMGGJEEDO.BHKPNICICFJ)
		{
			return false;
		}
		if (LHCLOPBKFLN != FAGMGGJEEDO.LHCLOPBKFLN)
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
	public void MergeFrom(KMFHNLHHFJK FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.PFGOIOFMADL.Length != 0)
		{
			PFGOIOFMADL = FAGMGGJEEDO.PFGOIOFMADL;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.FEPGDNOECMM)
		{
			FEPGDNOECMM = FAGMGGJEEDO.FEPGDNOECMM;
		}
		if (FAGMGGJEEDO.HPIFEMHEEMJ)
		{
			HPIFEMHEEMJ = FAGMGGJEEDO.HPIFEMHEEMJ;
		}
		if (FAGMGGJEEDO.BHKPNICICFJ.Length != 0)
		{
			BHKPNICICFJ = FAGMGGJEEDO.BHKPNICICFJ;
		}
		if (FAGMGGJEEDO.LHCLOPBKFLN.Length != 0)
		{
			LHCLOPBKFLN = FAGMGGJEEDO.LHCLOPBKFLN;
		}
	}

	[DebuggerNonUserCode]
	public KMFHNLHHFJK()
	{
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
		if (PFGOIOFMADL.Length != 0)
		{
			num ^= PFGOIOFMADL.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (FEPGDNOECMM)
		{
			num ^= FEPGDNOECMM.GetHashCode();
		}
		if (HPIFEMHEEMJ)
		{
			num ^= HPIFEMHEEMJ.GetHashCode();
		}
		if (BHKPNICICFJ.Length != 0)
		{
			num ^= BHKPNICICFJ.GetHashCode();
		}
		if (LHCLOPBKFLN.Length != 0)
		{
			num ^= LHCLOPBKFLN.GetHashCode();
		}
		return num;
	}
}
