using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BKLKBBMDOEK : IMessage<BKLKBBMDOEK>, IMessage, IEquatable<BKLKBBMDOEK>, IDeepCloneable<BKLKBBMDOEK>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JLFOCBLDIBC
	{
		public enum NNLHPEIIBAG
		{
			[OriginalName("SOURCE_ENTITY")]
			SourceEntity,
			[OriginalName("SOURCE_BUFF")]
			SourceBuff,
			[OriginalName("SOURCE_ITEM")]
			SourceItem,
			[OriginalName("SOURCE_AREA")]
			SourceArea,
			[OriginalName("SOURCE_SKILL")]
			SourceSkill,
			[OriginalName("SOURCE_SUMMON")]
			SourceSummon,
			[OriginalName("SOURCE_CELL")]
			SourceCell,
			[OriginalName("SOURCE_CHAIN")]
			SourceChain
		}
	}

	private static readonly MessageParser<BKLKBBMDOEK> MMNJJHHIGGP = new MessageParser<BKLKBBMDOEK>(() => new BKLKBBMDOEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJEDBMMCMMG = 1;

	private JLFOCBLDIBC.NNLHPEIIBAG BOCEGINFEKD;

	public const int ADNOBFLIACN = 2;

	private uint PKEJCMOAOGB;

	public const int KOOAGALMHFE = 3;

	private ulong JNOPLALAKED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BKLKBBMDOEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLFOCBLDIBC.NNLHPEIIBAG DIFODMKJDCG
	{
		get
		{
			return BOCEGINFEKD;
		}
		set
		{
			BOCEGINFEKD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMFHNCIIDAG
	{
		get
		{
			return PKEJCMOAOGB;
		}
		set
		{
			PKEJCMOAOGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong ALPBFMIOKNP
	{
		get
		{
			return JNOPLALAKED;
		}
		set
		{
			JNOPLALAKED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BKLKBBMDOEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DIFODMKJDCG != JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity)
			{
				DIFODMKJDCG = FAGMGGJEEDO.DIFODMKJDCG;
			}
			if (FAGMGGJEEDO.PMFHNCIIDAG != 0)
			{
				PMFHNCIIDAG = FAGMGGJEEDO.PMFHNCIIDAG;
			}
			if (FAGMGGJEEDO.ALPBFMIOKNP != 0L)
			{
				ALPBFMIOKNP = FAGMGGJEEDO.ALPBFMIOKNP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKLKBBMDOEK(BKLKBBMDOEK FAGMGGJEEDO)
		: this()
	{
		BOCEGINFEKD = FAGMGGJEEDO.BOCEGINFEKD;
		PKEJCMOAOGB = FAGMGGJEEDO.PKEJCMOAOGB;
		JNOPLALAKED = FAGMGGJEEDO.JNOPLALAKED;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKLKBBMDOEK()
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
	public BKLKBBMDOEK Clone()
	{
		return new BKLKBBMDOEK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKLKBBMDOEK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DIFODMKJDCG != JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)DIFODMKJDCG);
		}
		if (PMFHNCIIDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PMFHNCIIDAG);
		}
		if (ALPBFMIOKNP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(ALPBFMIOKNP);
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
		if (DIFODMKJDCG != JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DIFODMKJDCG);
		}
		if (PMFHNCIIDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMFHNCIIDAG);
		}
		if (ALPBFMIOKNP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ALPBFMIOKNP);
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
				DIFODMKJDCG = (JLFOCBLDIBC.NNLHPEIIBAG)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				PMFHNCIIDAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ALPBFMIOKNP = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DIFODMKJDCG != JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity)
		{
			num ^= DIFODMKJDCG.GetHashCode();
		}
		if (PMFHNCIIDAG != 0)
		{
			num ^= PMFHNCIIDAG.GetHashCode();
		}
		if (ALPBFMIOKNP != 0L)
		{
			num ^= ALPBFMIOKNP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BKLKBBMDOEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DIFODMKJDCG != FAGMGGJEEDO.DIFODMKJDCG)
		{
			return false;
		}
		if (PMFHNCIIDAG != FAGMGGJEEDO.PMFHNCIIDAG)
		{
			return false;
		}
		if (ALPBFMIOKNP != FAGMGGJEEDO.ALPBFMIOKNP)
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
}
