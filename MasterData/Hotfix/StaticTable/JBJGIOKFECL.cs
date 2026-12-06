using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JBJGIOKFECL : FNJFJGIKAEC, IMessage<JBJGIOKFECL>, IMessage, IEquatable<JBJGIOKFECL>, IDeepCloneable<JBJGIOKFECL>
{
	private static readonly MessageParser<JBJGIOKFECL> MMNJJHHIGGP = new MessageParser<JBJGIOKFECL>(() => new JBJGIOKFECL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJOJOCCODOF = 2;

	private uint OKCIGEFNANL;

	public const int IDABACIBPJO = 3;

	private uint HDABGDLNNJC;

	public const int JKOLDLPFGLH = 4;

	private uint FDBHIMEIBBE;

	public const int BNLCCHEGLAM = 5;

	private uint BFIOLIHGCJP;

	public const int FPBKNODNFHM = 6;

	private JPKBLHJDOAI KMHBKFLOECP;

	public const int OFACCIIPPIH = 7;

	private uint JAIGPJAILGG;

	[DebuggerNonUserCode]
	public static MessageParser<JBJGIOKFECL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleIndexReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEHDNCNJFMA
	{
		get
		{
			return HDABGDLNNJC;
		}
		set
		{
			HDABGDLNNJC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJBCOFPJPBM
	{
		get
		{
			return FDBHIMEIBBE;
		}
		set
		{
			FDBHIMEIBBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJFCGCAIDDB
	{
		get
		{
			return BFIOLIHGCJP;
		}
		set
		{
			BFIOLIHGCJP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ADDENNPBIDI
	{
		get
		{
			return KMHBKFLOECP;
		}
		set
		{
			KMHBKFLOECP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NJIEPLGIKBO
	{
		get
		{
			return JAIGPJAILGG;
		}
		set
		{
			JAIGPJAILGG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public uint MJMJCFOACKK => FEHDNCNJFMA;

	public uint KMEHEFAAGBL => PJBCOFPJPBM;

	public uint DGIMFCDOJKL => BJFCGCAIDDB;

	public JPKBLHJDOAI JFEHKBCGIOB => ADDENNPBIDI;

	public uint ACCIGPJMFCH => NJIEPLGIKBO;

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
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FEHDNCNJFMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PJBCOFPJPBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BJFCGCAIDDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (KMHBKFLOECP == null)
				{
					KMHBKFLOECP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KMHBKFLOECP);
				break;
			case 56u:
				NJIEPLGIKBO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JBJGIOKFECL Clone()
	{
		return new JBJGIOKFECL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (FEHDNCNJFMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FEHDNCNJFMA);
		}
		if (PJBCOFPJPBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PJBCOFPJPBM);
		}
		if (BJFCGCAIDDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJFCGCAIDDB);
		}
		if (KMHBKFLOECP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ADDENNPBIDI);
		}
		if (NJIEPLGIKBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NJIEPLGIKBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JBJGIOKFECL FAGMGGJEEDO)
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
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (FEHDNCNJFMA != FAGMGGJEEDO.FEHDNCNJFMA)
		{
			return false;
		}
		if (PJBCOFPJPBM != FAGMGGJEEDO.PJBCOFPJPBM)
		{
			return false;
		}
		if (BJFCGCAIDDB != FAGMGGJEEDO.BJFCGCAIDDB)
		{
			return false;
		}
		if (!object.Equals(ADDENNPBIDI, FAGMGGJEEDO.ADDENNPBIDI))
		{
			return false;
		}
		if (NJIEPLGIKBO != FAGMGGJEEDO.NJIEPLGIKBO)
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
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (FEHDNCNJFMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEHDNCNJFMA);
		}
		if (PJBCOFPJPBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJBCOFPJPBM);
		}
		if (BJFCGCAIDDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJFCGCAIDDB);
		}
		if (KMHBKFLOECP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ADDENNPBIDI);
		}
		if (NJIEPLGIKBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJIEPLGIKBO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBJGIOKFECL);
	}

	[DebuggerNonUserCode]
	public JBJGIOKFECL(JBJGIOKFECL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		HDABGDLNNJC = FAGMGGJEEDO.HDABGDLNNJC;
		FDBHIMEIBBE = FAGMGGJEEDO.FDBHIMEIBBE;
		BFIOLIHGCJP = FAGMGGJEEDO.BFIOLIHGCJP;
		ADDENNPBIDI = ((FAGMGGJEEDO.KMHBKFLOECP != null) ? FAGMGGJEEDO.ADDENNPBIDI.Clone() : null);
		JAIGPJAILGG = FAGMGGJEEDO.JAIGPJAILGG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBJGIOKFECL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		if (FAGMGGJEEDO.FEHDNCNJFMA != 0)
		{
			FEHDNCNJFMA = FAGMGGJEEDO.FEHDNCNJFMA;
		}
		if (FAGMGGJEEDO.PJBCOFPJPBM != 0)
		{
			PJBCOFPJPBM = FAGMGGJEEDO.PJBCOFPJPBM;
		}
		if (FAGMGGJEEDO.BJFCGCAIDDB != 0)
		{
			BJFCGCAIDDB = FAGMGGJEEDO.BJFCGCAIDDB;
		}
		if (FAGMGGJEEDO.KMHBKFLOECP != null)
		{
			if (KMHBKFLOECP == null)
			{
				KMHBKFLOECP = new JPKBLHJDOAI();
			}
			ADDENNPBIDI.MergeFrom(FAGMGGJEEDO.ADDENNPBIDI);
		}
		if (FAGMGGJEEDO.NJIEPLGIKBO != 0)
		{
			NJIEPLGIKBO = FAGMGGJEEDO.NJIEPLGIKBO;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JBJGIOKFECL()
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
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (FEHDNCNJFMA != 0)
		{
			num ^= FEHDNCNJFMA.GetHashCode();
		}
		if (PJBCOFPJPBM != 0)
		{
			num ^= PJBCOFPJPBM.GetHashCode();
		}
		if (BJFCGCAIDDB != 0)
		{
			num ^= BJFCGCAIDDB.GetHashCode();
		}
		if (KMHBKFLOECP != null)
		{
			num ^= ADDENNPBIDI.GetHashCode();
		}
		if (NJIEPLGIKBO != 0)
		{
			num ^= NJIEPLGIKBO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
