using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HNLPGDOLHCK : IMessage<HNLPGDOLHCK>, IMessage, IEquatable<HNLPGDOLHCK>, IDeepCloneable<HNLPGDOLHCK>, IBufferMessage
{
	private static readonly MessageParser<HNLPGDOLHCK> MMNJJHHIGGP = new MessageParser<HNLPGDOLHCK>(() => new HNLPGDOLHCK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FPBPFAIKHGB = 1;

	private OACJHIJLPLI NHNDFIOGJIB;

	public const int NLCPBBINIIM = 2;

	private int PBPPHEJEAHI;

	public const int EMNNPPMCGNA = 3;

	private bool KNNMCIMCNFE;

	public const int PJFOJPFPACA = 4;

	private int CNMFGFIBJJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HNLPGDOLHCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OACJHIJLPLI PPEDIIKHGLO
	{
		get
		{
			return NHNDFIOGJIB;
		}
		set
		{
			NHNDFIOGJIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KEDPPBJMCCL
	{
		get
		{
			return PBPPHEJEAHI;
		}
		set
		{
			PBPPHEJEAHI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JPOCOLJJIHD
	{
		get
		{
			return KNNMCIMCNFE;
		}
		set
		{
			KNNMCIMCNFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BNFMIPDHKBK
	{
		get
		{
			return CNMFGFIBJJE;
		}
		set
		{
			CNMFGFIBJJE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HNLPGDOLHCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NHNDFIOGJIB != null)
		{
			if (NHNDFIOGJIB == null)
			{
				PPEDIIKHGLO = new OACJHIJLPLI();
			}
			PPEDIIKHGLO.MergeFrom(FAGMGGJEEDO.PPEDIIKHGLO);
		}
		if (FAGMGGJEEDO.KEDPPBJMCCL != 0)
		{
			KEDPPBJMCCL = FAGMGGJEEDO.KEDPPBJMCCL;
		}
		if (FAGMGGJEEDO.JPOCOLJJIHD)
		{
			JPOCOLJJIHD = FAGMGGJEEDO.JPOCOLJJIHD;
		}
		if (FAGMGGJEEDO.BNFMIPDHKBK != 0)
		{
			BNFMIPDHKBK = FAGMGGJEEDO.BNFMIPDHKBK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NHNDFIOGJIB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PPEDIIKHGLO);
		}
		if (KEDPPBJMCCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(KEDPPBJMCCL);
		}
		if (JPOCOLJJIHD)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(JPOCOLJJIHD);
		}
		if (BNFMIPDHKBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BNFMIPDHKBK);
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
	public override string ToString()
	{
		return string.Empty;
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
				if (NHNDFIOGJIB == null)
				{
					PPEDIIKHGLO = new OACJHIJLPLI();
				}
				NJLELAOLJLP.ReadMessage(PPEDIIKHGLO);
				break;
			case 16u:
				KEDPPBJMCCL = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				JPOCOLJJIHD = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				BNFMIPDHKBK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NHNDFIOGJIB != null)
		{
			num ^= PPEDIIKHGLO.GetHashCode();
		}
		if (KEDPPBJMCCL != 0)
		{
			num ^= KEDPPBJMCCL.GetHashCode();
		}
		if (JPOCOLJJIHD)
		{
			num ^= JPOCOLJJIHD.GetHashCode();
		}
		if (BNFMIPDHKBK != 0)
		{
			num ^= BNFMIPDHKBK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNLPGDOLHCK()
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
	public bool Equals(HNLPGDOLHCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PPEDIIKHGLO, FAGMGGJEEDO.PPEDIIKHGLO))
		{
			return false;
		}
		if (KEDPPBJMCCL != FAGMGGJEEDO.KEDPPBJMCCL)
		{
			return false;
		}
		if (JPOCOLJJIHD != FAGMGGJEEDO.JPOCOLJJIHD)
		{
			return false;
		}
		if (BNFMIPDHKBK != FAGMGGJEEDO.BNFMIPDHKBK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNLPGDOLHCK(HNLPGDOLHCK FAGMGGJEEDO)
		: this()
	{
		NHNDFIOGJIB = ((FAGMGGJEEDO.NHNDFIOGJIB != null) ? FAGMGGJEEDO.NHNDFIOGJIB.Clone() : null);
		PBPPHEJEAHI = FAGMGGJEEDO.PBPPHEJEAHI;
		KNNMCIMCNFE = FAGMGGJEEDO.KNNMCIMCNFE;
		CNMFGFIBJJE = FAGMGGJEEDO.CNMFGFIBJJE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNLPGDOLHCK Clone()
	{
		return new HNLPGDOLHCK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NHNDFIOGJIB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PPEDIIKHGLO);
		}
		if (KEDPPBJMCCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KEDPPBJMCCL);
		}
		if (JPOCOLJJIHD)
		{
			num += 2;
		}
		if (BNFMIPDHKBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BNFMIPDHKBK);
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
		return Equals(FAGMGGJEEDO as HNLPGDOLHCK);
	}
}
