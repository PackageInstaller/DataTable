using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNBCJEEGEMC : FNJFJGIKAEC, IMessage<DNBCJEEGEMC>, IMessage, IEquatable<DNBCJEEGEMC>, IDeepCloneable<DNBCJEEGEMC>
{
	private static readonly MessageParser<DNBCJEEGEMC> MMNJJHHIGGP = new MessageParser<DNBCJEEGEMC>(() => new DNBCJEEGEMC());

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int DFNBELMDPHM = 3;

	private string JOBANFFEOKF = "";

	public const int BPGHPFIOLFJ = 4;

	private static readonly FieldCodec<uint> NNBIAFLINMO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BLGFJPIEIEI = new RepeatedField<uint>();

	public const int IGHPDMJIMGE = 5;

	private uint BKHAMEGEKDM;

	public const int DGOOMCBIMKG = 6;

	private uint JNFMEJGKGBE;

	public const int HGDPAEDOMCG = 7;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<DNBCJEEGEMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpecialReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string JBOPFKFAJBB
	{
		get
		{
			return JOBANFFEOKF;
		}
		set
		{
			JOBANFFEOKF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IEFEGJGGKMH => BLGFJPIEIEI;

	[DebuggerNonUserCode]
	public uint LPKHEECLCMA
	{
		get
		{
			return BKHAMEGEKDM;
		}
		set
		{
			BKHAMEGEKDM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint DLPENACKIEB => KPHCPDGPJBC;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string MGLIKBBEEAD => JBOPFKFAJBB;

	public RepeatedField<uint> ENJFAHGNLKK => IEFEGJGGKMH;

	public uint FIPEMHKGJEO => LPKHEECLCMA;

	public uint ELICMKOKKFL => CCDBPPIJCDF;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JBOPFKFAJBB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				BLGFJPIEIEI.AddEntriesFrom(NJLELAOLJLP, NNBIAFLINMO);
				break;
			case 40u:
				LPKHEECLCMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (JBOPFKFAJBB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JBOPFKFAJBB);
		}
		BLGFJPIEIEI.WriteTo(PIDKCNDGKEF, NNBIAFLINMO);
		if (LPKHEECLCMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DNBCJEEGEMC FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (JBOPFKFAJBB != FAGMGGJEEDO.JBOPFKFAJBB)
		{
			return false;
		}
		if (!BLGFJPIEIEI.Equals(FAGMGGJEEDO.BLGFJPIEIEI))
		{
			return false;
		}
		if (LPKHEECLCMA != FAGMGGJEEDO.LPKHEECLCMA)
		{
			return false;
		}
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DNBCJEEGEMC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNBCJEEGEMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.JBOPFKFAJBB.Length != 0)
			{
				JBOPFKFAJBB = FAGMGGJEEDO.JBOPFKFAJBB;
			}
			BLGFJPIEIEI.Add(FAGMGGJEEDO.BLGFJPIEIEI);
			if (FAGMGGJEEDO.LPKHEECLCMA != 0)
			{
				LPKHEECLCMA = FAGMGGJEEDO.LPKHEECLCMA;
			}
			if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
			{
				CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public DNBCJEEGEMC Clone()
	{
		return new DNBCJEEGEMC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNBCJEEGEMC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (JBOPFKFAJBB.Length != 0)
		{
			num ^= JBOPFKFAJBB.GetHashCode();
		}
		num ^= BLGFJPIEIEI.GetHashCode();
		if (LPKHEECLCMA != 0)
		{
			num ^= LPKHEECLCMA.GetHashCode();
		}
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DNBCJEEGEMC(DNBCJEEGEMC FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JOBANFFEOKF = FAGMGGJEEDO.JOBANFFEOKF;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI.Clone();
		BKHAMEGEKDM = FAGMGGJEEDO.BKHAMEGEKDM;
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	public override long GetID()
	{
		return KPHCPDGPJBC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (JBOPFKFAJBB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JBOPFKFAJBB);
		}
		num += BLGFJPIEIEI.CalculateSize(NNBIAFLINMO);
		if (LPKHEECLCMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPKHEECLCMA);
		}
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
