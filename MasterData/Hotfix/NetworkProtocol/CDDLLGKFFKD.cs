using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CDDLLGKFFKD : IMessage<CDDLLGKFFKD>, IMessage, IEquatable<CDDLLGKFFKD>, IDeepCloneable<CDDLLGKFFKD>, IBufferMessage
{
	private static readonly MessageParser<CDDLLGKFFKD> MMNJJHHIGGP = new MessageParser<CDDLLGKFFKD>(() => new CDDLLGKFFKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOEDNLPKEPN = 1;

	private uint GDIMJDDPNKK;

	public const int AJGKCNBDPAG = 2;

	private uint FAEKLPIIKPB;

	public const int GHBFPMEOLGH = 3;

	private uint EAIBOBDEEBK;

	public const int EDDGDLBJBGK = 4;

	private uint EPJEFOMIHAM;

	public const int GMLIBDOCBAH = 5;

	private double AFLJGEMIBHA;

	public const int CCPEBKJBBKG = 6;

	private double BJOJABGMPPN;

	public const int MINENHPEAEA = 7;

	private uint CBJCEKMGAIJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CDDLLGKFFKD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(100);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IGHHLIHLHKH
	{
		get
		{
			return FAEKLPIIKPB;
		}
		set
		{
			FAEKLPIIKPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OGNJFKJKDKF
	{
		get
		{
			return EAIBOBDEEBK;
		}
		set
		{
			EAIBOBDEEBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BIBAMACJHLE
	{
		get
		{
			return EPJEFOMIHAM;
		}
		set
		{
			EPJEFOMIHAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FEFAPGMFFEM
	{
		get
		{
			return AFLJGEMIBHA;
		}
		set
		{
			AFLJGEMIBHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double KNMMJNCLMDC
	{
		get
		{
			return BJOJABGMPPN;
		}
		set
		{
			BJOJABGMPPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (IGHHLIHLHKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGHHLIHLHKH);
		}
		if (OGNJFKJKDKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGNJFKJKDKF);
		}
		if (BIBAMACJHLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIBAMACJHLE);
		}
		if (FEFAPGMFFEM != 0.0)
		{
			num += 9;
		}
		if (KNMMJNCLMDC != 0.0)
		{
			num += 9;
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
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
		return Equals(FAGMGGJEEDO as CDDLLGKFFKD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CDDLLGKFFKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (IGHHLIHLHKH != FAGMGGJEEDO.IGHHLIHLHKH)
		{
			return false;
		}
		if (OGNJFKJKDKF != FAGMGGJEEDO.OGNJFKJKDKF)
		{
			return false;
		}
		if (BIBAMACJHLE != FAGMGGJEEDO.BIBAMACJHLE)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FEFAPGMFFEM, FAGMGGJEEDO.FEFAPGMFFEM))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(KNMMJNCLMDC, FAGMGGJEEDO.KNMMJNCLMDC))
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CDDLLGKFFKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.IGHHLIHLHKH != 0)
			{
				IGHHLIHLHKH = FAGMGGJEEDO.IGHHLIHLHKH;
			}
			if (FAGMGGJEEDO.OGNJFKJKDKF != 0)
			{
				OGNJFKJKDKF = FAGMGGJEEDO.OGNJFKJKDKF;
			}
			if (FAGMGGJEEDO.BIBAMACJHLE != 0)
			{
				BIBAMACJHLE = FAGMGGJEEDO.BIBAMACJHLE;
			}
			if (FAGMGGJEEDO.FEFAPGMFFEM != 0.0)
			{
				FEFAPGMFFEM = FAGMGGJEEDO.FEFAPGMFFEM;
			}
			if (FAGMGGJEEDO.KNMMJNCLMDC != 0.0)
			{
				KNMMJNCLMDC = FAGMGGJEEDO.KNMMJNCLMDC;
			}
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDDLLGKFFKD(CDDLLGKFFKD FAGMGGJEEDO)
		: this()
	{
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		FAEKLPIIKPB = FAGMGGJEEDO.FAEKLPIIKPB;
		EAIBOBDEEBK = FAGMGGJEEDO.EAIBOBDEEBK;
		EPJEFOMIHAM = FAGMGGJEEDO.EPJEFOMIHAM;
		AFLJGEMIBHA = FAGMGGJEEDO.AFLJGEMIBHA;
		BJOJABGMPPN = FAGMGGJEEDO.BJOJABGMPPN;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (IGHHLIHLHKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IGHHLIHLHKH);
		}
		if (OGNJFKJKDKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OGNJFKJKDKF);
		}
		if (BIBAMACJHLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BIBAMACJHLE);
		}
		if (FEFAPGMFFEM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(FEFAPGMFFEM);
		}
		if (KNMMJNCLMDC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(KNMMJNCLMDC);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (IGHHLIHLHKH != 0)
		{
			num ^= IGHHLIHLHKH.GetHashCode();
		}
		if (OGNJFKJKDKF != 0)
		{
			num ^= OGNJFKJKDKF.GetHashCode();
		}
		if (BIBAMACJHLE != 0)
		{
			num ^= BIBAMACJHLE.GetHashCode();
		}
		if (FEFAPGMFFEM != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FEFAPGMFFEM);
		}
		if (KNMMJNCLMDC != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(KNMMJNCLMDC);
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDDLLGKFFKD Clone()
	{
		return new CDDLLGKFFKD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDDLLGKFFKD()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IGHHLIHLHKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGNJFKJKDKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BIBAMACJHLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 41u:
				FEFAPGMFFEM = NJLELAOLJLP.ReadDouble();
				break;
			case 49u:
				KNMMJNCLMDC = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
