using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class BEPJFHPALEK : IMessage<BEPJFHPALEK>, IMessage, IEquatable<BEPJFHPALEK>, IDeepCloneable<BEPJFHPALEK>, IBufferMessage
{
	private static readonly MessageParser<BEPJFHPALEK> MMNJJHHIGGP = new MessageParser<BEPJFHPALEK>(() => new BEPJFHPALEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int AFDLJKJACPF = 2;

	private GDLIIIJNPAE ENKHHFMNEDH;

	public const int GDKHBOOJABM = 3;

	private int AGOIOPCCHFG;

	public const int MNBLIKOHKAM = 4;

	private int ANHBDDENHBK;

	public const int CMPMLCEPOMK = 5;

	private POEKPBOKCDI CLEBKHOHLHD;

	public const int OJECHPMHACE = 6;

	private MFOCBPNGPFI FAMPOOOOBCJ;

	public const int PLJKBCGBMME = 7;

	private bool FBAADHFONOL;

	public const int CDJNLBGGOBH = 8;

	private bool DBIPNGNNEMD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BEPJFHPALEK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BJHIGAPDGBP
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
	[GeneratedCode("protoc", null)]
	public GDLIIIJNPAE JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KFEFKPKMNBF
	{
		get
		{
			return ANHBDDENHBK;
		}
		set
		{
			ANHBDDENHBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POEKPBOKCDI CKPKDMGBDLE
	{
		get
		{
			return CLEBKHOHLHD;
		}
		set
		{
			CLEBKHOHLHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFOCBPNGPFI NDMLNFIJCLI
	{
		get
		{
			return FAMPOOOOBCJ;
		}
		set
		{
			FAMPOOOOBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JFJGMMKALLB
	{
		get
		{
			return FBAADHFONOL;
		}
		set
		{
			FBAADHFONOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JEFEMCKKLPN
	{
		get
		{
			return DBIPNGNNEMD;
		}
		set
		{
			DBIPNGNNEMD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BEPJFHPALEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ENKHHFMNEDH != null)
		{
			if (ENKHHFMNEDH == null)
			{
				JECALPKCGAH = new GDLIIIJNPAE();
			}
			JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.KFEFKPKMNBF != 0)
		{
			KFEFKPKMNBF = FAGMGGJEEDO.KFEFKPKMNBF;
		}
		if (FAGMGGJEEDO.CLEBKHOHLHD != null)
		{
			if (CLEBKHOHLHD == null)
			{
				CKPKDMGBDLE = new POEKPBOKCDI();
			}
			CKPKDMGBDLE.MergeFrom(FAGMGGJEEDO.CKPKDMGBDLE);
		}
		if (FAGMGGJEEDO.FAMPOOOOBCJ != null)
		{
			if (FAMPOOOOBCJ == null)
			{
				NDMLNFIJCLI = new MFOCBPNGPFI();
			}
			NDMLNFIJCLI.MergeFrom(FAGMGGJEEDO.NDMLNFIJCLI);
		}
		if (FAGMGGJEEDO.JFJGMMKALLB)
		{
			JFJGMMKALLB = FAGMGGJEEDO.JFJGMMKALLB;
		}
		if (FAGMGGJEEDO.JEFEMCKKLPN)
		{
			JEFEMCKKLPN = FAGMGGJEEDO.JEFEMCKKLPN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (ENKHHFMNEDH == null)
				{
					JECALPKCGAH = new GDLIIIJNPAE();
				}
				NJLELAOLJLP.ReadMessage(JECALPKCGAH);
				break;
			case 24u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				KFEFKPKMNBF = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				if (CLEBKHOHLHD == null)
				{
					CKPKDMGBDLE = new POEKPBOKCDI();
				}
				NJLELAOLJLP.ReadMessage(CKPKDMGBDLE);
				break;
			case 50u:
				if (FAMPOOOOBCJ == null)
				{
					NDMLNFIJCLI = new MFOCBPNGPFI();
				}
				NJLELAOLJLP.ReadMessage(NDMLNFIJCLI);
				break;
			case 56u:
				JFJGMMKALLB = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				JEFEMCKKLPN = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (ENKHHFMNEDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(FNLEFMLEHNK);
		}
		if (KFEFKPKMNBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KFEFKPKMNBF);
		}
		if (CLEBKHOHLHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CKPKDMGBDLE);
		}
		if (FAMPOOOOBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NDMLNFIJCLI);
		}
		if (JFJGMMKALLB)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(JFJGMMKALLB);
		}
		if (JEFEMCKKLPN)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(JEFEMCKKLPN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ENKHHFMNEDH != null)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (KFEFKPKMNBF != 0)
		{
			num ^= KFEFKPKMNBF.GetHashCode();
		}
		if (CLEBKHOHLHD != null)
		{
			num ^= CKPKDMGBDLE.GetHashCode();
		}
		if (FAMPOOOOBCJ != null)
		{
			num ^= NDMLNFIJCLI.GetHashCode();
		}
		if (JFJGMMKALLB)
		{
			num ^= JFJGMMKALLB.GetHashCode();
		}
		if (JEFEMCKKLPN)
		{
			num ^= JEFEMCKKLPN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEPJFHPALEK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BEPJFHPALEK FAGMGGJEEDO)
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
		if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (KFEFKPKMNBF != FAGMGGJEEDO.KFEFKPKMNBF)
		{
			return false;
		}
		if (!object.Equals(CKPKDMGBDLE, FAGMGGJEEDO.CKPKDMGBDLE))
		{
			return false;
		}
		if (!object.Equals(NDMLNFIJCLI, FAGMGGJEEDO.NDMLNFIJCLI))
		{
			return false;
		}
		if (JFJGMMKALLB != FAGMGGJEEDO.JFJGMMKALLB)
		{
			return false;
		}
		if (JEFEMCKKLPN != FAGMGGJEEDO.JEFEMCKKLPN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (ENKHHFMNEDH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FNLEFMLEHNK);
		}
		if (KFEFKPKMNBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFEFKPKMNBF);
		}
		if (CLEBKHOHLHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKPKDMGBDLE);
		}
		if (FAMPOOOOBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDMLNFIJCLI);
		}
		if (JFJGMMKALLB)
		{
			num += 2;
		}
		if (JEFEMCKKLPN)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BEPJFHPALEK Clone()
	{
		return new BEPJFHPALEK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BEPJFHPALEK(BEPJFHPALEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENKHHFMNEDH = ((FAGMGGJEEDO.ENKHHFMNEDH != null) ? FAGMGGJEEDO.ENKHHFMNEDH.Clone() : null);
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		ANHBDDENHBK = FAGMGGJEEDO.ANHBDDENHBK;
		CLEBKHOHLHD = ((FAGMGGJEEDO.CLEBKHOHLHD != null) ? FAGMGGJEEDO.CLEBKHOHLHD.Clone() : null);
		FAMPOOOOBCJ = ((FAGMGGJEEDO.FAMPOOOOBCJ != null) ? FAGMGGJEEDO.FAMPOOOOBCJ.Clone() : null);
		FBAADHFONOL = FAGMGGJEEDO.FBAADHFONOL;
		DBIPNGNNEMD = FAGMGGJEEDO.DBIPNGNNEMD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEPJFHPALEK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
