using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AIDDKICFGBB : IMessage<AIDDKICFGBB>, IMessage, IEquatable<AIDDKICFGBB>, IDeepCloneable<AIDDKICFGBB>, IBufferMessage
{
	private static readonly MessageParser<AIDDKICFGBB> MMNJJHHIGGP = new MessageParser<AIDDKICFGBB>(() => new AIDDKICFGBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int KOAIGCPLKDA = 2;

	private int GPBMBHNDJPJ;

	public const int IHDJPCEGDJN = 3;

	private uint KCAIDDCILFJ;

	public const int PAMEGCCCFCF = 4;

	private uint DIOHKHPHKNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AIDDKICFGBB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(9);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KJAMNHNJCMJ
	{
		get
		{
			return GPBMBHNDJPJ;
		}
		set
		{
			GPBMBHNDJPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HDAJEMGBPII
	{
		get
		{
			return KCAIDDCILFJ;
		}
		set
		{
			KCAIDDCILFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CGMJBLFMMIP
	{
		get
		{
			return DIOHKHPHKNC;
		}
		set
		{
			DIOHKHPHKNC = value;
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
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (KJAMNHNJCMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(KJAMNHNJCMJ);
		}
		if (HDAJEMGBPII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HDAJEMGBPII);
		}
		if (CGMJBLFMMIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CGMJBLFMMIP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIDDKICFGBB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIDDKICFGBB()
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
				KJAMNHNJCMJ = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				HDAJEMGBPII = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CGMJBLFMMIP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AIDDKICFGBB FAGMGGJEEDO)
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
		if (KJAMNHNJCMJ != FAGMGGJEEDO.KJAMNHNJCMJ)
		{
			return false;
		}
		if (HDAJEMGBPII != FAGMGGJEEDO.HDAJEMGBPII)
		{
			return false;
		}
		if (CGMJBLFMMIP != FAGMGGJEEDO.CGMJBLFMMIP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (KJAMNHNJCMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KJAMNHNJCMJ);
		}
		if (HDAJEMGBPII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDAJEMGBPII);
		}
		if (CGMJBLFMMIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGMJBLFMMIP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIDDKICFGBB Clone()
	{
		return new AIDDKICFGBB(this);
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
		if (KJAMNHNJCMJ != 0)
		{
			num ^= KJAMNHNJCMJ.GetHashCode();
		}
		if (HDAJEMGBPII != 0)
		{
			num ^= HDAJEMGBPII.GetHashCode();
		}
		if (CGMJBLFMMIP != 0)
		{
			num ^= CGMJBLFMMIP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AIDDKICFGBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.KJAMNHNJCMJ != 0)
			{
				KJAMNHNJCMJ = FAGMGGJEEDO.KJAMNHNJCMJ;
			}
			if (FAGMGGJEEDO.HDAJEMGBPII != 0)
			{
				HDAJEMGBPII = FAGMGGJEEDO.HDAJEMGBPII;
			}
			if (FAGMGGJEEDO.CGMJBLFMMIP != 0)
			{
				CGMJBLFMMIP = FAGMGGJEEDO.CGMJBLFMMIP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIDDKICFGBB(AIDDKICFGBB FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		GPBMBHNDJPJ = FAGMGGJEEDO.GPBMBHNDJPJ;
		KCAIDDCILFJ = FAGMGGJEEDO.KCAIDDCILFJ;
		DIOHKHPHKNC = FAGMGGJEEDO.DIOHKHPHKNC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
