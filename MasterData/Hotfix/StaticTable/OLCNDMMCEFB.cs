using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OLCNDMMCEFB : FNJFJGIKAEC, IMessage<OLCNDMMCEFB>, IMessage, IEquatable<OLCNDMMCEFB>, IDeepCloneable<OLCNDMMCEFB>
{
	private static readonly MessageParser<OLCNDMMCEFB> MMNJJHHIGGP = new MessageParser<OLCNDMMCEFB>(() => new OLCNDMMCEFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJBPDGNDJGN = 2;

	private double HEGLOHLJPIK;

	public const int DLPIKCFMJOO = 3;

	private double LIMMPLMAJCA;

	public const int LJBIJJGOFLL = 4;

	private double OMAJABJDNOB;

	public const int OHDLDDKACKN = 5;

	private static readonly FieldCodec<uint> ABKHCAMOHPO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OHEKKFEFIIN = new RepeatedField<uint>();

	public const int BCECEKIMDDI = 6;

	private static readonly FieldCodec<uint> KOKDGDCKJPA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> KOOLMOPJLOA = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 7;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 8;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int OHBHIAJKCJB = 9;

	private JPKBLHJDOAI AIGNLOILEBG;

	[DebuggerNonUserCode]
	public static MessageParser<OLCNDMMCEFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsEnemySkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public double CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public double HHPBKNNDNME
	{
		get
		{
			return LIMMPLMAJCA;
		}
		set
		{
			LIMMPLMAJCA = value;
		}
	}

	[DebuggerNonUserCode]
	public double OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KMJFHKHIHJC => OHEKKFEFIIN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KEHBBBEEEBB => KOOLMOPJLOA;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JIFEBAJMEEG
	{
		get
		{
			return AIGNLOILEBG;
		}
		set
		{
			AIGNLOILEBG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public double DJDIEELCCBG => CEHCLFNIAGB;

	public double BEEMCABLIIG => HHPBKNNDNME;

	public double GINCOJIAGKC => OLHCEDOOEKK;

	public RepeatedField<uint> PLDNADKNAIA => KMJFHKHIHJC;

	public RepeatedField<uint> OOBNPDNAHPA => KEHBBBEEEBB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public JPKBLHJDOAI DGHIOOJCBNJ => JIFEBAJMEEG;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CEHCLFNIAGB != 0.0)
		{
			num += 9;
		}
		if (HHPBKNNDNME != 0.0)
		{
			num += 9;
		}
		if (OLHCEDOOEKK != 0.0)
		{
			num += 9;
		}
		num += OHEKKFEFIIN.CalculateSize(ABKHCAMOHPO);
		num += KOOLMOPJLOA.CalculateSize(KOKDGDCKJPA);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (AIGNLOILEBG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIFEBAJMEEG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OLCNDMMCEFB FAGMGGJEEDO)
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
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
		{
			return false;
		}
		if (HHPBKNNDNME != FAGMGGJEEDO.HHPBKNNDNME)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (!OHEKKFEFIIN.Equals(FAGMGGJEEDO.OHEKKFEFIIN))
		{
			return false;
		}
		if (!KOOLMOPJLOA.Equals(FAGMGGJEEDO.KOOLMOPJLOA))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (!object.Equals(JIFEBAJMEEG, FAGMGGJEEDO.JIFEBAJMEEG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OLCNDMMCEFB(OLCNDMMCEFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
		LIMMPLMAJCA = FAGMGGJEEDO.LIMMPLMAJCA;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN.Clone();
		KOOLMOPJLOA = FAGMGGJEEDO.KOOLMOPJLOA.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		JIFEBAJMEEG = ((FAGMGGJEEDO.AIGNLOILEBG != null) ? FAGMGGJEEDO.JIFEBAJMEEG.Clone() : null);
	}

	[DebuggerNonUserCode]
	public OLCNDMMCEFB Clone()
	{
		return new OLCNDMMCEFB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OLCNDMMCEFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CEHCLFNIAGB != 0.0)
		{
			CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
		}
		if (FAGMGGJEEDO.HHPBKNNDNME != 0.0)
		{
			HHPBKNNDNME = FAGMGGJEEDO.HHPBKNNDNME;
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0.0)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		OHEKKFEFIIN.Add(FAGMGGJEEDO.OHEKKFEFIIN);
		KOOLMOPJLOA.Add(FAGMGGJEEDO.KOOLMOPJLOA);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.AIGNLOILEBG != null)
		{
			if (AIGNLOILEBG == null)
			{
				AIGNLOILEBG = new JPKBLHJDOAI();
			}
			JIFEBAJMEEG.MergeFrom(FAGMGGJEEDO.JIFEBAJMEEG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLCNDMMCEFB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CEHCLFNIAGB != 0.0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		if (HHPBKNNDNME != 0.0)
		{
			num ^= HHPBKNNDNME.GetHashCode();
		}
		if (OLHCEDOOEKK != 0.0)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		num ^= OHEKKFEFIIN.GetHashCode();
		num ^= KOOLMOPJLOA.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (AIGNLOILEBG != null)
		{
			num ^= JIFEBAJMEEG.GetHashCode();
		}
		return num;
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
		if (CEHCLFNIAGB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(CEHCLFNIAGB);
		}
		if (HHPBKNNDNME != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(HHPBKNNDNME);
		}
		if (OLHCEDOOEKK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(OLHCEDOOEKK);
		}
		OHEKKFEFIIN.WriteTo(PIDKCNDGKEF, ABKHCAMOHPO);
		KOOLMOPJLOA.WriteTo(PIDKCNDGKEF, KOKDGDCKJPA);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (AIGNLOILEBG != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JIFEBAJMEEG);
		}
	}

	[DebuggerNonUserCode]
	public OLCNDMMCEFB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 17u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadDouble();
				break;
			case 25u:
				HHPBKNNDNME = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
			case 42u:
				OHEKKFEFIIN.AddEntriesFrom(NJLELAOLJLP, ABKHCAMOHPO);
				break;
			case 48u:
			case 50u:
				KOOLMOPJLOA.AddEntriesFrom(NJLELAOLJLP, KOKDGDCKJPA);
				break;
			case 58u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 66u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 74u:
				if (AIGNLOILEBG == null)
				{
					AIGNLOILEBG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AIGNLOILEBG);
				break;
			}
		}
	}
}
