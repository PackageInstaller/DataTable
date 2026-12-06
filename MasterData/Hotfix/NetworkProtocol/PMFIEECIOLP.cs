using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PMFIEECIOLP : IMessage<PMFIEECIOLP>, IMessage, IEquatable<PMFIEECIOLP>, IDeepCloneable<PMFIEECIOLP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PMFIEECIOLP> MMNJJHHIGGP = new MessageParser<PMFIEECIOLP>(() => new PMFIEECIOLP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int PDHFGAPEPMA = 2;

	private KJGONKDLOBH MJIFBGOODKN;

	public const int LEGBMKCKPOM = 3;

	private JOINEEFKECC JMIGPKACKIE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PMFIEECIOLP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(43);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJGONKDLOBH FLECDLKDAFF
	{
		get
		{
			return MJIFBGOODKN;
		}
		set
		{
			MJIFBGOODKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC AKKEADBBHJL
	{
		get
		{
			return JMIGPKACKIE;
		}
		set
		{
			JMIGPKACKIE = value;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (MJIFBGOODKN != null)
		{
			num ^= FLECDLKDAFF.GetHashCode();
		}
		if (JMIGPKACKIE != null)
		{
			num ^= AKKEADBBHJL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PMFIEECIOLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.MJIFBGOODKN != null)
		{
			if (MJIFBGOODKN == null)
			{
				FLECDLKDAFF = new KJGONKDLOBH();
			}
			FLECDLKDAFF.MergeFrom(FAGMGGJEEDO.FLECDLKDAFF);
		}
		if (FAGMGGJEEDO.JMIGPKACKIE != null)
		{
			if (JMIGPKACKIE == null)
			{
				AKKEADBBHJL = new JOINEEFKECC();
			}
			AKKEADBBHJL.MergeFrom(FAGMGGJEEDO.AKKEADBBHJL);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMFIEECIOLP()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMFIEECIOLP Clone()
	{
		return new PMFIEECIOLP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (MJIFBGOODKN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FLECDLKDAFF);
		}
		if (JMIGPKACKIE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AKKEADBBHJL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMFIEECIOLP);
	}

	public uint KGGCAEPMFHB()
	{
		return 24111u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMFIEECIOLP(PMFIEECIOLP FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		MJIFBGOODKN = ((FAGMGGJEEDO.MJIFBGOODKN != null) ? FAGMGGJEEDO.MJIFBGOODKN.Clone() : null);
		JMIGPKACKIE = ((FAGMGGJEEDO.JMIGPKACKIE != null) ? FAGMGGJEEDO.JMIGPKACKIE.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MJIFBGOODKN == null)
				{
					FLECDLKDAFF = new KJGONKDLOBH();
				}
				NJLELAOLJLP.ReadMessage(FLECDLKDAFF);
				break;
			case 26u:
				if (JMIGPKACKIE == null)
				{
					AKKEADBBHJL = new JOINEEFKECC();
				}
				NJLELAOLJLP.ReadMessage(AKKEADBBHJL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (MJIFBGOODKN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLECDLKDAFF);
		}
		if (JMIGPKACKIE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKKEADBBHJL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PMFIEECIOLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(FLECDLKDAFF, FAGMGGJEEDO.FLECDLKDAFF))
		{
			return false;
		}
		if (!object.Equals(AKKEADBBHJL, FAGMGGJEEDO.AKKEADBBHJL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
