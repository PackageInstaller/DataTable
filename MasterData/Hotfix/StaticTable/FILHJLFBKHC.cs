using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FILHJLFBKHC : FNJFJGIKAEC, IMessage<FILHJLFBKHC>, IMessage, IEquatable<FILHJLFBKHC>, IDeepCloneable<FILHJLFBKHC>
{
	private static readonly MessageParser<FILHJLFBKHC> MMNJJHHIGGP = new MessageParser<FILHJLFBKHC>(() => new FILHJLFBKHC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IPLJNFDHPBN = 2;

	private uint EGMBMNPGPHC;

	public const int DLIDOPPJGDH = 3;

	private static readonly FieldCodec<uint> OLDJNFCDIOE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HCBJODBMHIK = new RepeatedField<uint>();

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int MJKOOOBKBDP = 5;

	private string KCBCLDAGKAK = "";

	public const int DCJAGHHEEIH = 6;

	private string PDGHKNMMKBE = "";

	public const int CIOACFJPHPB = 7;

	private string PBNIKFAAAEL = "";

	[DebuggerNonUserCode]
	public static MessageParser<FILHJLFBKHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MDHLAHJEJEC
	{
		get
		{
			return EGMBMNPGPHC;
		}
		set
		{
			EGMBMNPGPHC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DDFILLABJKL => HCBJODBMHIK;

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public string OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MADGPLDEICE
	{
		get
		{
			return PDGHKNMMKBE;
		}
		set
		{
			PDGHKNMMKBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FHLFMAIKDAB
	{
		get
		{
			return PBNIKFAAAEL;
		}
		set
		{
			PBNIKFAAAEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HNFPIKGOGBC => MDHLAHJEJEC;

	public RepeatedField<uint> BLBAOLKJKLI => DDFILLABJKL;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public string CKDEHPPKOEB => OMIBMHHMEMM;

	public string IFEBBLAJBCI => MADGPLDEICE;

	public string LNIMDABKJGC => FHLFMAIKDAB;

	[DebuggerNonUserCode]
	public FILHJLFBKHC()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FILHJLFBKHC(FILHJLFBKHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EGMBMNPGPHC = FAGMGGJEEDO.EGMBMNPGPHC;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK.Clone();
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		KCBCLDAGKAK = FAGMGGJEEDO.KCBCLDAGKAK;
		PDGHKNMMKBE = FAGMGGJEEDO.PDGHKNMMKBE;
		PBNIKFAAAEL = FAGMGGJEEDO.PBNIKFAAAEL;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FILHJLFBKHC);
	}

	[DebuggerNonUserCode]
	public FILHJLFBKHC Clone()
	{
		return new FILHJLFBKHC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MDHLAHJEJEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDHLAHJEJEC);
		}
		num += HCBJODBMHIK.CalculateSize(OLDJNFCDIOE);
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMIBMHHMEMM);
		}
		if (MADGPLDEICE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MADGPLDEICE);
		}
		if (FHLFMAIKDAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FHLFMAIKDAB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FILHJLFBKHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MDHLAHJEJEC != 0)
			{
				MDHLAHJEJEC = FAGMGGJEEDO.MDHLAHJEJEC;
			}
			HCBJODBMHIK.Add(FAGMGGJEEDO.HCBJODBMHIK);
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.OMIBMHHMEMM.Length != 0)
			{
				OMIBMHHMEMM = FAGMGGJEEDO.OMIBMHHMEMM;
			}
			if (FAGMGGJEEDO.MADGPLDEICE.Length != 0)
			{
				MADGPLDEICE = FAGMGGJEEDO.MADGPLDEICE;
			}
			if (FAGMGGJEEDO.FHLFMAIKDAB.Length != 0)
			{
				FHLFMAIKDAB = FAGMGGJEEDO.FHLFMAIKDAB;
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
		if (MDHLAHJEJEC != 0)
		{
			num ^= MDHLAHJEJEC.GetHashCode();
		}
		num ^= HCBJODBMHIK.GetHashCode();
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (MADGPLDEICE.Length != 0)
		{
			num ^= MADGPLDEICE.GetHashCode();
		}
		if (FHLFMAIKDAB.Length != 0)
		{
			num ^= FHLFMAIKDAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FILHJLFBKHC FAGMGGJEEDO)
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
		if (MDHLAHJEJEC != FAGMGGJEEDO.MDHLAHJEJEC)
		{
			return false;
		}
		if (!HCBJODBMHIK.Equals(FAGMGGJEEDO.HCBJODBMHIK))
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (OMIBMHHMEMM != FAGMGGJEEDO.OMIBMHHMEMM)
		{
			return false;
		}
		if (MADGPLDEICE != FAGMGGJEEDO.MADGPLDEICE)
		{
			return false;
		}
		if (FHLFMAIKDAB != FAGMGGJEEDO.FHLFMAIKDAB)
		{
			return false;
		}
		return true;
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
				MDHLAHJEJEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HCBJODBMHIK.AddEntriesFrom(NJLELAOLJLP, OLDJNFCDIOE);
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OMIBMHHMEMM = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MADGPLDEICE = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				FHLFMAIKDAB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MDHLAHJEJEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MDHLAHJEJEC);
		}
		HCBJODBMHIK.WriteTo(PIDKCNDGKEF, OLDJNFCDIOE);
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OMIBMHHMEMM);
		}
		if (MADGPLDEICE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MADGPLDEICE);
		}
		if (FHLFMAIKDAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(FHLFMAIKDAB);
		}
	}
}
