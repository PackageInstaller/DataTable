using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CLNMGALELFB : IMessage<CLNMGALELFB>, IMessage, IEquatable<CLNMGALELFB>, IDeepCloneable<CLNMGALELFB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CLNMGALELFB> MMNJJHHIGGP = new MessageParser<CLNMGALELFB>(() => new CLNMGALELFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGHAMLOEOEM = 1;

	private LJPPBEKAOIL PFEMFMGNDAH;

	public const int LOFLLAKNAHJ = 2;

	private bool KPKDMEHBONP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CLNMGALELFB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJPPBEKAOIL MLCCFMPNOIN
	{
		get
		{
			return PFEMFMGNDAH;
		}
		set
		{
			PFEMFMGNDAH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NBLHHEEDFJJ
	{
		get
		{
			return KPKDMEHBONP;
		}
		set
		{
			KPKDMEHBONP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLNMGALELFB Clone()
	{
		return new CLNMGALELFB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CLNMGALELFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MLCCFMPNOIN, FAGMGGJEEDO.MLCCFMPNOIN))
		{
			return false;
		}
		if (NBLHHEEDFJJ != FAGMGGJEEDO.NBLHHEEDFJJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLNMGALELFB()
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
	public int CalculateSize()
	{
		int num = 0;
		if (PFEMFMGNDAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MLCCFMPNOIN);
		}
		if (NBLHHEEDFJJ)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLNMGALELFB);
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
				if (PFEMFMGNDAH == null)
				{
					MLCCFMPNOIN = new LJPPBEKAOIL();
				}
				NJLELAOLJLP.ReadMessage(MLCCFMPNOIN);
				break;
			case 16u:
				NBLHHEEDFJJ = NJLELAOLJLP.ReadBool();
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
	public CLNMGALELFB(CLNMGALELFB FAGMGGJEEDO)
		: this()
	{
		PFEMFMGNDAH = ((FAGMGGJEEDO.PFEMFMGNDAH != null) ? FAGMGGJEEDO.PFEMFMGNDAH.Clone() : null);
		KPKDMEHBONP = FAGMGGJEEDO.KPKDMEHBONP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFEMFMGNDAH != null)
		{
			num ^= MLCCFMPNOIN.GetHashCode();
		}
		if (NBLHHEEDFJJ)
		{
			num ^= NBLHHEEDFJJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10809u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CLNMGALELFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFEMFMGNDAH != null)
		{
			if (PFEMFMGNDAH == null)
			{
				MLCCFMPNOIN = new LJPPBEKAOIL();
			}
			MLCCFMPNOIN.MergeFrom(FAGMGGJEEDO.MLCCFMPNOIN);
		}
		if (FAGMGGJEEDO.NBLHHEEDFJJ)
		{
			NBLHHEEDFJJ = FAGMGGJEEDO.NBLHHEEDFJJ;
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFEMFMGNDAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MLCCFMPNOIN);
		}
		if (NBLHHEEDFJJ)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NBLHHEEDFJJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
