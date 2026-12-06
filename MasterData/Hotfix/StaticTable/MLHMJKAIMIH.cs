using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLHMJKAIMIH : FNJFJGIKAEC, IMessage<MLHMJKAIMIH>, IMessage, IEquatable<MLHMJKAIMIH>, IDeepCloneable<MLHMJKAIMIH>
{
	private static readonly MessageParser<MLHMJKAIMIH> MMNJJHHIGGP = new MessageParser<MLHMJKAIMIH>(() => new MLHMJKAIMIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKOHJKLLAPC = 2;

	private static readonly FieldCodec<uint> ANCCJJJPBJF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HHHDJGJKICB = new RepeatedField<uint>();

	public const int HAOEOFJJGGP = 3;

	private string GNFBEAPMOAH = "";

	public const int FNEKBPPEKPG = 4;

	private uint KCBKDKKLJIJ;

	public const int ACGLCBEHGAD = 5;

	private uint FGDEPGJHHBE;

	public const int JGHMJDEJOCD = 6;

	private uint DABBNEPCNOC;

	public const int PCAJCMHOBKD = 7;

	private string NGBEGFFKMMA = "";

	public const int CCIHDHCOBIG = 8;

	private string BPILMMJCOCC = "";

	[DebuggerNonUserCode]
	public static MessageParser<MLHMJKAIMIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneHiddenStageBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> EPFCFJPLEID => HHHDJGJKICB;

	[DebuggerNonUserCode]
	public string IFDLCJPHCDG
	{
		get
		{
			return GNFBEAPMOAH;
		}
		set
		{
			GNFBEAPMOAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OINLJGAIAHL
	{
		get
		{
			return KCBKDKKLJIJ;
		}
		set
		{
			KCBKDKKLJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNIDHDKGFFG
	{
		get
		{
			return FGDEPGJHHBE;
		}
		set
		{
			FGDEPGJHHBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GNNMAIPDODC
	{
		get
		{
			return DABBNEPCNOC;
		}
		set
		{
			DABBNEPCNOC = value;
		}
	}

	[DebuggerNonUserCode]
	public string NIODLFDOOOE
	{
		get
		{
			return NGBEGFFKMMA;
		}
		set
		{
			NGBEGFFKMMA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JNNDHPJDNBO
	{
		get
		{
			return BPILMMJCOCC;
		}
		set
		{
			BPILMMJCOCC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> CGBHNCDFFND => EPFCFJPLEID;

	public string FLKBDCINFPM => IFDLCJPHCDG;

	public uint CGEJJBBMAJA => OINLJGAIAHL;

	public uint GNGPMKCPHFO => NNIDHDKGFFG;

	public uint EIMPBHBOCKM => GNNMAIPDODC;

	public string LDIEDJCHFMO => NIODLFDOOOE;

	public string MGGLIAIENDH => JNNDHPJDNBO;

	[DebuggerNonUserCode]
	public bool Equals(MLHMJKAIMIH FAGMGGJEEDO)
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
		if (!HHHDJGJKICB.Equals(FAGMGGJEEDO.HHHDJGJKICB))
		{
			return false;
		}
		if (IFDLCJPHCDG != FAGMGGJEEDO.IFDLCJPHCDG)
		{
			return false;
		}
		if (OINLJGAIAHL != FAGMGGJEEDO.OINLJGAIAHL)
		{
			return false;
		}
		if (NNIDHDKGFFG != FAGMGGJEEDO.NNIDHDKGFFG)
		{
			return false;
		}
		if (GNNMAIPDODC != FAGMGGJEEDO.GNNMAIPDODC)
		{
			return false;
		}
		if (NIODLFDOOOE != FAGMGGJEEDO.NIODLFDOOOE)
		{
			return false;
		}
		if (JNNDHPJDNBO != FAGMGGJEEDO.JNNDHPJDNBO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLHMJKAIMIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			HHHDJGJKICB.Add(FAGMGGJEEDO.HHHDJGJKICB);
			if (FAGMGGJEEDO.IFDLCJPHCDG.Length != 0)
			{
				IFDLCJPHCDG = FAGMGGJEEDO.IFDLCJPHCDG;
			}
			if (FAGMGGJEEDO.OINLJGAIAHL != 0)
			{
				OINLJGAIAHL = FAGMGGJEEDO.OINLJGAIAHL;
			}
			if (FAGMGGJEEDO.NNIDHDKGFFG != 0)
			{
				NNIDHDKGFFG = FAGMGGJEEDO.NNIDHDKGFFG;
			}
			if (FAGMGGJEEDO.GNNMAIPDODC != 0)
			{
				GNNMAIPDODC = FAGMGGJEEDO.GNNMAIPDODC;
			}
			if (FAGMGGJEEDO.NIODLFDOOOE.Length != 0)
			{
				NIODLFDOOOE = FAGMGGJEEDO.NIODLFDOOOE;
			}
			if (FAGMGGJEEDO.JNNDHPJDNBO.Length != 0)
			{
				JNNDHPJDNBO = FAGMGGJEEDO.JNNDHPJDNBO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= HHHDJGJKICB.GetHashCode();
		if (IFDLCJPHCDG.Length != 0)
		{
			num ^= IFDLCJPHCDG.GetHashCode();
		}
		if (OINLJGAIAHL != 0)
		{
			num ^= OINLJGAIAHL.GetHashCode();
		}
		if (NNIDHDKGFFG != 0)
		{
			num ^= NNIDHDKGFFG.GetHashCode();
		}
		if (GNNMAIPDODC != 0)
		{
			num ^= GNNMAIPDODC.GetHashCode();
		}
		if (NIODLFDOOOE.Length != 0)
		{
			num ^= NIODLFDOOOE.GetHashCode();
		}
		if (JNNDHPJDNBO.Length != 0)
		{
			num ^= JNNDHPJDNBO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MLHMJKAIMIH Clone()
	{
		return new MLHMJKAIMIH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		HHHDJGJKICB.WriteTo(PIDKCNDGKEF, ANCCJJJPBJF);
		if (IFDLCJPHCDG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IFDLCJPHCDG);
		}
		if (OINLJGAIAHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OINLJGAIAHL);
		}
		if (NNIDHDKGFFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NNIDHDKGFFG);
		}
		if (GNNMAIPDODC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GNNMAIPDODC);
		}
		if (NIODLFDOOOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NIODLFDOOOE);
		}
		if (JNNDHPJDNBO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(JNNDHPJDNBO);
		}
	}

	[DebuggerNonUserCode]
	public MLHMJKAIMIH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLHMJKAIMIH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MLHMJKAIMIH(MLHMJKAIMIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHHDJGJKICB = FAGMGGJEEDO.HHHDJGJKICB.Clone();
		GNFBEAPMOAH = FAGMGGJEEDO.GNFBEAPMOAH;
		KCBKDKKLJIJ = FAGMGGJEEDO.KCBKDKKLJIJ;
		FGDEPGJHHBE = FAGMGGJEEDO.FGDEPGJHHBE;
		DABBNEPCNOC = FAGMGGJEEDO.DABBNEPCNOC;
		NGBEGFFKMMA = FAGMGGJEEDO.NGBEGFFKMMA;
		BPILMMJCOCC = FAGMGGJEEDO.BPILMMJCOCC;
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
			case 16u:
			case 18u:
				HHHDJGJKICB.AddEntriesFrom(NJLELAOLJLP, ANCCJJJPBJF);
				break;
			case 26u:
				IFDLCJPHCDG = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				OINLJGAIAHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NNIDHDKGFFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GNNMAIPDODC = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				NIODLFDOOOE = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				JNNDHPJDNBO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += HHHDJGJKICB.CalculateSize(ANCCJJJPBJF);
		if (IFDLCJPHCDG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFDLCJPHCDG);
		}
		if (OINLJGAIAHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OINLJGAIAHL);
		}
		if (NNIDHDKGFFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNIDHDKGFFG);
		}
		if (GNNMAIPDODC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNNMAIPDODC);
		}
		if (NIODLFDOOOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NIODLFDOOOE);
		}
		if (JNNDHPJDNBO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JNNDHPJDNBO);
		}
		return num;
	}
}
