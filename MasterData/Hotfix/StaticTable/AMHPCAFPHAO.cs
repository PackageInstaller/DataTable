using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AMHPCAFPHAO : FNJFJGIKAEC, IMessage<AMHPCAFPHAO>, IMessage, IEquatable<AMHPCAFPHAO>, IDeepCloneable<AMHPCAFPHAO>
{
	private static readonly MessageParser<AMHPCAFPHAO> MMNJJHHIGGP = new MessageParser<AMHPCAFPHAO>(() => new AMHPCAFPHAO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KPMBJKLFGGH = 2;

	private uint PGKNIHHGDNM;

	public const int ODMLCPHIJOB = 3;

	private uint GBKLACOMLBN;

	public const int CCBNAFCODNB = 4;

	private uint EAGHOAJIIFB;

	public const int DEPLMFEJPIN = 5;

	private string JIIJEHJOACL = "";

	public const int PGBEPHMLAHB = 6;

	private uint GCOPAPDHFMH;

	public const int NNIACEFCOFE = 7;

	private string IPCJOKIAEFJ = "";

	public const int BBICGJAEEOJ = 8;

	private uint OOPCICFBGLO;

	public const int GGOECJMOCLC = 9;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OIOIAIJKDPD = 10;

	private uint PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public static MessageParser<AMHPCAFPHAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimTaskConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HIKPHFILANM
	{
		get
		{
			return PGKNIHHGDNM;
		}
		set
		{
			PGKNIHHGDNM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBJCGLDIBON
	{
		get
		{
			return GBKLACOMLBN;
		}
		set
		{
			GBKLACOMLBN = value;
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
	public string EAIHBDNBJDF
	{
		get
		{
			return JIIJEHJOACL;
		}
		set
		{
			JIIJEHJOACL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DOFBDHPABJD
	{
		get
		{
			return GCOPAPDHFMH;
		}
		set
		{
			GCOPAPDHFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JFALKJFCCDE
	{
		get
		{
			return IPCJOKIAEFJ;
		}
		set
		{
			IPCJOKIAEFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OCJHLDHJBDC
	{
		get
		{
			return OOPCICFBGLO;
		}
		set
		{
			OOPCICFBGLO = value;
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
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MGHKMHMLGNG => HIKPHFILANM;

	public uint NNOIDBNBAEH => GBJCGLDIBON;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public string LOBIOAGBILB => EAIHBDNBJDF;

	public uint LGKIOPEAFFL => DOFBDHPABJD;

	public string EKONGNFEAPF => JFALKJFCCDE;

	public uint OLLHGAKAMBF => OCJHLDHJBDC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint KOKKEMABOMA => HFECNFHCGGM;

	[DebuggerNonUserCode]
	public AMHPCAFPHAO()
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
		if (HIKPHFILANM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIKPHFILANM);
		}
		if (GBJCGLDIBON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBJCGLDIBON);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (EAIHBDNBJDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EAIHBDNBJDF);
		}
		if (DOFBDHPABJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOFBDHPABJD);
		}
		if (JFALKJFCCDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFALKJFCCDE);
		}
		if (OCJHLDHJBDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCJHLDHJBDC);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AMHPCAFPHAO(AMHPCAFPHAO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PGKNIHHGDNM = FAGMGGJEEDO.PGKNIHHGDNM;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		JIIJEHJOACL = FAGMGGJEEDO.JIIJEHJOACL;
		GCOPAPDHFMH = FAGMGGJEEDO.GCOPAPDHFMH;
		IPCJOKIAEFJ = FAGMGGJEEDO.IPCJOKIAEFJ;
		OOPCICFBGLO = FAGMGGJEEDO.OOPCICFBGLO;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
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
				HIKPHFILANM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GBJCGLDIBON = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				EAIHBDNBJDF = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DOFBDHPABJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				JFALKJFCCDE = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				OCJHLDHJBDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 80u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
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
	public bool Equals(AMHPCAFPHAO FAGMGGJEEDO)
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
		if (HIKPHFILANM != FAGMGGJEEDO.HIKPHFILANM)
		{
			return false;
		}
		if (GBJCGLDIBON != FAGMGGJEEDO.GBJCGLDIBON)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (EAIHBDNBJDF != FAGMGGJEEDO.EAIHBDNBJDF)
		{
			return false;
		}
		if (DOFBDHPABJD != FAGMGGJEEDO.DOFBDHPABJD)
		{
			return false;
		}
		if (JFALKJFCCDE != FAGMGGJEEDO.JFALKJFCCDE)
		{
			return false;
		}
		if (OCJHLDHJBDC != FAGMGGJEEDO.OCJHLDHJBDC)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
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
		return Equals(FAGMGGJEEDO as AMHPCAFPHAO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMHPCAFPHAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HIKPHFILANM != 0)
		{
			HIKPHFILANM = FAGMGGJEEDO.HIKPHFILANM;
		}
		if (FAGMGGJEEDO.GBJCGLDIBON != 0)
		{
			GBJCGLDIBON = FAGMGGJEEDO.GBJCGLDIBON;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.EAIHBDNBJDF.Length != 0)
		{
			EAIHBDNBJDF = FAGMGGJEEDO.EAIHBDNBJDF;
		}
		if (FAGMGGJEEDO.DOFBDHPABJD != 0)
		{
			DOFBDHPABJD = FAGMGGJEEDO.DOFBDHPABJD;
		}
		if (FAGMGGJEEDO.JFALKJFCCDE.Length != 0)
		{
			JFALKJFCCDE = FAGMGGJEEDO.JFALKJFCCDE;
		}
		if (FAGMGGJEEDO.OCJHLDHJBDC != 0)
		{
			OCJHLDHJBDC = FAGMGGJEEDO.OCJHLDHJBDC;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
	}

	[DebuggerNonUserCode]
	public AMHPCAFPHAO Clone()
	{
		return new AMHPCAFPHAO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HIKPHFILANM != 0)
		{
			num ^= HIKPHFILANM.GetHashCode();
		}
		if (GBJCGLDIBON != 0)
		{
			num ^= GBJCGLDIBON.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (EAIHBDNBJDF.Length != 0)
		{
			num ^= EAIHBDNBJDF.GetHashCode();
		}
		if (DOFBDHPABJD != 0)
		{
			num ^= DOFBDHPABJD.GetHashCode();
		}
		if (JFALKJFCCDE.Length != 0)
		{
			num ^= JFALKJFCCDE.GetHashCode();
		}
		if (OCJHLDHJBDC != 0)
		{
			num ^= OCJHLDHJBDC.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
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
		if (HIKPHFILANM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HIKPHFILANM);
		}
		if (GBJCGLDIBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GBJCGLDIBON);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (EAIHBDNBJDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(EAIHBDNBJDF);
		}
		if (DOFBDHPABJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DOFBDHPABJD);
		}
		if (JFALKJFCCDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JFALKJFCCDE);
		}
		if (OCJHLDHJBDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OCJHLDHJBDC);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
	}
}
