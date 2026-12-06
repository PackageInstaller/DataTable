using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ILOGNCEKKGC : IMessage<ILOGNCEKKGC>, IMessage, IEquatable<ILOGNCEKKGC>, IDeepCloneable<ILOGNCEKKGC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ILOGNCEKKGC> MMNJJHHIGGP = new MessageParser<ILOGNCEKKGC>(() => new ILOGNCEKKGC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGBJCMHDNCL = 1;

	private uint FBBFEJBKKDN;

	public const int JHLDCMFAEAO = 2;

	private uint ENNPOHBJMLH;

	public const int BPGHPFIOLFJ = 3;

	private uint BLGFJPIEIEI;

	public const int FOMKANDJMMP = 4;

	private uint GNNKPFDGMKD;

	public const int LNHOCAACAFP = 5;

	private bool CIPIGEEDOFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ILOGNCEKKGC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(78);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPFAJFADBGF
	{
		get
		{
			return FBBFEJBKKDN;
		}
		set
		{
			FBBFEJBKKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OHNDMNKIOLK
	{
		get
		{
			return ENNPOHBJMLH;
		}
		set
		{
			ENNPOHBJMLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DGMKMLBJDDM
	{
		get
		{
			return GNNKPFDGMKD;
		}
		set
		{
			GNNKPFDGMKD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CBGPBGDJGCK
	{
		get
		{
			return CIPIGEEDOFA;
		}
		set
		{
			CIPIGEEDOFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILOGNCEKKGC()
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
	public ILOGNCEKKGC Clone()
	{
		return new ILOGNCEKKGC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JPFAJFADBGF != 0)
		{
			num ^= JPFAJFADBGF.GetHashCode();
		}
		if (OHNDMNKIOLK != 0)
		{
			num ^= OHNDMNKIOLK.GetHashCode();
		}
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (DGMKMLBJDDM != 0)
		{
			num ^= DGMKMLBJDDM.GetHashCode();
		}
		if (CBGPBGDJGCK)
		{
			num ^= CBGPBGDJGCK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ILOGNCEKKGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JPFAJFADBGF != 0)
			{
				JPFAJFADBGF = FAGMGGJEEDO.JPFAJFADBGF;
			}
			if (FAGMGGJEEDO.OHNDMNKIOLK != 0)
			{
				OHNDMNKIOLK = FAGMGGJEEDO.OHNDMNKIOLK;
			}
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.DGMKMLBJDDM != 0)
			{
				DGMKMLBJDDM = FAGMGGJEEDO.DGMKMLBJDDM;
			}
			if (FAGMGGJEEDO.CBGPBGDJGCK)
			{
				CBGPBGDJGCK = FAGMGGJEEDO.CBGPBGDJGCK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29032u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JPFAJFADBGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JPFAJFADBGF);
		}
		if (OHNDMNKIOLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHNDMNKIOLK);
		}
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (DGMKMLBJDDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DGMKMLBJDDM);
		}
		if (CBGPBGDJGCK)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(CBGPBGDJGCK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ILOGNCEKKGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JPFAJFADBGF != FAGMGGJEEDO.JPFAJFADBGF)
		{
			return false;
		}
		if (OHNDMNKIOLK != FAGMGGJEEDO.OHNDMNKIOLK)
		{
			return false;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (DGMKMLBJDDM != FAGMGGJEEDO.DGMKMLBJDDM)
		{
			return false;
		}
		if (CBGPBGDJGCK != FAGMGGJEEDO.CBGPBGDJGCK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILOGNCEKKGC(ILOGNCEKKGC FAGMGGJEEDO)
		: this()
	{
		FBBFEJBKKDN = FAGMGGJEEDO.FBBFEJBKKDN;
		ENNPOHBJMLH = FAGMGGJEEDO.ENNPOHBJMLH;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		GNNKPFDGMKD = FAGMGGJEEDO.GNNKPFDGMKD;
		CIPIGEEDOFA = FAGMGGJEEDO.CIPIGEEDOFA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				JPFAJFADBGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OHNDMNKIOLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DGMKMLBJDDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CBGPBGDJGCK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JPFAJFADBGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPFAJFADBGF);
		}
		if (OHNDMNKIOLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHNDMNKIOLK);
		}
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (DGMKMLBJDDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGMKMLBJDDM);
		}
		if (CBGPBGDJGCK)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILOGNCEKKGC);
	}
}
