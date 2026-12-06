using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OHFDEMHIHCJ : IMessage<OHFDEMHIHCJ>, IMessage, IEquatable<OHFDEMHIHCJ>, IDeepCloneable<OHFDEMHIHCJ>, IBufferMessage
{
	private static readonly MessageParser<OHFDEMHIHCJ> MMNJJHHIGGP = new MessageParser<OHFDEMHIHCJ>(() => new OHFDEMHIHCJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BPCDEHOLMAG = 1;

	private uint OKCCKPNHEDM;

	public const int PPKLKAODBAE = 2;

	private uint EHINPHPJCID;

	public const int LGGHMEGCALN = 3;

	private uint MJLALMLBKDN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OHFDEMHIHCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GFDOANFMECB
	{
		get
		{
			return OKCCKPNHEDM;
		}
		set
		{
			OKCCKPNHEDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NOPJIFJLAIC
	{
		get
		{
			return EHINPHPJCID;
		}
		set
		{
			EHINPHPJCID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GFDOANFMECB != 0)
		{
			num ^= GFDOANFMECB.GetHashCode();
		}
		if (NOPJIFJLAIC != 0)
		{
			num ^= NOPJIFJLAIC.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GFDOANFMECB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GFDOANFMECB);
		}
		if (NOPJIFJLAIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NOPJIFJLAIC);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OHFDEMHIHCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GFDOANFMECB != FAGMGGJEEDO.GFDOANFMECB)
		{
			return false;
		}
		if (NOPJIFJLAIC != FAGMGGJEEDO.NOPJIFJLAIC)
		{
			return false;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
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
		if (GFDOANFMECB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFDOANFMECB);
		}
		if (NOPJIFJLAIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOPJIFJLAIC);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				GFDOANFMECB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NOPJIFJLAIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHFDEMHIHCJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHFDEMHIHCJ(OHFDEMHIHCJ FAGMGGJEEDO)
		: this()
	{
		OKCCKPNHEDM = FAGMGGJEEDO.OKCCKPNHEDM;
		EHINPHPJCID = FAGMGGJEEDO.EHINPHPJCID;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OHFDEMHIHCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GFDOANFMECB != 0)
			{
				GFDOANFMECB = FAGMGGJEEDO.GFDOANFMECB;
			}
			if (FAGMGGJEEDO.NOPJIFJLAIC != 0)
			{
				NOPJIFJLAIC = FAGMGGJEEDO.NOPJIFJLAIC;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHFDEMHIHCJ Clone()
	{
		return new OHFDEMHIHCJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public OHFDEMHIHCJ()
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
