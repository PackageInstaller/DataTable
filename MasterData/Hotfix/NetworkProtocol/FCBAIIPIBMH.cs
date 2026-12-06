using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FCBAIIPIBMH : IMessage<FCBAIIPIBMH>, IMessage, IEquatable<FCBAIIPIBMH>, IDeepCloneable<FCBAIIPIBMH>, IBufferMessage
{
	private static readonly MessageParser<FCBAIIPIBMH> MMNJJHHIGGP = new MessageParser<FCBAIIPIBMH>(() => new FCBAIIPIBMH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBGJOBGLCBP = 4;

	private int EFLBNONBGNB;

	public const int KBKDDJBIKGH = 5;

	private int HJIKHNFJIOP;

	public const int GJCMAMKAEBM = 6;

	private int HJOALBFPNEP;

	public const int FAKMHJIJPKI = 3;

	private int BAAIJAJGJBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FCBAIIPIBMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IKJFNPEOLAC
	{
		get
		{
			return EFLBNONBGNB;
		}
		set
		{
			EFLBNONBGNB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GDHJNDIODKJ
	{
		get
		{
			return HJIKHNFJIOP;
		}
		set
		{
			HJIKHNFJIOP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int EBPAPNPPMIB
	{
		get
		{
			return HJOALBFPNEP;
		}
		set
		{
			HJOALBFPNEP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IONGNCKDGBP
	{
		get
		{
			return BAAIJAJGJBA;
		}
		set
		{
			BAAIJAJGJBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCBAIIPIBMH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IKJFNPEOLAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IKJFNPEOLAC);
		}
		if (GDHJNDIODKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GDHJNDIODKJ);
		}
		if (EBPAPNPPMIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EBPAPNPPMIB);
		}
		if (IONGNCKDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IONGNCKDGBP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBAIIPIBMH()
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
	public void MergeFrom(FCBAIIPIBMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IKJFNPEOLAC != 0)
			{
				IKJFNPEOLAC = FAGMGGJEEDO.IKJFNPEOLAC;
			}
			if (FAGMGGJEEDO.GDHJNDIODKJ != 0)
			{
				GDHJNDIODKJ = FAGMGGJEEDO.GDHJNDIODKJ;
			}
			if (FAGMGGJEEDO.EBPAPNPPMIB != 0)
			{
				EBPAPNPPMIB = FAGMGGJEEDO.EBPAPNPPMIB;
			}
			if (FAGMGGJEEDO.IONGNCKDGBP != 0)
			{
				IONGNCKDGBP = FAGMGGJEEDO.IONGNCKDGBP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FCBAIIPIBMH Clone()
	{
		return new FCBAIIPIBMH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FCBAIIPIBMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IKJFNPEOLAC != FAGMGGJEEDO.IKJFNPEOLAC)
		{
			return false;
		}
		if (GDHJNDIODKJ != FAGMGGJEEDO.GDHJNDIODKJ)
		{
			return false;
		}
		if (EBPAPNPPMIB != FAGMGGJEEDO.EBPAPNPPMIB)
		{
			return false;
		}
		if (IONGNCKDGBP != FAGMGGJEEDO.IONGNCKDGBP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IONGNCKDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IONGNCKDGBP);
		}
		if (IKJFNPEOLAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IKJFNPEOLAC);
		}
		if (GDHJNDIODKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(GDHJNDIODKJ);
		}
		if (EBPAPNPPMIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(EBPAPNPPMIB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKJFNPEOLAC != 0)
		{
			num ^= IKJFNPEOLAC.GetHashCode();
		}
		if (GDHJNDIODKJ != 0)
		{
			num ^= GDHJNDIODKJ.GetHashCode();
		}
		if (EBPAPNPPMIB != 0)
		{
			num ^= EBPAPNPPMIB.GetHashCode();
		}
		if (IONGNCKDGBP != 0)
		{
			num ^= IONGNCKDGBP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBAIIPIBMH(FCBAIIPIBMH FAGMGGJEEDO)
		: this()
	{
		EFLBNONBGNB = FAGMGGJEEDO.EFLBNONBGNB;
		HJIKHNFJIOP = FAGMGGJEEDO.HJIKHNFJIOP;
		HJOALBFPNEP = FAGMGGJEEDO.HJOALBFPNEP;
		BAAIJAJGJBA = FAGMGGJEEDO.BAAIJAJGJBA;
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
			case 24u:
				IONGNCKDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				IKJFNPEOLAC = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				GDHJNDIODKJ = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				EBPAPNPPMIB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
