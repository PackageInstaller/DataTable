using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJMJDLIJMJC : FNJFJGIKAEC, IMessage<JJMJDLIJMJC>, IMessage, IEquatable<JJMJDLIJMJC>, IDeepCloneable<JJMJDLIJMJC>
{
	private static readonly MessageParser<JJMJDLIJMJC> MMNJJHHIGGP = new MessageParser<JJMJDLIJMJC>(() => new JJMJDLIJMJC());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int PHKGHMFPEEM = 2;

	private static readonly MapField<uint, uint>.Codec KGKNGBIAMGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> MLHPHILFCEO = new MapField<uint, uint>();

	public const int PEBINONLHBO = 3;

	private static readonly MapField<uint, uint>.Codec ACFOFMPLOAI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> BLBOOKCMHOH = new MapField<uint, uint>();

	public const int JGHNCAENDJA = 4;

	private uint GNLBJEIKPDL;

	public const int ILGHKBCFFAL = 5;

	private uint LGLJPCOLLHK;

	public const int OOJCHEGDCBP = 6;

	private uint JIHKGNAPBIK;

	[DebuggerNonUserCode]
	public static MessageParser<JJMJDLIJMJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomMaterialReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	public MapField<uint, uint> FMLGIHBEIEM => MLHPHILFCEO;

	[DebuggerNonUserCode]
	public MapField<uint, uint> BJMHHGODAAL => BLBOOKCMHOH;

	[DebuggerNonUserCode]
	public uint LLCKNPPKNJJ
	{
		get
		{
			return GNLBJEIKPDL;
		}
		set
		{
			GNLBJEIKPDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLGJNHJCIKC
	{
		get
		{
			return LGLJPCOLLHK;
		}
		set
		{
			LGLJPCOLLHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDPOOOOAJOF
	{
		get
		{
			return JIHKGNAPBIK;
		}
		set
		{
			JIHKGNAPBIK = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public MapField<uint, uint> GFAMPENMKMP => FMLGIHBEIEM;

	public MapField<uint, uint> KFEMBPGMFIB => BJMHHGODAAL;

	public uint JDDCEJJMMMN => LLCKNPPKNJJ;

	public uint NODGLGGHLEG => PLGJNHJCIKC;

	public uint NMHKBPMAPFN => DDPOOOOAJOF;

	[DebuggerNonUserCode]
	public JJMJDLIJMJC Clone()
	{
		return new JJMJDLIJMJC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJMJDLIJMJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!FMLGIHBEIEM.Equals(FAGMGGJEEDO.FMLGIHBEIEM))
		{
			return false;
		}
		if (!BJMHHGODAAL.Equals(FAGMGGJEEDO.BJMHHGODAAL))
		{
			return false;
		}
		if (LLCKNPPKNJJ != FAGMGGJEEDO.LLCKNPPKNJJ)
		{
			return false;
		}
		if (PLGJNHJCIKC != FAGMGGJEEDO.PLGJNHJCIKC)
		{
			return false;
		}
		if (DDPOOOOAJOF != FAGMGGJEEDO.DDPOOOOAJOF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		num += MLHPHILFCEO.CalculateSize(KGKNGBIAMGK);
		num += BLBOOKCMHOH.CalculateSize(ACFOFMPLOAI);
		if (LLCKNPPKNJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLCKNPPKNJJ);
		}
		if (PLGJNHJCIKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLGJNHJCIKC);
		}
		if (DDPOOOOAJOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDPOOOOAJOF);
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MLHPHILFCEO.AddEntriesFrom(NJLELAOLJLP, KGKNGBIAMGK);
				break;
			case 26u:
				BLBOOKCMHOH.AddEntriesFrom(NJLELAOLJLP, ACFOFMPLOAI);
				break;
			case 32u:
				LLCKNPPKNJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PLGJNHJCIKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				DDPOOOOAJOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJMJDLIJMJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			MLHPHILFCEO.Add(FAGMGGJEEDO.MLHPHILFCEO);
			BLBOOKCMHOH.Add(FAGMGGJEEDO.BLBOOKCMHOH);
			if (FAGMGGJEEDO.LLCKNPPKNJJ != 0)
			{
				LLCKNPPKNJJ = FAGMGGJEEDO.LLCKNPPKNJJ;
			}
			if (FAGMGGJEEDO.PLGJNHJCIKC != 0)
			{
				PLGJNHJCIKC = FAGMGGJEEDO.PLGJNHJCIKC;
			}
			if (FAGMGGJEEDO.DDPOOOOAJOF != 0)
			{
				DDPOOOOAJOF = FAGMGGJEEDO.DDPOOOOAJOF;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		num ^= FMLGIHBEIEM.GetHashCode();
		num ^= BJMHHGODAAL.GetHashCode();
		if (LLCKNPPKNJJ != 0)
		{
			num ^= LLCKNPPKNJJ.GetHashCode();
		}
		if (PLGJNHJCIKC != 0)
		{
			num ^= PLGJNHJCIKC.GetHashCode();
		}
		if (DDPOOOOAJOF != 0)
		{
			num ^= DDPOOOOAJOF.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		MLHPHILFCEO.WriteTo(PIDKCNDGKEF, KGKNGBIAMGK);
		BLBOOKCMHOH.WriteTo(PIDKCNDGKEF, ACFOFMPLOAI);
		if (LLCKNPPKNJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LLCKNPPKNJJ);
		}
		if (PLGJNHJCIKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PLGJNHJCIKC);
		}
		if (DDPOOOOAJOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DDPOOOOAJOF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJMJDLIJMJC);
	}

	[DebuggerNonUserCode]
	public JJMJDLIJMJC()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JJMJDLIJMJC(JJMJDLIJMJC FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		MLHPHILFCEO = FAGMGGJEEDO.MLHPHILFCEO.Clone();
		BLBOOKCMHOH = FAGMGGJEEDO.BLBOOKCMHOH.Clone();
		GNLBJEIKPDL = FAGMGGJEEDO.GNLBJEIKPDL;
		LGLJPCOLLHK = FAGMGGJEEDO.LGLJPCOLLHK;
		JIHKGNAPBIK = FAGMGGJEEDO.JIHKGNAPBIK;
	}
}
