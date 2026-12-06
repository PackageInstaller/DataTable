using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LBAGHINDFLB : IMessage<LBAGHINDFLB>, IMessage, IEquatable<LBAGHINDFLB>, IDeepCloneable<LBAGHINDFLB>, IBufferMessage
{
	private static readonly MessageParser<LBAGHINDFLB> MMNJJHHIGGP = new MessageParser<LBAGHINDFLB>(() => new LBAGHINDFLB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GBDHDCOKKAH = 1;

	private uint HCOJDKJBFPP;

	public const int GIMIGMCKJIG = 2;

	private uint BALMKAOKOCF;

	public const int IKDJKIMLHFK = 3;

	private uint IJLCNFMGBLD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LBAGHINDFLB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBJOFFMMNJP
	{
		get
		{
			return BALMKAOKOCF;
		}
		set
		{
			BALMKAOKOCF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJFMCPPHGKL
	{
		get
		{
			return IJLCNFMGBLD;
		}
		set
		{
			IJLCNFMGBLD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LBAGHINDFLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (CBJOFFMMNJP != FAGMGGJEEDO.CBJOFFMMNJP)
		{
			return false;
		}
		if (KJFMCPPHGKL != FAGMGGJEEDO.KJFMCPPHGKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (CBJOFFMMNJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBJOFFMMNJP);
		}
		if (KJFMCPPHGKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJFMCPPHGKL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LBAGHINDFLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			if (FAGMGGJEEDO.CBJOFFMMNJP != 0)
			{
				CBJOFFMMNJP = FAGMGGJEEDO.CBJOFFMMNJP;
			}
			if (FAGMGGJEEDO.KJFMCPPHGKL != 0)
			{
				KJFMCPPHGKL = FAGMGGJEEDO.KJFMCPPHGKL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBAGHINDFLB Clone()
	{
		return new LBAGHINDFLB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBAGHINDFLB()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (CBJOFFMMNJP != 0)
		{
			num ^= CBJOFFMMNJP.GetHashCode();
		}
		if (KJFMCPPHGKL != 0)
		{
			num ^= KJFMCPPHGKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBAGHINDFLB);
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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBJOFFMMNJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJFMCPPHGKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (CBJOFFMMNJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBJOFFMMNJP);
		}
		if (KJFMCPPHGKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJFMCPPHGKL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LBAGHINDFLB(LBAGHINDFLB FAGMGGJEEDO)
		: this()
	{
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		BALMKAOKOCF = FAGMGGJEEDO.BALMKAOKOCF;
		IJLCNFMGBLD = FAGMGGJEEDO.IJLCNFMGBLD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
