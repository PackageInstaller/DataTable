using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKPIIEGOPBJ : FNJFJGIKAEC, IMessage<AKPIIEGOPBJ>, IMessage, IEquatable<AKPIIEGOPBJ>, IDeepCloneable<AKPIIEGOPBJ>
{
	private static readonly MessageParser<AKPIIEGOPBJ> MMNJJHHIGGP = new MessageParser<AKPIIEGOPBJ>(() => new AKPIIEGOPBJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KEAGBHDAGNM = 2;

	private uint BNGCJNMMFFP;

	public const int DDFBKLFEFKD = 3;

	private static readonly FieldCodec<uint> EHNJJNBBNEB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IHAFOGBBLNF = new RepeatedField<uint>();

	public const int OHPOJHBEHGL = 4;

	private static readonly FieldCodec<uint> INKBPHFCEAO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> FJGNNAPHHMC = new RepeatedField<uint>();

	public const int HHNJLODLCGK = 5;

	private bool OGGCMJGHLBO;

	[DebuggerNonUserCode]
	public static MessageParser<AKPIIEGOPBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MMPFNFILIOF
	{
		get
		{
			return BNGCJNMMFFP;
		}
		set
		{
			BNGCJNMMFFP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GCFINDAKCBF => IHAFOGBBLNF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFDMBCLJKJL => FJGNNAPHHMC;

	[DebuggerNonUserCode]
	public bool ADCHPLBCOOD
	{
		get
		{
			return OGGCMJGHLBO;
		}
		set
		{
			OGGCMJGHLBO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BONKCMBPABK => MMPFNFILIOF;

	public RepeatedField<uint> IBHMLFGHPGM => GCFINDAKCBF;

	public RepeatedField<uint> HIJNKOPLMHA => PFDMBCLJKJL;

	public bool BANIDOMLFJJ => ADCHPLBCOOD;

	[DebuggerNonUserCode]
	public void MergeFrom(AKPIIEGOPBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MMPFNFILIOF != 0)
			{
				MMPFNFILIOF = FAGMGGJEEDO.MMPFNFILIOF;
			}
			IHAFOGBBLNF.Add(FAGMGGJEEDO.IHAFOGBBLNF);
			FJGNNAPHHMC.Add(FAGMGGJEEDO.FJGNNAPHHMC);
			if (FAGMGGJEEDO.ADCHPLBCOOD)
			{
				ADCHPLBCOOD = FAGMGGJEEDO.ADCHPLBCOOD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKPIIEGOPBJ);
	}

	[DebuggerNonUserCode]
	public AKPIIEGOPBJ(AKPIIEGOPBJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BNGCJNMMFFP = FAGMGGJEEDO.BNGCJNMMFFP;
		IHAFOGBBLNF = FAGMGGJEEDO.IHAFOGBBLNF.Clone();
		FJGNNAPHHMC = FAGMGGJEEDO.FJGNNAPHHMC.Clone();
		OGGCMJGHLBO = FAGMGGJEEDO.OGGCMJGHLBO;
	}

	[DebuggerNonUserCode]
	public AKPIIEGOPBJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MMPFNFILIOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMPFNFILIOF);
		}
		num += IHAFOGBBLNF.CalculateSize(EHNJJNBBNEB);
		num += FJGNNAPHHMC.CalculateSize(INKBPHFCEAO);
		if (ADCHPLBCOOD)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MMPFNFILIOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MMPFNFILIOF);
		}
		IHAFOGBBLNF.WriteTo(PIDKCNDGKEF, EHNJJNBBNEB);
		FJGNNAPHHMC.WriteTo(PIDKCNDGKEF, INKBPHFCEAO);
		if (ADCHPLBCOOD)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ADCHPLBCOOD);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AKPIIEGOPBJ FAGMGGJEEDO)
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
		if (MMPFNFILIOF != FAGMGGJEEDO.MMPFNFILIOF)
		{
			return false;
		}
		if (!IHAFOGBBLNF.Equals(FAGMGGJEEDO.IHAFOGBBLNF))
		{
			return false;
		}
		if (!FJGNNAPHHMC.Equals(FAGMGGJEEDO.FJGNNAPHHMC))
		{
			return false;
		}
		if (ADCHPLBCOOD != FAGMGGJEEDO.ADCHPLBCOOD)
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
				MMPFNFILIOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				IHAFOGBBLNF.AddEntriesFrom(NJLELAOLJLP, EHNJJNBBNEB);
				break;
			case 32u:
			case 34u:
				FJGNNAPHHMC.AddEntriesFrom(NJLELAOLJLP, INKBPHFCEAO);
				break;
			case 40u:
				ADCHPLBCOOD = NJLELAOLJLP.ReadBool();
				break;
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
		if (MMPFNFILIOF != 0)
		{
			num ^= MMPFNFILIOF.GetHashCode();
		}
		num ^= IHAFOGBBLNF.GetHashCode();
		num ^= FJGNNAPHHMC.GetHashCode();
		if (ADCHPLBCOOD)
		{
			num ^= ADCHPLBCOOD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AKPIIEGOPBJ Clone()
	{
		return new AKPIIEGOPBJ(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
