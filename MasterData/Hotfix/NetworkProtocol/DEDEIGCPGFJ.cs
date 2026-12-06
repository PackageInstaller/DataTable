using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DEDEIGCPGFJ : IMessage<DEDEIGCPGFJ>, IMessage, IEquatable<DEDEIGCPGFJ>, IDeepCloneable<DEDEIGCPGFJ>, IBufferMessage
{
	private static readonly MessageParser<DEDEIGCPGFJ> MMNJJHHIGGP = new MessageParser<DEDEIGCPGFJ>(() => new DEDEIGCPGFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMKFGMNOHNA = 1;

	private uint BOPJJMDPJNJ;

	public const int POIFPJFOANP = 2;

	private uint GDMMNPJNBGL;

	public const int FNNFFECKLCD = 3;

	private uint DKBHDKCBNHC;

	public const int BJJLCBCOFGF = 4;

	private uint FPDHNPDEDBM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DEDEIGCPGFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FPKMFENGMCB
	{
		get
		{
			return BOPJJMDPJNJ;
		}
		set
		{
			BOPJJMDPJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GIDDDLJFHOE
	{
		get
		{
			return GDMMNPJNBGL;
		}
		set
		{
			GDMMNPJNBGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFPAILFOLJI
	{
		get
		{
			return DKBHDKCBNHC;
		}
		set
		{
			DKBHDKCBNHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LOAAPNNJMPL
	{
		get
		{
			return FPDHNPDEDBM;
		}
		set
		{
			FPDHNPDEDBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DEDEIGCPGFJ(DEDEIGCPGFJ FAGMGGJEEDO)
		: this()
	{
		BOPJJMDPJNJ = FAGMGGJEEDO.BOPJJMDPJNJ;
		GDMMNPJNBGL = FAGMGGJEEDO.GDMMNPJNBGL;
		DKBHDKCBNHC = FAGMGGJEEDO.DKBHDKCBNHC;
		FPDHNPDEDBM = FAGMGGJEEDO.FPDHNPDEDBM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DEDEIGCPGFJ()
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
	public int CalculateSize()
	{
		int num = 0;
		if (FPKMFENGMCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMFENGMCB);
		}
		if (GIDDDLJFHOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIDDDLJFHOE);
		}
		if (OFPAILFOLJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFPAILFOLJI);
		}
		if (LOAAPNNJMPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOAAPNNJMPL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DEDEIGCPGFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FPKMFENGMCB != FAGMGGJEEDO.FPKMFENGMCB)
		{
			return false;
		}
		if (GIDDDLJFHOE != FAGMGGJEEDO.GIDDDLJFHOE)
		{
			return false;
		}
		if (OFPAILFOLJI != FAGMGGJEEDO.OFPAILFOLJI)
		{
			return false;
		}
		if (LOAAPNNJMPL != FAGMGGJEEDO.LOAAPNNJMPL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEDEIGCPGFJ Clone()
	{
		return new DEDEIGCPGFJ(this);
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
				FPKMFENGMCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GIDDDLJFHOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OFPAILFOLJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LOAAPNNJMPL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FPKMFENGMCB != 0)
		{
			num ^= FPKMFENGMCB.GetHashCode();
		}
		if (GIDDDLJFHOE != 0)
		{
			num ^= GIDDDLJFHOE.GetHashCode();
		}
		if (OFPAILFOLJI != 0)
		{
			num ^= OFPAILFOLJI.GetHashCode();
		}
		if (LOAAPNNJMPL != 0)
		{
			num ^= LOAAPNNJMPL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DEDEIGCPGFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FPKMFENGMCB != 0)
			{
				FPKMFENGMCB = FAGMGGJEEDO.FPKMFENGMCB;
			}
			if (FAGMGGJEEDO.GIDDDLJFHOE != 0)
			{
				GIDDDLJFHOE = FAGMGGJEEDO.GIDDDLJFHOE;
			}
			if (FAGMGGJEEDO.OFPAILFOLJI != 0)
			{
				OFPAILFOLJI = FAGMGGJEEDO.OFPAILFOLJI;
			}
			if (FAGMGGJEEDO.LOAAPNNJMPL != 0)
			{
				LOAAPNNJMPL = FAGMGGJEEDO.LOAAPNNJMPL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEDEIGCPGFJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FPKMFENGMCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FPKMFENGMCB);
		}
		if (GIDDDLJFHOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GIDDDLJFHOE);
		}
		if (OFPAILFOLJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OFPAILFOLJI);
		}
		if (LOAAPNNJMPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LOAAPNNJMPL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
