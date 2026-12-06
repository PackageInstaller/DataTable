using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HBBLEJCCNDA : IMessage<HBBLEJCCNDA>, IMessage, IEquatable<HBBLEJCCNDA>, IDeepCloneable<HBBLEJCCNDA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HBBLEJCCNDA> MMNJJHHIGGP = new MessageParser<HBBLEJCCNDA>(() => new HBBLEJCCNDA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNEDMGPMIGO = 1;

	private static readonly FieldCodec<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP> NMHJNLHAOGO = FieldCodec.ForEnum<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP>(10u, (JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, (int x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	});

	private readonly RepeatedField<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP> BDCEDMMMJGF = new RepeatedField<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HBBLEJCCNDA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP> GMLEIJNCMHN => BDCEDMMMJGF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBBLEJCCNDA(HBBLEJCCNDA FAGMGGJEEDO)
		: this()
	{
		BDCEDMMMJGF = FAGMGGJEEDO.BDCEDMMMJGF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HBBLEJCCNDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BDCEDMMMJGF.Add(FAGMGGJEEDO.BDCEDMMMJGF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BDCEDMMMJGF.WriteTo(ref PIDKCNDGKEF, NMHJNLHAOGO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HBBLEJCCNDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BDCEDMMMJGF.Equals(FAGMGGJEEDO.BDCEDMMMJGF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10832u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBBLEJCCNDA Clone()
	{
		return new HBBLEJCCNDA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BDCEDMMMJGF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BDCEDMMMJGF.CalculateSize(NMHJNLHAOGO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				BDCEDMMMJGF.AddEntriesFrom(ref NJLELAOLJLP, NMHJNLHAOGO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBBLEJCCNDA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBBLEJCCNDA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
