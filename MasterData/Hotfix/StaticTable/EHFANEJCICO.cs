using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EHFANEJCICO : FNJFJGIKAEC, IMessage<EHFANEJCICO>, IMessage, IEquatable<EHFANEJCICO>, IDeepCloneable<EHFANEJCICO>
{
	private static readonly MessageParser<EHFANEJCICO> MMNJJHHIGGP = new MessageParser<EHFANEJCICO>(() => new EHFANEJCICO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AFJNNNPEEED = 2;

	private string BIOENADPOPK = "";

	public const int OFBJPNLLDHP = 3;

	private double AKOMHHLPDNB;

	public const int DIONEENMFMF = 4;

	private static readonly FieldCodec<uint> CPCACJGLKPL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> ONJMNGCMKIO = new RepeatedField<uint>();

	public const int NPJFFMADMOJ = 5;

	private static readonly FieldCodec<uint> NHJEOJKKBJI = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> LOBPAIIOMAK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EHFANEJCICO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModCodGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EDKCGKOCPGC
	{
		get
		{
			return BIOENADPOPK;
		}
		set
		{
			BIOENADPOPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BCLNAMPCKLI => ONJMNGCMKIO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FGCOHCJPGMF => LOBPAIIOMAK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string IPFDFCDNOGE => EDKCGKOCPGC;

	public double MICLJJNHJEA => OCIPEFDNGOB;

	public RepeatedField<uint> BOHLKOGPJNB => BCLNAMPCKLI;

	public RepeatedField<uint> IAIFCCGJABL => FGCOHCJPGMF;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EDKCGKOCPGC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EDKCGKOCPGC);
		}
		if (OCIPEFDNGOB != 0.0)
		{
			num += 9;
		}
		num += ONJMNGCMKIO.CalculateSize(CPCACJGLKPL);
		return num + LOBPAIIOMAK.CalculateSize(NHJEOJKKBJI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EDKCGKOCPGC.Length != 0)
		{
			num ^= EDKCGKOCPGC.GetHashCode();
		}
		if (OCIPEFDNGOB != 0.0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		num ^= ONJMNGCMKIO.GetHashCode();
		return num ^ LOBPAIIOMAK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EHFANEJCICO(EHFANEJCICO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIOENADPOPK = FAGMGGJEEDO.BIOENADPOPK;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		ONJMNGCMKIO = FAGMGGJEEDO.ONJMNGCMKIO.Clone();
		LOBPAIIOMAK = FAGMGGJEEDO.LOBPAIIOMAK.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EHFANEJCICO FAGMGGJEEDO)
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
		if (EDKCGKOCPGC != FAGMGGJEEDO.EDKCGKOCPGC)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (!ONJMNGCMKIO.Equals(FAGMGGJEEDO.ONJMNGCMKIO))
		{
			return false;
		}
		if (!LOBPAIIOMAK.Equals(FAGMGGJEEDO.LOBPAIIOMAK))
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
			case 18u:
				EDKCGKOCPGC = NJLELAOLJLP.ReadString();
				break;
			case 25u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadDouble();
				break;
			case 32u:
			case 34u:
				ONJMNGCMKIO.AddEntriesFrom(NJLELAOLJLP, CPCACJGLKPL);
				break;
			case 40u:
			case 42u:
				LOBPAIIOMAK.AddEntriesFrom(NJLELAOLJLP, NHJEOJKKBJI);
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
		if (EDKCGKOCPGC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(EDKCGKOCPGC);
		}
		if (OCIPEFDNGOB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(OCIPEFDNGOB);
		}
		ONJMNGCMKIO.WriteTo(PIDKCNDGKEF, CPCACJGLKPL);
		LOBPAIIOMAK.WriteTo(PIDKCNDGKEF, NHJEOJKKBJI);
	}

	[DebuggerNonUserCode]
	public EHFANEJCICO Clone()
	{
		return new EHFANEJCICO(this);
	}

	[DebuggerNonUserCode]
	public EHFANEJCICO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHFANEJCICO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EDKCGKOCPGC.Length != 0)
			{
				EDKCGKOCPGC = FAGMGGJEEDO.EDKCGKOCPGC;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB != 0.0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
			ONJMNGCMKIO.Add(FAGMGGJEEDO.ONJMNGCMKIO);
			LOBPAIIOMAK.Add(FAGMGGJEEDO.LOBPAIIOMAK);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHFANEJCICO);
	}
}
