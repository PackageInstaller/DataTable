using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MDMJDHJHNHF : FNJFJGIKAEC, IMessage<MDMJDHJHNHF>, IMessage, IEquatable<MDMJDHJHNHF>, IDeepCloneable<MDMJDHJHNHF>, OCKHJIPBLAO
{
	private static readonly MessageParser<MDMJDHJHNHF> MMNJJHHIGGP = new MessageParser<MDMJDHJHNHF>(() => new MDMJDHJHNHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MAGKOJKDJPC = 3;

	private string HKEJAKFEBGO = "";

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int CIGHJGBKAAK = 5;

	private string AKCOIDNGMBJ = "";

	public const int DBOBFPMFNFG = 6;

	private string ONDPGBACNDK = "";

	public const int GFMCFFIBJAO = 7;

	private string GJMLECLOIOD = "";

	public const int NENCEIMPNHP = 8;

	private uint GDBPBEIHPNN;

	public const int HICBBLDPKBD = 9;

	private uint KDKPALPABEE;

	public const int NOCAMKIGCKF = 10;

	private uint PIKDKCCOGMF;

	public const int CDMMNGCDEAG = 11;

	private bool EJPGHDIKIKP;

	public const int LOPHDPGKELC = 12;

	private uint NEOAFFKAGNG;

	public const int PBGKNIACOMF = 13;

	private static readonly FieldCodec<uint> GOJMJOKJPEK = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> HIEMOHJAJHH = new RepeatedField<uint>();

	public const int HJPHFNFDMFC = 14;

	private uint AFCMKONBDMA;

	[DebuggerNonUserCode]
	public static MessageParser<MDMJDHJHNHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LanguageElementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CAICKIIIIHG
	{
		get
		{
			return HKEJAKFEBGO;
		}
		set
		{
			HKEJAKFEBGO = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string AMHBMPFGCIP
	{
		get
		{
			return AKCOIDNGMBJ;
		}
		set
		{
			AKCOIDNGMBJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IPIJIIJKMPE
	{
		get
		{
			return ONDPGBACNDK;
		}
		set
		{
			ONDPGBACNDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LFPLAOOIIHC
	{
		get
		{
			return GJMLECLOIOD;
		}
		set
		{
			GJMLECLOIOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IOMKKGCEKGA
	{
		get
		{
			return GDBPBEIHPNN;
		}
		set
		{
			GDBPBEIHPNN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LPBELJFFCCI
	{
		get
		{
			return KDKPALPABEE;
		}
		set
		{
			KDKPALPABEE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DFEBBEEBGKE
	{
		get
		{
			return PIKDKCCOGMF;
		}
		set
		{
			PIKDKCCOGMF = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OHKEOBEGEHA
	{
		get
		{
			return EJPGHDIKIKP;
		}
		set
		{
			EJPGHDIKIKP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FDANOHNFIGL => HIEMOHJAJHH;

	[DebuggerNonUserCode]
	public uint MCNLGBCNCJG
	{
		get
		{
			return AFCMKONBDMA;
		}
		set
		{
			AFCMKONBDMA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string EDGBAJNOBNO => CAICKIIIIHG;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string MJMLLCKILPB => AMHBMPFGCIP;

	public string PCIDGPFCDKC => IPIJIIJKMPE;

	public string DEMILDDLMBN => LFPLAOOIIHC;

	public uint NKMONCHJLNJ => IOMKKGCEKGA;

	public uint DGHEHAMJDCI => LPBELJFFCCI;

	public uint IAEHCLGJLCC => DFEBBEEBGKE;

	public bool AFOMHPCOFPG => OHKEOBEGEHA;

	public uint CBJNHMPKKCN => GNFCOGGNDKE;

	public RepeatedField<uint> CGICCNONPAJ => FDANOHNFIGL;

	public uint IHKPBHFKCIN => MCNLGBCNCJG;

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
				CAICKIIIIHG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				AMHBMPFGCIP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				IPIJIIJKMPE = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				LFPLAOOIIHC = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				IOMKKGCEKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LPBELJFFCCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DFEBBEEBGKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OHKEOBEGEHA = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				GNFCOGGNDKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				HIEMOHJAJHH.AddEntriesFrom(NJLELAOLJLP, GOJMJOKJPEK);
				break;
			case 112u:
				MCNLGBCNCJG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MDMJDHJHNHF()
	{
	}

	[DebuggerNonUserCode]
	public MDMJDHJHNHF Clone()
	{
		return new MDMJDHJHNHF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MDMJDHJHNHF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CAICKIIIIHG.Length != 0)
		{
			CAICKIIIIHG = FAGMGGJEEDO.CAICKIIIIHG;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.AMHBMPFGCIP.Length != 0)
		{
			AMHBMPFGCIP = FAGMGGJEEDO.AMHBMPFGCIP;
		}
		if (FAGMGGJEEDO.IPIJIIJKMPE.Length != 0)
		{
			IPIJIIJKMPE = FAGMGGJEEDO.IPIJIIJKMPE;
		}
		if (FAGMGGJEEDO.LFPLAOOIIHC.Length != 0)
		{
			LFPLAOOIIHC = FAGMGGJEEDO.LFPLAOOIIHC;
		}
		if (FAGMGGJEEDO.IOMKKGCEKGA != 0)
		{
			IOMKKGCEKGA = FAGMGGJEEDO.IOMKKGCEKGA;
		}
		if (FAGMGGJEEDO.LPBELJFFCCI != 0)
		{
			LPBELJFFCCI = FAGMGGJEEDO.LPBELJFFCCI;
		}
		if (FAGMGGJEEDO.DFEBBEEBGKE != 0)
		{
			DFEBBEEBGKE = FAGMGGJEEDO.DFEBBEEBGKE;
		}
		if (FAGMGGJEEDO.OHKEOBEGEHA)
		{
			OHKEOBEGEHA = FAGMGGJEEDO.OHKEOBEGEHA;
		}
		if (FAGMGGJEEDO.GNFCOGGNDKE != 0)
		{
			GNFCOGGNDKE = FAGMGGJEEDO.GNFCOGGNDKE;
		}
		HIEMOHJAJHH.Add(FAGMGGJEEDO.HIEMOHJAJHH);
		if (FAGMGGJEEDO.MCNLGBCNCJG != 0)
		{
			MCNLGBCNCJG = FAGMGGJEEDO.MCNLGBCNCJG;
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
		if (CAICKIIIIHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CAICKIIIIHG);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (AMHBMPFGCIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AMHBMPFGCIP);
		}
		if (IPIJIIJKMPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IPIJIIJKMPE);
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LFPLAOOIIHC);
		}
		if (IOMKKGCEKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IOMKKGCEKGA);
		}
		if (LPBELJFFCCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LPBELJFFCCI);
		}
		if (DFEBBEEBGKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DFEBBEEBGKE);
		}
		if (OHKEOBEGEHA)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(OHKEOBEGEHA);
		}
		if (GNFCOGGNDKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GNFCOGGNDKE);
		}
		HIEMOHJAJHH.WriteTo(PIDKCNDGKEF, GOJMJOKJPEK);
		if (MCNLGBCNCJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MCNLGBCNCJG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDMJDHJHNHF);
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
		if (CAICKIIIIHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CAICKIIIIHG);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (AMHBMPFGCIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMHBMPFGCIP);
		}
		if (IPIJIIJKMPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IPIJIIJKMPE);
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFPLAOOIIHC);
		}
		if (IOMKKGCEKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOMKKGCEKGA);
		}
		if (LPBELJFFCCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPBELJFFCCI);
		}
		if (DFEBBEEBGKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFEBBEEBGKE);
		}
		if (OHKEOBEGEHA)
		{
			num += 2;
		}
		if (GNFCOGGNDKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNFCOGGNDKE);
		}
		num += HIEMOHJAJHH.CalculateSize(GOJMJOKJPEK);
		if (MCNLGBCNCJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCNLGBCNCJG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MDMJDHJHNHF FAGMGGJEEDO)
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
		if (CAICKIIIIHG != FAGMGGJEEDO.CAICKIIIIHG)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (AMHBMPFGCIP != FAGMGGJEEDO.AMHBMPFGCIP)
		{
			return false;
		}
		if (IPIJIIJKMPE != FAGMGGJEEDO.IPIJIIJKMPE)
		{
			return false;
		}
		if (LFPLAOOIIHC != FAGMGGJEEDO.LFPLAOOIIHC)
		{
			return false;
		}
		if (IOMKKGCEKGA != FAGMGGJEEDO.IOMKKGCEKGA)
		{
			return false;
		}
		if (LPBELJFFCCI != FAGMGGJEEDO.LPBELJFFCCI)
		{
			return false;
		}
		if (DFEBBEEBGKE != FAGMGGJEEDO.DFEBBEEBGKE)
		{
			return false;
		}
		if (OHKEOBEGEHA != FAGMGGJEEDO.OHKEOBEGEHA)
		{
			return false;
		}
		if (GNFCOGGNDKE != FAGMGGJEEDO.GNFCOGGNDKE)
		{
			return false;
		}
		if (!HIEMOHJAJHH.Equals(FAGMGGJEEDO.HIEMOHJAJHH))
		{
			return false;
		}
		if (MCNLGBCNCJG != FAGMGGJEEDO.MCNLGBCNCJG)
		{
			return false;
		}
		return true;
	}

	public void Init()
	{
		DPHKMHGNKDM.GGLIFACBDIF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (CAICKIIIIHG.Length != 0)
		{
			num ^= CAICKIIIIHG.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (AMHBMPFGCIP.Length != 0)
		{
			num ^= AMHBMPFGCIP.GetHashCode();
		}
		if (IPIJIIJKMPE.Length != 0)
		{
			num ^= IPIJIIJKMPE.GetHashCode();
		}
		if (LFPLAOOIIHC.Length != 0)
		{
			num ^= LFPLAOOIIHC.GetHashCode();
		}
		if (IOMKKGCEKGA != 0)
		{
			num ^= IOMKKGCEKGA.GetHashCode();
		}
		if (LPBELJFFCCI != 0)
		{
			num ^= LPBELJFFCCI.GetHashCode();
		}
		if (DFEBBEEBGKE != 0)
		{
			num ^= DFEBBEEBGKE.GetHashCode();
		}
		if (OHKEOBEGEHA)
		{
			num ^= OHKEOBEGEHA.GetHashCode();
		}
		if (GNFCOGGNDKE != 0)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		num ^= HIEMOHJAJHH.GetHashCode();
		if (MCNLGBCNCJG != 0)
		{
			num ^= MCNLGBCNCJG.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MDMJDHJHNHF(MDMJDHJHNHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HKEJAKFEBGO = FAGMGGJEEDO.HKEJAKFEBGO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		AKCOIDNGMBJ = FAGMGGJEEDO.AKCOIDNGMBJ;
		ONDPGBACNDK = FAGMGGJEEDO.ONDPGBACNDK;
		GJMLECLOIOD = FAGMGGJEEDO.GJMLECLOIOD;
		GDBPBEIHPNN = FAGMGGJEEDO.GDBPBEIHPNN;
		KDKPALPABEE = FAGMGGJEEDO.KDKPALPABEE;
		PIKDKCCOGMF = FAGMGGJEEDO.PIKDKCCOGMF;
		EJPGHDIKIKP = FAGMGGJEEDO.EJPGHDIKIKP;
		NEOAFFKAGNG = FAGMGGJEEDO.NEOAFFKAGNG;
		HIEMOHJAJHH = FAGMGGJEEDO.HIEMOHJAJHH.Clone();
		AFCMKONBDMA = FAGMGGJEEDO.AFCMKONBDMA;
	}
}
