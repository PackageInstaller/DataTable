using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICAJMGNMKJN : FNJFJGIKAEC, IMessage<ICAJMGNMKJN>, IMessage, IEquatable<ICAJMGNMKJN>, IDeepCloneable<ICAJMGNMKJN>
{
	private static readonly MessageParser<ICAJMGNMKJN> MMNJJHHIGGP = new MessageParser<ICAJMGNMKJN>(() => new ICAJMGNMKJN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JBOAAKICHHC = 2;

	private uint GFOEDIPLPOD;

	public const int JIPKMOOAOPB = 3;

	private uint GGCIBDAEKCH;

	public const int LGLMPPALLKN = 4;

	private uint NMNEGBFBIPN;

	public const int OJMBHLDHCFC = 5;

	private static readonly MapField<uint, uint>.Codec BDJNNEPKCFN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> FIFDOKFIGIL = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ICAJMGNMKJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CModeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFPDJICIOPC
	{
		get
		{
			return GFOEDIPLPOD;
		}
		set
		{
			GFOEDIPLPOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LGHLKBGPDAH
	{
		get
		{
			return GGCIBDAEKCH;
		}
		set
		{
			GGCIBDAEKCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMGEIKMAPIH
	{
		get
		{
			return NMNEGBFBIPN;
		}
		set
		{
			NMNEGBFBIPN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MEFBFPJMONL => FIFDOKFIGIL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DNDPDELONBG => FFPDJICIOPC;

	public uint BHAAPNHAABJ => LGHLKBGPDAH;

	public uint BOABLAAEMOB => AMGEIKMAPIH;

	public MapField<uint, uint> ANANNIOHELO => MEFBFPJMONL;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ICAJMGNMKJN(ICAJMGNMKJN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GFOEDIPLPOD = FAGMGGJEEDO.GFOEDIPLPOD;
		GGCIBDAEKCH = FAGMGGJEEDO.GGCIBDAEKCH;
		NMNEGBFBIPN = FAGMGGJEEDO.NMNEGBFBIPN;
		FIFDOKFIGIL = FAGMGGJEEDO.FIFDOKFIGIL.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ICAJMGNMKJN FAGMGGJEEDO)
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
		if (FFPDJICIOPC != FAGMGGJEEDO.FFPDJICIOPC)
		{
			return false;
		}
		if (LGHLKBGPDAH != FAGMGGJEEDO.LGHLKBGPDAH)
		{
			return false;
		}
		if (AMGEIKMAPIH != FAGMGGJEEDO.AMGEIKMAPIH)
		{
			return false;
		}
		if (!MEFBFPJMONL.Equals(FAGMGGJEEDO.MEFBFPJMONL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FFPDJICIOPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFPDJICIOPC);
		}
		if (LGHLKBGPDAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LGHLKBGPDAH);
		}
		if (AMGEIKMAPIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AMGEIKMAPIH);
		}
		FIFDOKFIGIL.WriteTo(PIDKCNDGKEF, BDJNNEPKCFN);
	}

	[DebuggerNonUserCode]
	public ICAJMGNMKJN Clone()
	{
		return new ICAJMGNMKJN(this);
	}

	[DebuggerNonUserCode]
	public ICAJMGNMKJN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICAJMGNMKJN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFPDJICIOPC != 0)
		{
			num ^= FFPDJICIOPC.GetHashCode();
		}
		if (LGHLKBGPDAH != 0)
		{
			num ^= LGHLKBGPDAH.GetHashCode();
		}
		if (AMGEIKMAPIH != 0)
		{
			num ^= AMGEIKMAPIH.GetHashCode();
		}
		return num ^ MEFBFPJMONL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICAJMGNMKJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FFPDJICIOPC != 0)
			{
				FFPDJICIOPC = FAGMGGJEEDO.FFPDJICIOPC;
			}
			if (FAGMGGJEEDO.LGHLKBGPDAH != 0)
			{
				LGHLKBGPDAH = FAGMGGJEEDO.LGHLKBGPDAH;
			}
			if (FAGMGGJEEDO.AMGEIKMAPIH != 0)
			{
				AMGEIKMAPIH = FAGMGGJEEDO.AMGEIKMAPIH;
			}
			FIFDOKFIGIL.Add(FAGMGGJEEDO.FIFDOKFIGIL);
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
		if (FFPDJICIOPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFPDJICIOPC);
		}
		if (LGHLKBGPDAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGHLKBGPDAH);
		}
		if (AMGEIKMAPIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMGEIKMAPIH);
		}
		return num + FIFDOKFIGIL.CalculateSize(BDJNNEPKCFN);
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
				FFPDJICIOPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LGHLKBGPDAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AMGEIKMAPIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				FIFDOKFIGIL.AddEntriesFrom(NJLELAOLJLP, BDJNNEPKCFN);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
