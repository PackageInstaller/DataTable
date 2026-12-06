using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EJDKDAIFKEA : IMessage<EJDKDAIFKEA>, IMessage, IEquatable<EJDKDAIFKEA>, IDeepCloneable<EJDKDAIFKEA>, IBufferMessage
{
	private static readonly MessageParser<EJDKDAIFKEA> MMNJJHHIGGP = new MessageParser<EJDKDAIFKEA>(() => new EJDKDAIFKEA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int FNKKAGEFMMD = 2;

	private int KLDBBCGHCBI;

	public const int GDDFBOOBAMH = 3;

	private BOHCIPGCJKD INEMIEKMHIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EJDKDAIFKEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LPIJPJPCADO
	{
		get
		{
			return KLDBBCGHCBI;
		}
		set
		{
			KLDBBCGHCBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BOHCIPGCJKD JEMCDOEBHOF
	{
		get
		{
			return INEMIEKMHIK;
		}
		set
		{
			INEMIEKMHIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EJDKDAIFKEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (LPIJPJPCADO != FAGMGGJEEDO.LPIJPJPCADO)
		{
			return false;
		}
		if (!object.Equals(JEMCDOEBHOF, FAGMGGJEEDO.JEMCDOEBHOF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJDKDAIFKEA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (LPIJPJPCADO != 0)
		{
			num ^= LPIJPJPCADO.GetHashCode();
		}
		if (INEMIEKMHIK != null)
		{
			num ^= JEMCDOEBHOF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EJDKDAIFKEA()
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
	public EJDKDAIFKEA(EJDKDAIFKEA FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		KLDBBCGHCBI = FAGMGGJEEDO.KLDBBCGHCBI;
		INEMIEKMHIK = ((FAGMGGJEEDO.INEMIEKMHIK != null) ? FAGMGGJEEDO.INEMIEKMHIK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EJDKDAIFKEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
		{
			GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
		}
		if (FAGMGGJEEDO.LPIJPJPCADO != 0)
		{
			LPIJPJPCADO = FAGMGGJEEDO.LPIJPJPCADO;
		}
		if (FAGMGGJEEDO.INEMIEKMHIK != null)
		{
			if (INEMIEKMHIK == null)
			{
				JEMCDOEBHOF = new BOHCIPGCJKD();
			}
			JEMCDOEBHOF.MergeFrom(FAGMGGJEEDO.JEMCDOEBHOF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (LPIJPJPCADO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(LPIJPJPCADO);
		}
		if (INEMIEKMHIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JEMCDOEBHOF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				LPIJPJPCADO = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (INEMIEKMHIK == null)
				{
					JEMCDOEBHOF = new BOHCIPGCJKD();
				}
				NJLELAOLJLP.ReadMessage(JEMCDOEBHOF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EJDKDAIFKEA Clone()
	{
		return new EJDKDAIFKEA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (LPIJPJPCADO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LPIJPJPCADO);
		}
		if (INEMIEKMHIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEMCDOEBHOF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
