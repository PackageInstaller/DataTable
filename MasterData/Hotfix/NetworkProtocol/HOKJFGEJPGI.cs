using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HOKJFGEJPGI : IMessage<HOKJFGEJPGI>, IMessage, IEquatable<HOKJFGEJPGI>, IDeepCloneable<HOKJFGEJPGI>, IBufferMessage
{
	private static readonly MessageParser<HOKJFGEJPGI> MMNJJHHIGGP = new MessageParser<HOKJFGEJPGI>(() => new HOKJFGEJPGI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GLLEDKMFGMC = 1;

	private long DLCFCDOBDJI;

	public const int FBGGLFDKJKI = 2;

	private uint HLHLJCALOMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HOKJFGEJPGI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FLHDNMGENJO
	{
		get
		{
			return DLCFCDOBDJI;
		}
		set
		{
			DLCFCDOBDJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HABPJCKEHLO
	{
		get
		{
			return HLHLJCALOMM;
		}
		set
		{
			HLHLJCALOMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOKJFGEJPGI Clone()
	{
		return new HOKJFGEJPGI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HOKJFGEJPGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FLHDNMGENJO != 0L)
			{
				FLHDNMGENJO = FAGMGGJEEDO.FLHDNMGENJO;
			}
			if (FAGMGGJEEDO.HABPJCKEHLO != 0)
			{
				HABPJCKEHLO = FAGMGGJEEDO.HABPJCKEHLO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOKJFGEJPGI(HOKJFGEJPGI FAGMGGJEEDO)
		: this()
	{
		DLCFCDOBDJI = FAGMGGJEEDO.DLCFCDOBDJI;
		HLHLJCALOMM = FAGMGGJEEDO.HLHLJCALOMM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOKJFGEJPGI()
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
				FLHDNMGENJO = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				HABPJCKEHLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (FLHDNMGENJO != 0L)
		{
			num ^= FLHDNMGENJO.GetHashCode();
		}
		if (HABPJCKEHLO != 0)
		{
			num ^= HABPJCKEHLO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FLHDNMGENJO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(FLHDNMGENJO);
		}
		if (HABPJCKEHLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HABPJCKEHLO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOKJFGEJPGI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HOKJFGEJPGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FLHDNMGENJO != FAGMGGJEEDO.FLHDNMGENJO)
		{
			return false;
		}
		if (HABPJCKEHLO != FAGMGGJEEDO.HABPJCKEHLO)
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
		if (FLHDNMGENJO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FLHDNMGENJO);
		}
		if (HABPJCKEHLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HABPJCKEHLO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
