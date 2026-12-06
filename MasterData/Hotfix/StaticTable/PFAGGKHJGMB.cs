using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFAGGKHJGMB : FNJFJGIKAEC, IMessage<PFAGGKHJGMB>, IMessage, IEquatable<PFAGGKHJGMB>, IDeepCloneable<PFAGGKHJGMB>
{
	private static readonly MessageParser<PFAGGKHJGMB> MMNJJHHIGGP = new MessageParser<PFAGGKHJGMB>(() => new PFAGGKHJGMB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int GCFBBNOGLPI = 3;

	private static readonly MapField<uint, uint>.Codec EINHIBDJLDG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> JBMKGLPNAKL = new MapField<uint, uint>();

	public const int FOPOOENBAEK = 4;

	private string AACDKHAEIKA = "";

	[DebuggerNonUserCode]
	public static MessageParser<PFAGGKHJGMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AdvancedTrainingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ILBEEHNNNKN => JBMKGLPNAKL;

	[DebuggerNonUserCode]
	public string OPNJFIJKAFC
	{
		get
		{
			return AACDKHAEIKA;
		}
		set
		{
			AACDKHAEIKA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public MapField<uint, uint> BPHJIOAFPFO => ILBEEHNNNKN;

	public string EIOKNAGGIKB => OPNJFIJKAFC;

	[DebuggerNonUserCode]
	public void MergeFrom(PFAGGKHJGMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			JBMKGLPNAKL.Add(FAGMGGJEEDO.JBMKGLPNAKL);
			if (FAGMGGJEEDO.OPNJFIJKAFC.Length != 0)
			{
				OPNJFIJKAFC = FAGMGGJEEDO.OPNJFIJKAFC;
			}
		}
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JBMKGLPNAKL.AddEntriesFrom(NJLELAOLJLP, EINHIBDJLDG);
				break;
			case 34u:
				OPNJFIJKAFC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= ILBEEHNNNKN.GetHashCode();
		if (OPNJFIJKAFC.Length != 0)
		{
			num ^= OPNJFIJKAFC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PFAGGKHJGMB Clone()
	{
		return new PFAGGKHJGMB(this);
	}

	[DebuggerNonUserCode]
	public PFAGGKHJGMB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFAGGKHJGMB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		JBMKGLPNAKL.WriteTo(PIDKCNDGKEF, EINHIBDJLDG);
		if (OPNJFIJKAFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OPNJFIJKAFC);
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
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += JBMKGLPNAKL.CalculateSize(EINHIBDJLDG);
		if (OPNJFIJKAFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPNJFIJKAFC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PFAGGKHJGMB FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!ILBEEHNNNKN.Equals(FAGMGGJEEDO.ILBEEHNNNKN))
		{
			return false;
		}
		if (OPNJFIJKAFC != FAGMGGJEEDO.OPNJFIJKAFC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PFAGGKHJGMB(PFAGGKHJGMB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JBMKGLPNAKL = FAGMGGJEEDO.JBMKGLPNAKL.Clone();
		AACDKHAEIKA = FAGMGGJEEDO.AACDKHAEIKA;
	}
}
