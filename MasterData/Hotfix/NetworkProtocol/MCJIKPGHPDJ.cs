using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MCJIKPGHPDJ : IMessage<MCJIKPGHPDJ>, IMessage, IEquatable<MCJIKPGHPDJ>, IDeepCloneable<MCJIKPGHPDJ>, IBufferMessage
{
	private static readonly MessageParser<MCJIKPGHPDJ> MMNJJHHIGGP = new MessageParser<MCJIKPGHPDJ>(() => new MCJIKPGHPDJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FLIAKHKFFPB = 1;

	private uint NGCKLPPOFKO;

	public const int MMICKMMGBFF = 2;

	private uint DCHEKMIJPLM;

	public const int KBCJEHBLHAK = 3;

	private uint DKDKIKMKAJP;

	public const int BHKDKLCMJHE = 4;

	private uint FFBOJOCBFNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MCJIKPGHPDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(178);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CGCOFPIDLAG
	{
		get
		{
			return NGCKLPPOFKO;
		}
		set
		{
			NGCKLPPOFKO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKAEJFIBBDL
	{
		get
		{
			return DCHEKMIJPLM;
		}
		set
		{
			DCHEKMIJPLM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MHLBFDCIHJG
	{
		get
		{
			return DKDKIKMKAJP;
		}
		set
		{
			DKDKIKMKAJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AGPCGFCBALE
	{
		get
		{
			return FFBOJOCBFNN;
		}
		set
		{
			FFBOJOCBFNN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MCJIKPGHPDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CGCOFPIDLAG != 0)
			{
				CGCOFPIDLAG = FAGMGGJEEDO.CGCOFPIDLAG;
			}
			if (FAGMGGJEEDO.FKAEJFIBBDL != 0)
			{
				FKAEJFIBBDL = FAGMGGJEEDO.FKAEJFIBBDL;
			}
			if (FAGMGGJEEDO.MHLBFDCIHJG != 0)
			{
				MHLBFDCIHJG = FAGMGGJEEDO.MHLBFDCIHJG;
			}
			if (FAGMGGJEEDO.AGPCGFCBALE != 0)
			{
				AGPCGFCBALE = FAGMGGJEEDO.AGPCGFCBALE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCJIKPGHPDJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCJIKPGHPDJ Clone()
	{
		return new MCJIKPGHPDJ(this);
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
				CGCOFPIDLAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FKAEJFIBBDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MHLBFDCIHJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AGPCGFCBALE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CGCOFPIDLAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CGCOFPIDLAG);
		}
		if (FKAEJFIBBDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKAEJFIBBDL);
		}
		if (MHLBFDCIHJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MHLBFDCIHJG);
		}
		if (AGPCGFCBALE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AGPCGFCBALE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCJIKPGHPDJ()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MCJIKPGHPDJ(MCJIKPGHPDJ FAGMGGJEEDO)
		: this()
	{
		NGCKLPPOFKO = FAGMGGJEEDO.NGCKLPPOFKO;
		DCHEKMIJPLM = FAGMGGJEEDO.DCHEKMIJPLM;
		DKDKIKMKAJP = FAGMGGJEEDO.DKDKIKMKAJP;
		FFBOJOCBFNN = FAGMGGJEEDO.FFBOJOCBFNN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MCJIKPGHPDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CGCOFPIDLAG != FAGMGGJEEDO.CGCOFPIDLAG)
		{
			return false;
		}
		if (FKAEJFIBBDL != FAGMGGJEEDO.FKAEJFIBBDL)
		{
			return false;
		}
		if (MHLBFDCIHJG != FAGMGGJEEDO.MHLBFDCIHJG)
		{
			return false;
		}
		if (AGPCGFCBALE != FAGMGGJEEDO.AGPCGFCBALE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CGCOFPIDLAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGCOFPIDLAG);
		}
		if (FKAEJFIBBDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKAEJFIBBDL);
		}
		if (MHLBFDCIHJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHLBFDCIHJG);
		}
		if (AGPCGFCBALE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGPCGFCBALE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CGCOFPIDLAG != 0)
		{
			num ^= CGCOFPIDLAG.GetHashCode();
		}
		if (FKAEJFIBBDL != 0)
		{
			num ^= FKAEJFIBBDL.GetHashCode();
		}
		if (MHLBFDCIHJG != 0)
		{
			num ^= MHLBFDCIHJG.GetHashCode();
		}
		if (AGPCGFCBALE != 0)
		{
			num ^= AGPCGFCBALE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
