using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CBPOJPOKDIO : IMessage<CBPOJPOKDIO>, IMessage, IEquatable<CBPOJPOKDIO>, IDeepCloneable<CBPOJPOKDIO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CBPOJPOKDIO> MMNJJHHIGGP = new MessageParser<CBPOJPOKDIO>(() => new CBPOJPOKDIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLIDOPPJGDH = 1;

	private uint HCBJODBMHIK;

	public const int FEOOHKEPAGL = 2;

	private BMOEECKFJAJ GDOOKHFBDMI;

	public const int FNMCGLBDFLE = 3;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 4;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 5;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 6;

	private uint KGDMOLJLJHB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CBPOJPOKDIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(78);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMOEECKFJAJ HKLPGGLPNJM
	{
		get
		{
			return GDOOKHFBDMI;
		}
		set
		{
			GDOOKHFBDMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DDFILLABJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DDFILLABJKL);
		}
		if (HKLPGGLPNJM != BMOEECKFJAJ.CountTypeNone)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)HKLPGGLPNJM);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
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
		if (DDFILLABJKL != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (HKLPGGLPNJM != BMOEECKFJAJ.CountTypeNone)
		{
			num ^= HKLPGGLPNJM.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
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
		if (DDFILLABJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDFILLABJKL);
		}
		if (HKLPGGLPNJM != BMOEECKFJAJ.CountTypeNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HKLPGGLPNJM);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJIGKJONFIF);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBPOJPOKDIO Clone()
	{
		return new CBPOJPOKDIO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBPOJPOKDIO(CBPOJPOKDIO FAGMGGJEEDO)
		: this()
	{
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		GDOOKHFBDMI = FAGMGGJEEDO.GDOOKHFBDMI;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CBPOJPOKDIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (HKLPGGLPNJM != FAGMGGJEEDO.HKLPGGLPNJM)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBPOJPOKDIO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CBPOJPOKDIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DDFILLABJKL != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.HKLPGGLPNJM != BMOEECKFJAJ.CountTypeNone)
			{
				HKLPGGLPNJM = FAGMGGJEEDO.HKLPGGLPNJM;
			}
			if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
			{
				OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
			}
			if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
			{
				AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
			}
			if (FAGMGGJEEDO.HEGBFAIENNA != 0)
			{
				HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
			}
			if (FAGMGGJEEDO.IJIGKJONFIF != 0)
			{
				IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				DDFILLABJKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HKLPGGLPNJM = (BMOEECKFJAJ)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBPOJPOKDIO()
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

	public uint KGGCAEPMFHB()
	{
		return 10467u;
	}
}
