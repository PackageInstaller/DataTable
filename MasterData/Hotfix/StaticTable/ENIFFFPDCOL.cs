using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENIFFFPDCOL : FNJFJGIKAEC, IMessage<ENIFFFPDCOL>, IMessage, IEquatable<ENIFFFPDCOL>, IDeepCloneable<ENIFFFPDCOL>
{
	private static readonly MessageParser<ENIFFFPDCOL> MMNJJHHIGGP = new MessageParser<ENIFFFPDCOL>(() => new ENIFFFPDCOL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int ENKEAJJFBOI = 3;

	private string LMEHGECIPPP = "";

	public const int HAIGMMGKAHM = 4;

	private static readonly MapField<uint, uint>.Codec EBLNDEOHOIN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> JGBEHFBHDAN = new MapField<uint, uint>();

	public const int FHLIGJPDFAD = 5;

	private static readonly MapField<uint, uint>.Codec MLDECNAJJJD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> OHPCFHFLNHD = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ENIFFFPDCOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NMoodLikeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FLFGAHAHPKA => JGBEHFBHDAN;

	[DebuggerNonUserCode]
	public MapField<uint, uint> NHBHFOAGLHM => OHPCFHFLNHD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public MapField<uint, uint> ONJOFPPIENG => FLFGAHAHPKA;

	public MapField<uint, uint> FOIPLGMCLKN => NHBHFOAGLHM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENIFFFPDCOL);
	}

	[DebuggerNonUserCode]
	public ENIFFFPDCOL Clone()
	{
		return new ENIFFFPDCOL(this);
	}

	[DebuggerNonUserCode]
	public ENIFFFPDCOL(ENIFFFPDCOL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		JGBEHFBHDAN = FAGMGGJEEDO.JGBEHFBHDAN.Clone();
		OHPCFHFLNHD = FAGMGGJEEDO.OHPCFHFLNHD.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		num += JGBEHFBHDAN.CalculateSize(EBLNDEOHOIN);
		return num + OHPCFHFLNHD.CalculateSize(MLDECNAJJJD);
	}

	[DebuggerNonUserCode]
	public ENIFFFPDCOL()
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		JGBEHFBHDAN.WriteTo(PIDKCNDGKEF, EBLNDEOHOIN);
		OHPCFHFLNHD.WriteTo(PIDKCNDGKEF, MLDECNAJJJD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ENIFFFPDCOL FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (!FLFGAHAHPKA.Equals(FAGMGGJEEDO.FLFGAHAHPKA))
		{
			return false;
		}
		if (!NHBHFOAGLHM.Equals(FAGMGGJEEDO.NHBHFOAGLHM))
		{
			return false;
		}
		return true;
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
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				JGBEHFBHDAN.AddEntriesFrom(NJLELAOLJLP, EBLNDEOHOIN);
				break;
			case 42u:
				OHPCFHFLNHD.AddEntriesFrom(NJLELAOLJLP, MLDECNAJJJD);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		num ^= FLFGAHAHPKA.GetHashCode();
		return num ^ NHBHFOAGLHM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENIFFFPDCOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			JGBEHFBHDAN.Add(FAGMGGJEEDO.JGBEHFBHDAN);
			OHPCFHFLNHD.Add(FAGMGGJEEDO.OHPCFHFLNHD);
		}
	}
}
