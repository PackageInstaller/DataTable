using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KMNNAKMEPGJ : FNJFJGIKAEC, IMessage<KMNNAKMEPGJ>, IMessage, IEquatable<KMNNAKMEPGJ>, IDeepCloneable<KMNNAKMEPGJ>
{
	private static readonly MessageParser<KMNNAKMEPGJ> MMNJJHHIGGP = new MessageParser<KMNNAKMEPGJ>(() => new KMNNAKMEPGJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DHHJJAEMHDG = 2;

	private uint MCGFHGEJLBM;

	public const int LKONAHJKMJB = 3;

	private uint AIPDAJBHIMC;

	public const int CKDDCAEMFCC = 4;

	private static readonly FieldCodec<uint> ILLKONMJJEC = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PMAMDKDEKKD = new RepeatedField<uint>();

	public const int EFMDGMNJDEP = 5;

	private static readonly FieldCodec<uint> OCCNJHJHGAO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DBABJHILGPC = new RepeatedField<uint>();

	public const int KMHFOFENFBM = 6;

	private string EOLDBFHCINB = "";

	[DebuggerNonUserCode]
	public static MessageParser<KMNNAKMEPGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponSkinReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MFJBHGKIIHO
	{
		get
		{
			return MCGFHGEJLBM;
		}
		set
		{
			MCGFHGEJLBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCJAINHDNIO
	{
		get
		{
			return AIPDAJBHIMC;
		}
		set
		{
			AIPDAJBHIMC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NKHHGKEIJDN => PMAMDKDEKKD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GCIAFDBOAMP => DBABJHILGPC;

	[DebuggerNonUserCode]
	public string AJCENCENDEL
	{
		get
		{
			return EOLDBFHCINB;
		}
		set
		{
			EOLDBFHCINB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OAPKIFLIIBC => MFJBHGKIIHO;

	public uint DABACABPPDM => GCJAINHDNIO;

	public RepeatedField<uint> DDIAMMLPDGA => NKHHGKEIJDN;

	public RepeatedField<uint> FCFNFICPODI => GCIAFDBOAMP;

	public string CNELBGOCMON => AJCENCENDEL;

	[DebuggerNonUserCode]
	public KMNNAKMEPGJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MFJBHGKIIHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MFJBHGKIIHO);
		}
		if (GCJAINHDNIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GCJAINHDNIO);
		}
		PMAMDKDEKKD.WriteTo(PIDKCNDGKEF, ILLKONMJJEC);
		DBABJHILGPC.WriteTo(PIDKCNDGKEF, OCCNJHJHGAO);
		if (AJCENCENDEL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AJCENCENDEL);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KMNNAKMEPGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MFJBHGKIIHO != 0)
			{
				MFJBHGKIIHO = FAGMGGJEEDO.MFJBHGKIIHO;
			}
			if (FAGMGGJEEDO.GCJAINHDNIO != 0)
			{
				GCJAINHDNIO = FAGMGGJEEDO.GCJAINHDNIO;
			}
			PMAMDKDEKKD.Add(FAGMGGJEEDO.PMAMDKDEKKD);
			DBABJHILGPC.Add(FAGMGGJEEDO.DBABJHILGPC);
			if (FAGMGGJEEDO.AJCENCENDEL.Length != 0)
			{
				AJCENCENDEL = FAGMGGJEEDO.AJCENCENDEL;
			}
		}
	}

	[DebuggerNonUserCode]
	public KMNNAKMEPGJ Clone()
	{
		return new KMNNAKMEPGJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KMNNAKMEPGJ FAGMGGJEEDO)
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
		if (MFJBHGKIIHO != FAGMGGJEEDO.MFJBHGKIIHO)
		{
			return false;
		}
		if (GCJAINHDNIO != FAGMGGJEEDO.GCJAINHDNIO)
		{
			return false;
		}
		if (!PMAMDKDEKKD.Equals(FAGMGGJEEDO.PMAMDKDEKKD))
		{
			return false;
		}
		if (!DBABJHILGPC.Equals(FAGMGGJEEDO.DBABJHILGPC))
		{
			return false;
		}
		if (AJCENCENDEL != FAGMGGJEEDO.AJCENCENDEL)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				MFJBHGKIIHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GCJAINHDNIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				PMAMDKDEKKD.AddEntriesFrom(NJLELAOLJLP, ILLKONMJJEC);
				break;
			case 40u:
			case 42u:
				DBABJHILGPC.AddEntriesFrom(NJLELAOLJLP, OCCNJHJHGAO);
				break;
			case 50u:
				AJCENCENDEL = NJLELAOLJLP.ReadString();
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
		if (MFJBHGKIIHO != 0)
		{
			num ^= MFJBHGKIIHO.GetHashCode();
		}
		if (GCJAINHDNIO != 0)
		{
			num ^= GCJAINHDNIO.GetHashCode();
		}
		num ^= PMAMDKDEKKD.GetHashCode();
		num ^= DBABJHILGPC.GetHashCode();
		if (AJCENCENDEL.Length != 0)
		{
			num ^= AJCENCENDEL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KMNNAKMEPGJ(KMNNAKMEPGJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MCGFHGEJLBM = FAGMGGJEEDO.MCGFHGEJLBM;
		AIPDAJBHIMC = FAGMGGJEEDO.AIPDAJBHIMC;
		PMAMDKDEKKD = FAGMGGJEEDO.PMAMDKDEKKD.Clone();
		DBABJHILGPC = FAGMGGJEEDO.DBABJHILGPC.Clone();
		EOLDBFHCINB = FAGMGGJEEDO.EOLDBFHCINB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MFJBHGKIIHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFJBHGKIIHO);
		}
		if (GCJAINHDNIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCJAINHDNIO);
		}
		num += PMAMDKDEKKD.CalculateSize(ILLKONMJJEC);
		num += DBABJHILGPC.CalculateSize(OCCNJHJHGAO);
		if (AJCENCENDEL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AJCENCENDEL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMNNAKMEPGJ);
	}
}
