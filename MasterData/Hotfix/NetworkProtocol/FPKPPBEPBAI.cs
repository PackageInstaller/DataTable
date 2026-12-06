using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FPKPPBEPBAI : IMessage<FPKPPBEPBAI>, IMessage, IEquatable<FPKPPBEPBAI>, IDeepCloneable<FPKPPBEPBAI>, IBufferMessage
{
	private static readonly MessageParser<FPKPPBEPBAI> MMNJJHHIGGP = new MessageParser<FPKPPBEPBAI>(() => new FPKPPBEPBAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKHJDLJJOA = 1;

	private int AMHDGPMMEFH;

	public const int OPIFKJJIFKL = 2;

	private string OHEEBEEAAPJ = "";

	public const int GDNFPEGACIM = 3;

	private uint KCHCAENDOFO;

	public const int AAFEOPAFPFP = 4;

	private bool NCJHKKDLJMC;

	public const int IDCEKCIKJBB = 5;

	private string GNMMKACGAII = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FPKPPBEPBAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string ILFMDHCHEIA
	{
		get
		{
			return OHEEBEEAAPJ;
		}
		set
		{
			OHEEBEEAAPJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GLOIKPNOPKP
	{
		get
		{
			return KCHCAENDOFO;
		}
		set
		{
			KCHCAENDOFO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HAGDNPJEBKE
	{
		get
		{
			return NCJHKKDLJMC;
		}
		set
		{
			NCJHKKDLJMC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string JPKGADFIJAC
	{
		get
		{
			return GNMMKACGAII;
		}
		set
		{
			GNMMKACGAII = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FPKPPBEPBAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (ILFMDHCHEIA != FAGMGGJEEDO.ILFMDHCHEIA)
		{
			return false;
		}
		if (GLOIKPNOPKP != FAGMGGJEEDO.GLOIKPNOPKP)
		{
			return false;
		}
		if (HAGDNPJEBKE != FAGMGGJEEDO.HAGDNPJEBKE)
		{
			return false;
		}
		if (JPKGADFIJAC != FAGMGGJEEDO.JPKGADFIJAC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPKPPBEPBAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (ILFMDHCHEIA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILFMDHCHEIA);
		}
		if (GLOIKPNOPKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLOIKPNOPKP);
		}
		if (HAGDNPJEBKE)
		{
			num += 2;
		}
		if (JPKGADFIJAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JPKGADFIJAC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPKPPBEPBAI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPKPPBEPBAI Clone()
	{
		return new FPKPPBEPBAI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPKPPBEPBAI(FPKPPBEPBAI FAGMGGJEEDO)
		: this()
	{
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		OHEEBEEAAPJ = FAGMGGJEEDO.OHEEBEEAAPJ;
		KCHCAENDOFO = FAGMGGJEEDO.KCHCAENDOFO;
		NCJHKKDLJMC = FAGMGGJEEDO.NCJHKKDLJMC;
		GNMMKACGAII = FAGMGGJEEDO.GNMMKACGAII;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (ILFMDHCHEIA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ILFMDHCHEIA);
		}
		if (GLOIKPNOPKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GLOIKPNOPKP);
		}
		if (HAGDNPJEBKE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HAGDNPJEBKE);
		}
		if (JPKGADFIJAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JPKGADFIJAC);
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
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				ILFMDHCHEIA = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				GLOIKPNOPKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HAGDNPJEBKE = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				JPKGADFIJAC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (ILFMDHCHEIA.Length != 0)
		{
			num ^= ILFMDHCHEIA.GetHashCode();
		}
		if (GLOIKPNOPKP != 0)
		{
			num ^= GLOIKPNOPKP.GetHashCode();
		}
		if (HAGDNPJEBKE)
		{
			num ^= HAGDNPJEBKE.GetHashCode();
		}
		if (JPKGADFIJAC.Length != 0)
		{
			num ^= JPKGADFIJAC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FPKPPBEPBAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.ILFMDHCHEIA.Length != 0)
			{
				ILFMDHCHEIA = FAGMGGJEEDO.ILFMDHCHEIA;
			}
			if (FAGMGGJEEDO.GLOIKPNOPKP != 0)
			{
				GLOIKPNOPKP = FAGMGGJEEDO.GLOIKPNOPKP;
			}
			if (FAGMGGJEEDO.HAGDNPJEBKE)
			{
				HAGDNPJEBKE = FAGMGGJEEDO.HAGDNPJEBKE;
			}
			if (FAGMGGJEEDO.JPKGADFIJAC.Length != 0)
			{
				JPKGADFIJAC = FAGMGGJEEDO.JPKGADFIJAC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
