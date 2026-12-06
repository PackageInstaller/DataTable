using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HHEAJNBEHFA : IMessage<HHEAJNBEHFA>, IMessage, IEquatable<HHEAJNBEHFA>, IDeepCloneable<HHEAJNBEHFA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HHEAJNBEHFA> MMNJJHHIGGP = new MessageParser<HHEAJNBEHFA>(() => new HHEAJNBEHFA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFIFDJNJODJ = 1;

	private uint IOKAECFPEIB;

	public const int GMAELIHKAMJ = 2;

	private ADOINNKAGBJ HFGBPDPCNDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HHEAJNBEHFA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(173);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJBLFKOOPJB
	{
		get
		{
			return IOKAECFPEIB;
		}
		set
		{
			IOKAECFPEIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADOINNKAGBJ DGDCMHNACAL
	{
		get
		{
			return HFGBPDPCNDP;
		}
		set
		{
			HFGBPDPCNDP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJBLFKOOPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJBLFKOOPJB);
		}
		if (HFGBPDPCNDP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DGDCMHNACAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				MJBLFKOOPJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HFGBPDPCNDP == null)
				{
					DGDCMHNACAL = new ADOINNKAGBJ();
				}
				NJLELAOLJLP.ReadMessage(DGDCMHNACAL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MJBLFKOOPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJBLFKOOPJB);
		}
		if (HFGBPDPCNDP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGDCMHNACAL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHEAJNBEHFA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HHEAJNBEHFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJBLFKOOPJB != FAGMGGJEEDO.MJBLFKOOPJB)
		{
			return false;
		}
		if (!object.Equals(DGDCMHNACAL, FAGMGGJEEDO.DGDCMHNACAL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HHEAJNBEHFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MJBLFKOOPJB != 0)
		{
			MJBLFKOOPJB = FAGMGGJEEDO.MJBLFKOOPJB;
		}
		if (FAGMGGJEEDO.HFGBPDPCNDP != null)
		{
			if (HFGBPDPCNDP == null)
			{
				DGDCMHNACAL = new ADOINNKAGBJ();
			}
			DGDCMHNACAL.MergeFrom(FAGMGGJEEDO.DGDCMHNACAL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJBLFKOOPJB != 0)
		{
			num ^= MJBLFKOOPJB.GetHashCode();
		}
		if (HFGBPDPCNDP != null)
		{
			num ^= DGDCMHNACAL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHEAJNBEHFA Clone()
	{
		return new HHEAJNBEHFA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHEAJNBEHFA(HHEAJNBEHFA FAGMGGJEEDO)
		: this()
	{
		IOKAECFPEIB = FAGMGGJEEDO.IOKAECFPEIB;
		HFGBPDPCNDP = ((FAGMGGJEEDO.HFGBPDPCNDP != null) ? FAGMGGJEEDO.HFGBPDPCNDP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHEAJNBEHFA()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29302u;
	}
}
