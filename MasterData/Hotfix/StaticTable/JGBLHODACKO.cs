using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGBLHODACKO : FNJFJGIKAEC, IMessage<JGBLHODACKO>, IMessage, IEquatable<JGBLHODACKO>, IDeepCloneable<JGBLHODACKO>
{
	private static readonly MessageParser<JGBLHODACKO> MMNJJHHIGGP = new MessageParser<JGBLHODACKO>(() => new JGBLHODACKO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ACCHOFIHLDA = 2;

	private static readonly FieldCodec<uint> PPIADBHMOPI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BPNLGCBFGOG = new RepeatedField<uint>();

	public const int OIOIAIJKDPD = 3;

	private uint PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public static MessageParser<JGBLHODACKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookWildcardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MCEBPNLCKDA => BPNLGCBFGOG;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> KBDANJBLDEE => MCEBPNLCKDA;

	public uint CICBJAGANKJ => HFECNFHCGGM;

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
				BPNLGCBFGOG.AddEntriesFrom(NJLELAOLJLP, PPIADBHMOPI);
				break;
			case 24u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JGBLHODACKO FAGMGGJEEDO)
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
		if (!BPNLGCBFGOG.Equals(FAGMGGJEEDO.BPNLGCBFGOG))
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= BPNLGCBFGOG.GetHashCode();
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JGBLHODACKO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += BPNLGCBFGOG.CalculateSize(PPIADBHMOPI);
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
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
		BPNLGCBFGOG.WriteTo(PIDKCNDGKEF, PPIADBHMOPI);
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
	}

	[DebuggerNonUserCode]
	public JGBLHODACKO Clone()
	{
		return new JGBLHODACKO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGBLHODACKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			BPNLGCBFGOG.Add(FAGMGGJEEDO.BPNLGCBFGOG);
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JGBLHODACKO(JGBLHODACKO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BPNLGCBFGOG = FAGMGGJEEDO.BPNLGCBFGOG.Clone();
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGBLHODACKO);
	}
}
