using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OLLOCKDPPBK : IMessage<OLLOCKDPPBK>, IMessage, IEquatable<OLLOCKDPPBK>, IDeepCloneable<OLLOCKDPPBK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OLLOCKDPPBK> MMNJJHHIGGP = new MessageParser<OLLOCKDPPBK>(() => new OLLOCKDPPBK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int ODMLBHBOFEG = 2;

	private uint OBLBBPAPCMM;

	public const int ALEHDLDCKOJ = 3;

	private uint CMOMHKBOCAA;

	public const int LNMAMLCAKIG = 4;

	private uint EFMKMLFBAPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OLLOCKDPPBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AKNKPAIBMKE
	{
		get
		{
			return OBLBBPAPCMM;
		}
		set
		{
			OBLBBPAPCMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HBHHOAOCLJI
	{
		get
		{
			return CMOMHKBOCAA;
		}
		set
		{
			CMOMHKBOCAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JCOIOJHDAJM
	{
		get
		{
			return EFMKMLFBAPH;
		}
		set
		{
			EFMKMLFBAPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OLLOCKDPPBK(OLLOCKDPPBK FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
		CMOMHKBOCAA = FAGMGGJEEDO.CMOMHKBOCAA;
		EFMKMLFBAPH = FAGMGGJEEDO.EFMKMLFBAPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OLLOCKDPPBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (AKNKPAIBMKE != FAGMGGJEEDO.AKNKPAIBMKE)
		{
			return false;
		}
		if (HBHHOAOCLJI != FAGMGGJEEDO.HBHHOAOCLJI)
		{
			return false;
		}
		if (JCOIOJHDAJM != FAGMGGJEEDO.JCOIOJHDAJM)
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
	public OLLOCKDPPBK()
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
		return 29610u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLLOCKDPPBK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (AKNKPAIBMKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKNKPAIBMKE);
		}
		if (HBHHOAOCLJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBHHOAOCLJI);
		}
		if (JCOIOJHDAJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCOIOJHDAJM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OLLOCKDPPBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.AKNKPAIBMKE != 0)
			{
				AKNKPAIBMKE = FAGMGGJEEDO.AKNKPAIBMKE;
			}
			if (FAGMGGJEEDO.HBHHOAOCLJI != 0)
			{
				HBHHOAOCLJI = FAGMGGJEEDO.HBHHOAOCLJI;
			}
			if (FAGMGGJEEDO.JCOIOJHDAJM != 0)
			{
				JCOIOJHDAJM = FAGMGGJEEDO.JCOIOJHDAJM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLLOCKDPPBK Clone()
	{
		return new OLLOCKDPPBK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (AKNKPAIBMKE != 0)
		{
			num ^= AKNKPAIBMKE.GetHashCode();
		}
		if (HBHHOAOCLJI != 0)
		{
			num ^= HBHHOAOCLJI.GetHashCode();
		}
		if (JCOIOJHDAJM != 0)
		{
			num ^= JCOIOJHDAJM.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (AKNKPAIBMKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AKNKPAIBMKE);
		}
		if (HBHHOAOCLJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HBHHOAOCLJI);
		}
		if (JCOIOJHDAJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JCOIOJHDAJM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AKNKPAIBMKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HBHHOAOCLJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JCOIOJHDAJM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
