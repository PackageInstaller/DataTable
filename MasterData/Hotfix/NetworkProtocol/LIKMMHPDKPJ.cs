using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LIKMMHPDKPJ : IMessage<LIKMMHPDKPJ>, IMessage, IEquatable<LIKMMHPDKPJ>, IDeepCloneable<LIKMMHPDKPJ>, IBufferMessage
{
	private static readonly MessageParser<LIKMMHPDKPJ> MMNJJHHIGGP = new MessageParser<LIKMMHPDKPJ>(() => new LIKMMHPDKPJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GDKHBOOJABM = 2;

	private int AGOIOPCCHFG;

	public const int ONJBBLPGIBJ = 3;

	private int PADHHJOHPOE;

	public const int MNBLIKOHKAM = 4;

	private int ANHBDDENHBK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LIKMMHPDKPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BDILEKECPDO
	{
		get
		{
			return PADHHJOHPOE;
		}
		set
		{
			PADHHJOHPOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KFEFKPKMNBF
	{
		get
		{
			return ANHBDDENHBK;
		}
		set
		{
			ANHBDDENHBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIKMMHPDKPJ(LIKMMHPDKPJ FAGMGGJEEDO)
		: this()
	{
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		PADHHJOHPOE = FAGMGGJEEDO.PADHHJOHPOE;
		ANHBDDENHBK = FAGMGGJEEDO.ANHBDDENHBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 16u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				BDILEKECPDO = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				KFEFKPKMNBF = NJLELAOLJLP.ReadInt32();
				break;
			}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIKMMHPDKPJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FNLEFMLEHNK);
		}
		if (BDILEKECPDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BDILEKECPDO);
		}
		if (KFEFKPKMNBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFEFKPKMNBF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIKMMHPDKPJ()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (BDILEKECPDO != 0)
		{
			num ^= BDILEKECPDO.GetHashCode();
		}
		if (KFEFKPKMNBF != 0)
		{
			num ^= KFEFKPKMNBF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LIKMMHPDKPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (BDILEKECPDO != FAGMGGJEEDO.BDILEKECPDO)
		{
			return false;
		}
		if (KFEFKPKMNBF != FAGMGGJEEDO.KFEFKPKMNBF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FNLEFMLEHNK);
		}
		if (BDILEKECPDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(BDILEKECPDO);
		}
		if (KFEFKPKMNBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KFEFKPKMNBF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIKMMHPDKPJ Clone()
	{
		return new LIKMMHPDKPJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LIKMMHPDKPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.BDILEKECPDO != 0)
			{
				BDILEKECPDO = FAGMGGJEEDO.BDILEKECPDO;
			}
			if (FAGMGGJEEDO.KFEFKPKMNBF != 0)
			{
				KFEFKPKMNBF = FAGMGGJEEDO.KFEFKPKMNBF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
