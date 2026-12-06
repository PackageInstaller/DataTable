using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FODMIHOEEBF : IMessage<FODMIHOEEBF>, IMessage, IEquatable<FODMIHOEEBF>, IDeepCloneable<FODMIHOEEBF>, IBufferMessage, DJNHOCIIBMF
{
	public enum CDHOHNHHELF
	{
		None = 0,
		IwannaTouch = 3
	}

	private static readonly MessageParser<FODMIHOEEBF> MMNJJHHIGGP = new MessageParser<FODMIHOEEBF>(() => new FODMIHOEEBF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KKCODGOKNFC = 2;

	private uint MBCKKJCEDDP;

	public const int DBDIAGKLCAM = 3;

	private object IPBAMDFKMMK;

	private CDHOHNHHELF MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FODMIHOEEBF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(114);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HGECGHMPGJA
	{
		get
		{
			return MBCKKJCEDDP;
		}
		set
		{
			MBCKKJCEDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNEKAGAMDAH JKHJNHMFCIF
	{
		get
		{
			if (MGHIEIPIEPH != CDHOHNHHELF.IwannaTouch)
			{
				return null;
			}
			return (HNEKAGAMDAH)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? CDHOHNHHELF.IwannaTouch : CDHOHNHHELF.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDHOHNHHELF IEFGLJHAPNI => MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGECGHMPGJA);
		}
		if (MGHIEIPIEPH == CDHOHNHHELF.IwannaTouch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHJNHMFCIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public FODMIHOEEBF(FODMIHOEEBF FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MBCKKJCEDDP = FAGMGGJEEDO.MBCKKJCEDDP;
		CDHOHNHHELF cDHOHNHHELF = FAGMGGJEEDO.IEFGLJHAPNI;
		if (cDHOHNHHELF == CDHOHNHHELF.IwannaTouch)
		{
			JKHJNHMFCIF = FAGMGGJEEDO.JKHJNHMFCIF.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGECGHMPGJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
			{
				HNEKAGAMDAH hNEKAGAMDAH = new HNEKAGAMDAH();
				if (MGHIEIPIEPH == CDHOHNHHELF.IwannaTouch)
				{
					hNEKAGAMDAH.MergeFrom(JKHJNHMFCIF);
				}
				NJLELAOLJLP.ReadMessage(hNEKAGAMDAH);
				JKHJNHMFCIF = hNEKAGAMDAH;
				break;
			}
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 23262u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FODMIHOEEBF Clone()
	{
		return new FODMIHOEEBF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FODMIHOEEBF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FODMIHOEEBF()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGECGHMPGJA);
		}
		if (MGHIEIPIEPH == CDHOHNHHELF.IwannaTouch)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JKHJNHMFCIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (HGECGHMPGJA != 0)
		{
			num ^= HGECGHMPGJA.GetHashCode();
		}
		if (MGHIEIPIEPH == CDHOHNHHELF.IwannaTouch)
		{
			num ^= JKHJNHMFCIF.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FODMIHOEEBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		if (FAGMGGJEEDO.HGECGHMPGJA != 0)
		{
			HGECGHMPGJA = FAGMGGJEEDO.HGECGHMPGJA;
		}
		CDHOHNHHELF cDHOHNHHELF = FAGMGGJEEDO.IEFGLJHAPNI;
		if (cDHOHNHHELF == CDHOHNHHELF.IwannaTouch)
		{
			if (JKHJNHMFCIF == null)
			{
				JKHJNHMFCIF = new HNEKAGAMDAH();
			}
			JKHJNHMFCIF.MergeFrom(FAGMGGJEEDO.JKHJNHMFCIF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FODMIHOEEBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (HGECGHMPGJA != FAGMGGJEEDO.HGECGHMPGJA)
		{
			return false;
		}
		if (!object.Equals(JKHJNHMFCIF, FAGMGGJEEDO.JKHJNHMFCIF))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = CDHOHNHHELF.None;
		IPBAMDFKMMK = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
