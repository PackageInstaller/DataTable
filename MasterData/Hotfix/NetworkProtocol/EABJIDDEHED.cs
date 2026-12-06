using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EABJIDDEHED : IMessage<EABJIDDEHED>, IMessage, IEquatable<EABJIDDEHED>, IDeepCloneable<EABJIDDEHED>, IBufferMessage
{
	private static readonly MessageParser<EABJIDDEHED> MMNJJHHIGGP = new MessageParser<EABJIDDEHED>(() => new EABJIDDEHED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOMLOFEHAPB = 1;

	private uint FHNHJIAGHHC;

	public const int LHIGAMKPAKM = 3;

	private int HKCFMAKMEHA;

	public const int ANFALKGCABK = 4;

	private int FFAOJDJGNHN;

	public const int PEEOKHBAJFG = 5;

	private int CBNPNCGDNKA;

	public const int OIIFJHKOIBP = 7;

	private bool AHMDMIFKCLO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EABJIDDEHED> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LMEKGPFMEPD
	{
		get
		{
			return HKCFMAKMEHA;
		}
		set
		{
			HKCFMAKMEHA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LLFFFJKBCDD
	{
		get
		{
			return FFAOJDJGNHN;
		}
		set
		{
			FFAOJDJGNHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MKIKFNKIGDK
	{
		get
		{
			return CBNPNCGDNKA;
		}
		set
		{
			CBNPNCGDNKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JHALHJAIKAG
	{
		get
		{
			return AHMDMIFKCLO;
		}
		set
		{
			AHMDMIFKCLO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EABJIDDEHED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (LMEKGPFMEPD != FAGMGGJEEDO.LMEKGPFMEPD)
		{
			return false;
		}
		if (LLFFFJKBCDD != FAGMGGJEEDO.LLFFFJKBCDD)
		{
			return false;
		}
		if (MKIKFNKIGDK != FAGMGGJEEDO.MKIKFNKIGDK)
		{
			return false;
		}
		if (JHALHJAIKAG != FAGMGGJEEDO.JHALHJAIKAG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (LMEKGPFMEPD != 0)
		{
			num ^= LMEKGPFMEPD.GetHashCode();
		}
		if (LLFFFJKBCDD != 0)
		{
			num ^= LLFFFJKBCDD.GetHashCode();
		}
		if (MKIKFNKIGDK != 0)
		{
			num ^= MKIKFNKIGDK.GetHashCode();
		}
		if (JHALHJAIKAG)
		{
			num ^= JHALHJAIKAG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EABJIDDEHED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.LMEKGPFMEPD != 0)
			{
				LMEKGPFMEPD = FAGMGGJEEDO.LMEKGPFMEPD;
			}
			if (FAGMGGJEEDO.LLFFFJKBCDD != 0)
			{
				LLFFFJKBCDD = FAGMGGJEEDO.LLFFFJKBCDD;
			}
			if (FAGMGGJEEDO.MKIKFNKIGDK != 0)
			{
				MKIKFNKIGDK = FAGMGGJEEDO.MKIKFNKIGDK;
			}
			if (FAGMGGJEEDO.JHALHJAIKAG)
			{
				JHALHJAIKAG = FAGMGGJEEDO.JHALHJAIKAG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EABJIDDEHED(EABJIDDEHED FAGMGGJEEDO)
		: this()
	{
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		HKCFMAKMEHA = FAGMGGJEEDO.HKCFMAKMEHA;
		FFAOJDJGNHN = FAGMGGJEEDO.FFAOJDJGNHN;
		CBNPNCGDNKA = FAGMGGJEEDO.CBNPNCGDNKA;
		AHMDMIFKCLO = FAGMGGJEEDO.AHMDMIFKCLO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EABJIDDEHED Clone()
	{
		return new EABJIDDEHED(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EABJIDDEHED);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EABJIDDEHED()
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
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LMEKGPFMEPD = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				LLFFFJKBCDD = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				MKIKFNKIGDK = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				JHALHJAIKAG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (LMEKGPFMEPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(LMEKGPFMEPD);
		}
		if (LLFFFJKBCDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(LLFFFJKBCDD);
		}
		if (MKIKFNKIGDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(MKIKFNKIGDK);
		}
		if (JHALHJAIKAG)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(JHALHJAIKAG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (LMEKGPFMEPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LMEKGPFMEPD);
		}
		if (LLFFFJKBCDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LLFFFJKBCDD);
		}
		if (MKIKFNKIGDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MKIKFNKIGDK);
		}
		if (JHALHJAIKAG)
		{
			num += 2;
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
}
