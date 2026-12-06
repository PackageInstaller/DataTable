using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BAENDFGEOBE : FNJFJGIKAEC, IMessage<BAENDFGEOBE>, IMessage, IEquatable<BAENDFGEOBE>, IDeepCloneable<BAENDFGEOBE>
{
	private static readonly MessageParser<BAENDFGEOBE> MMNJJHHIGGP = new MessageParser<BAENDFGEOBE>(() => new BAENDFGEOBE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int FNODKMEILHA = 3;

	private uint NMCEODOLEKK;

	public const int MGOBGABJPAH = 4;

	private uint ECDFHGINCPC;

	public const int OGABDJGGHPO = 5;

	private static readonly MapField<uint, uint>.Codec BOEAHLEJJGJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> DCGNBMJNAKL = new MapField<uint, uint>();

	public const int CALLOGMEJAD = 6;

	private uint CJEEPMBNOJK;

	[DebuggerNonUserCode]
	public static MessageParser<BAENDFGEOBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2GradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JODEHDHNCBK
	{
		get
		{
			return NMCEODOLEKK;
		}
		set
		{
			NMCEODOLEKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DABNOEPPGIB => DCGNBMJNAKL;

	[DebuggerNonUserCode]
	public uint FJCKNDEFDKB
	{
		get
		{
			return CJEEPMBNOJK;
		}
		set
		{
			CJEEPMBNOJK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint OCEIMFDPMDO => JODEHDHNCBK;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public MapField<uint, uint> OHDGDCALNGB => DABNOEPPGIB;

	public uint IDJOLHPECMD => FJCKNDEFDKB;

	[DebuggerNonUserCode]
	public void MergeFrom(BAENDFGEOBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.JODEHDHNCBK != 0)
			{
				JODEHDHNCBK = FAGMGGJEEDO.JODEHDHNCBK;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			DCGNBMJNAKL.Add(FAGMGGJEEDO.DCGNBMJNAKL);
			if (FAGMGGJEEDO.FJCKNDEFDKB != 0)
			{
				FJCKNDEFDKB = FAGMGGJEEDO.FJCKNDEFDKB;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BAENDFGEOBE FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (JODEHDHNCBK != FAGMGGJEEDO.JODEHDHNCBK)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!DABNOEPPGIB.Equals(FAGMGGJEEDO.DABNOEPPGIB))
		{
			return false;
		}
		if (FJCKNDEFDKB != FAGMGGJEEDO.FJCKNDEFDKB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BAENDFGEOBE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (JODEHDHNCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JODEHDHNCBK);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		DCGNBMJNAKL.WriteTo(PIDKCNDGKEF, BOEAHLEJJGJ);
		if (FJCKNDEFDKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FJCKNDEFDKB);
		}
	}

	[DebuggerNonUserCode]
	public BAENDFGEOBE Clone()
	{
		return new BAENDFGEOBE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (JODEHDHNCBK != 0)
		{
			num ^= JODEHDHNCBK.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		num ^= DABNOEPPGIB.GetHashCode();
		if (FJCKNDEFDKB != 0)
		{
			num ^= FJCKNDEFDKB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (JODEHDHNCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODEHDHNCBK);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		num += DCGNBMJNAKL.CalculateSize(BOEAHLEJJGJ);
		if (FJCKNDEFDKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJCKNDEFDKB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAENDFGEOBE);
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JODEHDHNCBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DCGNBMJNAKL.AddEntriesFrom(NJLELAOLJLP, BOEAHLEJJGJ);
				break;
			case 48u:
				FJCKNDEFDKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BAENDFGEOBE(BAENDFGEOBE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		NMCEODOLEKK = FAGMGGJEEDO.NMCEODOLEKK;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		DCGNBMJNAKL = FAGMGGJEEDO.DCGNBMJNAKL.Clone();
		CJEEPMBNOJK = FAGMGGJEEDO.CJEEPMBNOJK;
	}
}
