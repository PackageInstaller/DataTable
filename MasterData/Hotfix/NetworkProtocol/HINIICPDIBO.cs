using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HINIICPDIBO : IMessage<HINIICPDIBO>, IMessage, IEquatable<HINIICPDIBO>, IDeepCloneable<HINIICPDIBO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HINIICPDIBO> MMNJJHHIGGP = new MessageParser<HINIICPDIBO>(() => new HINIICPDIBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOJONOCNJGD = 1;

	private uint MDJAHEPGNCL;

	public const int ODGPHHMHGED = 2;

	private uint IGJOJOPNLIO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HINIICPDIBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AsyncPvpReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFIAAJBPAPB
	{
		get
		{
			return MDJAHEPGNCL;
		}
		set
		{
			MDJAHEPGNCL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEIJEIOIFFP
	{
		get
		{
			return IGJOJOPNLIO;
		}
		set
		{
			IGJOJOPNLIO = value;
		}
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
				OFIAAJBPAPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GEIJEIOIFFP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HINIICPDIBO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFIAAJBPAPB != 0)
		{
			num ^= OFIAAJBPAPB.GetHashCode();
		}
		if (GEIJEIOIFFP != 0)
		{
			num ^= GEIJEIOIFFP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HINIICPDIBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFIAAJBPAPB != FAGMGGJEEDO.OFIAAJBPAPB)
		{
			return false;
		}
		if (GEIJEIOIFFP != FAGMGGJEEDO.GEIJEIOIFFP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HINIICPDIBO(HINIICPDIBO FAGMGGJEEDO)
		: this()
	{
		MDJAHEPGNCL = FAGMGGJEEDO.MDJAHEPGNCL;
		IGJOJOPNLIO = FAGMGGJEEDO.IGJOJOPNLIO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HINIICPDIBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFIAAJBPAPB != 0)
			{
				OFIAAJBPAPB = FAGMGGJEEDO.OFIAAJBPAPB;
			}
			if (FAGMGGJEEDO.GEIJEIOIFFP != 0)
			{
				GEIJEIOIFFP = FAGMGGJEEDO.GEIJEIOIFFP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HINIICPDIBO()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFIAAJBPAPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OFIAAJBPAPB);
		}
		if (GEIJEIOIFFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GEIJEIOIFFP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22961u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OFIAAJBPAPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFIAAJBPAPB);
		}
		if (GEIJEIOIFFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEIJEIOIFFP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HINIICPDIBO Clone()
	{
		return new HINIICPDIBO(this);
	}
}
