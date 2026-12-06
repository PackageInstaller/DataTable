using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CHFJBIJCNLM : IMessage<CHFJBIJCNLM>, IMessage, IEquatable<CHFJBIJCNLM>, IDeepCloneable<CHFJBIJCNLM>, IBufferMessage
{
	private static readonly MessageParser<CHFJBIJCNLM> MMNJJHHIGGP = new MessageParser<CHFJBIJCNLM>(() => new CHFJBIJCNLM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int AHPCCAMPION = 2;

	private uint FGKHLDKKLJL;

	public const int MPKIHBGAFAO = 3;

	private uint DFKELAPNLMG;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int ECAMFPIEKLH = 5;

	private uint OHAMBHDECEH;

	public const int HFKPMNPBAFP = 6;

	private uint IJECGGOMANE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CHFJBIJCNLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FNIMAGJNHPH
	{
		get
		{
			return DFKELAPNLMG;
		}
		set
		{
			DFKELAPNLMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HAAIPHNEGLK
	{
		get
		{
			return OHAMBHDECEH;
		}
		set
		{
			OHAMBHDECEH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NNJHNDEJPLB
	{
		get
		{
			return IJECGGOMANE;
		}
		set
		{
			IJECGGOMANE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CHFJBIJCNLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (FNIMAGJNHPH != FAGMGGJEEDO.FNIMAGJNHPH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (HAAIPHNEGLK != FAGMGGJEEDO.HAAIPHNEGLK)
		{
			return false;
		}
		if (NNJHNDEJPLB != FAGMGGJEEDO.NNJHNDEJPLB)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHFJBIJCNLM(CHFJBIJCNLM FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		DFKELAPNLMG = FAGMGGJEEDO.DFKELAPNLMG;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		OHAMBHDECEH = FAGMGGJEEDO.OHAMBHDECEH;
		IJECGGOMANE = FAGMGGJEEDO.IJECGGOMANE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (FNIMAGJNHPH != 0)
		{
			num ^= FNIMAGJNHPH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (HAAIPHNEGLK != 0)
		{
			num ^= HAAIPHNEGLK.GetHashCode();
		}
		if (NNJHNDEJPLB != 0)
		{
			num ^= NNJHNDEJPLB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CHFJBIJCNLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.IJKEAFKNBND != 0)
			{
				IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
			}
			if (FAGMGGJEEDO.FNIMAGJNHPH != 0)
			{
				FNIMAGJNHPH = FAGMGGJEEDO.FNIMAGJNHPH;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.HAAIPHNEGLK != 0)
			{
				HAAIPHNEGLK = FAGMGGJEEDO.HAAIPHNEGLK;
			}
			if (FAGMGGJEEDO.NNJHNDEJPLB != 0)
			{
				NNJHNDEJPLB = FAGMGGJEEDO.NNJHNDEJPLB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFJBIJCNLM Clone()
	{
		return new CHFJBIJCNLM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFJBIJCNLM()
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IJKEAFKNBND = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FNIMAGJNHPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HAAIPHNEGLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NNJHNDEJPLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IJKEAFKNBND);
		}
		if (FNIMAGJNHPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FNIMAGJNHPH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (HAAIPHNEGLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HAAIPHNEGLK);
		}
		if (NNJHNDEJPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NNJHNDEJPLB);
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
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJKEAFKNBND);
		}
		if (FNIMAGJNHPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNIMAGJNHPH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (HAAIPHNEGLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAAIPHNEGLK);
		}
		if (NNJHNDEJPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNJHNDEJPLB);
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
		return Equals(FAGMGGJEEDO as CHFJBIJCNLM);
	}
}
