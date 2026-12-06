using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AFBNLMLOALC : IMessage<AFBNLMLOALC>, IMessage, IEquatable<AFBNLMLOALC>, IDeepCloneable<AFBNLMLOALC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AFBNLMLOALC> MMNJJHHIGGP = new MessageParser<AFBNLMLOALC>(() => new AFBNLMLOALC());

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

	private static readonly FieldCodec<LMCGALJOELI> CAMAIAFEJCJ = FieldCodec.ForMessage(42u, LMCGALJOELI.IDHIIDONIOL);

	private readonly RepeatedField<LMCGALJOELI> MIPHPFNMFPF = new RepeatedField<LMCGALJOELI>();

	public const int OGCACODIJDP = 6;

	private LMCGALJOELI KCMMCIAIJLP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AFBNLMLOALC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(23);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LMCGALJOELI> LBPOADKAFHA => MIPHPFNMFPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMCGALJOELI CBCONHANHBF
	{
		get
		{
			return KCMMCIAIJLP;
		}
		set
		{
			KCMMCIAIJLP = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29613u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AFBNLMLOALC(AFBNLMLOALC FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OBLBBPAPCMM = FAGMGGJEEDO.OBLBBPAPCMM;
		CMOMHKBOCAA = FAGMGGJEEDO.CMOMHKBOCAA;
		EFMKMLFBAPH = FAGMGGJEEDO.EFMKMLFBAPH;
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		KCMMCIAIJLP = ((FAGMGGJEEDO.KCMMCIAIJLP != null) ? FAGMGGJEEDO.KCMMCIAIJLP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (KCMMCIAIJLP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CBCONHANHBF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFBNLMLOALC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (KCMMCIAIJLP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBCONHANHBF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFBNLMLOALC()
	{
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
			case 50u:
				if (KCMMCIAIJLP == null)
				{
					CBCONHANHBF = new LMCGALJOELI();
				}
				NJLELAOLJLP.ReadMessage(CBCONHANHBF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AFBNLMLOALC FAGMGGJEEDO)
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
		if (!object.Equals(CBCONHANHBF, FAGMGGJEEDO.CBCONHANHBF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (KCMMCIAIJLP != null)
		{
			num ^= CBCONHANHBF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFBNLMLOALC Clone()
	{
		return new AFBNLMLOALC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AFBNLMLOALC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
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
		if (FAGMGGJEEDO.KCMMCIAIJLP != null)
		{
			if (KCMMCIAIJLP == null)
			{
				CBCONHANHBF = new LMCGALJOELI();
			}
			CBCONHANHBF.MergeFrom(FAGMGGJEEDO.CBCONHANHBF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
