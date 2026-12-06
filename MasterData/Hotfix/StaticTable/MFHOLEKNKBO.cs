using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFHOLEKNKBO : FNJFJGIKAEC, IMessage<MFHOLEKNKBO>, IMessage, IEquatable<MFHOLEKNKBO>, IDeepCloneable<MFHOLEKNKBO>
{
	private static readonly MessageParser<MFHOLEKNKBO> MMNJJHHIGGP = new MessageParser<MFHOLEKNKBO>(() => new MFHOLEKNKBO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJIINJBMMIG = 2;

	private static readonly FieldCodec<double> PNKJCFEDNKF = FieldCodec.ForDouble(18u);

	private readonly RepeatedField<double> KABADDEFOEH = new RepeatedField<double>();

	public const int FFADALLOPFH = 3;

	private static readonly FieldCodec<double> FDHMKMJCNNG = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> BFKIJFPFLLB = new RepeatedField<double>();

	public const int BPGHPFIOLFJ = 4;

	private uint BLGFJPIEIEI;

	public const int BANAKEDLOEA = 5;

	private uint PLLLACDKHNI;

	public const int KNPLGCJIAMO = 6;

	private uint FNBDIEJNGMI;

	public const int CAOLCDEDAOL = 7;

	private uint FHCMCOLAMIJ;

	public const int DPCKPOJKAKA = 8;

	private uint DKBHFOBIDDJ;

	public const int JCPBNDPDKJE = 9;

	private uint MACPMANGIDN;

	public const int PKHCJNHFOBA = 10;

	private uint KIJFMHHMPLJ;

	public const int NCFMNKKLDLP = 11;

	private uint IEMLGKFBPPB;

	public const int NIEKAADMDDK = 12;

	private uint JPIFFBEIPIB;

	[DebuggerNonUserCode]
	public static MessageParser<MFHOLEKNKBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialAvgReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NFKDCJBKGPI => KABADDEFOEH;

	[DebuggerNonUserCode]
	public RepeatedField<double> FKDFJLILEJC => BFKIJFPFLLB;

	[DebuggerNonUserCode]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMHCKOJOPNN
	{
		get
		{
			return PLLLACDKHNI;
		}
		set
		{
			PLLLACDKHNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NMFPIFOLIIN
	{
		get
		{
			return FHCMCOLAMIJ;
		}
		set
		{
			FHCMCOLAMIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNINFFHENOJ
	{
		get
		{
			return DKBHFOBIDDJ;
		}
		set
		{
			DKBHFOBIDDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAAGJNMCGOA
	{
		get
		{
			return MACPMANGIDN;
		}
		set
		{
			MACPMANGIDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPKONHNNCOL
	{
		get
		{
			return KIJFMHHMPLJ;
		}
		set
		{
			KIJFMHHMPLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHNIECJKIJF
	{
		get
		{
			return IEMLGKFBPPB;
		}
		set
		{
			IEMLGKFBPPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHNLELMDLHI
	{
		get
		{
			return JPIFFBEIPIB;
		}
		set
		{
			JPIFFBEIPIB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<double> NBGEMHEBIJO => NFKDCJBKGPI;

	public RepeatedField<double> AFIFDOPFHNK => FKDFJLILEJC;

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public uint IOEOPLEFHBJ => DMHCKOJOPNN;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public uint KBCPPBGFFLD => NMFPIFOLIIN;

	public uint ECADNJBHAKC => LNINFFHENOJ;

	public uint LGCHLFBHODI => OAAGJNMCGOA;

	public uint MOCIDIAFOIO => PPKONHNNCOL;

	public uint DFLNOENNFNB => JHNIECJKIJF;

	public uint LDFDKFBCNIF => MHNLELMDLHI;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= KABADDEFOEH.GetHashCode();
		num ^= BFKIJFPFLLB.GetHashCode();
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (NMFPIFOLIIN != 0)
		{
			num ^= NMFPIFOLIIN.GetHashCode();
		}
		if (LNINFFHENOJ != 0)
		{
			num ^= LNINFFHENOJ.GetHashCode();
		}
		if (OAAGJNMCGOA != 0)
		{
			num ^= OAAGJNMCGOA.GetHashCode();
		}
		if (PPKONHNNCOL != 0)
		{
			num ^= PPKONHNNCOL.GetHashCode();
		}
		if (JHNIECJKIJF != 0)
		{
			num ^= JHNIECJKIJF.GetHashCode();
		}
		if (MHNLELMDLHI != 0)
		{
			num ^= MHNLELMDLHI.GetHashCode();
		}
		return num;
	}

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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
			case 18u:
				KABADDEFOEH.AddEntriesFrom(NJLELAOLJLP, PNKJCFEDNKF);
				break;
			case 25u:
			case 26u:
				BFKIJFPFLLB.AddEntriesFrom(NJLELAOLJLP, FDHMKMJCNNG);
				break;
			case 32u:
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NMFPIFOLIIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LNINFFHENOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OAAGJNMCGOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PPKONHNNCOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				JHNIECJKIJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				MHNLELMDLHI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MFHOLEKNKBO(MFHOLEKNKBO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KABADDEFOEH = FAGMGGJEEDO.KABADDEFOEH.Clone();
		BFKIJFPFLLB = FAGMGGJEEDO.BFKIJFPFLLB.Clone();
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		FHCMCOLAMIJ = FAGMGGJEEDO.FHCMCOLAMIJ;
		DKBHFOBIDDJ = FAGMGGJEEDO.DKBHFOBIDDJ;
		MACPMANGIDN = FAGMGGJEEDO.MACPMANGIDN;
		KIJFMHHMPLJ = FAGMGGJEEDO.KIJFMHHMPLJ;
		IEMLGKFBPPB = FAGMGGJEEDO.IEMLGKFBPPB;
		JPIFFBEIPIB = FAGMGGJEEDO.JPIFFBEIPIB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += KABADDEFOEH.CalculateSize(PNKJCFEDNKF);
		num += BFKIJFPFLLB.CalculateSize(FDHMKMJCNNG);
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (NMFPIFOLIIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMFPIFOLIIN);
		}
		if (LNINFFHENOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNINFFHENOJ);
		}
		if (OAAGJNMCGOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAAGJNMCGOA);
		}
		if (PPKONHNNCOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKONHNNCOL);
		}
		if (JHNIECJKIJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNIECJKIJF);
		}
		if (MHNLELMDLHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHNLELMDLHI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KABADDEFOEH.WriteTo(PIDKCNDGKEF, PNKJCFEDNKF);
		BFKIJFPFLLB.WriteTo(PIDKCNDGKEF, FDHMKMJCNNG);
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (NMFPIFOLIIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NMFPIFOLIIN);
		}
		if (LNINFFHENOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LNINFFHENOJ);
		}
		if (OAAGJNMCGOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OAAGJNMCGOA);
		}
		if (PPKONHNNCOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PPKONHNNCOL);
		}
		if (JHNIECJKIJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(JHNIECJKIJF);
		}
		if (MHNLELMDLHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MHNLELMDLHI);
		}
	}

	[DebuggerNonUserCode]
	public MFHOLEKNKBO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFHOLEKNKBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KABADDEFOEH.Add(FAGMGGJEEDO.KABADDEFOEH);
			BFKIJFPFLLB.Add(FAGMGGJEEDO.BFKIJFPFLLB);
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
			{
				DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.NMFPIFOLIIN != 0)
			{
				NMFPIFOLIIN = FAGMGGJEEDO.NMFPIFOLIIN;
			}
			if (FAGMGGJEEDO.LNINFFHENOJ != 0)
			{
				LNINFFHENOJ = FAGMGGJEEDO.LNINFFHENOJ;
			}
			if (FAGMGGJEEDO.OAAGJNMCGOA != 0)
			{
				OAAGJNMCGOA = FAGMGGJEEDO.OAAGJNMCGOA;
			}
			if (FAGMGGJEEDO.PPKONHNNCOL != 0)
			{
				PPKONHNNCOL = FAGMGGJEEDO.PPKONHNNCOL;
			}
			if (FAGMGGJEEDO.JHNIECJKIJF != 0)
			{
				JHNIECJKIJF = FAGMGGJEEDO.JHNIECJKIJF;
			}
			if (FAGMGGJEEDO.MHNLELMDLHI != 0)
			{
				MHNLELMDLHI = FAGMGGJEEDO.MHNLELMDLHI;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFHOLEKNKBO);
	}

	[DebuggerNonUserCode]
	public bool Equals(MFHOLEKNKBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!KABADDEFOEH.Equals(FAGMGGJEEDO.KABADDEFOEH))
		{
			return false;
		}
		if (!BFKIJFPFLLB.Equals(FAGMGGJEEDO.BFKIJFPFLLB))
		{
			return false;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (NMFPIFOLIIN != FAGMGGJEEDO.NMFPIFOLIIN)
		{
			return false;
		}
		if (LNINFFHENOJ != FAGMGGJEEDO.LNINFFHENOJ)
		{
			return false;
		}
		if (OAAGJNMCGOA != FAGMGGJEEDO.OAAGJNMCGOA)
		{
			return false;
		}
		if (PPKONHNNCOL != FAGMGGJEEDO.PPKONHNNCOL)
		{
			return false;
		}
		if (JHNIECJKIJF != FAGMGGJEEDO.JHNIECJKIJF)
		{
			return false;
		}
		if (MHNLELMDLHI != FAGMGGJEEDO.MHNLELMDLHI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MFHOLEKNKBO Clone()
	{
		return new MFHOLEKNKBO(this);
	}
}
