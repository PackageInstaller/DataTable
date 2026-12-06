using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MIHDIAOMCHB : IMessage<MIHDIAOMCHB>, IMessage, IEquatable<MIHDIAOMCHB>, IDeepCloneable<MIHDIAOMCHB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MIHDIAOMCHB> MMNJJHHIGGP = new MessageParser<MIHDIAOMCHB>(() => new MIHDIAOMCHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COPPCPLECKF = 1;

	private HKMLENGALDP IHPEBMFCJKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MIHDIAOMCHB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKMLENGALDP ACKBJCHJADL
	{
		get
		{
			return IHPEBMFCJKG;
		}
		set
		{
			IHPEBMFCJKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (IHPEBMFCJKG == null)
			{
				ACKBJCHJADL = new HKMLENGALDP();
			}
			NJLELAOLJLP.ReadMessage(ACKBJCHJADL);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIHDIAOMCHB()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IHPEBMFCJKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ACKBJCHJADL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public bool Equals(MIHDIAOMCHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ACKBJCHJADL, FAGMGGJEEDO.ACKBJCHJADL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IHPEBMFCJKG != null)
		{
			num ^= ACKBJCHJADL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIHDIAOMCHB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIHDIAOMCHB(MIHDIAOMCHB FAGMGGJEEDO)
		: this()
	{
		IHPEBMFCJKG = ((FAGMGGJEEDO.IHPEBMFCJKG != null) ? FAGMGGJEEDO.IHPEBMFCJKG.Clone() : null);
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
	public int CalculateSize()
	{
		int num = 0;
		if (IHPEBMFCJKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACKBJCHJADL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MIHDIAOMCHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IHPEBMFCJKG != null)
		{
			if (IHPEBMFCJKG == null)
			{
				ACKBJCHJADL = new HKMLENGALDP();
			}
			ACKBJCHJADL.MergeFrom(FAGMGGJEEDO.ACKBJCHJADL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MIHDIAOMCHB Clone()
	{
		return new MIHDIAOMCHB(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12132u;
	}
}
