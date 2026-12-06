using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFFICAMIAOC : IMessage<MFFICAMIAOC>, IMessage, IEquatable<MFFICAMIAOC>, IDeepCloneable<MFFICAMIAOC>, IBufferMessage
{
	private static readonly MessageParser<MFFICAMIAOC> MMNJJHHIGGP = new MessageParser<MFFICAMIAOC>(() => new MFFICAMIAOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 2;

	private uint LEEGEFDPOFE;

	public const int LOAPFBHDOMJ = 3;

	private uint OBENDHOHDBJ;

	public const int LAJALFJENKH = 4;

	private uint PIHDDFKBLJN;

	public const int ANMHDHEOICH = 5;

	private uint LACDDELCCFI;

	public const int CFIKHIBCKCI = 6;

	private uint LOJNGGLGEEC;

	public const int KPGKIFOBJMA = 7;

	private uint IFLHGHNCLOF;

	public const int POGONLGAOND = 8;

	private uint JGJGONNJLGE;

	public const int ODMLBHBOFEG = 9;

	private uint OBLBBPAPCMM;

	public const int ALLMHLCKLFA = 10;

	private uint HACLIPCMEGM;

	public const int NDBHBOFKFOL = 11;

	private uint HAIHAPELBBB;

	public const int HEJDPOBLODB = 12;

	private uint DJICACOHCGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MFFICAMIAOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AHLAFIEFBED
	{
		get
		{
			return OBENDHOHDBJ;
		}
		set
		{
			OBENDHOHDBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JLLBCAKPNIM
	{
		get
		{
			return IFLHGHNCLOF;
		}
		set
		{
			IFLHGHNCLOF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EBHPKGAKJLB
	{
		get
		{
			return JGJGONNJLGE;
		}
		set
		{
			JGJGONNJLGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AKNKPAIBMKE
	{
		get
		{
			return OBLBBPAPCMM;
		}
		set
		{
			OBLBBPAPCMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint EBJODBPPKBP
	{
		get
		{
			return HACLIPCMEGM;
		}
		set
		{
			HACLIPCMEGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KCNAICPPABK
	{
		get
		{
			return HAIHAPELBBB;
		}
		set
		{
			HAIHAPELBBB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JFFIKMHLGPB
	{
		get
		{
			return DJICACOHCGO;
		}
		set
		{
			DJICACOHCGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFFICAMIAOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFFICAMIAOC(MFFICAMIAOC FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		IFLHGHNCLOF = FAGMGGJEEDO.IFLHGHNCLOF;
		JGJGONNJLGE = FAGMGGJEEDO.JGJGONNJLGE;
		OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
		HACLIPCMEGM = FAGMGGJEEDO.HACLIPCMEGM;
		HAIHAPELBBB = FAGMGGJEEDO.HAIHAPELBBB;
		DJICACOHCGO = FAGMGGJEEDO.DJICACOHCGO;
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
			case 16u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AHLAFIEFBED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JLLBCAKPNIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EBHPKGAKJLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AKNKPAIBMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EBJODBPPKBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				KCNAICPPABK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				JFFIKMHLGPB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (AHLAFIEFBED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHLAFIEFBED);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (JLLBCAKPNIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLLBCAKPNIM);
		}
		if (EBHPKGAKJLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBHPKGAKJLB);
		}
		if (AKNKPAIBMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKNKPAIBMKE);
		}
		if (EBJODBPPKBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBJODBPPKBP);
		}
		if (KCNAICPPABK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCNAICPPABK);
		}
		if (JFFIKMHLGPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFFIKMHLGPB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFFICAMIAOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != 0)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			if (FAGMGGJEEDO.JLLBCAKPNIM != 0)
			{
				JLLBCAKPNIM = FAGMGGJEEDO.JLLBCAKPNIM;
			}
			if (FAGMGGJEEDO.EBHPKGAKJLB != 0)
			{
				EBHPKGAKJLB = FAGMGGJEEDO.EBHPKGAKJLB;
			}
			if (FAGMGGJEEDO.AKNKPAIBMKE != 0)
			{
				AKNKPAIBMKE = FAGMGGJEEDO.AKNKPAIBMKE;
			}
			if (FAGMGGJEEDO.EBJODBPPKBP != 0)
			{
				EBJODBPPKBP = FAGMGGJEEDO.EBJODBPPKBP;
			}
			if (FAGMGGJEEDO.KCNAICPPABK != 0)
			{
				KCNAICPPABK = FAGMGGJEEDO.KCNAICPPABK;
			}
			if (FAGMGGJEEDO.JFFIKMHLGPB != 0)
			{
				JFFIKMHLGPB = FAGMGGJEEDO.JFFIKMHLGPB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MFFICAMIAOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (AHLAFIEFBED != FAGMGGJEEDO.AHLAFIEFBED)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (JLLBCAKPNIM != FAGMGGJEEDO.JLLBCAKPNIM)
		{
			return false;
		}
		if (EBHPKGAKJLB != FAGMGGJEEDO.EBHPKGAKJLB)
		{
			return false;
		}
		if (AKNKPAIBMKE != FAGMGGJEEDO.AKNKPAIBMKE)
		{
			return false;
		}
		if (EBJODBPPKBP != FAGMGGJEEDO.EBJODBPPKBP)
		{
			return false;
		}
		if (KCNAICPPABK != FAGMGGJEEDO.KCNAICPPABK)
		{
			return false;
		}
		if (JFFIKMHLGPB != FAGMGGJEEDO.JFFIKMHLGPB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (AHLAFIEFBED != 0)
		{
			num ^= AHLAFIEFBED.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (JLLBCAKPNIM != 0)
		{
			num ^= JLLBCAKPNIM.GetHashCode();
		}
		if (EBHPKGAKJLB != 0)
		{
			num ^= EBHPKGAKJLB.GetHashCode();
		}
		if (AKNKPAIBMKE != 0)
		{
			num ^= AKNKPAIBMKE.GetHashCode();
		}
		if (EBJODBPPKBP != 0)
		{
			num ^= EBJODBPPKBP.GetHashCode();
		}
		if (KCNAICPPABK != 0)
		{
			num ^= KCNAICPPABK.GetHashCode();
		}
		if (JFFIKMHLGPB != 0)
		{
			num ^= JFFIKMHLGPB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFFICAMIAOC()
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
	public MFFICAMIAOC Clone()
	{
		return new MFFICAMIAOC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (AHLAFIEFBED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AHLAFIEFBED);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (JLLBCAKPNIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JLLBCAKPNIM);
		}
		if (EBHPKGAKJLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EBHPKGAKJLB);
		}
		if (AKNKPAIBMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(AKNKPAIBMKE);
		}
		if (EBJODBPPKBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EBJODBPPKBP);
		}
		if (KCNAICPPABK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KCNAICPPABK);
		}
		if (JFFIKMHLGPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JFFIKMHLGPB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
