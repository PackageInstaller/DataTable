using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FLLIADNDDIK : FNJFJGIKAEC, IMessage<FLLIADNDDIK>, IMessage, IEquatable<FLLIADNDDIK>, IDeepCloneable<FLLIADNDDIK>
{
	private static readonly MessageParser<FLLIADNDDIK> MMNJJHHIGGP = new MessageParser<FLLIADNDDIK>(() => new FLLIADNDDIK());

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

	[DebuggerNonUserCode]
	public static MessageParser<FLLIADNDDIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleGunGradeReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public FLLIADNDDIK()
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
		return num;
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
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FLLIADNDDIK FAGMGGJEEDO)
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
	}

	[DebuggerNonUserCode]
	public FLLIADNDDIK(FLLIADNDDIK FAGMGGJEEDO)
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
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FLLIADNDDIK FAGMGGJEEDO)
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
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLLIADNDDIK);
	}

	[DebuggerNonUserCode]
	public FLLIADNDDIK Clone()
	{
		return new FLLIADNDDIK(this);
	}
}
