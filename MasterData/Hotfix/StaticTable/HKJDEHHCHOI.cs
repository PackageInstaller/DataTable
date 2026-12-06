using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKJDEHHCHOI : FNJFJGIKAEC, IMessage<HKJDEHHCHOI>, IMessage, IEquatable<HKJDEHHCHOI>, IDeepCloneable<HKJDEHHCHOI>
{
	private static readonly MessageParser<HKJDEHHCHOI> MMNJJHHIGGP = new MessageParser<HKJDEHHCHOI>(() => new HKJDEHHCHOI());

	public const int AKFOFPLFNGK = 1;

	private uint JLHBDOIDILC;

	public const int GDLIFNBBKAG = 2;

	private JPKBLHJDOAI HADOIGNADCM;

	public const int IGEIPNBGADD = 3;

	private JPKBLHJDOAI PBAIILPBDOK;

	public const int GKJOIJCOPFO = 4;

	private static readonly FieldCodec<uint> BJMFNGCHMEA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> DIKCJGAAGNG = new RepeatedField<uint>();

	public const int GCLHDCAICEL = 5;

	private string KEOGKOIBFJL = "";

	public const int GODHCEGIOAB = 6;

	private string PMJFLKNGJKE = "";

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int GBEFNNIFJKI = 8;

	private string BBLNLPOGMCP = "";

	public const int NMOMFKKNJIJ = 9;

	private double BDOMCGIMAKD;

	[DebuggerNonUserCode]
	public static MessageParser<HKJDEHHCHOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KDLGOFFHGDH
	{
		get
		{
			return JLHBDOIDILC;
		}
		set
		{
			JLHBDOIDILC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KCLAHKAKCMN
	{
		get
		{
			return HADOIGNADCM;
		}
		set
		{
			HADOIGNADCM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EMEPLOFBHAB
	{
		get
		{
			return PBAIILPBDOK;
		}
		set
		{
			PBAIILPBDOK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ONCFEKONIPF => DIKCJGAAGNG;

	[DebuggerNonUserCode]
	public string BBMEIFPDDEJ
	{
		get
		{
			return KEOGKOIBFJL;
		}
		set
		{
			KEOGKOIBFJL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MHOJOFLDMPD
	{
		get
		{
			return PMJFLKNGJKE;
		}
		set
		{
			PMJFLKNGJKE = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string EHFLAMFHPON
	{
		get
		{
			return BBLNLPOGMCP;
		}
		set
		{
			BBLNLPOGMCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double NJGIKBNJLBM
	{
		get
		{
			return BDOMCGIMAKD;
		}
		set
		{
			BDOMCGIMAKD = value;
		}
	}

	public uint GCAFOENGOKM => KDLGOFFHGDH;

	public JPKBLHJDOAI OJNOIFOOJKL => KCLAHKAKCMN;

	public JPKBLHJDOAI LMDPEIHKDEB => EMEPLOFBHAB;

	public RepeatedField<uint> PHPAAAOANGM => ONCFEKONIPF;

	public string LEJGMIELLCL => BBMEIFPDDEJ;

	public string HOCBKNIBBEH => MHOJOFLDMPD;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string AOMNHBLIEOK => EHFLAMFHPON;

	public double BFEGNCCNCEN => NJGIKBNJLBM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKJDEHHCHOI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HKJDEHHCHOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KDLGOFFHGDH != 0)
		{
			KDLGOFFHGDH = FAGMGGJEEDO.KDLGOFFHGDH;
		}
		if (FAGMGGJEEDO.HADOIGNADCM != null)
		{
			if (HADOIGNADCM == null)
			{
				HADOIGNADCM = new JPKBLHJDOAI();
			}
			KCLAHKAKCMN.MergeFrom(FAGMGGJEEDO.KCLAHKAKCMN);
		}
		if (FAGMGGJEEDO.PBAIILPBDOK != null)
		{
			if (PBAIILPBDOK == null)
			{
				PBAIILPBDOK = new JPKBLHJDOAI();
			}
			EMEPLOFBHAB.MergeFrom(FAGMGGJEEDO.EMEPLOFBHAB);
		}
		DIKCJGAAGNG.Add(FAGMGGJEEDO.DIKCJGAAGNG);
		if (FAGMGGJEEDO.BBMEIFPDDEJ.Length != 0)
		{
			BBMEIFPDDEJ = FAGMGGJEEDO.BBMEIFPDDEJ;
		}
		if (FAGMGGJEEDO.MHOJOFLDMPD.Length != 0)
		{
			MHOJOFLDMPD = FAGMGGJEEDO.MHOJOFLDMPD;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.EHFLAMFHPON.Length != 0)
		{
			EHFLAMFHPON = FAGMGGJEEDO.EHFLAMFHPON;
		}
		if (FAGMGGJEEDO.NJGIKBNJLBM != 0.0)
		{
			NJGIKBNJLBM = FAGMGGJEEDO.NJGIKBNJLBM;
		}
	}

	[DebuggerNonUserCode]
	public HKJDEHHCHOI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KDLGOFFHGDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDLGOFFHGDH);
		}
		if (HADOIGNADCM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KCLAHKAKCMN);
		}
		if (PBAIILPBDOK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMEPLOFBHAB);
		}
		num += DIKCJGAAGNG.CalculateSize(BJMFNGCHMEA);
		if (BBMEIFPDDEJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBMEIFPDDEJ);
		}
		if (MHOJOFLDMPD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MHOJOFLDMPD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (EHFLAMFHPON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EHFLAMFHPON);
		}
		if (NJGIKBNJLBM != 0.0)
		{
			num += 9;
		}
		return num;
	}

	public override long GetID()
	{
		return KDLGOFFHGDH;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KDLGOFFHGDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KDLGOFFHGDH);
		}
		if (HADOIGNADCM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KCLAHKAKCMN);
		}
		if (PBAIILPBDOK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EMEPLOFBHAB);
		}
		DIKCJGAAGNG.WriteTo(PIDKCNDGKEF, BJMFNGCHMEA);
		if (BBMEIFPDDEJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BBMEIFPDDEJ);
		}
		if (MHOJOFLDMPD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MHOJOFLDMPD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (EHFLAMFHPON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(EHFLAMFHPON);
		}
		if (NJGIKBNJLBM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(NJGIKBNJLBM);
		}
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
		if (KDLGOFFHGDH != 0)
		{
			num ^= KDLGOFFHGDH.GetHashCode();
		}
		if (HADOIGNADCM != null)
		{
			num ^= KCLAHKAKCMN.GetHashCode();
		}
		if (PBAIILPBDOK != null)
		{
			num ^= EMEPLOFBHAB.GetHashCode();
		}
		num ^= DIKCJGAAGNG.GetHashCode();
		if (BBMEIFPDDEJ.Length != 0)
		{
			num ^= BBMEIFPDDEJ.GetHashCode();
		}
		if (MHOJOFLDMPD.Length != 0)
		{
			num ^= MHOJOFLDMPD.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (EHFLAMFHPON.Length != 0)
		{
			num ^= EHFLAMFHPON.GetHashCode();
		}
		if (NJGIKBNJLBM != 0.0)
		{
			num ^= NJGIKBNJLBM.GetHashCode();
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
				KDLGOFFHGDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HADOIGNADCM == null)
				{
					HADOIGNADCM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HADOIGNADCM);
				break;
			case 26u:
				if (PBAIILPBDOK == null)
				{
					PBAIILPBDOK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PBAIILPBDOK);
				break;
			case 32u:
			case 34u:
				DIKCJGAAGNG.AddEntriesFrom(NJLELAOLJLP, BJMFNGCHMEA);
				break;
			case 42u:
				BBMEIFPDDEJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MHOJOFLDMPD = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				EHFLAMFHPON = NJLELAOLJLP.ReadString();
				break;
			case 73u:
				NJGIKBNJLBM = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HKJDEHHCHOI Clone()
	{
		return new HKJDEHHCHOI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKJDEHHCHOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KDLGOFFHGDH != FAGMGGJEEDO.KDLGOFFHGDH)
		{
			return false;
		}
		if (!object.Equals(KCLAHKAKCMN, FAGMGGJEEDO.KCLAHKAKCMN))
		{
			return false;
		}
		if (!object.Equals(EMEPLOFBHAB, FAGMGGJEEDO.EMEPLOFBHAB))
		{
			return false;
		}
		if (!DIKCJGAAGNG.Equals(FAGMGGJEEDO.DIKCJGAAGNG))
		{
			return false;
		}
		if (BBMEIFPDDEJ != FAGMGGJEEDO.BBMEIFPDDEJ)
		{
			return false;
		}
		if (MHOJOFLDMPD != FAGMGGJEEDO.MHOJOFLDMPD)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (EHFLAMFHPON != FAGMGGJEEDO.EHFLAMFHPON)
		{
			return false;
		}
		if (NJGIKBNJLBM != FAGMGGJEEDO.NJGIKBNJLBM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HKJDEHHCHOI(HKJDEHHCHOI FAGMGGJEEDO)
		: this()
	{
		JLHBDOIDILC = FAGMGGJEEDO.JLHBDOIDILC;
		KCLAHKAKCMN = ((FAGMGGJEEDO.HADOIGNADCM != null) ? FAGMGGJEEDO.KCLAHKAKCMN.Clone() : null);
		EMEPLOFBHAB = ((FAGMGGJEEDO.PBAIILPBDOK != null) ? FAGMGGJEEDO.EMEPLOFBHAB.Clone() : null);
		DIKCJGAAGNG = FAGMGGJEEDO.DIKCJGAAGNG.Clone();
		KEOGKOIBFJL = FAGMGGJEEDO.KEOGKOIBFJL;
		PMJFLKNGJKE = FAGMGGJEEDO.PMJFLKNGJKE;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		BBLNLPOGMCP = FAGMGGJEEDO.BBLNLPOGMCP;
		BDOMCGIMAKD = FAGMGGJEEDO.BDOMCGIMAKD;
	}
}
