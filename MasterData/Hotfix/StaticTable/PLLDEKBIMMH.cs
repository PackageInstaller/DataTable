using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLLDEKBIMMH : FNJFJGIKAEC, IMessage<PLLDEKBIMMH>, IMessage, IEquatable<PLLDEKBIMMH>, IDeepCloneable<PLLDEKBIMMH>
{
	private static readonly MessageParser<PLLDEKBIMMH> MMNJJHHIGGP = new MessageParser<PLLDEKBIMMH>(() => new PLLDEKBIMMH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CBDOLPMDMBL = 2;

	private static readonly FieldCodec<uint> IAFPABLIJAL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FDMGNBGPNKB = new RepeatedField<uint>();

	public const int HGDPAEDOMCG = 3;

	private int NPLJLMHKGDE;

	public const int HNPGJLBJCIO = 4;

	private uint FDFLNENFINM;

	public const int BAFJHBFLPMC = 5;

	private uint GBGLHAHNPKL;

	public const int IOMMIPPGIDD = 6;

	private JPKBLHJDOAI AIONAFKDOMG;

	public const int HOODBDIOGLA = 7;

	private uint BBCBJDAKMLP;

	public const int PFODOKGNDOK = 8;

	private uint PJCJCIOALEB;

	public const int OPPODCFLHBH = 9;

	private bool HMJHFHPKFOO;

	[DebuggerNonUserCode]
	public static MessageParser<PLLDEKBIMMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanCardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	public int OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FDGIKCFGPLB
	{
		get
		{
			return FDFLNENFINM;
		}
		set
		{
			FDFLNENFINM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGADLIMGCHG
	{
		get
		{
			return GBGLHAHNPKL;
		}
		set
		{
			GBGLHAHNPKL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KKIIFKJCFOD
	{
		get
		{
			return AIONAFKDOMG;
		}
		set
		{
			AIONAFKDOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBCJFAEHPGF
	{
		get
		{
			return BBCBJDAKMLP;
		}
		set
		{
			BBCBJDAKMLP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJJOFCMILOC
	{
		get
		{
			return PJCJCIOALEB;
		}
		set
		{
			PJCJCIOALEB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AGGONMPMDIE
	{
		get
		{
			return HMJHFHPKFOO;
		}
		set
		{
			HMJHFHPKFOO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> AIGDKNCFJMJ => LNACJKKBFCK;

	public int HKBKMKOIBMD => OIHOGHDOJED;

	public uint LJIKGLFJAPD => FDGIKCFGPLB;

	public uint DLHBPIPIJGK => IGADLIMGCHG;

	public JPKBLHJDOAI IGMCGEOFNFN => KKIIFKJCFOD;

	public uint IHCOGLNNHLB => BBCJFAEHPGF;

	public uint MPAMFOADMDH => PJJOFCMILOC;

	public bool HICFLLCDEKI => AGGONMPMDIE;

	[DebuggerNonUserCode]
	public PLLDEKBIMMH()
	{
	}

	[DebuggerNonUserCode]
	public PLLDEKBIMMH Clone()
	{
		return new PLLDEKBIMMH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
		}
		if (FDGIKCFGPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
		}
		if (IGADLIMGCHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGADLIMGCHG);
		}
		if (AIONAFKDOMG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKIIFKJCFOD);
		}
		if (BBCJFAEHPGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBCJFAEHPGF);
		}
		if (PJJOFCMILOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJJOFCMILOC);
		}
		if (AGGONMPMDIE)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(PLLDEKBIMMH FAGMGGJEEDO)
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
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
		{
			return false;
		}
		if (IGADLIMGCHG != FAGMGGJEEDO.IGADLIMGCHG)
		{
			return false;
		}
		if (!object.Equals(KKIIFKJCFOD, FAGMGGJEEDO.KKIIFKJCFOD))
		{
			return false;
		}
		if (BBCJFAEHPGF != FAGMGGJEEDO.BBCJFAEHPGF)
		{
			return false;
		}
		if (PJJOFCMILOC != FAGMGGJEEDO.PJJOFCMILOC)
		{
			return false;
		}
		if (AGGONMPMDIE != FAGMGGJEEDO.AGGONMPMDIE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLLDEKBIMMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
		{
			FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
		}
		if (FAGMGGJEEDO.IGADLIMGCHG != 0)
		{
			IGADLIMGCHG = FAGMGGJEEDO.IGADLIMGCHG;
		}
		if (FAGMGGJEEDO.AIONAFKDOMG != null)
		{
			if (AIONAFKDOMG == null)
			{
				AIONAFKDOMG = new JPKBLHJDOAI();
			}
			KKIIFKJCFOD.MergeFrom(FAGMGGJEEDO.KKIIFKJCFOD);
		}
		if (FAGMGGJEEDO.BBCJFAEHPGF != 0)
		{
			BBCJFAEHPGF = FAGMGGJEEDO.BBCJFAEHPGF;
		}
		if (FAGMGGJEEDO.PJJOFCMILOC != 0)
		{
			PJJOFCMILOC = FAGMGGJEEDO.PJJOFCMILOC;
		}
		if (FAGMGGJEEDO.AGGONMPMDIE)
		{
			AGGONMPMDIE = FAGMGGJEEDO.AGGONMPMDIE;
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
			case 18u:
				FDMGNBGPNKB.AddEntriesFrom(NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 24u:
				OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IGADLIMGCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (AIONAFKDOMG == null)
				{
					AIONAFKDOMG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AIONAFKDOMG);
				break;
			case 56u:
				BBCJFAEHPGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PJJOFCMILOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AGGONMPMDIE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLLDEKBIMMH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= FDMGNBGPNKB.GetHashCode();
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (FDGIKCFGPLB != 0)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
		}
		if (IGADLIMGCHG != 0)
		{
			num ^= IGADLIMGCHG.GetHashCode();
		}
		if (AIONAFKDOMG != null)
		{
			num ^= KKIIFKJCFOD.GetHashCode();
		}
		if (BBCJFAEHPGF != 0)
		{
			num ^= BBCJFAEHPGF.GetHashCode();
		}
		if (PJJOFCMILOC != 0)
		{
			num ^= PJJOFCMILOC.GetHashCode();
		}
		if (AGGONMPMDIE)
		{
			num ^= AGGONMPMDIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		FDMGNBGPNKB.WriteTo(PIDKCNDGKEF, IAFPABLIJAL);
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
		}
		if (FDGIKCFGPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
		}
		if (IGADLIMGCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IGADLIMGCHG);
		}
		if (AIONAFKDOMG != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(KKIIFKJCFOD);
		}
		if (BBCJFAEHPGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BBCJFAEHPGF);
		}
		if (PJJOFCMILOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PJJOFCMILOC);
		}
		if (AGGONMPMDIE)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(AGGONMPMDIE);
		}
	}

	[DebuggerNonUserCode]
	public PLLDEKBIMMH(PLLDEKBIMMH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		GBGLHAHNPKL = FAGMGGJEEDO.GBGLHAHNPKL;
		KKIIFKJCFOD = ((FAGMGGJEEDO.AIONAFKDOMG != null) ? FAGMGGJEEDO.KKIIFKJCFOD.Clone() : null);
		BBCBJDAKMLP = FAGMGGJEEDO.BBCBJDAKMLP;
		PJCJCIOALEB = FAGMGGJEEDO.PJCJCIOALEB;
		HMJHFHPKFOO = FAGMGGJEEDO.HMJHFHPKFOO;
	}
}
