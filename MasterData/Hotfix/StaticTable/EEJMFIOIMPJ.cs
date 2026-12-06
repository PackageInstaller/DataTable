using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EEJMFIOIMPJ : FNJFJGIKAEC, IMessage<EEJMFIOIMPJ>, IMessage, IEquatable<EEJMFIOIMPJ>, IDeepCloneable<EEJMFIOIMPJ>
{
	private static readonly MessageParser<EEJMFIOIMPJ> MMNJJHHIGGP = new MessageParser<EEJMFIOIMPJ>(() => new EEJMFIOIMPJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NBPCLBBHFPB = 2;

	private uint OFDEJHNHMJI;

	public const int ONGLJOKFFNL = 3;

	private uint OJJECJECCMO;

	public const int DNJFCCEFLGO = 4;

	private static readonly FieldCodec<uint> MPLAGCMFABP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EMMHMAKDJEA = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EEJMFIOIMPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EntryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LCMJCKBMOMB
	{
		get
		{
			return OFDEJHNHMJI;
		}
		set
		{
			OFDEJHNHMJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKGIBHMAFEK
	{
		get
		{
			return OJJECJECCMO;
		}
		set
		{
			OJJECJECCMO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CNKAPIOBDKI => EMMHMAKDJEA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LMNELBIOPMA => LCMJCKBMOMB;

	public uint NPHKKFCKDII => MKGIBHMAFEK;

	public RepeatedField<uint> EOOJNLOIJMP => CNKAPIOBDKI;

	[DebuggerNonUserCode]
	public EEJMFIOIMPJ()
	{
	}

	[DebuggerNonUserCode]
	public EEJMFIOIMPJ Clone()
	{
		return new EEJMFIOIMPJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LCMJCKBMOMB != 0)
		{
			num ^= LCMJCKBMOMB.GetHashCode();
		}
		if (MKGIBHMAFEK != 0)
		{
			num ^= MKGIBHMAFEK.GetHashCode();
		}
		return num ^ EMMHMAKDJEA.GetHashCode();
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
				LCMJCKBMOMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MKGIBHMAFEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				EMMHMAKDJEA.AddEntriesFrom(NJLELAOLJLP, MPLAGCMFABP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LCMJCKBMOMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCMJCKBMOMB);
		}
		if (MKGIBHMAFEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKGIBHMAFEK);
		}
		return num + EMMHMAKDJEA.CalculateSize(MPLAGCMFABP);
	}

	[DebuggerNonUserCode]
	public EEJMFIOIMPJ(EEJMFIOIMPJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OFDEJHNHMJI = FAGMGGJEEDO.OFDEJHNHMJI;
		OJJECJECCMO = FAGMGGJEEDO.OJJECJECCMO;
		EMMHMAKDJEA = FAGMGGJEEDO.EMMHMAKDJEA.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EEJMFIOIMPJ FAGMGGJEEDO)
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
		if (LCMJCKBMOMB != FAGMGGJEEDO.LCMJCKBMOMB)
		{
			return false;
		}
		if (MKGIBHMAFEK != FAGMGGJEEDO.MKGIBHMAFEK)
		{
			return false;
		}
		if (!EMMHMAKDJEA.Equals(FAGMGGJEEDO.EMMHMAKDJEA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEJMFIOIMPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LCMJCKBMOMB != 0)
			{
				LCMJCKBMOMB = FAGMGGJEEDO.LCMJCKBMOMB;
			}
			if (FAGMGGJEEDO.MKGIBHMAFEK != 0)
			{
				MKGIBHMAFEK = FAGMGGJEEDO.MKGIBHMAFEK;
			}
			EMMHMAKDJEA.Add(FAGMGGJEEDO.EMMHMAKDJEA);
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
		if (LCMJCKBMOMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LCMJCKBMOMB);
		}
		if (MKGIBHMAFEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MKGIBHMAFEK);
		}
		EMMHMAKDJEA.WriteTo(PIDKCNDGKEF, MPLAGCMFABP);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEJMFIOIMPJ);
	}
}
