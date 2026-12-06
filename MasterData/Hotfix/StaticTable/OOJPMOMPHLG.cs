using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOJPMOMPHLG : FNJFJGIKAEC, IMessage<OOJPMOMPHLG>, IMessage, IEquatable<OOJPMOMPHLG>, IDeepCloneable<OOJPMOMPHLG>
{
	private static readonly MessageParser<OOJPMOMPHLG> MMNJJHHIGGP = new MessageParser<OOJPMOMPHLG>(() => new OOJPMOMPHLG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KOGPJNLPIAP = 2;

	private static readonly FieldCodec<uint> FBJLKHNEHJH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BCPDAICIHKG = new RepeatedField<uint>();

	public const int BKBHEGADMEH = 3;

	private uint KPACHCCDMNK;

	public const int OIOIAIJKDPD = 4;

	private static readonly FieldCodec<uint> HEMGOHMMKFO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PBIAOLFIJOP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OOJPMOMPHLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RebateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IOGPPMLPBDE => BCPDAICIHKG;

	[DebuggerNonUserCode]
	public uint LKEFNJGIDOM
	{
		get
		{
			return KPACHCCDMNK;
		}
		set
		{
			KPACHCCDMNK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFECNFHCGGM => PBIAOLFIJOP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> FMDDONDECMJ => IOGPPMLPBDE;

	public uint NBLBGOJDHKI => LKEFNJGIDOM;

	public RepeatedField<uint> CICBJAGANKJ => HFECNFHCGGM;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OOJPMOMPHLG Clone()
	{
		return new OOJPMOMPHLG(this);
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
				BCPDAICIHKG.AddEntriesFrom(NJLELAOLJLP, FBJLKHNEHJH);
				break;
			case 24u:
				LKEFNJGIDOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, HEMGOHMMKFO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OOJPMOMPHLG FAGMGGJEEDO)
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
		if (!BCPDAICIHKG.Equals(FAGMGGJEEDO.BCPDAICIHKG))
		{
			return false;
		}
		if (LKEFNJGIDOM != FAGMGGJEEDO.LKEFNJGIDOM)
		{
			return false;
		}
		if (!PBIAOLFIJOP.Equals(FAGMGGJEEDO.PBIAOLFIJOP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OOJPMOMPHLG(OOJPMOMPHLG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCPDAICIHKG = FAGMGGJEEDO.BCPDAICIHKG.Clone();
		KPACHCCDMNK = FAGMGGJEEDO.KPACHCCDMNK;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOJPMOMPHLG);
	}

	[DebuggerNonUserCode]
	public OOJPMOMPHLG()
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
		num ^= BCPDAICIHKG.GetHashCode();
		if (LKEFNJGIDOM != 0)
		{
			num ^= LKEFNJGIDOM.GetHashCode();
		}
		return num ^ PBIAOLFIJOP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += BCPDAICIHKG.CalculateSize(FBJLKHNEHJH);
		if (LKEFNJGIDOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKEFNJGIDOM);
		}
		return num + PBIAOLFIJOP.CalculateSize(HEMGOHMMKFO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOJPMOMPHLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			BCPDAICIHKG.Add(FAGMGGJEEDO.BCPDAICIHKG);
			if (FAGMGGJEEDO.LKEFNJGIDOM != 0)
			{
				LKEFNJGIDOM = FAGMGGJEEDO.LKEFNJGIDOM;
			}
			PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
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
		BCPDAICIHKG.WriteTo(PIDKCNDGKEF, FBJLKHNEHJH);
		if (LKEFNJGIDOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LKEFNJGIDOM);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, HEMGOHMMKFO);
	}
}
