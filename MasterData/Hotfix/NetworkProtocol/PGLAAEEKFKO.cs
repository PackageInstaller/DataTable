using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGLAAEEKFKO : IMessage<PGLAAEEKFKO>, IMessage, IEquatable<PGLAAEEKFKO>, IDeepCloneable<PGLAAEEKFKO>, IBufferMessage
{
	private static readonly MessageParser<PGLAAEEKFKO> MMNJJHHIGGP = new MessageParser<PGLAAEEKFKO>(() => new PGLAAEEKFKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int FNKKAGEFMMD = 2;

	private int KLDBBCGHCBI;

	public const int GDDFBOOBAMH = 3;

	private AABLHDBJCPN INEMIEKMHIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PGLAAEEKFKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(39);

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
	public AABLHDBJCPN JEMCDOEBHOF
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
	public PGLAAEEKFKO Clone()
	{
		return new PGLAAEEKFKO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGLAAEEKFKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGLAAEEKFKO(PGLAAEEKFKO FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		KLDBBCGHCBI = FAGMGGJEEDO.KLDBBCGHCBI;
		INEMIEKMHIK = ((FAGMGGJEEDO.INEMIEKMHIK != null) ? FAGMGGJEEDO.INEMIEKMHIK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PGLAAEEKFKO FAGMGGJEEDO)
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				LPIJPJPCADO = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (INEMIEKMHIK == null)
				{
					JEMCDOEBHOF = new AABLHDBJCPN();
				}
				NJLELAOLJLP.ReadMessage(JEMCDOEBHOF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PGLAAEEKFKO FAGMGGJEEDO)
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
				JEMCDOEBHOF = new AABLHDBJCPN();
			}
			JEMCDOEBHOF.MergeFrom(FAGMGGJEEDO.JEMCDOEBHOF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PGLAAEEKFKO()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
