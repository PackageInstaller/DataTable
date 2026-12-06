using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CGBLDNDAHLI : IMessage<CGBLDNDAHLI>, IMessage, IEquatable<CGBLDNDAHLI>, IDeepCloneable<CGBLDNDAHLI>, IBufferMessage
{
	private static readonly MessageParser<CGBLDNDAHLI> MMNJJHHIGGP = new MessageParser<CGBLDNDAHLI>(() => new CGBLDNDAHLI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NFFCOEECIKB = 1;

	private PCPFGBOCNOA KEPKDBFNPLP;

	public const int EDMOKIKPGGK = 2;

	private uint KPJGKHJOJKB;

	public const int EEGMOAAGOMA = 3;

	private uint EKLHBHHEEEM;

	public const int GDKPMBPIDNH = 4;

	private bool ONFJOCIABLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CGBLDNDAHLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(71);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PCPFGBOCNOA KLCCCCFMFGK
	{
		get
		{
			return KEPKDBFNPLP;
		}
		set
		{
			KEPKDBFNPLP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JCGILBILHAN
	{
		get
		{
			return KPJGKHJOJKB;
		}
		set
		{
			KPJGKHJOJKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JFOKKJLBEPB
	{
		get
		{
			return ONFJOCIABLH;
		}
		set
		{
			ONFJOCIABLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGBLDNDAHLI()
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
	public CGBLDNDAHLI Clone()
	{
		return new CGBLDNDAHLI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CGBLDNDAHLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KLCCCCFMFGK != FAGMGGJEEDO.KLCCCCFMFGK)
		{
			return false;
		}
		if (JCGILBILHAN != FAGMGGJEEDO.JCGILBILHAN)
		{
			return false;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (JFOKKJLBEPB != FAGMGGJEEDO.JFOKKJLBEPB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (KLCCCCFMFGK != PCPFGBOCNOA.BingoLogNone)
		{
			num ^= KLCCCCFMFGK.GetHashCode();
		}
		if (JCGILBILHAN != 0)
		{
			num ^= JCGILBILHAN.GetHashCode();
		}
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (JFOKKJLBEPB)
		{
			num ^= JFOKKJLBEPB.GetHashCode();
		}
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
		if (KLCCCCFMFGK != PCPFGBOCNOA.BingoLogNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KLCCCCFMFGK);
		}
		if (JCGILBILHAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCGILBILHAN);
		}
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (JFOKKJLBEPB)
		{
			num += 2;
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
		if (KLCCCCFMFGK != PCPFGBOCNOA.BingoLogNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)KLCCCCFMFGK);
		}
		if (JCGILBILHAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JCGILBILHAN);
		}
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (JFOKKJLBEPB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(JFOKKJLBEPB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CGBLDNDAHLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KLCCCCFMFGK != PCPFGBOCNOA.BingoLogNone)
			{
				KLCCCCFMFGK = FAGMGGJEEDO.KLCCCCFMFGK;
			}
			if (FAGMGGJEEDO.JCGILBILHAN != 0)
			{
				JCGILBILHAN = FAGMGGJEEDO.JCGILBILHAN;
			}
			if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.JFOKKJLBEPB)
			{
				JFOKKJLBEPB = FAGMGGJEEDO.JFOKKJLBEPB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGBLDNDAHLI);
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
				KLCCCCFMFGK = (PCPFGBOCNOA)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				JCGILBILHAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JFOKKJLBEPB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGBLDNDAHLI(CGBLDNDAHLI FAGMGGJEEDO)
		: this()
	{
		KEPKDBFNPLP = FAGMGGJEEDO.KEPKDBFNPLP;
		KPJGKHJOJKB = FAGMGGJEEDO.KPJGKHJOJKB;
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		ONFJOCIABLH = FAGMGGJEEDO.ONFJOCIABLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
