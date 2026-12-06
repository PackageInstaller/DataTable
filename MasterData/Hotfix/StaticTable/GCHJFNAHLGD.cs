using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GCHJFNAHLGD : FNJFJGIKAEC, IMessage<GCHJFNAHLGD>, IMessage, IEquatable<GCHJFNAHLGD>, IDeepCloneable<GCHJFNAHLGD>
{
	private static readonly MessageParser<GCHJFNAHLGD> MMNJJHHIGGP = new MessageParser<GCHJFNAHLGD>(() => new GCHJFNAHLGD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MAGKOJKDJPC = 3;

	private string HKEJAKFEBGO = "";

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int GFMCFFIBJAO = 5;

	private string GJMLECLOIOD = "";

	public const int NENCEIMPNHP = 6;

	private uint GDBPBEIHPNN;

	public const int HICBBLDPKBD = 7;

	private uint KDKPALPABEE;

	public const int NOCAMKIGCKF = 8;

	private uint PIKDKCCOGMF;

	[DebuggerNonUserCode]
	public static MessageParser<GCHJFNAHLGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LanguageWeaponElementReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string EDGBAJNOBNO => CAICKIIIIHG;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string DEMILDDLMBN => LFPLAOOIIHC;

	public uint NKMONCHJLNJ => IOMKKGCEKGA;

	public uint DGHEHAMJDCI => LPBELJFFCCI;

	public uint IAEHCLGJLCC => DFEBBEEBGKE;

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
		return num;
	}

	[DebuggerNonUserCode]
	public GCHJFNAHLGD()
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
		if (CAICKIIIIHG.Length != 0)
		{
			num ^= CAICKIIIIHG.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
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
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GCHJFNAHLGD Clone()
	{
		return new GCHJFNAHLGD(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCHJFNAHLGD);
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
				CAICKIIIIHG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				LFPLAOOIIHC = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				IOMKKGCEKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LPBELJFFCCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DFEBBEEBGKE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GCHJFNAHLGD FAGMGGJEEDO)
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
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GCHJFNAHLGD(GCHJFNAHLGD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HKEJAKFEBGO = FAGMGGJEEDO.HKEJAKFEBGO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		GJMLECLOIOD = FAGMGGJEEDO.GJMLECLOIOD;
		GDBPBEIHPNN = FAGMGGJEEDO.GDBPBEIHPNN;
		KDKPALPABEE = FAGMGGJEEDO.KDKPALPABEE;
		PIKDKCCOGMF = FAGMGGJEEDO.PIKDKCCOGMF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCHJFNAHLGD FAGMGGJEEDO)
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
		if (LFPLAOOIIHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(LFPLAOOIIHC);
		}
		if (IOMKKGCEKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IOMKKGCEKGA);
		}
		if (LPBELJFFCCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LPBELJFFCCI);
		}
		if (DFEBBEEBGKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DFEBBEEBGKE);
		}
	}
}
