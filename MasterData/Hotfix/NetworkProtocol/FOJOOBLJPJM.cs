using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FOJOOBLJPJM : IMessage<FOJOOBLJPJM>, IMessage, IEquatable<FOJOOBLJPJM>, IDeepCloneable<FOJOOBLJPJM>, IBufferMessage
{
	private static readonly MessageParser<FOJOOBLJPJM> MMNJJHHIGGP = new MessageParser<FOJOOBLJPJM>(() => new FOJOOBLJPJM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOLEJMEABDG = 1;

	private uint ADDFBNMALBC;

	public const int EHNAKONEFOC = 2;

	private uint OKPBJOFNPLG;

	public const int DLJPHHIFAEM = 3;

	private uint CGDKPIPLKMF;

	public const int DJGNMKEIMEK = 4;

	private uint JIBHHIOHEJH;

	public const int FGHBIEJGPAL = 5;

	private OJMPNELDOIE PNAEENDMOFE;

	public const int CIHDJPOEAEL = 9;

	private bool MMBJGPEKMKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FOJOOBLJPJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IIAJBGHIJIK
	{
		get
		{
			return ADDFBNMALBC;
		}
		set
		{
			ADDFBNMALBC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLDJLHNKEBF
	{
		get
		{
			return JIBHHIOHEJH;
		}
		set
		{
			JIBHHIOHEJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMPNELDOIE NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CHBHOPHEGHL
	{
		get
		{
			return MMBJGPEKMKG;
		}
		set
		{
			MMBJGPEKMKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FOJOOBLJPJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IIAJBGHIJIK != FAGMGGJEEDO.IIAJBGHIJIK)
		{
			return false;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (BLDJLHNKEBF != FAGMGGJEEDO.BLDJLHNKEBF)
		{
			return false;
		}
		if (!object.Equals(NGKDJOAJPGD, FAGMGGJEEDO.NGKDJOAJPGD))
		{
			return false;
		}
		if (CHBHOPHEGHL != FAGMGGJEEDO.CHBHOPHEGHL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOJOOBLJPJM()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOJOOBLJPJM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IIAJBGHIJIK != 0)
		{
			num ^= IIAJBGHIJIK.GetHashCode();
		}
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (BLDJLHNKEBF != 0)
		{
			num ^= BLDJLHNKEBF.GetHashCode();
		}
		if (PNAEENDMOFE != null)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (CHBHOPHEGHL)
		{
			num ^= CHBHOPHEGHL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				IIAJBGHIJIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BLDJLHNKEBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (PNAEENDMOFE == null)
				{
					NGKDJOAJPGD = new OJMPNELDOIE();
				}
				NJLELAOLJLP.ReadMessage(NGKDJOAJPGD);
				break;
			case 72u:
				CHBHOPHEGHL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOJOOBLJPJM Clone()
	{
		return new FOJOOBLJPJM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOJOOBLJPJM(FOJOOBLJPJM FAGMGGJEEDO)
		: this()
	{
		ADDFBNMALBC = FAGMGGJEEDO.ADDFBNMALBC;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		JIBHHIOHEJH = FAGMGGJEEDO.JIBHHIOHEJH;
		PNAEENDMOFE = ((FAGMGGJEEDO.PNAEENDMOFE != null) ? FAGMGGJEEDO.PNAEENDMOFE.Clone() : null);
		MMBJGPEKMKG = FAGMGGJEEDO.MMBJGPEKMKG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IIAJBGHIJIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIAJBGHIJIK);
		}
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (BLDJLHNKEBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLDJLHNKEBF);
		}
		if (PNAEENDMOFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGKDJOAJPGD);
		}
		if (CHBHOPHEGHL)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FOJOOBLJPJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IIAJBGHIJIK != 0)
		{
			IIAJBGHIJIK = FAGMGGJEEDO.IIAJBGHIJIK;
		}
		if (FAGMGGJEEDO.OMLLHNECHED != 0)
		{
			OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
		}
		if (FAGMGGJEEDO.IHAAMANEKNM != 0)
		{
			IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
		}
		if (FAGMGGJEEDO.BLDJLHNKEBF != 0)
		{
			BLDJLHNKEBF = FAGMGGJEEDO.BLDJLHNKEBF;
		}
		if (FAGMGGJEEDO.PNAEENDMOFE != null)
		{
			if (PNAEENDMOFE == null)
			{
				NGKDJOAJPGD = new OJMPNELDOIE();
			}
			NGKDJOAJPGD.MergeFrom(FAGMGGJEEDO.NGKDJOAJPGD);
		}
		if (FAGMGGJEEDO.CHBHOPHEGHL)
		{
			CHBHOPHEGHL = FAGMGGJEEDO.CHBHOPHEGHL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IIAJBGHIJIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IIAJBGHIJIK);
		}
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (BLDJLHNKEBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BLDJLHNKEBF);
		}
		if (PNAEENDMOFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NGKDJOAJPGD);
		}
		if (CHBHOPHEGHL)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(CHBHOPHEGHL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
