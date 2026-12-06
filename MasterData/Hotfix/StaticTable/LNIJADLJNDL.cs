using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNIJADLJNDL : FNJFJGIKAEC, IMessage<LNIJADLJNDL>, IMessage, IEquatable<LNIJADLJNDL>, IDeepCloneable<LNIJADLJNDL>
{
	private static readonly MessageParser<LNIJADLJNDL> MMNJJHHIGGP = new MessageParser<LNIJADLJNDL>(() => new LNIJADLJNDL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NCHIDMJEGAF = 2;

	private static readonly FieldCodec<uint> CPBFNOLAJOJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KBLNGEKOIEI = new RepeatedField<uint>();

	public const int EBLDFPHBAEP = 3;

	private JPKBLHJDOAI ILENGJBPFIA;

	[DebuggerNonUserCode]
	public static MessageParser<LNIJADLJNDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> DMBKKKNJHJG => KBLNGEKOIEI;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EDBPMPJLBPE
	{
		get
		{
			return ILENGJBPFIA;
		}
		set
		{
			ILENGJBPFIA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> NMCLPAKMMLC => DMBKKKNJHJG;

	public JPKBLHJDOAI HDDBIGLKIGL => EDBPMPJLBPE;

	[DebuggerNonUserCode]
	public void MergeFrom(LNIJADLJNDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		KBLNGEKOIEI.Add(FAGMGGJEEDO.KBLNGEKOIEI);
		if (FAGMGGJEEDO.ILENGJBPFIA != null)
		{
			if (ILENGJBPFIA == null)
			{
				ILENGJBPFIA = new JPKBLHJDOAI();
			}
			EDBPMPJLBPE.MergeFrom(FAGMGGJEEDO.EDBPMPJLBPE);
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
		num += KBLNGEKOIEI.CalculateSize(CPBFNOLAJOJ);
		if (ILENGJBPFIA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EDBPMPJLBPE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LNIJADLJNDL(LNIJADLJNDL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KBLNGEKOIEI = FAGMGGJEEDO.KBLNGEKOIEI.Clone();
		EDBPMPJLBPE = ((FAGMGGJEEDO.ILENGJBPFIA != null) ? FAGMGGJEEDO.EDBPMPJLBPE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public LNIJADLJNDL()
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
		KBLNGEKOIEI.WriteTo(PIDKCNDGKEF, CPBFNOLAJOJ);
		if (ILENGJBPFIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EDBPMPJLBPE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LNIJADLJNDL FAGMGGJEEDO)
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
		if (!KBLNGEKOIEI.Equals(FAGMGGJEEDO.KBLNGEKOIEI))
		{
			return false;
		}
		if (!object.Equals(EDBPMPJLBPE, FAGMGGJEEDO.EDBPMPJLBPE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNIJADLJNDL);
	}

	[DebuggerNonUserCode]
	public LNIJADLJNDL Clone()
	{
		return new LNIJADLJNDL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= KBLNGEKOIEI.GetHashCode();
		if (ILENGJBPFIA != null)
		{
			num ^= EDBPMPJLBPE.GetHashCode();
		}
		return num;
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
			case 18u:
				KBLNGEKOIEI.AddEntriesFrom(NJLELAOLJLP, CPBFNOLAJOJ);
				break;
			case 26u:
				if (ILENGJBPFIA == null)
				{
					ILENGJBPFIA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILENGJBPFIA);
				break;
			}
		}
	}
}
