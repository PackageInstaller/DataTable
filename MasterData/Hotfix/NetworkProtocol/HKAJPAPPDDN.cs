using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HKAJPAPPDDN : IMessage<HKAJPAPPDDN>, IMessage, IEquatable<HKAJPAPPDDN>, IDeepCloneable<HKAJPAPPDDN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HKAJPAPPDDN> MMNJJHHIGGP = new MessageParser<HKAJPAPPDDN>(() => new HKAJPAPPDDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int NIHNOCKBDPG = 2;

	private uint JMBBMBOMCKB;

	public const int OGLAIJFCCMC = 3;

	private uint DKPKAHOMFFC;

	public const int LHIFNNNOGNE = 4;

	private uint PLNLFFCOFFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HKAJPAPPDDN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FNBBNBMIJLN
	{
		get
		{
			return PLNLFFCOFFC;
		}
		set
		{
			PLNLFFCOFFC = value;
		}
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MJCJGJMKAGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FNBBNBMIJLN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (MJCJGJMKAGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJCJGJMKAGE);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (FNBBNBMIJLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNBBNBMIJLN);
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
	public HKAJPAPPDDN(HKAJPAPPDDN FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKAJPAPPDDN Clone()
	{
		return new HKAJPAPPDDN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (MJCJGJMKAGE != 0)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (FNBBNBMIJLN != 0)
		{
			num ^= FNBBNBMIJLN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 22040u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKAJPAPPDDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.MJCJGJMKAGE != 0)
			{
				MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
			}
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			if (FAGMGGJEEDO.FNBBNBMIJLN != 0)
			{
				FNBBNBMIJLN = FAGMGGJEEDO.FNBBNBMIJLN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (MJCJGJMKAGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MJCJGJMKAGE);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (FNBBNBMIJLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FNBBNBMIJLN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKAJPAPPDDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (FNBBNBMIJLN != FAGMGGJEEDO.FNBBNBMIJLN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKAJPAPPDDN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKAJPAPPDDN()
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
