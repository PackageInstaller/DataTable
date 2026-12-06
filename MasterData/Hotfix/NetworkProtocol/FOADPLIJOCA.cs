using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FOADPLIJOCA : IMessage<FOADPLIJOCA>, IMessage, IEquatable<FOADPLIJOCA>, IDeepCloneable<FOADPLIJOCA>, IBufferMessage
{
	private static readonly MessageParser<FOADPLIJOCA> MMNJJHHIGGP = new MessageParser<FOADPLIJOCA>(() => new FOADPLIJOCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KOIMOKEPDMK = 1;

	private ulong LFMKNLAGNJN;

	public const int GDFHKNBGNMP = 2;

	private uint OCEOLGLBGKE;

	public const int NHBMOGAJCNI = 3;

	private uint DANKGOEODED;

	public const int ENBOLJCDIKH = 4;

	private uint ONNIBIMPBKA;

	public const int PGDICCPJIMO = 5;

	private uint LEEGEFDPOFE;

	public const int PMPGGLHHOIF = 6;

	private uint HOEMIFPMPDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FOADPLIJOCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(46);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IHACDHKHCBK
	{
		get
		{
			return LFMKNLAGNJN;
		}
		set
		{
			LFMKNLAGNJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAEFBEIDEDG
	{
		get
		{
			return OCEOLGLBGKE;
		}
		set
		{
			OCEOLGLBGKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DHJGDEJOFCP
	{
		get
		{
			return DANKGOEODED;
		}
		set
		{
			DANKGOEODED = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BGAPNJCEBFN
	{
		get
		{
			return ONNIBIMPBKA;
		}
		set
		{
			ONNIBIMPBKA = value;
		}
	}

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
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHKHAEHOJHN
	{
		get
		{
			return HOEMIFPMPDI;
		}
		set
		{
			HOEMIFPMPDI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IHACDHKHCBK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IHACDHKHCBK);
		}
		if (KAEFBEIDEDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAEFBEIDEDG);
		}
		if (DHJGDEJOFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
		}
		if (BGAPNJCEBFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGAPNJCEBFN);
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (JHKHAEHOJHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHKHAEHOJHN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOADPLIJOCA Clone()
	{
		return new FOADPLIJOCA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				IHACDHKHCBK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				KAEFBEIDEDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BGAPNJCEBFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JHKHAEHOJHN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FOADPLIJOCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IHACDHKHCBK != 0L)
			{
				IHACDHKHCBK = FAGMGGJEEDO.IHACDHKHCBK;
			}
			if (FAGMGGJEEDO.KAEFBEIDEDG != 0)
			{
				KAEFBEIDEDG = FAGMGGJEEDO.KAEFBEIDEDG;
			}
			if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
			{
				DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
			}
			if (FAGMGGJEEDO.BGAPNJCEBFN != 0)
			{
				BGAPNJCEBFN = FAGMGGJEEDO.BGAPNJCEBFN;
			}
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.JHKHAEHOJHN != 0)
			{
				JHKHAEHOJHN = FAGMGGJEEDO.JHKHAEHOJHN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IHACDHKHCBK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IHACDHKHCBK);
		}
		if (KAEFBEIDEDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KAEFBEIDEDG);
		}
		if (DHJGDEJOFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
		}
		if (BGAPNJCEBFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BGAPNJCEBFN);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (JHKHAEHOJHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JHKHAEHOJHN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOADPLIJOCA()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FOADPLIJOCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IHACDHKHCBK != FAGMGGJEEDO.IHACDHKHCBK)
		{
			return false;
		}
		if (KAEFBEIDEDG != FAGMGGJEEDO.KAEFBEIDEDG)
		{
			return false;
		}
		if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
		{
			return false;
		}
		if (BGAPNJCEBFN != FAGMGGJEEDO.BGAPNJCEBFN)
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (JHKHAEHOJHN != FAGMGGJEEDO.JHKHAEHOJHN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IHACDHKHCBK != 0L)
		{
			num ^= IHACDHKHCBK.GetHashCode();
		}
		if (KAEFBEIDEDG != 0)
		{
			num ^= KAEFBEIDEDG.GetHashCode();
		}
		if (DHJGDEJOFCP != 0)
		{
			num ^= DHJGDEJOFCP.GetHashCode();
		}
		if (BGAPNJCEBFN != 0)
		{
			num ^= BGAPNJCEBFN.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (JHKHAEHOJHN != 0)
		{
			num ^= JHKHAEHOJHN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOADPLIJOCA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOADPLIJOCA(FOADPLIJOCA FAGMGGJEEDO)
		: this()
	{
		LFMKNLAGNJN = FAGMGGJEEDO.LFMKNLAGNJN;
		OCEOLGLBGKE = FAGMGGJEEDO.OCEOLGLBGKE;
		DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
		ONNIBIMPBKA = FAGMGGJEEDO.ONNIBIMPBKA;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		HOEMIFPMPDI = FAGMGGJEEDO.HOEMIFPMPDI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
