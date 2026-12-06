using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FEBJGMIODBC : IMessage<FEBJGMIODBC>, IMessage, IEquatable<FEBJGMIODBC>, IDeepCloneable<FEBJGMIODBC>, IBufferMessage
{
	private static readonly MessageParser<FEBJGMIODBC> MMNJJHHIGGP = new MessageParser<FEBJGMIODBC>(() => new FEBJGMIODBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAGGADAOGG = 1;

	private long CFAEOJCHKFF;

	public const int PMBLPMHJPII = 2;

	private HDMOGEFCEMI KOEIEKEIHFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FEBJGMIODBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IEBJBCIMBDM
	{
		get
		{
			return CFAEOJCHKFF;
		}
		set
		{
			CFAEOJCHKFF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HDMOGEFCEMI DOHHHKIDDEJ
	{
		get
		{
			return KOEIEKEIHFI;
		}
		set
		{
			KOEIEKEIHFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FEBJGMIODBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IEBJBCIMBDM != 0L)
		{
			IEBJBCIMBDM = FAGMGGJEEDO.IEBJBCIMBDM;
		}
		if (FAGMGGJEEDO.KOEIEKEIHFI != null)
		{
			if (KOEIEKEIHFI == null)
			{
				DOHHHKIDDEJ = new HDMOGEFCEMI();
			}
			DOHHHKIDDEJ.MergeFrom(FAGMGGJEEDO.DOHHHKIDDEJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEBJGMIODBC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEBJGMIODBC()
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
	public bool Equals(FEBJGMIODBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEBJBCIMBDM != FAGMGGJEEDO.IEBJBCIMBDM)
		{
			return false;
		}
		if (!object.Equals(DOHHHKIDDEJ, FAGMGGJEEDO.DOHHHKIDDEJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEBJGMIODBC(FEBJGMIODBC FAGMGGJEEDO)
		: this()
	{
		CFAEOJCHKFF = FAGMGGJEEDO.CFAEOJCHKFF;
		KOEIEKEIHFI = ((FAGMGGJEEDO.KOEIEKEIHFI != null) ? FAGMGGJEEDO.KOEIEKEIHFI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IEBJBCIMBDM = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				if (KOEIEKEIHFI == null)
				{
					DOHHHKIDDEJ = new HDMOGEFCEMI();
				}
				NJLELAOLJLP.ReadMessage(DOHHHKIDDEJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEBJGMIODBC Clone()
	{
		return new FEBJGMIODBC(this);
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
		if (IEBJBCIMBDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEBJBCIMBDM);
		}
		if (KOEIEKEIHFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOHHHKIDDEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEBJBCIMBDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEBJBCIMBDM);
		}
		if (KOEIEKEIHFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DOHHHKIDDEJ);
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
		if (IEBJBCIMBDM != 0L)
		{
			num ^= IEBJBCIMBDM.GetHashCode();
		}
		if (KOEIEKEIHFI != null)
		{
			num ^= DOHHHKIDDEJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
