using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HAGNAHECNKC : IMessage<HAGNAHECNKC>, IMessage, IEquatable<HAGNAHECNKC>, IDeepCloneable<HAGNAHECNKC>, IBufferMessage
{
	private static readonly MessageParser<HAGNAHECNKC> MMNJJHHIGGP = new MessageParser<HAGNAHECNKC>(() => new HAGNAHECNKC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IKAGHPKKMJC = 1;

	private bool NGFBFOMOIJH;

	public const int ECKECIBJHCI = 2;

	private long BJDMHGMOCKL;

	public const int ACDIOKNNAOB = 3;

	private uint ONGLHLJFDLN;

	public const int BAIEJKHDKKP = 4;

	private uint HECJMGJOHNB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HAGNAHECNKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AMGBFFKBAKG
	{
		get
		{
			return NGFBFOMOIJH;
		}
		set
		{
			NGFBFOMOIJH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FPKNKKNEFMB
	{
		get
		{
			return ONGLHLJFDLN;
		}
		set
		{
			ONGLHLJFDLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MAPCELAKEAH
	{
		get
		{
			return HECJMGJOHNB;
		}
		set
		{
			HECJMGJOHNB = value;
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
	public bool Equals(HAGNAHECNKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AMGBFFKBAKG != FAGMGGJEEDO.AMGBFFKBAKG)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (FPKNKKNEFMB != FAGMGGJEEDO.FPKNKKNEFMB)
		{
			return false;
		}
		if (MAPCELAKEAH != FAGMGGJEEDO.MAPCELAKEAH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAGNAHECNKC Clone()
	{
		return new HAGNAHECNKC(this);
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
		if (AMGBFFKBAKG)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(AMGBFFKBAKG);
		}
		if (FJGEBJEBPJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(FJGEBJEBPJG);
		}
		if (FPKNKKNEFMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPKNKKNEFMB);
		}
		if (MAPCELAKEAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MAPCELAKEAH);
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
			case 8u:
				AMGBFFKBAKG = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				FPKNKKNEFMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MAPCELAKEAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAGNAHECNKC(HAGNAHECNKC FAGMGGJEEDO)
		: this()
	{
		NGFBFOMOIJH = FAGMGGJEEDO.NGFBFOMOIJH;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		ONGLHLJFDLN = FAGMGGJEEDO.ONGLHLJFDLN;
		HECJMGJOHNB = FAGMGGJEEDO.HECJMGJOHNB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HAGNAHECNKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AMGBFFKBAKG)
			{
				AMGBFFKBAKG = FAGMGGJEEDO.AMGBFFKBAKG;
			}
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0L)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.FPKNKKNEFMB != 0)
			{
				FPKNKKNEFMB = FAGMGGJEEDO.FPKNKKNEFMB;
			}
			if (FAGMGGJEEDO.MAPCELAKEAH != 0)
			{
				MAPCELAKEAH = FAGMGGJEEDO.MAPCELAKEAH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AMGBFFKBAKG)
		{
			num ^= AMGBFFKBAKG.GetHashCode();
		}
		if (FJGEBJEBPJG != 0L)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (FPKNKKNEFMB != 0)
		{
			num ^= FPKNKKNEFMB.GetHashCode();
		}
		if (MAPCELAKEAH != 0)
		{
			num ^= MAPCELAKEAH.GetHashCode();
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
		return Equals(FAGMGGJEEDO as HAGNAHECNKC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAGNAHECNKC()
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
	public int CalculateSize()
	{
		int num = 0;
		if (AMGBFFKBAKG)
		{
			num += 2;
		}
		if (FJGEBJEBPJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FJGEBJEBPJG);
		}
		if (FPKNKKNEFMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKNKKNEFMB);
		}
		if (MAPCELAKEAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAPCELAKEAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
