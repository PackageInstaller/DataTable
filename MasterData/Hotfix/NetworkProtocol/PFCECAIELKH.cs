using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PFCECAIELKH : IMessage<PFCECAIELKH>, IMessage, IEquatable<PFCECAIELKH>, IDeepCloneable<PFCECAIELKH>, IBufferMessage
{
	private static readonly MessageParser<PFCECAIELKH> MMNJJHHIGGP = new MessageParser<PFCECAIELKH>(() => new PFCECAIELKH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NKNMHLACOHC = 1;

	private uint AACEGJBIMID;

	public const int DGOBBDEGENA = 2;

	private uint NANJPINOMEK;

	public const int LDECCEHMOCN = 3;

	private uint DCDHLKEJBMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PFCECAIELKH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(10);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JNMBCMFDCOD
	{
		get
		{
			return AACEGJBIMID;
		}
		set
		{
			AACEGJBIMID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKHKJLLHDAL
	{
		get
		{
			return NANJPINOMEK;
		}
		set
		{
			NANJPINOMEK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PGDCCCDNACF
	{
		get
		{
			return DCDHLKEJBMO;
		}
		set
		{
			DCDHLKEJBMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFCECAIELKH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNMBCMFDCOD != 0)
		{
			num ^= JNMBCMFDCOD.GetHashCode();
		}
		if (FKHKJLLHDAL != 0)
		{
			num ^= FKHKJLLHDAL.GetHashCode();
		}
		if (PGDCCCDNACF != 0)
		{
			num ^= PGDCCCDNACF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFCECAIELKH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFCECAIELKH Clone()
	{
		return new PFCECAIELKH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PFCECAIELKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JNMBCMFDCOD != 0)
			{
				JNMBCMFDCOD = FAGMGGJEEDO.JNMBCMFDCOD;
			}
			if (FAGMGGJEEDO.FKHKJLLHDAL != 0)
			{
				FKHKJLLHDAL = FAGMGGJEEDO.FKHKJLLHDAL;
			}
			if (FAGMGGJEEDO.PGDCCCDNACF != 0)
			{
				PGDCCCDNACF = FAGMGGJEEDO.PGDCCCDNACF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public PFCECAIELKH(PFCECAIELKH FAGMGGJEEDO)
		: this()
	{
		AACEGJBIMID = FAGMGGJEEDO.AACEGJBIMID;
		NANJPINOMEK = FAGMGGJEEDO.NANJPINOMEK;
		DCDHLKEJBMO = FAGMGGJEEDO.DCDHLKEJBMO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JNMBCMFDCOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JNMBCMFDCOD);
		}
		if (FKHKJLLHDAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKHKJLLHDAL);
		}
		if (PGDCCCDNACF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PGDCCCDNACF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JNMBCMFDCOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNMBCMFDCOD);
		}
		if (FKHKJLLHDAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKHKJLLHDAL);
		}
		if (PGDCCCDNACF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGDCCCDNACF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				JNMBCMFDCOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FKHKJLLHDAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PGDCCCDNACF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PFCECAIELKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JNMBCMFDCOD != FAGMGGJEEDO.JNMBCMFDCOD)
		{
			return false;
		}
		if (FKHKJLLHDAL != FAGMGGJEEDO.FKHKJLLHDAL)
		{
			return false;
		}
		if (PGDCCCDNACF != FAGMGGJEEDO.PGDCCCDNACF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
