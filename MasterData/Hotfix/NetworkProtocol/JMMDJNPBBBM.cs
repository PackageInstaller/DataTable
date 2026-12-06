using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JMMDJNPBBBM : IMessage<JMMDJNPBBBM>, IMessage, IEquatable<JMMDJNPBBBM>, IDeepCloneable<JMMDJNPBBBM>, IBufferMessage
{
	private static readonly MessageParser<JMMDJNPBBBM> MMNJJHHIGGP = new MessageParser<JMMDJNPBBBM>(() => new JMMDJNPBBBM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPIFKJJIFKL = 1;

	private int OHEEBEEAAPJ;

	public const int IMKHJDLJJOA = 2;

	private int AMHDGPMMEFH;

	public const int AAFEOPAFPFP = 3;

	private bool NCJHKKDLJMC;

	public const int HOACFIIJANL = 4;

	private int IFDIDKAAOJG;

	public const int GDNFPEGACIM = 5;

	private uint KCHCAENDOFO;

	public const int NBKBDNJJHMC = 6;

	private StageProgress DBCFHKAADMH;

	public const int LGJGEALGIBK = 7;

	private uint JCGGNJMJEHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JMMDJNPBBBM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ILFMDHCHEIA
	{
		get
		{
			return OHEEBEEAAPJ;
		}
		set
		{
			OHEEBEEAAPJ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageProgress PEINODAHNBE
	{
		get
		{
			return DBCFHKAADMH;
		}
		set
		{
			DBCFHKAADMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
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
		if (ILFMDHCHEIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(ILFMDHCHEIA);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (HAGDNPJEBKE)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(HAGDNPJEBKE);
		}
		if (MAAHNFPPCKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MAAHNFPPCKM);
		}
		if (GLOIKPNOPKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GLOIKPNOPKP);
		}
		if (DBCFHKAADMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PEINODAHNBE);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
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
		if (ILFMDHCHEIA != 0)
		{
			num ^= ILFMDHCHEIA.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (HAGDNPJEBKE)
		{
			num ^= HAGDNPJEBKE.GetHashCode();
		}
		if (MAAHNFPPCKM != 0)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (GLOIKPNOPKP != 0)
		{
			num ^= GLOIKPNOPKP.GetHashCode();
		}
		if (DBCFHKAADMH != null)
		{
			num ^= PEINODAHNBE.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMMDJNPBBBM(JMMDJNPBBBM FAGMGGJEEDO)
		: this()
	{
		OHEEBEEAAPJ = FAGMGGJEEDO.OHEEBEEAAPJ;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		NCJHKKDLJMC = FAGMGGJEEDO.NCJHKKDLJMC;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		KCHCAENDOFO = FAGMGGJEEDO.KCHCAENDOFO;
		DBCFHKAADMH = ((FAGMGGJEEDO.DBCFHKAADMH != null) ? FAGMGGJEEDO.DBCFHKAADMH.Clone() : null);
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JMMDJNPBBBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ILFMDHCHEIA != 0)
		{
			ILFMDHCHEIA = FAGMGGJEEDO.ILFMDHCHEIA;
		}
		if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
		{
			HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
		}
		if (FAGMGGJEEDO.HAGDNPJEBKE)
		{
			HAGDNPJEBKE = FAGMGGJEEDO.HAGDNPJEBKE;
		}
		if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		if (FAGMGGJEEDO.GLOIKPNOPKP != 0)
		{
			GLOIKPNOPKP = FAGMGGJEEDO.GLOIKPNOPKP;
		}
		if (FAGMGGJEEDO.DBCFHKAADMH != null)
		{
			if (DBCFHKAADMH == null)
			{
				PEINODAHNBE = new StageProgress();
			}
			PEINODAHNBE.MergeFrom(FAGMGGJEEDO.PEINODAHNBE);
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				ILFMDHCHEIA = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				HAGDNPJEBKE = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				MAAHNFPPCKM = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				GLOIKPNOPKP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (DBCFHKAADMH == null)
				{
					PEINODAHNBE = new StageProgress();
				}
				NJLELAOLJLP.ReadMessage(PEINODAHNBE);
				break;
			case 56u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMMDJNPBBBM Clone()
	{
		return new JMMDJNPBBBM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ILFMDHCHEIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ILFMDHCHEIA);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (HAGDNPJEBKE)
		{
			num += 2;
		}
		if (MAAHNFPPCKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MAAHNFPPCKM);
		}
		if (GLOIKPNOPKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLOIKPNOPKP);
		}
		if (DBCFHKAADMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEINODAHNBE);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JMMDJNPBBBM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JMMDJNPBBBM()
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
	public bool Equals(JMMDJNPBBBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ILFMDHCHEIA != FAGMGGJEEDO.ILFMDHCHEIA)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (HAGDNPJEBKE != FAGMGGJEEDO.HAGDNPJEBKE)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (GLOIKPNOPKP != FAGMGGJEEDO.GLOIKPNOPKP)
		{
			return false;
		}
		if (!object.Equals(PEINODAHNBE, FAGMGGJEEDO.PEINODAHNBE))
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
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
