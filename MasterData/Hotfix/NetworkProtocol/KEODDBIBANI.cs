using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KEODDBIBANI : IMessage<KEODDBIBANI>, IMessage, IEquatable<KEODDBIBANI>, IDeepCloneable<KEODDBIBANI>, IBufferMessage
{
	private static readonly MessageParser<KEODDBIBANI> MMNJJHHIGGP = new MessageParser<KEODDBIBANI>(() => new KEODDBIBANI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IAOMFBALPAN = 1;

	private NJMGPBBOCHA MKMCALFLDCH;

	public const int LNILAGEGIAK = 2;

	private int LHDILPBIHMI;

	public const int AEBCDAKGILL = 4;

	private int JJIFHKAGNKE;

	public const int LKKHHHJEEEN = 5;

	private bool HNKCPCPGBGP;

	public const int NJKJAFFOMFP = 6;

	private int PGINLFPHJNE;

	public const int ALODHOIHHLN = 7;

	private uint NJPKMOIPKNI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KEODDBIBANI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJMGPBBOCHA EMELMHEJHPF
	{
		get
		{
			return MKMCALFLDCH;
		}
		set
		{
			MKMCALFLDCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DEGIHLKPONG
	{
		get
		{
			return LHDILPBIHMI;
		}
		set
		{
			LHDILPBIHMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MBKFGKEGDKO
	{
		get
		{
			return JJIFHKAGNKE;
		}
		set
		{
			JJIFHKAGNKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HGNGACCPDEC
	{
		get
		{
			return HNKCPCPGBGP;
		}
		set
		{
			HNKCPCPGBGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OMPGGEAPCHA
	{
		get
		{
			return PGINLFPHJNE;
		}
		set
		{
			PGINLFPHJNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGHHIKEPMBM
	{
		get
		{
			return NJPKMOIPKNI;
		}
		set
		{
			NJPKMOIPKNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEODDBIBANI Clone()
	{
		return new KEODDBIBANI(this);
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
		if (MKMCALFLDCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EMELMHEJHPF);
		}
		if (DEGIHLKPONG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DEGIHLKPONG);
		}
		if (MBKFGKEGDKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MBKFGKEGDKO);
		}
		if (HGNGACCPDEC)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(HGNGACCPDEC);
		}
		if (OMPGGEAPCHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(OMPGGEAPCHA);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEODDBIBANI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MKMCALFLDCH != null)
		{
			if (MKMCALFLDCH == null)
			{
				EMELMHEJHPF = new NJMGPBBOCHA();
			}
			EMELMHEJHPF.MergeFrom(FAGMGGJEEDO.EMELMHEJHPF);
		}
		if (FAGMGGJEEDO.DEGIHLKPONG != 0)
		{
			DEGIHLKPONG = FAGMGGJEEDO.DEGIHLKPONG;
		}
		if (FAGMGGJEEDO.MBKFGKEGDKO != 0)
		{
			MBKFGKEGDKO = FAGMGGJEEDO.MBKFGKEGDKO;
		}
		if (FAGMGGJEEDO.HGNGACCPDEC)
		{
			HGNGACCPDEC = FAGMGGJEEDO.HGNGACCPDEC;
		}
		if (FAGMGGJEEDO.OMPGGEAPCHA != 0)
		{
			OMPGGEAPCHA = FAGMGGJEEDO.OMPGGEAPCHA;
		}
		if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
		{
			MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEODDBIBANI(KEODDBIBANI FAGMGGJEEDO)
		: this()
	{
		MKMCALFLDCH = ((FAGMGGJEEDO.MKMCALFLDCH != null) ? FAGMGGJEEDO.MKMCALFLDCH.Clone() : null);
		LHDILPBIHMI = FAGMGGJEEDO.LHDILPBIHMI;
		JJIFHKAGNKE = FAGMGGJEEDO.JJIFHKAGNKE;
		HNKCPCPGBGP = FAGMGGJEEDO.HNKCPCPGBGP;
		PGINLFPHJNE = FAGMGGJEEDO.PGINLFPHJNE;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEODDBIBANI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEODDBIBANI()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (MKMCALFLDCH != null)
		{
			num ^= EMELMHEJHPF.GetHashCode();
		}
		if (DEGIHLKPONG != 0)
		{
			num ^= DEGIHLKPONG.GetHashCode();
		}
		if (MBKFGKEGDKO != 0)
		{
			num ^= MBKFGKEGDKO.GetHashCode();
		}
		if (HGNGACCPDEC)
		{
			num ^= HGNGACCPDEC.GetHashCode();
		}
		if (OMPGGEAPCHA != 0)
		{
			num ^= OMPGGEAPCHA.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MKMCALFLDCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMELMHEJHPF);
		}
		if (DEGIHLKPONG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DEGIHLKPONG);
		}
		if (MBKFGKEGDKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MBKFGKEGDKO);
		}
		if (HGNGACCPDEC)
		{
			num += 2;
		}
		if (OMPGGEAPCHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OMPGGEAPCHA);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KEODDBIBANI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EMELMHEJHPF, FAGMGGJEEDO.EMELMHEJHPF))
		{
			return false;
		}
		if (DEGIHLKPONG != FAGMGGJEEDO.DEGIHLKPONG)
		{
			return false;
		}
		if (MBKFGKEGDKO != FAGMGGJEEDO.MBKFGKEGDKO)
		{
			return false;
		}
		if (HGNGACCPDEC != FAGMGGJEEDO.HGNGACCPDEC)
		{
			return false;
		}
		if (OMPGGEAPCHA != FAGMGGJEEDO.OMPGGEAPCHA)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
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
				if (MKMCALFLDCH == null)
				{
					EMELMHEJHPF = new NJMGPBBOCHA();
				}
				NJLELAOLJLP.ReadMessage(EMELMHEJHPF);
				break;
			case 16u:
				DEGIHLKPONG = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				MBKFGKEGDKO = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HGNGACCPDEC = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				OMPGGEAPCHA = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
