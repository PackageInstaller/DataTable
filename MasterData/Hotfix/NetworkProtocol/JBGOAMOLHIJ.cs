using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JBGOAMOLHIJ : IMessage<JBGOAMOLHIJ>, IMessage, IEquatable<JBGOAMOLHIJ>, IDeepCloneable<JBGOAMOLHIJ>, IBufferMessage
{
	public enum LGGDBNDIGHK
	{
		None,
		IsCollected,
		CollectedPhase
	}

	private static readonly MessageParser<JBGOAMOLHIJ> MMNJJHHIGGP = new MessageParser<JBGOAMOLHIJ>(() => new JBGOAMOLHIJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MJPGHKDKJJL = 1;

	public const int AFOJJNIIDDF = 2;

	private object ENGLNJNNAOJ;

	private LGGDBNDIGHK OECOGMPANHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBGOAMOLHIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MCEDIPDMMJO
	{
		get
		{
			if (OECOGMPANHH != LGGDBNDIGHK.IsCollected)
			{
				return false;
			}
			return (bool)ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
			OECOGMPANHH = LGGDBNDIGHK.IsCollected;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FNIKILLBOGN
	{
		get
		{
			if (OECOGMPANHH != LGGDBNDIGHK.CollectedPhase)
			{
				return 0u;
			}
			return (uint)ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
			OECOGMPANHH = LGGDBNDIGHK.CollectedPhase;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGGDBNDIGHK DHLEFHMCBMG => OECOGMPANHH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBGOAMOLHIJ(JBGOAMOLHIJ FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.DHLEFHMCBMG)
		{
		case LGGDBNDIGHK.IsCollected:
			MCEDIPDMMJO = FAGMGGJEEDO.MCEDIPDMMJO;
			break;
		case LGGDBNDIGHK.CollectedPhase:
			FNIKILLBOGN = FAGMGGJEEDO.FNIKILLBOGN;
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DFIALHMLJOH()
	{
		OECOGMPANHH = LGGDBNDIGHK.None;
		ENGLNJNNAOJ = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OECOGMPANHH == LGGDBNDIGHK.IsCollected)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(MCEDIPDMMJO);
		}
		if (OECOGMPANHH == LGGDBNDIGHK.CollectedPhase)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FNIKILLBOGN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OECOGMPANHH == LGGDBNDIGHK.IsCollected)
		{
			num ^= MCEDIPDMMJO.GetHashCode();
		}
		if (OECOGMPANHH == LGGDBNDIGHK.CollectedPhase)
		{
			num ^= FNIKILLBOGN.GetHashCode();
		}
		num ^= (int)OECOGMPANHH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				MCEDIPDMMJO = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				FNIKILLBOGN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBGOAMOLHIJ()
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
		if (OECOGMPANHH == LGGDBNDIGHK.IsCollected)
		{
			num += 2;
		}
		if (OECOGMPANHH == LGGDBNDIGHK.CollectedPhase)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNIKILLBOGN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JBGOAMOLHIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCEDIPDMMJO != FAGMGGJEEDO.MCEDIPDMMJO)
		{
			return false;
		}
		if (FNIKILLBOGN != FAGMGGJEEDO.FNIKILLBOGN)
		{
			return false;
		}
		if (DHLEFHMCBMG != FAGMGGJEEDO.DHLEFHMCBMG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JBGOAMOLHIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			switch (FAGMGGJEEDO.DHLEFHMCBMG)
			{
			case LGGDBNDIGHK.IsCollected:
				MCEDIPDMMJO = FAGMGGJEEDO.MCEDIPDMMJO;
				break;
			case LGGDBNDIGHK.CollectedPhase:
				FNIKILLBOGN = FAGMGGJEEDO.FNIKILLBOGN;
				break;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBGOAMOLHIJ Clone()
	{
		return new JBGOAMOLHIJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBGOAMOLHIJ);
	}
}
