using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KLILHAPHFNP : FNJFJGIKAEC, IMessage<KLILHAPHFNP>, IMessage, IEquatable<KLILHAPHFNP>, IDeepCloneable<KLILHAPHFNP>
{
	private static readonly MessageParser<KLILHAPHFNP> MMNJJHHIGGP = new MessageParser<KLILHAPHFNP>(() => new KLILHAPHFNP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int AGNFIANACAG = 3;

	private JPKBLHJDOAI MAADNFKKOGC;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int IFMMHBAPGED = 5;

	private static readonly MapField<uint, uint>.Codec DMDFBCGCODJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> GEOJGKOLPBE = new MapField<uint, uint>();

	public const int IIKELDLOOFM = 6;

	private IBADIKIBBBI IHHBEMMENOH;

	public const int DNADPMCCAEO = 7;

	private uint LALCJJJINPA;

	public const int OPLBKKNNAHM = 8;

	private uint FPNKJHNCDNI;

	public const int KEMGJCKANAP = 9;

	private JPKBLHJDOAI KECDGHENBFD;

	public const int FPGIMPENGAL = 10;

	private uint MJJGOHHIPPC;

	public const int CIKGIMOLGKD = 11;

	private string BJMFIEGOCNP = "";

	public const int HBDBLLLENCK = 12;

	private string BOFKLNNNKFH = "";

	[DebuggerNonUserCode]
	public static MessageParser<KLILHAPHFNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneNpcReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GHBMGDPMCED
	{
		get
		{
			return MAADNFKKOGC;
		}
		set
		{
			MAADNFKKOGC = value;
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

	[DebuggerNonUserCode]
	public MapField<uint, uint> OHJNFACBLLM => GEOJGKOLPBE;

	[DebuggerNonUserCode]
	public IBADIKIBBBI IDHNKHMOEHN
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
	public uint NDIPIIIGLPO
	{
		get
		{
			return LALCJJJINPA;
		}
		set
		{
			LALCJJJINPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPDGJDBMKPI
	{
		get
		{
			return FPNKJHNCDNI;
		}
		set
		{
			FPNKJHNCDNI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DMNNPHFLHOE
	{
		get
		{
			return KECDGHENBFD;
		}
		set
		{
			KECDGHENBFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ECKFCELEPCM
	{
		get
		{
			return MJJGOHHIPPC;
		}
		set
		{
			MJJGOHHIPPC = value;
		}
	}

	[DebuggerNonUserCode]
	public string EHGKKCJOCDP
	{
		get
		{
			return BJMFIEGOCNP;
		}
		set
		{
			BJMFIEGOCNP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NBEGEFJGLHJ
	{
		get
		{
			return BOFKLNNNKFH;
		}
		set
		{
			BOFKLNNNKFH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JBKKGMOLMEF => GHBMGDPMCED;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, uint> EBAKELGCOFD => OHJNFACBLLM;

	public IBADIKIBBBI AKJFLNJEBCF => IDHNKHMOEHN;

	public uint BHOJCFHPJGB => NDIPIIIGLPO;

	public uint KHIJAKNFJCK => CPDGJDBMKPI;

	public JPKBLHJDOAI EAFMFBELFEA => DMNNPHFLHOE;

	public uint APAANJOAANG => ECKFCELEPCM;

	public string JABFFNDBHFG => EHGKKCJOCDP;

	public string DMFNJNMEOOK => NBEGEFJGLHJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KLILHAPHFNP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.MAADNFKKOGC != null)
		{
			if (MAADNFKKOGC == null)
			{
				MAADNFKKOGC = new JPKBLHJDOAI();
			}
			GHBMGDPMCED.MergeFrom(FAGMGGJEEDO.GHBMGDPMCED);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		GEOJGKOLPBE.Add(FAGMGGJEEDO.GEOJGKOLPBE);
		if (FAGMGGJEEDO.IDHNKHMOEHN != IBADIKIBBBI.None)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.NDIPIIIGLPO != 0)
		{
			NDIPIIIGLPO = FAGMGGJEEDO.NDIPIIIGLPO;
		}
		if (FAGMGGJEEDO.CPDGJDBMKPI != 0)
		{
			CPDGJDBMKPI = FAGMGGJEEDO.CPDGJDBMKPI;
		}
		if (FAGMGGJEEDO.KECDGHENBFD != null)
		{
			if (KECDGHENBFD == null)
			{
				KECDGHENBFD = new JPKBLHJDOAI();
			}
			DMNNPHFLHOE.MergeFrom(FAGMGGJEEDO.DMNNPHFLHOE);
		}
		if (FAGMGGJEEDO.ECKFCELEPCM != 0)
		{
			ECKFCELEPCM = FAGMGGJEEDO.ECKFCELEPCM;
		}
		if (FAGMGGJEEDO.EHGKKCJOCDP.Length != 0)
		{
			EHGKKCJOCDP = FAGMGGJEEDO.EHGKKCJOCDP;
		}
		if (FAGMGGJEEDO.NBEGEFJGLHJ.Length != 0)
		{
			NBEGEFJGLHJ = FAGMGGJEEDO.NBEGEFJGLHJ;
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
		if (MAADNFKKOGC != null)
		{
			num ^= GHBMGDPMCED.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= OHJNFACBLLM.GetHashCode();
		if (IDHNKHMOEHN != IBADIKIBBBI.None)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (NDIPIIIGLPO != 0)
		{
			num ^= NDIPIIIGLPO.GetHashCode();
		}
		if (CPDGJDBMKPI != 0)
		{
			num ^= CPDGJDBMKPI.GetHashCode();
		}
		if (KECDGHENBFD != null)
		{
			num ^= DMNNPHFLHOE.GetHashCode();
		}
		if (ECKFCELEPCM != 0)
		{
			num ^= ECKFCELEPCM.GetHashCode();
		}
		if (EHGKKCJOCDP.Length != 0)
		{
			num ^= EHGKKCJOCDP.GetHashCode();
		}
		if (NBEGEFJGLHJ.Length != 0)
		{
			num ^= NBEGEFJGLHJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLILHAPHFNP);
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
		if (MAADNFKKOGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GHBMGDPMCED);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += GEOJGKOLPBE.CalculateSize(DMDFBCGCODJ);
		if (IDHNKHMOEHN != IBADIKIBBBI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IDHNKHMOEHN);
		}
		if (NDIPIIIGLPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDIPIIIGLPO);
		}
		if (CPDGJDBMKPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPDGJDBMKPI);
		}
		if (KECDGHENBFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMNNPHFLHOE);
		}
		if (ECKFCELEPCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECKFCELEPCM);
		}
		if (EHGKKCJOCDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EHGKKCJOCDP);
		}
		if (NBEGEFJGLHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBEGEFJGLHJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KLILHAPHFNP()
	{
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
				if (MAADNFKKOGC == null)
				{
					MAADNFKKOGC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MAADNFKKOGC);
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GEOJGKOLPBE.AddEntriesFrom(NJLELAOLJLP, DMDFBCGCODJ);
				break;
			case 48u:
				IHHBEMMENOH = (IBADIKIBBBI)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				NDIPIIIGLPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CPDGJDBMKPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (KECDGHENBFD == null)
				{
					KECDGHENBFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KECDGHENBFD);
				break;
			case 80u:
				ECKFCELEPCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				EHGKKCJOCDP = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				NBEGEFJGLHJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KLILHAPHFNP(KLILHAPHFNP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GHBMGDPMCED = ((FAGMGGJEEDO.MAADNFKKOGC != null) ? FAGMGGJEEDO.GHBMGDPMCED.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GEOJGKOLPBE = FAGMGGJEEDO.GEOJGKOLPBE.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		LALCJJJINPA = FAGMGGJEEDO.LALCJJJINPA;
		FPNKJHNCDNI = FAGMGGJEEDO.FPNKJHNCDNI;
		DMNNPHFLHOE = ((FAGMGGJEEDO.KECDGHENBFD != null) ? FAGMGGJEEDO.DMNNPHFLHOE.Clone() : null);
		MJJGOHHIPPC = FAGMGGJEEDO.MJJGOHHIPPC;
		BJMFIEGOCNP = FAGMGGJEEDO.BJMFIEGOCNP;
		BOFKLNNNKFH = FAGMGGJEEDO.BOFKLNNNKFH;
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
		if (MAADNFKKOGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GHBMGDPMCED);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		GEOJGKOLPBE.WriteTo(PIDKCNDGKEF, DMDFBCGCODJ);
		if (IDHNKHMOEHN != IBADIKIBBBI.None)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)IDHNKHMOEHN);
		}
		if (NDIPIIIGLPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NDIPIIIGLPO);
		}
		if (CPDGJDBMKPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CPDGJDBMKPI);
		}
		if (KECDGHENBFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(DMNNPHFLHOE);
		}
		if (ECKFCELEPCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ECKFCELEPCM);
		}
		if (EHGKKCJOCDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(EHGKKCJOCDP);
		}
		if (NBEGEFJGLHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(NBEGEFJGLHJ);
		}
	}

	[DebuggerNonUserCode]
	public KLILHAPHFNP Clone()
	{
		return new KLILHAPHFNP(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KLILHAPHFNP FAGMGGJEEDO)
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
		if (!object.Equals(GHBMGDPMCED, FAGMGGJEEDO.GHBMGDPMCED))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!OHJNFACBLLM.Equals(FAGMGGJEEDO.OHJNFACBLLM))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (NDIPIIIGLPO != FAGMGGJEEDO.NDIPIIIGLPO)
		{
			return false;
		}
		if (CPDGJDBMKPI != FAGMGGJEEDO.CPDGJDBMKPI)
		{
			return false;
		}
		if (!object.Equals(DMNNPHFLHOE, FAGMGGJEEDO.DMNNPHFLHOE))
		{
			return false;
		}
		if (ECKFCELEPCM != FAGMGGJEEDO.ECKFCELEPCM)
		{
			return false;
		}
		if (EHGKKCJOCDP != FAGMGGJEEDO.EHGKKCJOCDP)
		{
			return false;
		}
		if (NBEGEFJGLHJ != FAGMGGJEEDO.NBEGEFJGLHJ)
		{
			return false;
		}
		return true;
	}
}
