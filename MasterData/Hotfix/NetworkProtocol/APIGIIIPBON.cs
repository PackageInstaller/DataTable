using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class APIGIIIPBON : IMessage<APIGIIIPBON>, IMessage, IEquatable<APIGIIIPBON>, IDeepCloneable<APIGIIIPBON>, IBufferMessage
{
	private static readonly MessageParser<APIGIIIPBON> MMNJJHHIGGP = new MessageParser<APIGIIIPBON>(() => new APIGIIIPBON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFDJCHHCLPO = 1;

	private int DCGPAAJHMOO;

	public const int MLECFIKKAPI = 2;

	private int NDMFPCFFMCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<APIGIIIPBON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(48);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HFGLBPFJAHK
	{
		get
		{
			return DCGPAAJHMOO;
		}
		set
		{
			DCGPAAJHMOO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DOIKNOJGGDL
	{
		get
		{
			return NDMFPCFFMCO;
		}
		set
		{
			NDMFPCFFMCO = value;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APIGIIIPBON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HFGLBPFJAHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HFGLBPFJAHK);
		}
		if (DOIKNOJGGDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DOIKNOJGGDL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(APIGIIIPBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFGLBPFJAHK != 0)
			{
				HFGLBPFJAHK = FAGMGGJEEDO.HFGLBPFJAHK;
			}
			if (FAGMGGJEEDO.DOIKNOJGGDL != 0)
			{
				DOIKNOJGGDL = FAGMGGJEEDO.DOIKNOJGGDL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APIGIIIPBON()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (HFGLBPFJAHK != 0)
		{
			num ^= HFGLBPFJAHK.GetHashCode();
		}
		if (DOIKNOJGGDL != 0)
		{
			num ^= DOIKNOJGGDL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APIGIIIPBON(APIGIIIPBON FAGMGGJEEDO)
		: this()
	{
		DCGPAAJHMOO = FAGMGGJEEDO.DCGPAAJHMOO;
		NDMFPCFFMCO = FAGMGGJEEDO.NDMFPCFFMCO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				HFGLBPFJAHK = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				DOIKNOJGGDL = NJLELAOLJLP.ReadInt32();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HFGLBPFJAHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HFGLBPFJAHK);
		}
		if (DOIKNOJGGDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DOIKNOJGGDL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(APIGIIIPBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFGLBPFJAHK != FAGMGGJEEDO.HFGLBPFJAHK)
		{
			return false;
		}
		if (DOIKNOJGGDL != FAGMGGJEEDO.DOIKNOJGGDL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APIGIIIPBON Clone()
	{
		return new APIGIIIPBON(this);
	}
}
