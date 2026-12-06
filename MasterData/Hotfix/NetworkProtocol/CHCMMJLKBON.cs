using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CHCMMJLKBON : IMessage<CHCMMJLKBON>, IMessage, IEquatable<CHCMMJLKBON>, IDeepCloneable<CHCMMJLKBON>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CHCMMJLKBON> MMNJJHHIGGP = new MessageParser<CHCMMJLKBON>(() => new CHCMMJLKBON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int ODMLBHBOFEG = 2;

	private uint OBLBBPAPCMM;

	public const int ALEHDLDCKOJ = 3;

	private uint CMOMHKBOCAA;

	public const int LNMAMLCAKIG = 4;

	private uint EFMKMLFBAPH;

	public const int IEFJDFIPEJE = 5;

	private static readonly FieldCodec<LHNGMPICPAA> CAMAIAFEJCJ = FieldCodec.ForMessage(42u, LHNGMPICPAA.IDHIIDONIOL);

	private readonly RepeatedField<LHNGMPICPAA> MIPHPFNMFPF = new RepeatedField<LHNGMPICPAA>();

	public const int EFAIHKEFEMM = 6;

	private uint FMMGOOADGPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CHCMMJLKBON> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public RepeatedField<LHNGMPICPAA> LBPOADKAFHA => MIPHPFNMFPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OIPCFENDADF
	{
		get
		{
			return FMMGOOADGPF;
		}
		set
		{
			FMMGOOADGPF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CHCMMJLKBON FAGMGGJEEDO)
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
			MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
			if (FAGMGGJEEDO.OIPCFENDADF != 0)
			{
				OIPCFENDADF = FAGMGGJEEDO.OIPCFENDADF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		num ^= MIPHPFNMFPF.GetHashCode();
		if (OIPCFENDADF != 0)
		{
			num ^= OIPCFENDADF.GetHashCode();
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
			case 42u:
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
				break;
			case 48u:
				OIPCFENDADF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CHCMMJLKBON FAGMGGJEEDO)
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
		if (!MIPHPFNMFPF.Equals(FAGMGGJEEDO.MIPHPFNMFPF))
		{
			return false;
		}
		if (OIPCFENDADF != FAGMGGJEEDO.OIPCFENDADF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHCMMJLKBON(CHCMMJLKBON FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
		CMOMHKBOCAA = FAGMGGJEEDO.CMOMHKBOCAA;
		EFMKMLFBAPH = FAGMGGJEEDO.EFMKMLFBAPH;
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		FMMGOOADGPF = FAGMGGJEEDO.FMMGOOADGPF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29611u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHCMMJLKBON()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
		if (OIPCFENDADF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OIPCFENDADF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHCMMJLKBON);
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
		num += MIPHPFNMFPF.CalculateSize(CAMAIAFEJCJ);
		if (OIPCFENDADF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIPCFENDADF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CHCMMJLKBON Clone()
	{
		return new CHCMMJLKBON(this);
	}
}
