using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HPCCMIFMEHI : FNJFJGIKAEC, IMessage<HPCCMIFMEHI>, IMessage, IEquatable<HPCCMIFMEHI>, IDeepCloneable<HPCCMIFMEHI>
{
	private static readonly MessageParser<HPCCMIFMEHI> MMNJJHHIGGP = new MessageParser<HPCCMIFMEHI>(() => new HPCCMIFMEHI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EBNOCMOEAIK = 2;

	private string KGLCELKPPAP = "";

	public const int NNKFMGFKFMJ = 3;

	private JPKBLHJDOAI LHLLHINPLJD;

	public const int GADCBGNPEHI = 4;

	private uint KIPJHMDKCKE;

	public const int NKNFFIHLHEP = 5;

	private string JCCHPCLKLPK = "";

	public const int JNLHIGIBJAB = 6;

	private string CEEFBHBOAPF = "";

	[DebuggerNonUserCode]
	public static MessageParser<HPCCMIFMEHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemTagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OKBKLKCKPGJ
	{
		get
		{
			return KGLCELKPPAP;
		}
		set
		{
			KGLCELKPPAP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BCHCDGFEOFA
	{
		get
		{
			return LHLLHINPLJD;
		}
		set
		{
			LHLLHINPLJD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MICMKHPPDJB
	{
		get
		{
			return KIPJHMDKCKE;
		}
		set
		{
			KIPJHMDKCKE = value;
		}
	}

	[DebuggerNonUserCode]
	public string HJODIAIEPCJ
	{
		get
		{
			return JCCHPCLKLPK;
		}
		set
		{
			JCCHPCLKLPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JMINAJFPGHL
	{
		get
		{
			return CEEFBHBOAPF;
		}
		set
		{
			CEEFBHBOAPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LDEIOEHPNFG => OKBKLKCKPGJ;

	public JPKBLHJDOAI PKJLMHBCCAP => BCHCDGFEOFA;

	public uint ELHFLBNCPNI => MICMKHPPDJB;

	public string DBCFOPGIJNN => HJODIAIEPCJ;

	public string DEEOIDMIMBD => JMINAJFPGHL;

	[DebuggerNonUserCode]
	public HPCCMIFMEHI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPCCMIFMEHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OKBKLKCKPGJ.Length != 0)
		{
			OKBKLKCKPGJ = FAGMGGJEEDO.OKBKLKCKPGJ;
		}
		if (FAGMGGJEEDO.LHLLHINPLJD != null)
		{
			if (LHLLHINPLJD == null)
			{
				LHLLHINPLJD = new JPKBLHJDOAI();
			}
			BCHCDGFEOFA.MergeFrom(FAGMGGJEEDO.BCHCDGFEOFA);
		}
		if (FAGMGGJEEDO.MICMKHPPDJB != 0)
		{
			MICMKHPPDJB = FAGMGGJEEDO.MICMKHPPDJB;
		}
		if (FAGMGGJEEDO.HJODIAIEPCJ.Length != 0)
		{
			HJODIAIEPCJ = FAGMGGJEEDO.HJODIAIEPCJ;
		}
		if (FAGMGGJEEDO.JMINAJFPGHL.Length != 0)
		{
			JMINAJFPGHL = FAGMGGJEEDO.JMINAJFPGHL;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPCCMIFMEHI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKBKLKCKPGJ);
		}
		if (LHLLHINPLJD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BCHCDGFEOFA);
		}
		if (MICMKHPPDJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MICMKHPPDJB);
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJODIAIEPCJ);
		}
		if (JMINAJFPGHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JMINAJFPGHL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HPCCMIFMEHI FAGMGGJEEDO)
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
		if (OKBKLKCKPGJ != FAGMGGJEEDO.OKBKLKCKPGJ)
		{
			return false;
		}
		if (!object.Equals(BCHCDGFEOFA, FAGMGGJEEDO.BCHCDGFEOFA))
		{
			return false;
		}
		if (MICMKHPPDJB != FAGMGGJEEDO.MICMKHPPDJB)
		{
			return false;
		}
		if (HJODIAIEPCJ != FAGMGGJEEDO.HJODIAIEPCJ)
		{
			return false;
		}
		if (JMINAJFPGHL != FAGMGGJEEDO.JMINAJFPGHL)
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HPCCMIFMEHI(HPCCMIFMEHI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KGLCELKPPAP = FAGMGGJEEDO.KGLCELKPPAP;
		BCHCDGFEOFA = ((FAGMGGJEEDO.LHLLHINPLJD != null) ? FAGMGGJEEDO.BCHCDGFEOFA.Clone() : null);
		KIPJHMDKCKE = FAGMGGJEEDO.KIPJHMDKCKE;
		JCCHPCLKLPK = FAGMGGJEEDO.JCCHPCLKLPK;
		CEEFBHBOAPF = FAGMGGJEEDO.CEEFBHBOAPF;
	}

	[DebuggerNonUserCode]
	public HPCCMIFMEHI Clone()
	{
		return new HPCCMIFMEHI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OKBKLKCKPGJ);
		}
		if (LHLLHINPLJD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BCHCDGFEOFA);
		}
		if (MICMKHPPDJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MICMKHPPDJB);
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HJODIAIEPCJ);
		}
		if (JMINAJFPGHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JMINAJFPGHL);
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
		if (OKBKLKCKPGJ.Length != 0)
		{
			num ^= OKBKLKCKPGJ.GetHashCode();
		}
		if (LHLLHINPLJD != null)
		{
			num ^= BCHCDGFEOFA.GetHashCode();
		}
		if (MICMKHPPDJB != 0)
		{
			num ^= MICMKHPPDJB.GetHashCode();
		}
		if (HJODIAIEPCJ.Length != 0)
		{
			num ^= HJODIAIEPCJ.GetHashCode();
		}
		if (JMINAJFPGHL.Length != 0)
		{
			num ^= JMINAJFPGHL.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OKBKLKCKPGJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (LHLLHINPLJD == null)
				{
					LHLLHINPLJD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LHLLHINPLJD);
				break;
			case 32u:
				MICMKHPPDJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				HJODIAIEPCJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				JMINAJFPGHL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
