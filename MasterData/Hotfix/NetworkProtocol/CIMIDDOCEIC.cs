using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CIMIDDOCEIC : IMessage<CIMIDDOCEIC>, IMessage, IEquatable<CIMIDDOCEIC>, IDeepCloneable<CIMIDDOCEIC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CIMIDDOCEIC> MMNJJHHIGGP = new MessageParser<CIMIDDOCEIC>(() => new CIMIDDOCEIC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int CCMPKIJHKIE = 2;

	private uint FPAJDFOPAIF;

	public const int JMMPGMLPPBG = 3;

	private uint LLEAOKNJPKL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CIMIDDOCEIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(80);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AOOBBHEKDOD
	{
		get
		{
			return FPAJDFOPAIF;
		}
		set
		{
			FPAJDFOPAIF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NFFLFNBGKKK
	{
		get
		{
			return LLEAOKNJPKL;
		}
		set
		{
			LLEAOKNJPKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (AOOBBHEKDOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOOBBHEKDOD);
		}
		if (NFFLFNBGKKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFLFNBGKKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (AOOBBHEKDOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AOOBBHEKDOD);
		}
		if (NFFLFNBGKKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NFFLFNBGKKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CIMIDDOCEIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (AOOBBHEKDOD != FAGMGGJEEDO.AOOBBHEKDOD)
		{
			return false;
		}
		if (NFFLFNBGKKK != FAGMGGJEEDO.NFFLFNBGKKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AOOBBHEKDOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NFFLFNBGKKK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIMIDDOCEIC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CIMIDDOCEIC()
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
	public CIMIDDOCEIC Clone()
	{
		return new CIMIDDOCEIC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21423u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CIMIDDOCEIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.AOOBBHEKDOD != 0)
			{
				AOOBBHEKDOD = FAGMGGJEEDO.AOOBBHEKDOD;
			}
			if (FAGMGGJEEDO.NFFLFNBGKKK != 0)
			{
				NFFLFNBGKKK = FAGMGGJEEDO.NFFLFNBGKKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CIMIDDOCEIC(CIMIDDOCEIC FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		FPAJDFOPAIF = FAGMGGJEEDO.FPAJDFOPAIF;
		LLEAOKNJPKL = FAGMGGJEEDO.LLEAOKNJPKL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (AOOBBHEKDOD != 0)
		{
			num ^= AOOBBHEKDOD.GetHashCode();
		}
		if (NFFLFNBGKKK != 0)
		{
			num ^= NFFLFNBGKKK.GetHashCode();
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
}
