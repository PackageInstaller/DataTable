using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JFMJPOGGDGO : IMessage<JFMJPOGGDGO>, IMessage, IEquatable<JFMJPOGGDGO>, IDeepCloneable<JFMJPOGGDGO>, IBufferMessage
{
	private static readonly MessageParser<JFMJPOGGDGO> MMNJJHHIGGP = new MessageParser<JFMJPOGGDGO>(() => new JFMJPOGGDGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGIDCGAPHIM = 1;

	private int BEGBBPFDLJP;

	public const int JOGEJDHDDEL = 2;

	private int KPKOIHKLEON;

	public const int FLPKEALIMBH = 3;

	private int IIOEIODEKHP;

	public const int BHIIIBIAMGD = 4;

	private int ENNABEMFLKB;

	public const int IFENMFNGEAK = 5;

	private int NDLAFJCFDEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JFMJPOGGDGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ILFGOGHHKPC
	{
		get
		{
			return BEGBBPFDLJP;
		}
		set
		{
			BEGBBPFDLJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NNBNDJMKHAB
	{
		get
		{
			return KPKOIHKLEON;
		}
		set
		{
			KPKOIHKLEON = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AMDKJLOOHGE
	{
		get
		{
			return IIOEIODEKHP;
		}
		set
		{
			IIOEIODEKHP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BIAGGPLPPIC
	{
		get
		{
			return ENNABEMFLKB;
		}
		set
		{
			ENNABEMFLKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ICNBGCCJDIB
	{
		get
		{
			return NDLAFJCFDEB;
		}
		set
		{
			NDLAFJCFDEB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFMJPOGGDGO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JFMJPOGGDGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ILFGOGHHKPC != FAGMGGJEEDO.ILFGOGHHKPC)
		{
			return false;
		}
		if (NNBNDJMKHAB != FAGMGGJEEDO.NNBNDJMKHAB)
		{
			return false;
		}
		if (AMDKJLOOHGE != FAGMGGJEEDO.AMDKJLOOHGE)
		{
			return false;
		}
		if (BIAGGPLPPIC != FAGMGGJEEDO.BIAGGPLPPIC)
		{
			return false;
		}
		if (ICNBGCCJDIB != FAGMGGJEEDO.ICNBGCCJDIB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFMJPOGGDGO()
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
	public JFMJPOGGDGO Clone()
	{
		return new JFMJPOGGDGO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ILFGOGHHKPC != 0)
		{
			num ^= ILFGOGHHKPC.GetHashCode();
		}
		if (NNBNDJMKHAB != 0)
		{
			num ^= NNBNDJMKHAB.GetHashCode();
		}
		if (AMDKJLOOHGE != 0)
		{
			num ^= AMDKJLOOHGE.GetHashCode();
		}
		if (BIAGGPLPPIC != 0)
		{
			num ^= BIAGGPLPPIC.GetHashCode();
		}
		if (ICNBGCCJDIB != 0)
		{
			num ^= ICNBGCCJDIB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				ILFGOGHHKPC = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				NNBNDJMKHAB = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				AMDKJLOOHGE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				BIAGGPLPPIC = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				ICNBGCCJDIB = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ILFGOGHHKPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(ILFGOGHHKPC);
		}
		if (NNBNDJMKHAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NNBNDJMKHAB);
		}
		if (AMDKJLOOHGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(AMDKJLOOHGE);
		}
		if (BIAGGPLPPIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BIAGGPLPPIC);
		}
		if (ICNBGCCJDIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(ICNBGCCJDIB);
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
		if (ILFGOGHHKPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ILFGOGHHKPC);
		}
		if (NNBNDJMKHAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NNBNDJMKHAB);
		}
		if (AMDKJLOOHGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AMDKJLOOHGE);
		}
		if (BIAGGPLPPIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BIAGGPLPPIC);
		}
		if (ICNBGCCJDIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ICNBGCCJDIB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JFMJPOGGDGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ILFGOGHHKPC != 0)
			{
				ILFGOGHHKPC = FAGMGGJEEDO.ILFGOGHHKPC;
			}
			if (FAGMGGJEEDO.NNBNDJMKHAB != 0)
			{
				NNBNDJMKHAB = FAGMGGJEEDO.NNBNDJMKHAB;
			}
			if (FAGMGGJEEDO.AMDKJLOOHGE != 0)
			{
				AMDKJLOOHGE = FAGMGGJEEDO.AMDKJLOOHGE;
			}
			if (FAGMGGJEEDO.BIAGGPLPPIC != 0)
			{
				BIAGGPLPPIC = FAGMGGJEEDO.BIAGGPLPPIC;
			}
			if (FAGMGGJEEDO.ICNBGCCJDIB != 0)
			{
				ICNBGCCJDIB = FAGMGGJEEDO.ICNBGCCJDIB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFMJPOGGDGO(JFMJPOGGDGO FAGMGGJEEDO)
		: this()
	{
		BEGBBPFDLJP = FAGMGGJEEDO.BEGBBPFDLJP;
		KPKOIHKLEON = FAGMGGJEEDO.KPKOIHKLEON;
		IIOEIODEKHP = FAGMGGJEEDO.IIOEIODEKHP;
		ENNABEMFLKB = FAGMGGJEEDO.ENNABEMFLKB;
		NDLAFJCFDEB = FAGMGGJEEDO.NDLAFJCFDEB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
