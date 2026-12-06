using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPJHNPIMKKL : FNJFJGIKAEC, IMessage<NPJHNPIMKKL>, IMessage, IEquatable<NPJHNPIMKKL>, IDeepCloneable<NPJHNPIMKKL>
{
	private static readonly MessageParser<NPJHNPIMKKL> MMNJJHHIGGP = new MessageParser<NPJHNPIMKKL>(() => new NPJHNPIMKKL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OHANCGINIIJ = 2;

	private uint ECEDMPNIKGA;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int MEDDMNFNBLL = 4;

	private static readonly MapField<uint, uint>.Codec EACKAKFADCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MLGHOGICOOO = new MapField<uint, uint>();

	public const int BBDJJICJJPA = 5;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 7;

	private uint LJECEHADFGE;

	[DebuggerNonUserCode]
	public static MessageParser<NPJHNPIMKKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CollectionActivityKeyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HMMNLNCAAOB
	{
		get
		{
			return ECEDMPNIKGA;
		}
		set
		{
			ECEDMPNIKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> OFFCOJPKHLJ => MLGHOGICOOO;

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IOCFGHHEOEM => HMMNLNCAAOB;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public MapField<uint, uint> NHPBKDNBKGD => OFFCOJPKHLJ;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HMMNLNCAAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMMNLNCAAOB);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		MLGHOGICOOO.WriteTo(PIDKCNDGKEF, EACKAKFADCE);
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NPJHNPIMKKL(NPJHNPIMKKL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECEDMPNIKGA = FAGMGGJEEDO.ECEDMPNIKGA;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		MLGHOGICOOO = FAGMGGJEEDO.MLGHOGICOOO.Clone();
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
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
				HMMNLNCAAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 34u:
				MLGHOGICOOO.AddEntriesFrom(NJLELAOLJLP, EACKAKFADCE);
				break;
			case 40u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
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
		if (HMMNLNCAAOB != 0)
		{
			num ^= HMMNLNCAAOB.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		num ^= OFFCOJPKHLJ.GetHashCode();
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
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
		if (HMMNLNCAAOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMMNLNCAAOB);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		num += MLGHOGICOOO.CalculateSize(EACKAKFADCE);
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPJHNPIMKKL);
	}

	[DebuggerNonUserCode]
	public NPJHNPIMKKL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPJHNPIMKKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HMMNLNCAAOB != 0)
			{
				HMMNLNCAAOB = FAGMGGJEEDO.HMMNLNCAAOB;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			MLGHOGICOOO.Add(FAGMGGJEEDO.MLGHOGICOOO);
			if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
			{
				CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
			}
			if (FAGMGGJEEDO.JANBCAGKDBA != 0)
			{
				JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
			}
			if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
			{
				OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NPJHNPIMKKL FAGMGGJEEDO)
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
		if (HMMNLNCAAOB != FAGMGGJEEDO.HMMNLNCAAOB)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!OFFCOJPKHLJ.Equals(FAGMGGJEEDO.OFFCOJPKHLJ))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NPJHNPIMKKL Clone()
	{
		return new NPJHNPIMKKL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
