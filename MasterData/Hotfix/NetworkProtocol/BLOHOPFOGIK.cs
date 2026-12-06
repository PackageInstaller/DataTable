using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BLOHOPFOGIK : IMessage<BLOHOPFOGIK>, IMessage, IEquatable<BLOHOPFOGIK>, IDeepCloneable<BLOHOPFOGIK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BLOHOPFOGIK> MMNJJHHIGGP = new MessageParser<BLOHOPFOGIK>(() => new BLOHOPFOGIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ALCGGJDBKAO = 1;

	private uint CCEANGHFOLH;

	public const int KDLEGKHBKCC = 2;

	private ADMOHHHBPKL CDHJMOAOBLJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BLOHOPFOGIK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIHMJKMMILL
	{
		get
		{
			return CCEANGHFOLH;
		}
		set
		{
			CCEANGHFOLH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADMOHHHBPKL IADFPNDOMEK
	{
		get
		{
			return CDHJMOAOBLJ;
		}
		set
		{
			CDHJMOAOBLJ = value;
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
				JIHMJKMMILL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IADFPNDOMEK = (ADMOHHHBPKL)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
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
		if (JIHMJKMMILL != 0)
		{
			num ^= JIHMJKMMILL.GetHashCode();
		}
		if (IADFPNDOMEK != ADMOHHHBPKL.System)
		{
			num ^= IADFPNDOMEK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BLOHOPFOGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JIHMJKMMILL != FAGMGGJEEDO.JIHMJKMMILL)
		{
			return false;
		}
		if (IADFPNDOMEK != FAGMGGJEEDO.IADFPNDOMEK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JIHMJKMMILL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIHMJKMMILL);
		}
		if (IADFPNDOMEK != ADMOHHHBPKL.System)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IADFPNDOMEK);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BLOHOPFOGIK Clone()
	{
		return new BLOHOPFOGIK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BLOHOPFOGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JIHMJKMMILL != 0)
			{
				JIHMJKMMILL = FAGMGGJEEDO.JIHMJKMMILL;
			}
			if (FAGMGGJEEDO.IADFPNDOMEK != ADMOHHHBPKL.System)
			{
				IADFPNDOMEK = FAGMGGJEEDO.IADFPNDOMEK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLOHOPFOGIK);
	}

	public uint KGGCAEPMFHB()
	{
		return 11404u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIHMJKMMILL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JIHMJKMMILL);
		}
		if (IADFPNDOMEK != ADMOHHHBPKL.System)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)IADFPNDOMEK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLOHOPFOGIK(BLOHOPFOGIK FAGMGGJEEDO)
		: this()
	{
		CCEANGHFOLH = FAGMGGJEEDO.CCEANGHFOLH;
		CDHJMOAOBLJ = FAGMGGJEEDO.CDHJMOAOBLJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLOHOPFOGIK()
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
}
