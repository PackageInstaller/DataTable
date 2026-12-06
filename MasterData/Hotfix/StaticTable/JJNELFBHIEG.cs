using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJNELFBHIEG : FNJFJGIKAEC, IMessage<JJNELFBHIEG>, IMessage, IEquatable<JJNELFBHIEG>, IDeepCloneable<JJNELFBHIEG>
{
	private static readonly MessageParser<JJNELFBHIEG> MMNJJHHIGGP = new MessageParser<JJNELFBHIEG>(() => new JJNELFBHIEG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCGHPKAEPFL = 2;

	private uint AADOIBGMNHK;

	public const int HEJDNPFJAJD = 3;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	public const int IJPHHHFONLD = 4;

	private static readonly FieldCodec<uint> LNFEOPEGDGM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BNPFECJGOCG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JJNELFBHIEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ BAAFFGEDLBK
	{
		get
		{
			return OMGJGEFHFGD;
		}
		set
		{
			OMGJGEFHFGD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BNMIMODLHDJ => BNPFECJGOCG;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IMBDBDFDNLH => DNKINNAGKKE;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	public RepeatedField<uint> NBFLLOOIEMA => BNMIMODLHDJ;

	[DebuggerNonUserCode]
	public JJNELFBHIEG Clone()
	{
		return new JJNELFBHIEG(this);
	}

	[DebuggerNonUserCode]
	public JJNELFBHIEG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJNELFBHIEG);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJNELFBHIEG FAGMGGJEEDO)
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
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (!BNPFECJGOCG.Equals(FAGMGGJEEDO.BNPFECJGOCG))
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
	public void MergeFrom(JJNELFBHIEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DNKINNAGKKE != 0)
		{
			DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
		}
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
		BNPFECJGOCG.Add(FAGMGGJEEDO.BNPFECJGOCG);
	}

	[DebuggerNonUserCode]
	public JJNELFBHIEG(JJNELFBHIEG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
		BNPFECJGOCG = FAGMGGJEEDO.BNPFECJGOCG.Clone();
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
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DNKINNAGKKE);
		}
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
		BNPFECJGOCG.WriteTo(PIDKCNDGKEF, LNFEOPEGDGM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNKINNAGKKE);
		}
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		return num + BNPFECJGOCG.CalculateSize(LNFEOPEGDGM);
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
				DNKINNAGKKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			case 32u:
			case 34u:
				BNPFECJGOCG.AddEntriesFrom(NJLELAOLJLP, LNFEOPEGDGM);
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
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		return num ^ BNPFECJGOCG.GetHashCode();
	}
}
