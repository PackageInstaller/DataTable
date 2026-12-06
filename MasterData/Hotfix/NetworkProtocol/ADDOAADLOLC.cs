using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ADDOAADLOLC : IMessage<ADDOAADLOLC>, IMessage, IEquatable<ADDOAADLOLC>, IDeepCloneable<ADDOAADLOLC>, IBufferMessage
{
	private static readonly MessageParser<ADDOAADLOLC> MMNJJHHIGGP = new MessageParser<ADDOAADLOLC>(() => new ADDOAADLOLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int IKAGHPKKMJC = 5;

	private bool NGFBFOMOIJH;

	public const int ECKECIBJHCI = 2;

	private long BJDMHGMOCKL;

	public const int ACDIOKNNAOB = 3;

	private uint ONGLHLJFDLN;

	public const int BAIEJKHDKKP = 4;

	private uint HECJMGJOHNB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ADDOAADLOLC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public ADDOAADLOLC()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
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
		if (AMGBFFKBAKG)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(AMGBFFKBAKG);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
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
			case 40u:
				AMGBFFKBAKG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ADDOAADLOLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADDOAADLOLC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADDOAADLOLC Clone()
	{
		return new ADDOAADLOLC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ADDOAADLOLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADDOAADLOLC(ADDOAADLOLC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		NGFBFOMOIJH = FAGMGGJEEDO.NGFBFOMOIJH;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		ONGLHLJFDLN = FAGMGGJEEDO.ONGLHLJFDLN;
		HECJMGJOHNB = FAGMGGJEEDO.HECJMGJOHNB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
