using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKACDEAPLHP : FNJFJGIKAEC, IMessage<IKACDEAPLHP>, IMessage, IEquatable<IKACDEAPLHP>, IDeepCloneable<IKACDEAPLHP>
{
	private static readonly MessageParser<IKACDEAPLHP> MMNJJHHIGGP = new MessageParser<IKACDEAPLHP>(() => new IKACDEAPLHP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int CBDOLPMDMBL = 3;

	private static readonly FieldCodec<uint> IAFPABLIJAL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FDMGNBGPNKB = new RepeatedField<uint>();

	public const int JPINMEHJGPM = 4;

	private uint CGCOKGCHIBK;

	public const int MHEGMEFJIHE = 5;

	private JPKBLHJDOAI NKMLKEPJONH;

	[DebuggerNonUserCode]
	public static MessageParser<IKACDEAPLHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanAbilityReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	public uint GNDNFOOIMFD
	{
		get
		{
			return CGCOKGCHIBK;
		}
		set
		{
			CGCOKGCHIBK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AGLFKHJIKLJ
	{
		get
		{
			return NKMLKEPJONH;
		}
		set
		{
			NKMLKEPJONH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public RepeatedField<uint> AIGDKNCFJMJ => LNACJKKBFCK;

	public uint KIAJINHPELL => GNDNFOOIMFD;

	public JPKBLHJDOAI IPKLIIIABPE => AGLFKHJIKLJ;

	[DebuggerNonUserCode]
	public void MergeFrom(IKACDEAPLHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
		if (FAGMGGJEEDO.GNDNFOOIMFD != 0)
		{
			GNDNFOOIMFD = FAGMGGJEEDO.GNDNFOOIMFD;
		}
		if (FAGMGGJEEDO.NKMLKEPJONH != null)
		{
			if (NKMLKEPJONH == null)
			{
				NKMLKEPJONH = new JPKBLHJDOAI();
			}
			AGLFKHJIKLJ.MergeFrom(FAGMGGJEEDO.AGLFKHJIKLJ);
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
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		FDMGNBGPNKB.WriteTo(PIDKCNDGKEF, IAFPABLIJAL);
		if (GNDNFOOIMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GNDNFOOIMFD);
		}
		if (NKMLKEPJONH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(AGLFKHJIKLJ);
		}
	}

	[DebuggerNonUserCode]
	public IKACDEAPLHP(IKACDEAPLHP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		CGCOKGCHIBK = FAGMGGJEEDO.CGCOKGCHIBK;
		AGLFKHJIKLJ = ((FAGMGGJEEDO.NKMLKEPJONH != null) ? FAGMGGJEEDO.AGLFKHJIKLJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKACDEAPLHP);
	}

	[DebuggerNonUserCode]
	public bool Equals(IKACDEAPLHP FAGMGGJEEDO)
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
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (GNDNFOOIMFD != FAGMGGJEEDO.GNDNFOOIMFD)
		{
			return false;
		}
		if (!object.Equals(AGLFKHJIKLJ, FAGMGGJEEDO.AGLFKHJIKLJ))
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
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		if (GNDNFOOIMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNDNFOOIMFD);
		}
		if (NKMLKEPJONH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AGLFKHJIKLJ);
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FDMGNBGPNKB.AddEntriesFrom(NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 32u:
				GNDNFOOIMFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (NKMLKEPJONH == null)
				{
					NKMLKEPJONH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NKMLKEPJONH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IKACDEAPLHP()
	{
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		num ^= FDMGNBGPNKB.GetHashCode();
		if (GNDNFOOIMFD != 0)
		{
			num ^= GNDNFOOIMFD.GetHashCode();
		}
		if (NKMLKEPJONH != null)
		{
			num ^= AGLFKHJIKLJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IKACDEAPLHP Clone()
	{
		return new IKACDEAPLHP(this);
	}
}
