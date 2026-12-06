using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JBKJKNJLFNC : IMessage<JBKJKNJLFNC>, IMessage, IEquatable<JBKJKNJLFNC>, IDeepCloneable<JBKJKNJLFNC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JBKJKNJLFNC> MMNJJHHIGGP = new MessageParser<JBKJKNJLFNC>(() => new JBKJKNJLFNC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HPAHCMFIFJD = 1;

	private HMGNKIMGGFL PAJMFFMEIHN;

	public const int BOMMOOJNLPJ = 2;

	private uint PJODAOAKPBF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBKJKNJLFNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMGNKIMGGFL ILFMAOACBAK
	{
		get
		{
			return PAJMFFMEIHN;
		}
		set
		{
			PAJMFFMEIHN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AGCOHFGBFEL
	{
		get
		{
			return PJODAOAKPBF;
		}
		set
		{
			PJODAOAKPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PAJMFFMEIHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILFMAOACBAK);
		}
		if (AGCOHFGBFEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGCOHFGBFEL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBKJKNJLFNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PAJMFFMEIHN != null)
		{
			if (PAJMFFMEIHN == null)
			{
				ILFMAOACBAK = new HMGNKIMGGFL();
			}
			ILFMAOACBAK.MergeFrom(FAGMGGJEEDO.ILFMAOACBAK);
		}
		if (FAGMGGJEEDO.AGCOHFGBFEL != 0)
		{
			AGCOHFGBFEL = FAGMGGJEEDO.AGCOHFGBFEL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBKJKNJLFNC()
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

	public uint KGGCAEPMFHB()
	{
		return 29604u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JBKJKNJLFNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ILFMAOACBAK, FAGMGGJEEDO.ILFMAOACBAK))
		{
			return false;
		}
		if (AGCOHFGBFEL != FAGMGGJEEDO.AGCOHFGBFEL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PAJMFFMEIHN != null)
		{
			num ^= ILFMAOACBAK.GetHashCode();
		}
		if (AGCOHFGBFEL != 0)
		{
			num ^= AGCOHFGBFEL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBKJKNJLFNC Clone()
	{
		return new JBKJKNJLFNC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBKJKNJLFNC(JBKJKNJLFNC FAGMGGJEEDO)
		: this()
	{
		PAJMFFMEIHN = ((FAGMGGJEEDO.PAJMFFMEIHN != null) ? FAGMGGJEEDO.PAJMFFMEIHN.Clone() : null);
		PJODAOAKPBF = FAGMGGJEEDO.PJODAOAKPBF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBKJKNJLFNC);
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
				if (PAJMFFMEIHN == null)
				{
					ILFMAOACBAK = new HMGNKIMGGFL();
				}
				NJLELAOLJLP.ReadMessage(ILFMAOACBAK);
				break;
			case 16u:
				AGCOHFGBFEL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PAJMFFMEIHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ILFMAOACBAK);
		}
		if (AGCOHFGBFEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AGCOHFGBFEL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
