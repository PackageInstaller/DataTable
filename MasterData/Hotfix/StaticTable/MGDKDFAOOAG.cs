using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGDKDFAOOAG : FNJFJGIKAEC, IMessage<MGDKDFAOOAG>, IMessage, IEquatable<MGDKDFAOOAG>, IDeepCloneable<MGDKDFAOOAG>
{
	private static readonly MessageParser<MGDKDFAOOAG> MMNJJHHIGGP = new MessageParser<MGDKDFAOOAG>(() => new MGDKDFAOOAG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	public const int LNDNKPEGLBP = 3;

	private JPKBLHJDOAI LDLJPPEGHJO;

	public const int HKEADHMDENE = 4;

	private bool BGJEBAEMNME;

	public const int IGDCMGHIEMO = 5;

	private bool OENKIJDKFFK;

	public const int EMBKHDEJCBF = 6;

	private static readonly FieldCodec<uint> BJEDPBBEHCA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JPDINACMPOK = new RepeatedField<uint>();

	public const int ODNDAAOJKHL = 7;

	private JPKBLHJDOAI IBDMFOLKENP;

	public const int MGICDGJHCMA = 8;

	private uint FECILPIADDK;

	public const int IMDEMNLKPLB = 9;

	private uint NIFPOOFDKHP;

	[DebuggerNonUserCode]
	public static MessageParser<MGDKDFAOOAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMinimapIconReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI POCDOGDOJGI
	{
		get
		{
			return LDLJPPEGHJO;
		}
		set
		{
			LDLJPPEGHJO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DLNCFCOOGAF
	{
		get
		{
			return BGJEBAEMNME;
		}
		set
		{
			BGJEBAEMNME = value;
		}
	}

	[DebuggerNonUserCode]
	public bool KDIJAKEGGBL
	{
		get
		{
			return OENKIJDKFFK;
		}
		set
		{
			OENKIJDKFFK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IJCNJEGOFHN => JPDINACMPOK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KBDMOODGKDM
	{
		get
		{
			return IBDMFOLKENP;
		}
		set
		{
			IBDMFOLKENP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NOPPOOHFHIA
	{
		get
		{
			return FECILPIADDK;
		}
		set
		{
			FECILPIADDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EPIIAECLCGJ
	{
		get
		{
			return NIFPOOFDKHP;
		}
		set
		{
			NIFPOOFDKHP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI LOKLNIFDLHI => POCDOGDOJGI;

	public bool JNPAFHNJLIN => DLNCFCOOGAF;

	public bool FHLDMEDHGAF => KDIJAKEGGBL;

	public RepeatedField<uint> JNEMDNJIAJJ => IJCNJEGOFHN;

	public JPKBLHJDOAI LBNCLOEGMKD => KBDMOODGKDM;

	public uint MECGLHMMMGN => NOPPOOHFHIA;

	public uint GPIAJIPBOOJ => EPIIAECLCGJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (LDLJPPEGHJO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(POCDOGDOJGI);
		}
		if (DLNCFCOOGAF)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(DLNCFCOOGAF);
		}
		if (KDIJAKEGGBL)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(KDIJAKEGGBL);
		}
		JPDINACMPOK.WriteTo(PIDKCNDGKEF, BJEDPBBEHCA);
		if (IBDMFOLKENP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(KBDMOODGKDM);
		}
		if (NOPPOOHFHIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NOPPOOHFHIA);
		}
		if (EPIIAECLCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EPIIAECLCGJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MGDKDFAOOAG()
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
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (LDLJPPEGHJO == null)
				{
					LDLJPPEGHJO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LDLJPPEGHJO);
				break;
			case 32u:
				DLNCFCOOGAF = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				KDIJAKEGGBL = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				JPDINACMPOK.AddEntriesFrom(NJLELAOLJLP, BJEDPBBEHCA);
				break;
			case 58u:
				if (IBDMFOLKENP == null)
				{
					IBDMFOLKENP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IBDMFOLKENP);
				break;
			case 64u:
				NOPPOOHFHIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EPIIAECLCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MGDKDFAOOAG(MGDKDFAOOAG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		POCDOGDOJGI = ((FAGMGGJEEDO.LDLJPPEGHJO != null) ? FAGMGGJEEDO.POCDOGDOJGI.Clone() : null);
		BGJEBAEMNME = FAGMGGJEEDO.BGJEBAEMNME;
		OENKIJDKFFK = FAGMGGJEEDO.OENKIJDKFFK;
		JPDINACMPOK = FAGMGGJEEDO.JPDINACMPOK.Clone();
		KBDMOODGKDM = ((FAGMGGJEEDO.IBDMFOLKENP != null) ? FAGMGGJEEDO.KBDMOODGKDM.Clone() : null);
		FECILPIADDK = FAGMGGJEEDO.FECILPIADDK;
		NIFPOOFDKHP = FAGMGGJEEDO.NIFPOOFDKHP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (LDLJPPEGHJO != null)
		{
			num ^= POCDOGDOJGI.GetHashCode();
		}
		if (DLNCFCOOGAF)
		{
			num ^= DLNCFCOOGAF.GetHashCode();
		}
		if (KDIJAKEGGBL)
		{
			num ^= KDIJAKEGGBL.GetHashCode();
		}
		num ^= JPDINACMPOK.GetHashCode();
		if (IBDMFOLKENP != null)
		{
			num ^= KBDMOODGKDM.GetHashCode();
		}
		if (NOPPOOHFHIA != 0)
		{
			num ^= NOPPOOHFHIA.GetHashCode();
		}
		if (EPIIAECLCGJ != 0)
		{
			num ^= EPIIAECLCGJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MGDKDFAOOAG Clone()
	{
		return new MGDKDFAOOAG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGDKDFAOOAG);
	}

	[DebuggerNonUserCode]
	public bool Equals(MGDKDFAOOAG FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(POCDOGDOJGI, FAGMGGJEEDO.POCDOGDOJGI))
		{
			return false;
		}
		if (DLNCFCOOGAF != FAGMGGJEEDO.DLNCFCOOGAF)
		{
			return false;
		}
		if (KDIJAKEGGBL != FAGMGGJEEDO.KDIJAKEGGBL)
		{
			return false;
		}
		if (!JPDINACMPOK.Equals(FAGMGGJEEDO.JPDINACMPOK))
		{
			return false;
		}
		if (!object.Equals(KBDMOODGKDM, FAGMGGJEEDO.KBDMOODGKDM))
		{
			return false;
		}
		if (NOPPOOHFHIA != FAGMGGJEEDO.NOPPOOHFHIA)
		{
			return false;
		}
		if (EPIIAECLCGJ != FAGMGGJEEDO.EPIIAECLCGJ)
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
	public void MergeFrom(MGDKDFAOOAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.LDLJPPEGHJO != null)
		{
			if (LDLJPPEGHJO == null)
			{
				LDLJPPEGHJO = new JPKBLHJDOAI();
			}
			POCDOGDOJGI.MergeFrom(FAGMGGJEEDO.POCDOGDOJGI);
		}
		if (FAGMGGJEEDO.DLNCFCOOGAF)
		{
			DLNCFCOOGAF = FAGMGGJEEDO.DLNCFCOOGAF;
		}
		if (FAGMGGJEEDO.KDIJAKEGGBL)
		{
			KDIJAKEGGBL = FAGMGGJEEDO.KDIJAKEGGBL;
		}
		JPDINACMPOK.Add(FAGMGGJEEDO.JPDINACMPOK);
		if (FAGMGGJEEDO.IBDMFOLKENP != null)
		{
			if (IBDMFOLKENP == null)
			{
				IBDMFOLKENP = new JPKBLHJDOAI();
			}
			KBDMOODGKDM.MergeFrom(FAGMGGJEEDO.KBDMOODGKDM);
		}
		if (FAGMGGJEEDO.NOPPOOHFHIA != 0)
		{
			NOPPOOHFHIA = FAGMGGJEEDO.NOPPOOHFHIA;
		}
		if (FAGMGGJEEDO.EPIIAECLCGJ != 0)
		{
			EPIIAECLCGJ = FAGMGGJEEDO.EPIIAECLCGJ;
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
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (LDLJPPEGHJO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(POCDOGDOJGI);
		}
		if (DLNCFCOOGAF)
		{
			num += 2;
		}
		if (KDIJAKEGGBL)
		{
			num += 2;
		}
		num += JPDINACMPOK.CalculateSize(BJEDPBBEHCA);
		if (IBDMFOLKENP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBDMOODGKDM);
		}
		if (NOPPOOHFHIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOPPOOHFHIA);
		}
		if (EPIIAECLCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPIIAECLCGJ);
		}
		return num;
	}
}
