using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IAIFPAOLDII : FNJFJGIKAEC, IMessage<IAIFPAOLDII>, IMessage, IEquatable<IAIFPAOLDII>, IDeepCloneable<IAIFPAOLDII>
{
	private static readonly MessageParser<IAIFPAOLDII> MMNJJHHIGGP = new MessageParser<IAIFPAOLDII>(() => new IAIFPAOLDII());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NNKFMGFKFMJ = 2;

	private string LHLLHINPLJD = "";

	public const int EBNOCMOEAIK = 3;

	private string KGLCELKPPAP = "";

	[DebuggerNonUserCode]
	public static MessageParser<IAIFPAOLDII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialPageTagsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BCHCDGFEOFA
	{
		get
		{
			return LHLLHINPLJD;
		}
		set
		{
			LHLLHINPLJD = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PKJLMHBCCAP => BCHCDGFEOFA;

	public string LDEIOEHPNFG => OKBKLKCKPGJ;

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
				BCHCDGFEOFA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OKBKLKCKPGJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IAIFPAOLDII()
	{
	}

	[DebuggerNonUserCode]
	public IAIFPAOLDII(IAIFPAOLDII FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LHLLHINPLJD = FAGMGGJEEDO.LHLLHINPLJD;
		KGLCELKPPAP = FAGMGGJEEDO.KGLCELKPPAP;
	}

	[DebuggerNonUserCode]
	public bool Equals(IAIFPAOLDII FAGMGGJEEDO)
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
		if (BCHCDGFEOFA != FAGMGGJEEDO.BCHCDGFEOFA)
		{
			return false;
		}
		if (OKBKLKCKPGJ != FAGMGGJEEDO.OKBKLKCKPGJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IAIFPAOLDII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BCHCDGFEOFA.Length != 0)
			{
				BCHCDGFEOFA = FAGMGGJEEDO.BCHCDGFEOFA;
			}
			if (FAGMGGJEEDO.OKBKLKCKPGJ.Length != 0)
			{
				OKBKLKCKPGJ = FAGMGGJEEDO.OKBKLKCKPGJ;
			}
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
		if (BCHCDGFEOFA.Length != 0)
		{
			num ^= BCHCDGFEOFA.GetHashCode();
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			num ^= OKBKLKCKPGJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BCHCDGFEOFA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCHCDGFEOFA);
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKBKLKCKPGJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAIFPAOLDII);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BCHCDGFEOFA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BCHCDGFEOFA);
		}
		if (OKBKLKCKPGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OKBKLKCKPGJ);
		}
	}

	[DebuggerNonUserCode]
	public IAIFPAOLDII Clone()
	{
		return new IAIFPAOLDII(this);
	}
}
