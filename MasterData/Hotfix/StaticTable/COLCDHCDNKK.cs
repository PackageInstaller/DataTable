using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class COLCDHCDNKK : FNJFJGIKAEC, IMessage<COLCDHCDNKK>, IMessage, IEquatable<COLCDHCDNKK>, IDeepCloneable<COLCDHCDNKK>
{
	private static readonly MessageParser<COLCDHCDNKK> MMNJJHHIGGP = new MessageParser<COLCDHCDNKK>(() => new COLCDHCDNKK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private string CBEDEOEGADN = "";

	public const int MBKDANLEPDK = 3;

	private int GCMIOPOCHGH;

	public const int OBAHMHIKDID = 4;

	private string MJDKGEBGAPL = "";

	public const int GNMJBMFAHGE = 5;

	private string OMILKGLFJFN = "";

	public const int ICPENDEDMHE = 6;

	private static readonly MapField<uint, uint>.Codec DMACDNGMFDE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LCAMFIGIKJC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<COLCDHCDNKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string EHKHPBBHPOC
	{
		get
		{
			return MJDKGEBGAPL;
		}
		set
		{
			MJDKGEBGAPL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPNMHBHEHGM
	{
		get
		{
			return OMILKGLFJFN;
		}
		set
		{
			OMILKGLFJFN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LNGFOILBKBF => LCAMFIGIKJC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FGEANDDHBBM => GOLAOIABNFD;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public string JAEAJPOPOIN => EHKHPBBHPOC;

	public string MIPEEHACPHH => GPNMHBHEHGM;

	public MapField<uint, uint> BNKDJMAFDAG => LNGFOILBKBF;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COLCDHCDNKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GOLAOIABNFD.Length != 0)
			{
				GOLAOIABNFD = FAGMGGJEEDO.GOLAOIABNFD;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.EHKHPBBHPOC.Length != 0)
			{
				EHKHPBBHPOC = FAGMGGJEEDO.EHKHPBBHPOC;
			}
			if (FAGMGGJEEDO.GPNMHBHEHGM.Length != 0)
			{
				GPNMHBHEHGM = FAGMGGJEEDO.GPNMHBHEHGM;
			}
			LCAMFIGIKJC.Add(FAGMGGJEEDO.LCAMFIGIKJC);
		}
	}

	[DebuggerNonUserCode]
	public COLCDHCDNKK(COLCDHCDNKK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBEDEOEGADN = FAGMGGJEEDO.CBEDEOEGADN;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MJDKGEBGAPL = FAGMGGJEEDO.MJDKGEBGAPL;
		OMILKGLFJFN = FAGMGGJEEDO.OMILKGLFJFN;
		LCAMFIGIKJC = FAGMGGJEEDO.LCAMFIGIKJC.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(COLCDHCDNKK FAGMGGJEEDO)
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
		if (GOLAOIABNFD != FAGMGGJEEDO.GOLAOIABNFD)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (EHKHPBBHPOC != FAGMGGJEEDO.EHKHPBBHPOC)
		{
			return false;
		}
		if (GPNMHBHEHGM != FAGMGGJEEDO.GPNMHBHEHGM)
		{
			return false;
		}
		if (!LNGFOILBKBF.Equals(FAGMGGJEEDO.LNGFOILBKBF))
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GOLAOIABNFD.Length != 0)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EHKHPBBHPOC.Length != 0)
		{
			num ^= EHKHPBBHPOC.GetHashCode();
		}
		if (GPNMHBHEHGM.Length != 0)
		{
			num ^= GPNMHBHEHGM.GetHashCode();
		}
		return num ^ LNGFOILBKBF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COLCDHCDNKK);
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
				GOLAOIABNFD = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				EHKHPBBHPOC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GPNMHBHEHGM = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LCAMFIGIKJC.AddEntriesFrom(NJLELAOLJLP, DMACDNGMFDE);
				break;
			}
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
		if (GOLAOIABNFD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GOLAOIABNFD);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (EHKHPBBHPOC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EHKHPBBHPOC);
		}
		if (GPNMHBHEHGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPNMHBHEHGM);
		}
		LCAMFIGIKJC.WriteTo(PIDKCNDGKEF, DMACDNGMFDE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GOLAOIABNFD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOLAOIABNFD);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (EHKHPBBHPOC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EHKHPBBHPOC);
		}
		if (GPNMHBHEHGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPNMHBHEHGM);
		}
		return num + LCAMFIGIKJC.CalculateSize(DMACDNGMFDE);
	}

	[DebuggerNonUserCode]
	public COLCDHCDNKK Clone()
	{
		return new COLCDHCDNKK(this);
	}

	[DebuggerNonUserCode]
	public COLCDHCDNKK()
	{
	}
}
