using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IANFKFLLLAJ : FNJFJGIKAEC, IMessage<IANFKFLLLAJ>, IMessage, IEquatable<IANFKFLLLAJ>, IDeepCloneable<IANFKFLLLAJ>
{
	private static readonly MessageParser<IANFKFLLLAJ> MMNJJHHIGGP = new MessageParser<IANFKFLLLAJ>(() => new IANFKFLLLAJ());

	public const int BADHNPBLCED = 1;

	private uint LJCIAGCAIDH;

	public const int NBMHOPHOEGJ = 2;

	private bool EAPDCBJGBDA;

	public const int HIJACPGMAIF = 3;

	private JPKBLHJDOAI EGKLDACDHPO;

	public const int KJFBLJGCNDA = 4;

	private string MLGBDEONDCE = "";

	public const int GPGPMJPNOEB = 5;

	private string ALNDPKGKOOO = "";

	public const int BECPKKFGMMC = 6;

	private string NAFGCBANKPN = "";

	public const int HGDPAEDOMCG = 7;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<IANFKFLLLAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMessageboardWeatherReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NJNNJJOKKFO
	{
		get
		{
			return EAPDCBJGBDA;
		}
		set
		{
			EAPDCBJGBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DHDCJBHOEKF
	{
		get
		{
			return EGKLDACDHPO;
		}
		set
		{
			EGKLDACDHPO = value;
		}
	}

	[DebuggerNonUserCode]
	public string ALAAKEFJAHM
	{
		get
		{
			return MLGBDEONDCE;
		}
		set
		{
			MLGBDEONDCE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KHNMGILLIGK
	{
		get
		{
			return ALNDPKGKOOO;
		}
		set
		{
			ALNDPKGKOOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GNBGPLIDGMJ
	{
		get
		{
			return NAFGCBANKPN;
		}
		set
		{
			NAFGCBANKPN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint OBMOLPPDAGM => KCLNHFELMPA;

	public bool BFFJNJNKIFO => NJNNJJOKKFO;

	public JPKBLHJDOAI PILCIILECJM => DHDCJBHOEKF;

	public string IDAHIGJHMAM => ALAAKEFJAHM;

	public string CBMKANNKFBB => KHNMGILLIGK;

	public string MFNCGBIGOCJ => GNBGPLIDGMJ;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (NJNNJJOKKFO)
		{
			num ^= NJNNJJOKKFO.GetHashCode();
		}
		if (EGKLDACDHPO != null)
		{
			num ^= DHDCJBHOEKF.GetHashCode();
		}
		if (ALAAKEFJAHM.Length != 0)
		{
			num ^= ALAAKEFJAHM.GetHashCode();
		}
		if (KHNMGILLIGK.Length != 0)
		{
			num ^= KHNMGILLIGK.GetHashCode();
		}
		if (GNBGPLIDGMJ.Length != 0)
		{
			num ^= GNBGPLIDGMJ.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
		}
		if (NJNNJJOKKFO)
		{
			num += 2;
		}
		if (EGKLDACDHPO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DHDCJBHOEKF);
		}
		if (ALAAKEFJAHM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ALAAKEFJAHM);
		}
		if (KHNMGILLIGK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHNMGILLIGK);
		}
		if (GNBGPLIDGMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GNBGPLIDGMJ);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NJNNJJOKKFO = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				if (EGKLDACDHPO == null)
				{
					EGKLDACDHPO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EGKLDACDHPO);
				break;
			case 34u:
				ALAAKEFJAHM = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KHNMGILLIGK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				GNBGPLIDGMJ = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IANFKFLLLAJ(IANFKFLLLAJ FAGMGGJEEDO)
		: this()
	{
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
		EAPDCBJGBDA = FAGMGGJEEDO.EAPDCBJGBDA;
		DHDCJBHOEKF = ((FAGMGGJEEDO.EGKLDACDHPO != null) ? FAGMGGJEEDO.DHDCJBHOEKF.Clone() : null);
		MLGBDEONDCE = FAGMGGJEEDO.MLGBDEONDCE;
		ALNDPKGKOOO = FAGMGGJEEDO.ALNDPKGKOOO;
		NAFGCBANKPN = FAGMGGJEEDO.NAFGCBANKPN;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public IANFKFLLLAJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
		if (NJNNJJOKKFO)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NJNNJJOKKFO);
		}
		if (EGKLDACDHPO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DHDCJBHOEKF);
		}
		if (ALAAKEFJAHM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ALAAKEFJAHM);
		}
		if (KHNMGILLIGK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KHNMGILLIGK);
		}
		if (GNBGPLIDGMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GNBGPLIDGMJ);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public IANFKFLLLAJ Clone()
	{
		return new IANFKFLLLAJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IANFKFLLLAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		if (NJNNJJOKKFO != FAGMGGJEEDO.NJNNJJOKKFO)
		{
			return false;
		}
		if (!object.Equals(DHDCJBHOEKF, FAGMGGJEEDO.DHDCJBHOEKF))
		{
			return false;
		}
		if (ALAAKEFJAHM != FAGMGGJEEDO.ALAAKEFJAHM)
		{
			return false;
		}
		if (KHNMGILLIGK != FAGMGGJEEDO.KHNMGILLIGK)
		{
			return false;
		}
		if (GNBGPLIDGMJ != FAGMGGJEEDO.GNBGPLIDGMJ)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IANFKFLLLAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KCLNHFELMPA != 0)
		{
			KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
		}
		if (FAGMGGJEEDO.NJNNJJOKKFO)
		{
			NJNNJJOKKFO = FAGMGGJEEDO.NJNNJJOKKFO;
		}
		if (FAGMGGJEEDO.EGKLDACDHPO != null)
		{
			if (EGKLDACDHPO == null)
			{
				EGKLDACDHPO = new JPKBLHJDOAI();
			}
			DHDCJBHOEKF.MergeFrom(FAGMGGJEEDO.DHDCJBHOEKF);
		}
		if (FAGMGGJEEDO.ALAAKEFJAHM.Length != 0)
		{
			ALAAKEFJAHM = FAGMGGJEEDO.ALAAKEFJAHM;
		}
		if (FAGMGGJEEDO.KHNMGILLIGK.Length != 0)
		{
			KHNMGILLIGK = FAGMGGJEEDO.KHNMGILLIGK;
		}
		if (FAGMGGJEEDO.GNBGPLIDGMJ.Length != 0)
		{
			GNBGPLIDGMJ = FAGMGGJEEDO.GNBGPLIDGMJ;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IANFKFLLLAJ);
	}

	public override long GetID()
	{
		return KCLNHFELMPA;
	}
}
