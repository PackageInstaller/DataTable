using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPDHFICFGNK : FNJFJGIKAEC, IMessage<NPDHFICFGNK>, IMessage, IEquatable<NPDHFICFGNK>, IDeepCloneable<NPDHFICFGNK>
{
	private static readonly MessageParser<NPDHFICFGNK> MMNJJHHIGGP = new MessageParser<NPDHFICFGNK>(() => new NPDHFICFGNK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AOGKOJKFBCG = 2;

	private uint BOABBILOIOP;

	public const int PPEIFAPPEEM = 3;

	private uint PHAAEPMJBEJ;

	public const int JAIPMFKJLHG = 4;

	private uint ABJCENBIBJF;

	public const int DMBLANODMLL = 5;

	private static readonly MapField<uint, uint>.Codec HMGPNFJPKEB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> AKOBLLEIPPI = new MapField<uint, uint>();

	public const int KOOBLGAJPKF = 6;

	private uint JIBGBFBLJEB;

	[DebuggerNonUserCode]
	public static MessageParser<NPDHFICFGNK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimStoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IOEEBANCNCC
	{
		get
		{
			return BOABBILOIOP;
		}
		set
		{
			BOABBILOIOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLBLMOMFOPP
	{
		get
		{
			return PHAAEPMJBEJ;
		}
		set
		{
			PHAAEPMJBEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KONOAELJELG
	{
		get
		{
			return ABJCENBIBJF;
		}
		set
		{
			ABJCENBIBJF = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MBDABOECGJH => AKOBLLEIPPI;

	[DebuggerNonUserCode]
	public uint BNGIJKJJHPO
	{
		get
		{
			return JIBGBFBLJEB;
		}
		set
		{
			JIBGBFBLJEB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AEHAEBDEOIL => IOEEBANCNCC;

	public uint LGJIOAFMIFH => FLBLMOMFOPP;

	public uint NMGLCKOGMPM => KONOAELJELG;

	public MapField<uint, uint> KPLBBCMGMKJ => MBDABOECGJH;

	public uint JAADMLMLIAB => BNGIJKJJHPO;

	[DebuggerNonUserCode]
	public NPDHFICFGNK()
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
		if (IOEEBANCNCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IOEEBANCNCC);
		}
		if (FLBLMOMFOPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FLBLMOMFOPP);
		}
		if (KONOAELJELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KONOAELJELG);
		}
		AKOBLLEIPPI.WriteTo(PIDKCNDGKEF, HMGPNFJPKEB);
		if (BNGIJKJJHPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BNGIJKJJHPO);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (IOEEBANCNCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOEEBANCNCC);
		}
		if (FLBLMOMFOPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLBLMOMFOPP);
		}
		if (KONOAELJELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KONOAELJELG);
		}
		num += AKOBLLEIPPI.CalculateSize(HMGPNFJPKEB);
		if (BNGIJKJJHPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNGIJKJJHPO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NPDHFICFGNK Clone()
	{
		return new NPDHFICFGNK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IOEEBANCNCC != 0)
		{
			num ^= IOEEBANCNCC.GetHashCode();
		}
		if (FLBLMOMFOPP != 0)
		{
			num ^= FLBLMOMFOPP.GetHashCode();
		}
		if (KONOAELJELG != 0)
		{
			num ^= KONOAELJELG.GetHashCode();
		}
		num ^= MBDABOECGJH.GetHashCode();
		if (BNGIJKJJHPO != 0)
		{
			num ^= BNGIJKJJHPO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NPDHFICFGNK(NPDHFICFGNK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BOABBILOIOP = FAGMGGJEEDO.BOABBILOIOP;
		PHAAEPMJBEJ = FAGMGGJEEDO.PHAAEPMJBEJ;
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI.Clone();
		JIBGBFBLJEB = FAGMGGJEEDO.JIBGBFBLJEB;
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
				IOEEBANCNCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FLBLMOMFOPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KONOAELJELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				AKOBLLEIPPI.AddEntriesFrom(NJLELAOLJLP, HMGPNFJPKEB);
				break;
			case 48u:
				BNGIJKJJHPO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPDHFICFGNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IOEEBANCNCC != 0)
			{
				IOEEBANCNCC = FAGMGGJEEDO.IOEEBANCNCC;
			}
			if (FAGMGGJEEDO.FLBLMOMFOPP != 0)
			{
				FLBLMOMFOPP = FAGMGGJEEDO.FLBLMOMFOPP;
			}
			if (FAGMGGJEEDO.KONOAELJELG != 0)
			{
				KONOAELJELG = FAGMGGJEEDO.KONOAELJELG;
			}
			AKOBLLEIPPI.Add(FAGMGGJEEDO.AKOBLLEIPPI);
			if (FAGMGGJEEDO.BNGIJKJJHPO != 0)
			{
				BNGIJKJJHPO = FAGMGGJEEDO.BNGIJKJJHPO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPDHFICFGNK);
	}

	[DebuggerNonUserCode]
	public bool Equals(NPDHFICFGNK FAGMGGJEEDO)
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
		if (IOEEBANCNCC != FAGMGGJEEDO.IOEEBANCNCC)
		{
			return false;
		}
		if (FLBLMOMFOPP != FAGMGGJEEDO.FLBLMOMFOPP)
		{
			return false;
		}
		if (KONOAELJELG != FAGMGGJEEDO.KONOAELJELG)
		{
			return false;
		}
		if (!MBDABOECGJH.Equals(FAGMGGJEEDO.MBDABOECGJH))
		{
			return false;
		}
		if (BNGIJKJJHPO != FAGMGGJEEDO.BNGIJKJJHPO)
		{
			return false;
		}
		return true;
	}
}
