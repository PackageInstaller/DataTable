using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIHHHLGHNAM : FNJFJGIKAEC, IMessage<NIHHHLGHNAM>, IMessage, IEquatable<NIHHHLGHNAM>, IDeepCloneable<NIHHHLGHNAM>
{
	private static readonly MessageParser<NIHHHLGHNAM> MMNJJHHIGGP = new MessageParser<NIHHHLGHNAM>(() => new NIHHHLGHNAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CIKOAENOIOH = 2;

	private uint LPHKOCBGCGP;

	public const int BCBLOBGAODH = 3;

	private uint IMLDNLIBBHC;

	public const int NMEJHFOEFIG = 4;

	private string PHHKBLAPOLN = "";

	public const int NKBNKCHKPJH = 5;

	private static readonly FieldCodec<uint> CDIEABBPGEI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NKHDBDCMOJE = new RepeatedField<uint>();

	public const int MFAFHBJMDBB = 6;

	private uint NKPKJBGMNJD;

	public const int KAJLDFAOJCO = 7;

	private static readonly FieldCodec<uint> OCBLOJFBOKE = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> JHJHKODJFGG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NIHHHLGHNAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatTutorialLevelsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CHBAMDHCILF
	{
		get
		{
			return LPHKOCBGCGP;
		}
		set
		{
			LPHKOCBGCGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CLNNKKGPLNE
	{
		get
		{
			return IMLDNLIBBHC;
		}
		set
		{
			IMLDNLIBBHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string PCHJHNEAPGG
	{
		get
		{
			return PHHKBLAPOLN;
		}
		set
		{
			PHHKBLAPOLN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KJCHIHAGGOI => NKHDBDCMOJE;

	[DebuggerNonUserCode]
	public uint BHCMBHLEBBM
	{
		get
		{
			return NKPKJBGMNJD;
		}
		set
		{
			NKPKJBGMNJD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NFEIPKBLIIF => JHJHKODJFGG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ADJBNPIFEKD => CHBAMDHCILF;

	public uint OLEKALOLFCE => CLNNKKGPLNE;

	public string LGBKMADJNPD => PCHJHNEAPGG;

	public RepeatedField<uint> DDIIEGKAFLO => KJCHIHAGGOI;

	public uint FPGCDAAIPMG => BHCMBHLEBBM;

	public RepeatedField<uint> AEJEAGFGLIG => NFEIPKBLIIF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CHBAMDHCILF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CHBAMDHCILF);
		}
		if (CLNNKKGPLNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CLNNKKGPLNE);
		}
		if (PCHJHNEAPGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PCHJHNEAPGG);
		}
		NKHDBDCMOJE.WriteTo(PIDKCNDGKEF, CDIEABBPGEI);
		if (BHCMBHLEBBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BHCMBHLEBBM);
		}
		JHJHKODJFGG.WriteTo(PIDKCNDGKEF, OCBLOJFBOKE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIHHHLGHNAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CHBAMDHCILF != 0)
			{
				CHBAMDHCILF = FAGMGGJEEDO.CHBAMDHCILF;
			}
			if (FAGMGGJEEDO.CLNNKKGPLNE != 0)
			{
				CLNNKKGPLNE = FAGMGGJEEDO.CLNNKKGPLNE;
			}
			if (FAGMGGJEEDO.PCHJHNEAPGG.Length != 0)
			{
				PCHJHNEAPGG = FAGMGGJEEDO.PCHJHNEAPGG;
			}
			NKHDBDCMOJE.Add(FAGMGGJEEDO.NKHDBDCMOJE);
			if (FAGMGGJEEDO.BHCMBHLEBBM != 0)
			{
				BHCMBHLEBBM = FAGMGGJEEDO.BHCMBHLEBBM;
			}
			JHJHKODJFGG.Add(FAGMGGJEEDO.JHJHKODJFGG);
		}
	}

	[DebuggerNonUserCode]
	public NIHHHLGHNAM(NIHHHLGHNAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LPHKOCBGCGP = FAGMGGJEEDO.LPHKOCBGCGP;
		IMLDNLIBBHC = FAGMGGJEEDO.IMLDNLIBBHC;
		PHHKBLAPOLN = FAGMGGJEEDO.PHHKBLAPOLN;
		NKHDBDCMOJE = FAGMGGJEEDO.NKHDBDCMOJE.Clone();
		NKPKJBGMNJD = FAGMGGJEEDO.NKPKJBGMNJD;
		JHJHKODJFGG = FAGMGGJEEDO.JHJHKODJFGG.Clone();
	}

	[DebuggerNonUserCode]
	public NIHHHLGHNAM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CHBAMDHCILF != 0)
		{
			num ^= CHBAMDHCILF.GetHashCode();
		}
		if (CLNNKKGPLNE != 0)
		{
			num ^= CLNNKKGPLNE.GetHashCode();
		}
		if (PCHJHNEAPGG.Length != 0)
		{
			num ^= PCHJHNEAPGG.GetHashCode();
		}
		num ^= NKHDBDCMOJE.GetHashCode();
		if (BHCMBHLEBBM != 0)
		{
			num ^= BHCMBHLEBBM.GetHashCode();
		}
		return num ^ JHJHKODJFGG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CHBAMDHCILF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHBAMDHCILF);
		}
		if (CLNNKKGPLNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLNNKKGPLNE);
		}
		if (PCHJHNEAPGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PCHJHNEAPGG);
		}
		num += NKHDBDCMOJE.CalculateSize(CDIEABBPGEI);
		if (BHCMBHLEBBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHCMBHLEBBM);
		}
		return num + JHJHKODJFGG.CalculateSize(OCBLOJFBOKE);
	}

	[DebuggerNonUserCode]
	public NIHHHLGHNAM Clone()
	{
		return new NIHHHLGHNAM(this);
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
				CHBAMDHCILF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CLNNKKGPLNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PCHJHNEAPGG = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				NKHDBDCMOJE.AddEntriesFrom(NJLELAOLJLP, CDIEABBPGEI);
				break;
			case 48u:
				BHCMBHLEBBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				JHJHKODJFGG.AddEntriesFrom(NJLELAOLJLP, OCBLOJFBOKE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NIHHHLGHNAM FAGMGGJEEDO)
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
		if (CHBAMDHCILF != FAGMGGJEEDO.CHBAMDHCILF)
		{
			return false;
		}
		if (CLNNKKGPLNE != FAGMGGJEEDO.CLNNKKGPLNE)
		{
			return false;
		}
		if (PCHJHNEAPGG != FAGMGGJEEDO.PCHJHNEAPGG)
		{
			return false;
		}
		if (!NKHDBDCMOJE.Equals(FAGMGGJEEDO.NKHDBDCMOJE))
		{
			return false;
		}
		if (BHCMBHLEBBM != FAGMGGJEEDO.BHCMBHLEBBM)
		{
			return false;
		}
		if (!JHJHKODJFGG.Equals(FAGMGGJEEDO.JHJHKODJFGG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIHHHLGHNAM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
