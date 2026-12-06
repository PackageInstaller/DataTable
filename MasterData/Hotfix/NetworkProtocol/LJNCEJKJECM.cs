using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class LJNCEJKJECM : IMessage<LJNCEJKJECM>, IMessage, IEquatable<LJNCEJKJECM>, IDeepCloneable<LJNCEJKJECM>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class JJDJOPMJIMI
	{
		public enum NOBELGONBLB
		{
			[OriginalName("HasEffect")]
			HasEffect,
			[OriginalName("NoEffect")]
			NoEffect
		}
	}

	private static readonly MessageParser<LJNCEJKJECM> MMNJJHHIGGP = new MessageParser<LJNCEJKJECM>(() => new LJNCEJKJECM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFDLJKJACPF = 1;

	private KDIKNDHONGM ENKHHFMNEDH;

	public const int AHPCCAMPION = 2;

	private int FGKHLDKKLJL;

	public const int GDKHBOOJABM = 3;

	private int AGOIOPCCHFG;

	public const int MNBLIKOHKAM = 4;

	private uint ANHBDDENHBK;

	public const int BDFOELPMJFK = 5;

	private bool MGKOHDGNOPG;

	public const int AFABJMKEJHG = 6;

	private bool LEFKLMMKKDI;

	public const int PNOFBLHLOIM = 7;

	private JJDJOPMJIMI.NOBELGONBLB ENGLNJNNAOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJNCEJKJECM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDIKNDHONGM JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IJKEAFKNBND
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KFEFKPKMNBF
	{
		get
		{
			return ANHBDDENHBK;
		}
		set
		{
			ANHBDDENHBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MDPGIKPHHDN
	{
		get
		{
			return MGKOHDGNOPG;
		}
		set
		{
			MGKOHDGNOPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FKFALHDAFHM
	{
		get
		{
			return LEFKLMMKKDI;
		}
		set
		{
			LEFKLMMKKDI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJDJOPMJIMI.NOBELGONBLB OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJNCEJKJECM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJNCEJKJECM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ENKHHFMNEDH != null)
		{
			if (ENKHHFMNEDH == null)
			{
				JECALPKCGAH = new KDIKNDHONGM();
			}
			JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.KFEFKPKMNBF != 0)
		{
			KFEFKPKMNBF = FAGMGGJEEDO.KFEFKPKMNBF;
		}
		if (FAGMGGJEEDO.MDPGIKPHHDN)
		{
			MDPGIKPHHDN = FAGMGGJEEDO.MDPGIKPHHDN;
		}
		if (FAGMGGJEEDO.FKFALHDAFHM)
		{
			FKFALHDAFHM = FAGMGGJEEDO.FKFALHDAFHM;
		}
		if (FAGMGGJEEDO.OFCHBADIANN != JJDJOPMJIMI.NOBELGONBLB.HasEffect)
		{
			OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LJNCEJKJECM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (KFEFKPKMNBF != FAGMGGJEEDO.KFEFKPKMNBF)
		{
			return false;
		}
		if (MDPGIKPHHDN != FAGMGGJEEDO.MDPGIKPHHDN)
		{
			return false;
		}
		if (FKFALHDAFHM != FAGMGGJEEDO.FKFALHDAFHM)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ENKHHFMNEDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IJKEAFKNBND);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(FNLEFMLEHNK);
		}
		if (KFEFKPKMNBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KFEFKPKMNBF);
		}
		if (MDPGIKPHHDN)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(MDPGIKPHHDN);
		}
		if (FKFALHDAFHM)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(FKFALHDAFHM);
		}
		if (OFCHBADIANN != JJDJOPMJIMI.NOBELGONBLB.HasEffect)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJNCEJKJECM(LJNCEJKJECM FAGMGGJEEDO)
		: this()
	{
		ENKHHFMNEDH = ((FAGMGGJEEDO.ENKHHFMNEDH != null) ? FAGMGGJEEDO.ENKHHFMNEDH.Clone() : null);
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		ANHBDDENHBK = FAGMGGJEEDO.ANHBDDENHBK;
		MGKOHDGNOPG = FAGMGGJEEDO.MGKOHDGNOPG;
		LEFKLMMKKDI = FAGMGGJEEDO.LEFKLMMKKDI;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (ENKHHFMNEDH == null)
				{
					JECALPKCGAH = new KDIKNDHONGM();
				}
				NJLELAOLJLP.ReadMessage(JECALPKCGAH);
				break;
			case 16u:
				IJKEAFKNBND = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				KFEFKPKMNBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MDPGIKPHHDN = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				FKFALHDAFHM = NJLELAOLJLP.ReadBool();
				break;
			case 56u:
				OFCHBADIANN = (JJDJOPMJIMI.NOBELGONBLB)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ENKHHFMNEDH != null)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (KFEFKPKMNBF != 0)
		{
			num ^= KFEFKPKMNBF.GetHashCode();
		}
		if (MDPGIKPHHDN)
		{
			num ^= MDPGIKPHHDN.GetHashCode();
		}
		if (FKFALHDAFHM)
		{
			num ^= FKFALHDAFHM.GetHashCode();
		}
		if (OFCHBADIANN != JJDJOPMJIMI.NOBELGONBLB.HasEffect)
		{
			num ^= OFCHBADIANN.GetHashCode();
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
	public LJNCEJKJECM()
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
	public LJNCEJKJECM Clone()
	{
		return new LJNCEJKJECM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ENKHHFMNEDH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJKEAFKNBND);
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FNLEFMLEHNK);
		}
		if (KFEFKPKMNBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFEFKPKMNBF);
		}
		if (MDPGIKPHHDN)
		{
			num += 2;
		}
		if (FKFALHDAFHM)
		{
			num += 2;
		}
		if (OFCHBADIANN != JJDJOPMJIMI.NOBELGONBLB.HasEffect)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
