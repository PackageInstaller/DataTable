using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ALJEEHMLBKB : FNJFJGIKAEC, IMessage<ALJEEHMLBKB>, IMessage, IEquatable<ALJEEHMLBKB>, IDeepCloneable<ALJEEHMLBKB>
{
	private static readonly MessageParser<ALJEEHMLBKB> MMNJJHHIGGP = new MessageParser<ALJEEHMLBKB>(() => new ALJEEHMLBKB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LIIHPFKAMJH = 2;

	private uint PBLIDFHEBFM;

	public const int DONMNAHAPEF = 3;

	private int KIADFIHEBOA;

	public const int IICKFJMAJPL = 4;

	private string LBCLLGCEHPF = "";

	public const int ACGNEHJCJPF = 5;

	private JPKBLHJDOAI JMLGOAAJGFP;

	[DebuggerNonUserCode]
	public static MessageParser<ALJEEHMLBKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSystemAttrReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MJFOKKLDAHN
	{
		get
		{
			return PBLIDFHEBFM;
		}
		set
		{
			PBLIDFHEBFM = value;
		}
	}

	[DebuggerNonUserCode]
	public int EAJIPAJNGOG
	{
		get
		{
			return KIADFIHEBOA;
		}
		set
		{
			KIADFIHEBOA = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LNCOPPOEFLL
	{
		get
		{
			return JMLGOAAJGFP;
		}
		set
		{
			JMLGOAAJGFP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PODMOKGJGJN => MJFOKKLDAHN;

	public int EMOKBDNACKN => EAJIPAJNGOG;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public JPKBLHJDOAI NALBOGJHKLA => LNCOPPOEFLL;

	[DebuggerNonUserCode]
	public void MergeFrom(ALJEEHMLBKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MJFOKKLDAHN != 0)
		{
			MJFOKKLDAHN = FAGMGGJEEDO.MJFOKKLDAHN;
		}
		if (FAGMGGJEEDO.EAJIPAJNGOG != 0)
		{
			EAJIPAJNGOG = FAGMGGJEEDO.EAJIPAJNGOG;
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.JMLGOAAJGFP != null)
		{
			if (JMLGOAAJGFP == null)
			{
				JMLGOAAJGFP = new JPKBLHJDOAI();
			}
			LNCOPPOEFLL.MergeFrom(FAGMGGJEEDO.LNCOPPOEFLL);
		}
	}

	[DebuggerNonUserCode]
	public ALJEEHMLBKB(ALJEEHMLBKB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBLIDFHEBFM = FAGMGGJEEDO.PBLIDFHEBFM;
		KIADFIHEBOA = FAGMGGJEEDO.KIADFIHEBOA;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		LNCOPPOEFLL = ((FAGMGGJEEDO.JMLGOAAJGFP != null) ? FAGMGGJEEDO.LNCOPPOEFLL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(ALJEEHMLBKB FAGMGGJEEDO)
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
		if (MJFOKKLDAHN != FAGMGGJEEDO.MJFOKKLDAHN)
		{
			return false;
		}
		if (EAJIPAJNGOG != FAGMGGJEEDO.EAJIPAJNGOG)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (!object.Equals(LNCOPPOEFLL, FAGMGGJEEDO.LNCOPPOEFLL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ALJEEHMLBKB Clone()
	{
		return new ALJEEHMLBKB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MJFOKKLDAHN != 0)
		{
			num ^= MJFOKKLDAHN.GetHashCode();
		}
		if (EAJIPAJNGOG != 0)
		{
			num ^= EAJIPAJNGOG.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (JMLGOAAJGFP != null)
		{
			num ^= LNCOPPOEFLL.GetHashCode();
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
			case 16u:
				MJFOKKLDAHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAJIPAJNGOG = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (JMLGOAAJGFP == null)
				{
					JMLGOAAJGFP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMLGOAAJGFP);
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
		if (MJFOKKLDAHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJFOKKLDAHN);
		}
		if (EAJIPAJNGOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EAJIPAJNGOG);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (JMLGOAAJGFP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNCOPPOEFLL);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public ALJEEHMLBKB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MJFOKKLDAHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJFOKKLDAHN);
		}
		if (EAJIPAJNGOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(EAJIPAJNGOG);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (JMLGOAAJGFP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LNCOPPOEFLL);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALJEEHMLBKB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
