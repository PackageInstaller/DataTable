using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PBJDOLAFKEA : IMessage<PBJDOLAFKEA>, IMessage, IEquatable<PBJDOLAFKEA>, IDeepCloneable<PBJDOLAFKEA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PBJDOLAFKEA> MMNJJHHIGGP = new MessageParser<PBJDOLAFKEA>(() => new PBJDOLAFKEA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OEMNBEAJAHI = 1;

	private uint JIBDBINBDPO;

	public const int HGMADJIIEHG = 2;

	private uint HNLMMLHLBMF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PBJDOLAFKEA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(81);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GNFLJCPKGBH
	{
		get
		{
			return HNLMMLHLBMF;
		}
		set
		{
			HNLMMLHLBMF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBJDOLAFKEA()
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
		if (BCHKCJMBCJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BCHKCJMBCJF);
		}
		if (GNFLJCPKGBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GNFLJCPKGBH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PBJDOLAFKEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCHKCJMBCJF != 0)
			{
				BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
			}
			if (FAGMGGJEEDO.GNFLJCPKGBH != 0)
			{
				GNFLJCPKGBH = FAGMGGJEEDO.GNFLJCPKGBH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBJDOLAFKEA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBJDOLAFKEA Clone()
	{
		return new PBJDOLAFKEA(this);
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
				BCHKCJMBCJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GNFLJCPKGBH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCHKCJMBCJF != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		if (GNFLJCPKGBH != 0)
		{
			num ^= GNFLJCPKGBH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10408u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BCHKCJMBCJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCHKCJMBCJF);
		}
		if (GNFLJCPKGBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNFLJCPKGBH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBJDOLAFKEA(PBJDOLAFKEA FAGMGGJEEDO)
		: this()
	{
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		HNLMMLHLBMF = FAGMGGJEEDO.HNLMMLHLBMF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PBJDOLAFKEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		if (GNFLJCPKGBH != FAGMGGJEEDO.GNFLJCPKGBH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
