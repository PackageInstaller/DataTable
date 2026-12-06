using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GDHOLMALIPN : IMessage<GDHOLMALIPN>, IMessage, IEquatable<GDHOLMALIPN>, IDeepCloneable<GDHOLMALIPN>, IBufferMessage
{
	public enum BGMAKDKFMBJ
	{
		None = 0,
		Bag = 5
	}

	private static readonly MessageParser<GDHOLMALIPN> MMNJJHHIGGP = new MessageParser<GDHOLMALIPN>(() => new GDHOLMALIPN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DCPNIIOJOCH = 1;

	private uint APNMEOPBCKI;

	public const int LDEDPMCNDGJ = 2;

	private BNDOBNBJFBP CKOGDKBLCGM;

	public const int GDKHBOOJABM = 3;

	private uint AGOIOPCCHFG;

	public const int LHJBCCHLLHB = 4;

	private uint OABFILPBLDD;

	public const int JMCJEGIBDFJ = 5;

	public const int PMAAPNJJNGE = 6;

	private uint OBDNOOOCDFE;

	public const int CHNDMOOMOAM = 7;

	private uint OOABCLEGIKH;

	private object EJAAPEFDGPF;

	private BGMAKDKFMBJ LLFLPKCBCOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GDHOLMALIPN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP BEGGJMADLDC
	{
		get
		{
			return CKOGDKBLCGM;
		}
		set
		{
			CKOGDKBLCGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FNLEFMLEHNK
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
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB HOHEIBLEKPC
	{
		get
		{
			if (LLFLPKCBCOF != BGMAKDKFMBJ.Bag)
			{
				return null;
			}
			return (HOPJKOJOIEB)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? BGMAKDKFMBJ.Bag : BGMAKDKFMBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HOMIJOAIJHL
	{
		get
		{
			return OOABCLEGIKH;
		}
		set
		{
			OOABCLEGIKH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGMAKDKFMBJ NKPBLBNDFCH => LLFLPKCBCOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GDHOLMALIPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.CKOGDKBLCGM != null)
		{
			if (CKOGDKBLCGM == null)
			{
				BEGGJMADLDC = new BNDOBNBJFBP();
			}
			BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != 0)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.JOGLHHDALBE != 0)
		{
			JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
		}
		if (FAGMGGJEEDO.HOMIJOAIJHL != 0)
		{
			HOMIJOAIJHL = FAGMGGJEEDO.HOMIJOAIJHL;
		}
		BGMAKDKFMBJ bGMAKDKFMBJ = FAGMGGJEEDO.NKPBLBNDFCH;
		if (bGMAKDKFMBJ == BGMAKDKFMBJ.Bag)
		{
			if (HOHEIBLEKPC == null)
			{
				HOHEIBLEKPC = new HOPJKOJOIEB();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GDHOLMALIPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (HOMIJOAIJHL != FAGMGGJEEDO.HOMIJOAIJHL)
		{
			return false;
		}
		if (NKPBLBNDFCH != FAGMGGJEEDO.NKPBLBNDFCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (CKOGDKBLCGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (LLFLPKCBCOF == BGMAKDKFMBJ.Bag)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (JOGLHHDALBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JOGLHHDALBE);
		}
		if (HOMIJOAIJHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HOMIJOAIJHL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDHOLMALIPN()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void FMFCHAEMEBE()
	{
		LLFLPKCBCOF = BGMAKDKFMBJ.None;
		EJAAPEFDGPF = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (CKOGDKBLCGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (LLFLPKCBCOF == BGMAKDKFMBJ.Bag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (JOGLHHDALBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOGLHHDALBE);
		}
		if (HOMIJOAIJHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOMIJOAIJHL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDHOLMALIPN Clone()
	{
		return new GDHOLMALIPN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (CKOGDKBLCGM != null)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (LLFLPKCBCOF == BGMAKDKFMBJ.Bag)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (JOGLHHDALBE != 0)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (HOMIJOAIJHL != 0)
		{
			num ^= HOMIJOAIJHL.GetHashCode();
		}
		num ^= (int)LLFLPKCBCOF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CKOGDKBLCGM == null)
				{
					BEGGJMADLDC = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
				break;
			case 24u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
			{
				HOPJKOJOIEB hOPJKOJOIEB = new HOPJKOJOIEB();
				if (LLFLPKCBCOF == BGMAKDKFMBJ.Bag)
				{
					hOPJKOJOIEB.MergeFrom(HOHEIBLEKPC);
				}
				NJLELAOLJLP.ReadMessage(hOPJKOJOIEB);
				HOHEIBLEKPC = hOPJKOJOIEB;
				break;
			}
			case 48u:
				JOGLHHDALBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HOMIJOAIJHL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDHOLMALIPN(GDHOLMALIPN FAGMGGJEEDO)
		: this()
	{
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		OOABCLEGIKH = FAGMGGJEEDO.OOABCLEGIKH;
		BGMAKDKFMBJ bGMAKDKFMBJ = FAGMGGJEEDO.NKPBLBNDFCH;
		if (bGMAKDKFMBJ == BGMAKDKFMBJ.Bag)
		{
			HOHEIBLEKPC = FAGMGGJEEDO.HOHEIBLEKPC.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDHOLMALIPN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
