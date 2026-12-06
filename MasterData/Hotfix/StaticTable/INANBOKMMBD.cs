using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INANBOKMMBD : FNJFJGIKAEC, IMessage<INANBOKMMBD>, IMessage, IEquatable<INANBOKMMBD>, IDeepCloneable<INANBOKMMBD>
{
	private static readonly MessageParser<INANBOKMMBD> MMNJJHHIGGP = new MessageParser<INANBOKMMBD>(() => new INANBOKMMBD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BEHPBBFNDMO = 2;

	private uint LKELOPHJIEH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OOBJADOCAAI = 4;

	private static readonly FieldCodec<uint> HCLCNDLKOBO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JEDENEJFLAL = new RepeatedField<uint>();

	public const int EHFNADDCBOA = 5;

	private static readonly FieldCodec<uint> NKNDKPLLHKE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BEOGLJIJNEC = new RepeatedField<uint>();

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int DCNILFMJKJN = 7;

	private string LBMHDAOMMEB = "";

	public const int ACGPIPPGEMP = 8;

	private uint BCLPMKEDHNE;

	public const int BPFHBNEFGNO = 9;

	private double LGAAFAJPLEE;

	public const int PDBJNLLMIEJ = 10;

	private string NBDLEFPNOLO = "";

	public const int KDKNEPKGKGJ = 11;

	private string LGGOKACABDP = "";

	public const int GNFMBKHBPHN = 12;

	private string GFCLBDCDMLA = "";

	public const int AMPJCLHKGMN = 13;

	private string MGJGJJIACIN = "";

	public const int LCGLBIJJGJE = 14;

	private static readonly FieldCodec<uint> IHLBLPJIDCL = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> DIJAJGJPEAE = new RepeatedField<uint>();

	public const int COMAECLFDKJ = 15;

	private uint KODDCFDCAGA;

	[DebuggerNonUserCode]
	public static MessageParser<INANBOKMMBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunGradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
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
	public RepeatedField<uint> FNNPJGIMHLK => JEDENEJFLAL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LPHICCKHLFC => BEOGLJIJNEC;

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
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KLPGOPFMEAN
	{
		get
		{
			return BCLPMKEDHNE;
		}
		set
		{
			BCLPMKEDHNE = value;
		}
	}

	[DebuggerNonUserCode]
	public double OIONPMGFGGK
	{
		get
		{
			return LGAAFAJPLEE;
		}
		set
		{
			LGAAFAJPLEE = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGEBAJOHELK
	{
		get
		{
			return NBDLEFPNOLO;
		}
		set
		{
			NBDLEFPNOLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AHJCJCGPMKE
	{
		get
		{
			return LGGOKACABDP;
		}
		set
		{
			LGGOKACABDP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANDBJIDMFFP
	{
		get
		{
			return GFCLBDCDMLA;
		}
		set
		{
			GFCLBDCDMLA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OGGJJIHMMAC
	{
		get
		{
			return MGJGJJIACIN;
		}
		set
		{
			MGJGJJIACIN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FPONAHCDOLJ => DIJAJGJPEAE;

	[DebuggerNonUserCode]
	public uint MAOOFHIPBMP
	{
		get
		{
			return KODDCFDCAGA;
		}
		set
		{
			KODDCFDCAGA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MFEDIPDEJIO => GEHDGIPELJC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> DOBLPHAOLEE => FNNPJGIMHLK;

	public RepeatedField<uint> IGCAOGEPHKF => LPHICCKHLFC;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public uint EAFBDMFPGMM => KLPGOPFMEAN;

	public double HGBFLAPDKOG => OIONPMGFGGK;

	public string NBPIIGBKJGN => BGEBAJOHELK;

	public string GIHEBPNAADI => AHJCJCGPMKE;

	public string DMKNNHIEIHF => ANDBJIDMFFP;

	public string JAAKEFBENGD => OGGJJIHMMAC;

	public RepeatedField<uint> ACFKDCHBLPH => FPONAHCDOLJ;

	public uint CPDKKCOMAMD => MAOOFHIPBMP;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		JEDENEJFLAL.WriteTo(PIDKCNDGKEF, HCLCNDLKOBO);
		BEOGLJIJNEC.WriteTo(PIDKCNDGKEF, NKNDKPLLHKE);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (KLPGOPFMEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KLPGOPFMEAN);
		}
		if (OIONPMGFGGK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(OIONPMGFGGK);
		}
		if (BGEBAJOHELK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BGEBAJOHELK);
		}
		if (AHJCJCGPMKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(AHJCJCGPMKE);
		}
		if (ANDBJIDMFFP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(ANDBJIDMFFP);
		}
		if (OGGJJIHMMAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(OGGJJIHMMAC);
		}
		DIJAJGJPEAE.WriteTo(PIDKCNDGKEF, IHLBLPJIDCL);
		if (MAOOFHIPBMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MAOOFHIPBMP);
		}
	}

	[DebuggerNonUserCode]
	public INANBOKMMBD Clone()
	{
		return new INANBOKMMBD(this);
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
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
			case 34u:
				JEDENEJFLAL.AddEntriesFrom(NJLELAOLJLP, HCLCNDLKOBO);
				break;
			case 40u:
			case 42u:
				BEOGLJIJNEC.AddEntriesFrom(NJLELAOLJLP, NKNDKPLLHKE);
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				KLPGOPFMEAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 73u:
				OIONPMGFGGK = NJLELAOLJLP.ReadDouble();
				break;
			case 82u:
				BGEBAJOHELK = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				AHJCJCGPMKE = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				ANDBJIDMFFP = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				OGGJJIHMMAC = NJLELAOLJLP.ReadString();
				break;
			case 112u:
			case 114u:
				DIJAJGJPEAE.AddEntriesFrom(NJLELAOLJLP, IHLBLPJIDCL);
				break;
			case 120u:
				MAOOFHIPBMP = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += JEDENEJFLAL.CalculateSize(HCLCNDLKOBO);
		num += BEOGLJIJNEC.CalculateSize(NKNDKPLLHKE);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (KLPGOPFMEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLPGOPFMEAN);
		}
		if (OIONPMGFGGK != 0.0)
		{
			num += 9;
		}
		if (BGEBAJOHELK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGEBAJOHELK);
		}
		if (AHJCJCGPMKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AHJCJCGPMKE);
		}
		if (ANDBJIDMFFP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANDBJIDMFFP);
		}
		if (OGGJJIHMMAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OGGJJIHMMAC);
		}
		num += DIJAJGJPEAE.CalculateSize(IHLBLPJIDCL);
		if (MAOOFHIPBMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAOOFHIPBMP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(INANBOKMMBD FAGMGGJEEDO)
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
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!JEDENEJFLAL.Equals(FAGMGGJEEDO.JEDENEJFLAL))
		{
			return false;
		}
		if (!BEOGLJIJNEC.Equals(FAGMGGJEEDO.BEOGLJIJNEC))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (KLPGOPFMEAN != FAGMGGJEEDO.KLPGOPFMEAN)
		{
			return false;
		}
		if (OIONPMGFGGK != FAGMGGJEEDO.OIONPMGFGGK)
		{
			return false;
		}
		if (BGEBAJOHELK != FAGMGGJEEDO.BGEBAJOHELK)
		{
			return false;
		}
		if (AHJCJCGPMKE != FAGMGGJEEDO.AHJCJCGPMKE)
		{
			return false;
		}
		if (ANDBJIDMFFP != FAGMGGJEEDO.ANDBJIDMFFP)
		{
			return false;
		}
		if (OGGJJIHMMAC != FAGMGGJEEDO.OGGJJIHMMAC)
		{
			return false;
		}
		if (!DIJAJGJPEAE.Equals(FAGMGGJEEDO.DIJAJGJPEAE))
		{
			return false;
		}
		if (MAOOFHIPBMP != FAGMGGJEEDO.MAOOFHIPBMP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INANBOKMMBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GEHDGIPELJC != 0)
		{
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		JEDENEJFLAL.Add(FAGMGGJEEDO.JEDENEJFLAL);
		BEOGLJIJNEC.Add(FAGMGGJEEDO.BEOGLJIJNEC);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
		{
			CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
		}
		if (FAGMGGJEEDO.KLPGOPFMEAN != 0)
		{
			KLPGOPFMEAN = FAGMGGJEEDO.KLPGOPFMEAN;
		}
		if (FAGMGGJEEDO.OIONPMGFGGK != 0.0)
		{
			OIONPMGFGGK = FAGMGGJEEDO.OIONPMGFGGK;
		}
		if (FAGMGGJEEDO.BGEBAJOHELK.Length != 0)
		{
			BGEBAJOHELK = FAGMGGJEEDO.BGEBAJOHELK;
		}
		if (FAGMGGJEEDO.AHJCJCGPMKE.Length != 0)
		{
			AHJCJCGPMKE = FAGMGGJEEDO.AHJCJCGPMKE;
		}
		if (FAGMGGJEEDO.ANDBJIDMFFP.Length != 0)
		{
			ANDBJIDMFFP = FAGMGGJEEDO.ANDBJIDMFFP;
		}
		if (FAGMGGJEEDO.OGGJJIHMMAC.Length != 0)
		{
			OGGJJIHMMAC = FAGMGGJEEDO.OGGJJIHMMAC;
		}
		DIJAJGJPEAE.Add(FAGMGGJEEDO.DIJAJGJPEAE);
		if (FAGMGGJEEDO.MAOOFHIPBMP != 0)
		{
			MAOOFHIPBMP = FAGMGGJEEDO.MAOOFHIPBMP;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= JEDENEJFLAL.GetHashCode();
		num ^= BEOGLJIJNEC.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (KLPGOPFMEAN != 0)
		{
			num ^= KLPGOPFMEAN.GetHashCode();
		}
		if (OIONPMGFGGK != 0.0)
		{
			num ^= OIONPMGFGGK.GetHashCode();
		}
		if (BGEBAJOHELK.Length != 0)
		{
			num ^= BGEBAJOHELK.GetHashCode();
		}
		if (AHJCJCGPMKE.Length != 0)
		{
			num ^= AHJCJCGPMKE.GetHashCode();
		}
		if (ANDBJIDMFFP.Length != 0)
		{
			num ^= ANDBJIDMFFP.GetHashCode();
		}
		if (OGGJJIHMMAC.Length != 0)
		{
			num ^= OGGJJIHMMAC.GetHashCode();
		}
		num ^= DIJAJGJPEAE.GetHashCode();
		if (MAOOFHIPBMP != 0)
		{
			num ^= MAOOFHIPBMP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public INANBOKMMBD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INANBOKMMBD);
	}

	[DebuggerNonUserCode]
	public INANBOKMMBD(INANBOKMMBD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JEDENEJFLAL = FAGMGGJEEDO.JEDENEJFLAL.Clone();
		BEOGLJIJNEC = FAGMGGJEEDO.BEOGLJIJNEC.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		BCLPMKEDHNE = FAGMGGJEEDO.BCLPMKEDHNE;
		LGAAFAJPLEE = FAGMGGJEEDO.LGAAFAJPLEE;
		NBDLEFPNOLO = FAGMGGJEEDO.NBDLEFPNOLO;
		LGGOKACABDP = FAGMGGJEEDO.LGGOKACABDP;
		GFCLBDCDMLA = FAGMGGJEEDO.GFCLBDCDMLA;
		MGJGJJIACIN = FAGMGGJEEDO.MGJGJJIACIN;
		DIJAJGJPEAE = FAGMGGJEEDO.DIJAJGJPEAE.Clone();
		KODDCFDCAGA = FAGMGGJEEDO.KODDCFDCAGA;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
