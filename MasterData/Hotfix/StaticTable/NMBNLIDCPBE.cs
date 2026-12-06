using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMBNLIDCPBE : FNJFJGIKAEC, IMessage<NMBNLIDCPBE>, IMessage, IEquatable<NMBNLIDCPBE>, IDeepCloneable<NMBNLIDCPBE>
{
	private static readonly MessageParser<NMBNLIDCPBE> MMNJJHHIGGP = new MessageParser<NMBNLIDCPBE>(() => new NMBNLIDCPBE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BDCAHBFMHFC = 2;

	private static readonly FieldCodec<uint> OJPMBLEKLLG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BJJHMLENIPI = new RepeatedField<uint>();

	public const int ELDLHOCOCAB = 3;

	private JPKBLHJDOAI JGMLIMGLJBB;

	[DebuggerNonUserCode]
	public static MessageParser<NMBNLIDCPBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardSpBuffTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> OBADNIKPGMD => BJJHMLENIPI;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OAHPOCMEFNJ
	{
		get
		{
			return JGMLIMGLJBB;
		}
		set
		{
			JGMLIMGLJBB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> BNGPICBAHID => OBADNIKPGMD;

	public JPKBLHJDOAI MDMJEMNCHLL => OAHPOCMEFNJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMBNLIDCPBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		BJJHMLENIPI.Add(FAGMGGJEEDO.BJJHMLENIPI);
		if (FAGMGGJEEDO.JGMLIMGLJBB != null)
		{
			if (JGMLIMGLJBB == null)
			{
				JGMLIMGLJBB = new JPKBLHJDOAI();
			}
			OAHPOCMEFNJ.MergeFrom(FAGMGGJEEDO.OAHPOCMEFNJ);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMBNLIDCPBE);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NMBNLIDCPBE Clone()
	{
		return new NMBNLIDCPBE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		BJJHMLENIPI.WriteTo(PIDKCNDGKEF, OJPMBLEKLLG);
		if (JGMLIMGLJBB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OAHPOCMEFNJ);
		}
	}

	[DebuggerNonUserCode]
	public NMBNLIDCPBE(NMBNLIDCPBE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BJJHMLENIPI = FAGMGGJEEDO.BJJHMLENIPI.Clone();
		OAHPOCMEFNJ = ((FAGMGGJEEDO.JGMLIMGLJBB != null) ? FAGMGGJEEDO.OAHPOCMEFNJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= BJJHMLENIPI.GetHashCode();
		if (JGMLIMGLJBB != null)
		{
			num ^= OAHPOCMEFNJ.GetHashCode();
		}
		return num;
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
				BJJHMLENIPI.AddEntriesFrom(NJLELAOLJLP, OJPMBLEKLLG);
				break;
			case 26u:
				if (JGMLIMGLJBB == null)
				{
					JGMLIMGLJBB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JGMLIMGLJBB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NMBNLIDCPBE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NMBNLIDCPBE FAGMGGJEEDO)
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
		if (!BJJHMLENIPI.Equals(FAGMGGJEEDO.BJJHMLENIPI))
		{
			return false;
		}
		if (!object.Equals(OAHPOCMEFNJ, FAGMGGJEEDO.OAHPOCMEFNJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += BJJHMLENIPI.CalculateSize(OJPMBLEKLLG);
		if (JGMLIMGLJBB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OAHPOCMEFNJ);
		}
		return num;
	}
}
