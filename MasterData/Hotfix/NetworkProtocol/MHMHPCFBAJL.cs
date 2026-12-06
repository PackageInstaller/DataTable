using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MHMHPCFBAJL : IMessage<MHMHPCFBAJL>, IMessage, IEquatable<MHMHPCFBAJL>, IDeepCloneable<MHMHPCFBAJL>, IBufferMessage
{
	private static readonly MessageParser<MHMHPCFBAJL> MMNJJHHIGGP = new MessageParser<MHMHPCFBAJL>(() => new MHMHPCFBAJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MONDHPCNJKI = 1;

	private LEDFBDCNMFE CEKLNLFLDNM;

	public const int ODBGDIFLLFF = 2;

	private long HBIBAJGOENO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MHMHPCFBAJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LEDFBDCNMFE ELNACDAMPEL
	{
		get
		{
			return CEKLNLFLDNM;
		}
		set
		{
			CEKLNLFLDNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HJOKEPJPFPD
	{
		get
		{
			return HBIBAJGOENO;
		}
		set
		{
			HBIBAJGOENO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CEKLNLFLDNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ELNACDAMPEL);
		}
		if (HJOKEPJPFPD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(HJOKEPJPFPD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 10u:
				if (CEKLNLFLDNM == null)
				{
					ELNACDAMPEL = new LEDFBDCNMFE();
				}
				NJLELAOLJLP.ReadMessage(ELNACDAMPEL);
				break;
			case 16u:
				HJOKEPJPFPD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CEKLNLFLDNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELNACDAMPEL);
		}
		if (HJOKEPJPFPD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HJOKEPJPFPD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHMHPCFBAJL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MHMHPCFBAJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ELNACDAMPEL, FAGMGGJEEDO.ELNACDAMPEL))
		{
			return false;
		}
		if (HJOKEPJPFPD != FAGMGGJEEDO.HJOKEPJPFPD)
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
	public MHMHPCFBAJL Clone()
	{
		return new MHMHPCFBAJL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MHMHPCFBAJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CEKLNLFLDNM != null)
		{
			if (CEKLNLFLDNM == null)
			{
				ELNACDAMPEL = new LEDFBDCNMFE();
			}
			ELNACDAMPEL.MergeFrom(FAGMGGJEEDO.ELNACDAMPEL);
		}
		if (FAGMGGJEEDO.HJOKEPJPFPD != 0L)
		{
			HJOKEPJPFPD = FAGMGGJEEDO.HJOKEPJPFPD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHMHPCFBAJL()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (CEKLNLFLDNM != null)
		{
			num ^= ELNACDAMPEL.GetHashCode();
		}
		if (HJOKEPJPFPD != 0L)
		{
			num ^= HJOKEPJPFPD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHMHPCFBAJL(MHMHPCFBAJL FAGMGGJEEDO)
		: this()
	{
		CEKLNLFLDNM = ((FAGMGGJEEDO.CEKLNLFLDNM != null) ? FAGMGGJEEDO.CEKLNLFLDNM.Clone() : null);
		HBIBAJGOENO = FAGMGGJEEDO.HBIBAJGOENO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
