using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JJHMEBFPNOK : FNJFJGIKAEC, IMessage<JJHMEBFPNOK>, IMessage, IEquatable<JJHMEBFPNOK>, IDeepCloneable<JJHMEBFPNOK>
{
	private static readonly MessageParser<JJHMEBFPNOK> MMNJJHHIGGP = new MessageParser<JJHMEBFPNOK>(() => new JJHMEBFPNOK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int NKJLCLAFJMB = 3;

	private JPKBLHJDOAI IKECKNMOMCF;

	public const int BIDHOFEDPLE = 4;

	private JPKBLHJDOAI OFONOPCFBCJ;

	public const int NGPAJKKGMKN = 5;

	private uint PAAAFDCHCJJ;

	public const int CCBNAFCODNB = 6;

	private uint EAGHOAJIIFB;

	public const int FDFKBHBOOIE = 7;

	private uint AHHNGKPIILF;

	public const int IHPJDPDIFGB = 8;

	private uint AAGPNGKMPBO;

	public const int CFBOEOOGLMF = 9;

	private string IKCBNNCKBJH = "";

	public const int NPODNEFOMGB = 10;

	private uint AHGAKKMJBJB;

	[DebuggerNonUserCode]
	public static MessageParser<JJHMEBFPNOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI KHMILGGGDLF
	{
		get
		{
			return IKECKNMOMCF;
		}
		set
		{
			IKECKNMOMCF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMGEIDFHJIO
	{
		get
		{
			return OFONOPCFBCJ;
		}
		set
		{
			OFONOPCFBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKFPPADFNOP
	{
		get
		{
			return PAAAFDCHCJJ;
		}
		set
		{
			PAAAFDCHCJJ = value;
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
	public uint MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OEGLFLBOHCK
	{
		get
		{
			return AAGPNGKMPBO;
		}
		set
		{
			AAGPNGKMPBO = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMNCAONOHJD
	{
		get
		{
			return IKCBNNCKBJH;
		}
		set
		{
			IKCBNNCKBJH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OEMDCMFAGOO
	{
		get
		{
			return AHGAKKMJBJB;
		}
		set
		{
			AHGAKKMJBJB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI KHPIPKEKHGN => KHMILGGGDLF;

	public JPKBLHJDOAI JCCADHNHNNC => OMGEIDFHJIO;

	public uint KGGMGNODPBD => FKFPPADFNOP;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint OFOHIJMODGN => MNLPMGLNLEE;

	public uint IAIAJBNBBGK => OEGLFLBOHCK;

	public string IANJGCCPFIJ => BMNCAONOHJD;

	public uint HLBKNEFOKEN => OEMDCMFAGOO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJHMEBFPNOK);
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
		if (IKECKNMOMCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KHMILGGGDLF);
		}
		if (OFONOPCFBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMGEIDFHJIO);
		}
		if (FKFPPADFNOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FKFPPADFNOP);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (MNLPMGLNLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MNLPMGLNLEE);
		}
		if (OEGLFLBOHCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OEGLFLBOHCK);
		}
		if (BMNCAONOHJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(BMNCAONOHJD);
		}
		if (OEMDCMFAGOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OEMDCMFAGOO);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JJHMEBFPNOK FAGMGGJEEDO)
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
		if (!object.Equals(KHMILGGGDLF, FAGMGGJEEDO.KHMILGGGDLF))
		{
			return false;
		}
		if (!object.Equals(OMGEIDFHJIO, FAGMGGJEEDO.OMGEIDFHJIO))
		{
			return false;
		}
		if (FKFPPADFNOP != FAGMGGJEEDO.FKFPPADFNOP)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (MNLPMGLNLEE != FAGMGGJEEDO.MNLPMGLNLEE)
		{
			return false;
		}
		if (OEGLFLBOHCK != FAGMGGJEEDO.OEGLFLBOHCK)
		{
			return false;
		}
		if (BMNCAONOHJD != FAGMGGJEEDO.BMNCAONOHJD)
		{
			return false;
		}
		if (OEMDCMFAGOO != FAGMGGJEEDO.OEMDCMFAGOO)
		{
			return false;
		}
		return true;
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
		if (IKECKNMOMCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHMILGGGDLF);
		}
		if (OFONOPCFBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMGEIDFHJIO);
		}
		if (FKFPPADFNOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKFPPADFNOP);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (MNLPMGLNLEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNLPMGLNLEE);
		}
		if (OEGLFLBOHCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEGLFLBOHCK);
		}
		if (BMNCAONOHJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMNCAONOHJD);
		}
		if (OEMDCMFAGOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEMDCMFAGOO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JJHMEBFPNOK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JJHMEBFPNOK Clone()
	{
		return new JJHMEBFPNOK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJHMEBFPNOK FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IKECKNMOMCF != null)
		{
			if (IKECKNMOMCF == null)
			{
				IKECKNMOMCF = new JPKBLHJDOAI();
			}
			KHMILGGGDLF.MergeFrom(FAGMGGJEEDO.KHMILGGGDLF);
		}
		if (FAGMGGJEEDO.OFONOPCFBCJ != null)
		{
			if (OFONOPCFBCJ == null)
			{
				OFONOPCFBCJ = new JPKBLHJDOAI();
			}
			OMGEIDFHJIO.MergeFrom(FAGMGGJEEDO.OMGEIDFHJIO);
		}
		if (FAGMGGJEEDO.FKFPPADFNOP != 0)
		{
			FKFPPADFNOP = FAGMGGJEEDO.FKFPPADFNOP;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.MNLPMGLNLEE != 0)
		{
			MNLPMGLNLEE = FAGMGGJEEDO.MNLPMGLNLEE;
		}
		if (FAGMGGJEEDO.OEGLFLBOHCK != 0)
		{
			OEGLFLBOHCK = FAGMGGJEEDO.OEGLFLBOHCK;
		}
		if (FAGMGGJEEDO.BMNCAONOHJD.Length != 0)
		{
			BMNCAONOHJD = FAGMGGJEEDO.BMNCAONOHJD;
		}
		if (FAGMGGJEEDO.OEMDCMFAGOO != 0)
		{
			OEMDCMFAGOO = FAGMGGJEEDO.OEMDCMFAGOO;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (IKECKNMOMCF == null)
				{
					IKECKNMOMCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IKECKNMOMCF);
				break;
			case 34u:
				if (OFONOPCFBCJ == null)
				{
					OFONOPCFBCJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OFONOPCFBCJ);
				break;
			case 40u:
				FKFPPADFNOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MNLPMGLNLEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OEGLFLBOHCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				BMNCAONOHJD = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				OEMDCMFAGOO = NJLELAOLJLP.ReadUInt32();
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IKECKNMOMCF != null)
		{
			num ^= KHMILGGGDLF.GetHashCode();
		}
		if (OFONOPCFBCJ != null)
		{
			num ^= OMGEIDFHJIO.GetHashCode();
		}
		if (FKFPPADFNOP != 0)
		{
			num ^= FKFPPADFNOP.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (MNLPMGLNLEE != 0)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		if (OEGLFLBOHCK != 0)
		{
			num ^= OEGLFLBOHCK.GetHashCode();
		}
		if (BMNCAONOHJD.Length != 0)
		{
			num ^= BMNCAONOHJD.GetHashCode();
		}
		if (OEMDCMFAGOO != 0)
		{
			num ^= OEMDCMFAGOO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JJHMEBFPNOK(JJHMEBFPNOK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KHMILGGGDLF = ((FAGMGGJEEDO.IKECKNMOMCF != null) ? FAGMGGJEEDO.KHMILGGGDLF.Clone() : null);
		OMGEIDFHJIO = ((FAGMGGJEEDO.OFONOPCFBCJ != null) ? FAGMGGJEEDO.OMGEIDFHJIO.Clone() : null);
		PAAAFDCHCJJ = FAGMGGJEEDO.PAAAFDCHCJJ;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		AHHNGKPIILF = FAGMGGJEEDO.AHHNGKPIILF;
		AAGPNGKMPBO = FAGMGGJEEDO.AAGPNGKMPBO;
		IKCBNNCKBJH = FAGMGGJEEDO.IKCBNNCKBJH;
		AHGAKKMJBJB = FAGMGGJEEDO.AHGAKKMJBJB;
	}
}
