using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LALCJGBAMLM : IMessage<LALCJGBAMLM>, IMessage, IEquatable<LALCJGBAMLM>, IDeepCloneable<LALCJGBAMLM>, IBufferMessage
{
	private static readonly MessageParser<LALCJGBAMLM> MMNJJHHIGGP = new MessageParser<LALCJGBAMLM>(() => new LALCJGBAMLM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AMIFJBPKCCL = 1;

	private GDMJGFANEAM NIDMLFGGAOL;

	public const int MBHJJCGPOFB = 2;

	private uint JAPHACNPCJI;

	public const int NFIMKOCLOPE = 3;

	private FPNOGMGDHMM NIGMFLPJKHF;

	public const int IFPPEJGHLBK = 4;

	private NLABCEOLKAI GEBNLMMPKDL;

	public const int KGMGCIFDKKO = 5;

	private bool HLBFMJGBBMP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LALCJGBAMLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDMJGFANEAM PGAEONFLLNP
	{
		get
		{
			return NIDMLFGGAOL;
		}
		set
		{
			NIDMLFGGAOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MEDONGGBAPI
	{
		get
		{
			return JAPHACNPCJI;
		}
		set
		{
			JAPHACNPCJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPNOGMGDHMM BLHALMIBDOJ
	{
		get
		{
			return NIGMFLPJKHF;
		}
		set
		{
			NIGMFLPJKHF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLABCEOLKAI NINDLLMPOED
	{
		get
		{
			return GEBNLMMPKDL;
		}
		set
		{
			GEBNLMMPKDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EIIGMHPABBC
	{
		get
		{
			return HLBFMJGBBMP;
		}
		set
		{
			HLBFMJGBBMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIDMLFGGAOL != null)
		{
			num ^= PGAEONFLLNP.GetHashCode();
		}
		if (MEDONGGBAPI != 0)
		{
			num ^= MEDONGGBAPI.GetHashCode();
		}
		if (NIGMFLPJKHF != null)
		{
			num ^= BLHALMIBDOJ.GetHashCode();
		}
		if (GEBNLMMPKDL != null)
		{
			num ^= NINDLLMPOED.GetHashCode();
		}
		if (EIIGMHPABBC)
		{
			num ^= EIIGMHPABBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LALCJGBAMLM()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIDMLFGGAOL != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PGAEONFLLNP);
		}
		if (MEDONGGBAPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MEDONGGBAPI);
		}
		if (NIGMFLPJKHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BLHALMIBDOJ);
		}
		if (GEBNLMMPKDL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NINDLLMPOED);
		}
		if (EIIGMHPABBC)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(EIIGMHPABBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 10u:
				if (NIDMLFGGAOL == null)
				{
					PGAEONFLLNP = new GDMJGFANEAM();
				}
				NJLELAOLJLP.ReadMessage(PGAEONFLLNP);
				break;
			case 16u:
				MEDONGGBAPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NIGMFLPJKHF == null)
				{
					BLHALMIBDOJ = new FPNOGMGDHMM();
				}
				NJLELAOLJLP.ReadMessage(BLHALMIBDOJ);
				break;
			case 34u:
				if (GEBNLMMPKDL == null)
				{
					NINDLLMPOED = new NLABCEOLKAI();
				}
				NJLELAOLJLP.ReadMessage(NINDLLMPOED);
				break;
			case 40u:
				EIIGMHPABBC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LALCJGBAMLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PGAEONFLLNP, FAGMGGJEEDO.PGAEONFLLNP))
		{
			return false;
		}
		if (MEDONGGBAPI != FAGMGGJEEDO.MEDONGGBAPI)
		{
			return false;
		}
		if (!object.Equals(BLHALMIBDOJ, FAGMGGJEEDO.BLHALMIBDOJ))
		{
			return false;
		}
		if (!object.Equals(NINDLLMPOED, FAGMGGJEEDO.NINDLLMPOED))
		{
			return false;
		}
		if (EIIGMHPABBC != FAGMGGJEEDO.EIIGMHPABBC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LALCJGBAMLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIDMLFGGAOL != null)
		{
			if (NIDMLFGGAOL == null)
			{
				PGAEONFLLNP = new GDMJGFANEAM();
			}
			PGAEONFLLNP.MergeFrom(FAGMGGJEEDO.PGAEONFLLNP);
		}
		if (FAGMGGJEEDO.MEDONGGBAPI != 0)
		{
			MEDONGGBAPI = FAGMGGJEEDO.MEDONGGBAPI;
		}
		if (FAGMGGJEEDO.NIGMFLPJKHF != null)
		{
			if (NIGMFLPJKHF == null)
			{
				BLHALMIBDOJ = new FPNOGMGDHMM();
			}
			BLHALMIBDOJ.MergeFrom(FAGMGGJEEDO.BLHALMIBDOJ);
		}
		if (FAGMGGJEEDO.GEBNLMMPKDL != null)
		{
			if (GEBNLMMPKDL == null)
			{
				NINDLLMPOED = new NLABCEOLKAI();
			}
			NINDLLMPOED.MergeFrom(FAGMGGJEEDO.NINDLLMPOED);
		}
		if (FAGMGGJEEDO.EIIGMHPABBC)
		{
			EIIGMHPABBC = FAGMGGJEEDO.EIIGMHPABBC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LALCJGBAMLM Clone()
	{
		return new LALCJGBAMLM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LALCJGBAMLM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIDMLFGGAOL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGAEONFLLNP);
		}
		if (MEDONGGBAPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEDONGGBAPI);
		}
		if (NIGMFLPJKHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLHALMIBDOJ);
		}
		if (GEBNLMMPKDL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NINDLLMPOED);
		}
		if (EIIGMHPABBC)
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
	public LALCJGBAMLM(LALCJGBAMLM FAGMGGJEEDO)
		: this()
	{
		NIDMLFGGAOL = ((FAGMGGJEEDO.NIDMLFGGAOL != null) ? FAGMGGJEEDO.NIDMLFGGAOL.Clone() : null);
		JAPHACNPCJI = FAGMGGJEEDO.JAPHACNPCJI;
		NIGMFLPJKHF = ((FAGMGGJEEDO.NIGMFLPJKHF != null) ? FAGMGGJEEDO.NIGMFLPJKHF.Clone() : null);
		GEBNLMMPKDL = ((FAGMGGJEEDO.GEBNLMMPKDL != null) ? FAGMGGJEEDO.GEBNLMMPKDL.Clone() : null);
		HLBFMJGBBMP = FAGMGGJEEDO.HLBFMJGBBMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
