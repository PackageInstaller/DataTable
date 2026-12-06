using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HEHIIBALCAE : IMessage<HEHIIBALCAE>, IMessage, IEquatable<HEHIIBALCAE>, IDeepCloneable<HEHIIBALCAE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HEHIIBALCAE> MMNJJHHIGGP = new MessageParser<HEHIIBALCAE>(() => new HEHIIBALCAE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPLEJLCGEJD = 1;

	private CCACJCMPLPE CGPGFEHFKDD;

	public const int KHEMIOKOCDO = 2;

	private GFPDJEOLCMC DKDBIFLIGAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HEHIIBALCAE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CCACJCMPLPE FFABLNNICMH
	{
		get
		{
			return CGPGFEHFKDD;
		}
		set
		{
			CGPGFEHFKDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GFPDJEOLCMC EFAPDNEDEAF
	{
		get
		{
			return DKDBIFLIGAH;
		}
		set
		{
			DKDBIFLIGAH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CGPGFEHFKDD != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FFABLNNICMH);
		}
		if (DKDBIFLIGAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EFAPDNEDEAF);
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
		if (CGPGFEHFKDD != null)
		{
			num ^= FFABLNNICMH.GetHashCode();
		}
		if (DKDBIFLIGAH != null)
		{
			num ^= EFAPDNEDEAF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEHIIBALCAE Clone()
	{
		return new HEHIIBALCAE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEHIIBALCAE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEHIIBALCAE()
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

	public uint KGGCAEPMFHB()
	{
		return 22063u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HEHIIBALCAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FFABLNNICMH, FAGMGGJEEDO.FFABLNNICMH))
		{
			return false;
		}
		if (!object.Equals(EFAPDNEDEAF, FAGMGGJEEDO.EFAPDNEDEAF))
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
		if (CGPGFEHFKDD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFABLNNICMH);
		}
		if (DKDBIFLIGAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EFAPDNEDEAF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 10u:
				if (CGPGFEHFKDD == null)
				{
					FFABLNNICMH = new CCACJCMPLPE();
				}
				NJLELAOLJLP.ReadMessage(FFABLNNICMH);
				break;
			case 18u:
				if (DKDBIFLIGAH == null)
				{
					EFAPDNEDEAF = new GFPDJEOLCMC();
				}
				NJLELAOLJLP.ReadMessage(EFAPDNEDEAF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEHIIBALCAE(HEHIIBALCAE FAGMGGJEEDO)
		: this()
	{
		CGPGFEHFKDD = ((FAGMGGJEEDO.CGPGFEHFKDD != null) ? FAGMGGJEEDO.CGPGFEHFKDD.Clone() : null);
		DKDBIFLIGAH = ((FAGMGGJEEDO.DKDBIFLIGAH != null) ? FAGMGGJEEDO.DKDBIFLIGAH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HEHIIBALCAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CGPGFEHFKDD != null)
		{
			if (CGPGFEHFKDD == null)
			{
				FFABLNNICMH = new CCACJCMPLPE();
			}
			FFABLNNICMH.MergeFrom(FAGMGGJEEDO.FFABLNNICMH);
		}
		if (FAGMGGJEEDO.DKDBIFLIGAH != null)
		{
			if (DKDBIFLIGAH == null)
			{
				EFAPDNEDEAF = new GFPDJEOLCMC();
			}
			EFAPDNEDEAF.MergeFrom(FAGMGGJEEDO.EFAPDNEDEAF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
