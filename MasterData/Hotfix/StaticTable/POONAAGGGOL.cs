using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POONAAGGGOL : FNJFJGIKAEC, IMessage<POONAAGGGOL>, IMessage, IEquatable<POONAAGGGOL>, IDeepCloneable<POONAAGGGOL>
{
	private static readonly MessageParser<POONAAGGGOL> MMNJJHHIGGP = new MessageParser<POONAAGGGOL>(() => new POONAAGGGOL());

	public const int DICPOKCBHEB = 1;

	private uint OBKEFPHKLDC;

	public const int JJFCBJHLAAG = 2;

	private uint FCCMJEOFCAH;

	public const int MMFPJNGKHJK = 3;

	private uint JDIPOJPEMKO;

	public const int FDHDDINBGNO = 4;

	private uint GBNIJBHIIJM;

	public const int EIGKOPJOHMM = 5;

	private static readonly MapField<uint, uint>.Codec GIJBODKPMHE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> PANCCNCJDJO = new MapField<uint, uint>();

	public const int DGOPOHMPDJE = 6;

	private static readonly FieldCodec<string> NOAPEGGPFBH = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> ELEAMLMELCB = new RepeatedField<string>();

	public const int KPJFODJEINM = 7;

	private static readonly FieldCodec<uint> EAOOAKPFFFC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> OCGDBOFONCO = new RepeatedField<uint>();

	public const int JPDOKFJMOHG = 8;

	private static readonly FieldCodec<uint> JDKHLMIPEFM = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> IKIEJPNMOGD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<POONAAGGGOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimSynthesisTransferReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FDOPMODOLCC
	{
		get
		{
			return OBKEFPHKLDC;
		}
		set
		{
			OBKEFPHKLDC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMIHLENKECH
	{
		get
		{
			return FCCMJEOFCAH;
		}
		set
		{
			FCCMJEOFCAH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCAHLIIKFFG
	{
		get
		{
			return JDIPOJPEMKO;
		}
		set
		{
			JDIPOJPEMKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BIFJEPIABDH
	{
		get
		{
			return GBNIJBHIIJM;
		}
		set
		{
			GBNIJBHIIJM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MBFIJAHOOKD => PANCCNCJDJO;

	[DebuggerNonUserCode]
	public RepeatedField<string> NEDCPJOCEIK => ELEAMLMELCB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JKHPDAKBFEF => OCGDBOFONCO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FJFCEHGPLHI => IKIEJPNMOGD;

	public uint JBMPKGGBNGM => FDOPMODOLCC;

	public uint JBKGFKAIFKB => FMIHLENKECH;

	public uint ABIMNEEDMGA => JCAHLIIKFFG;

	public uint NLALHFHGBJF => BIFJEPIABDH;

	public MapField<uint, uint> NLEJIOCDGBE => MBFIJAHOOKD;

	public RepeatedField<string> IGFKHIOBDDL => NEDCPJOCEIK;

	public RepeatedField<uint> DHPJPGLNBBK => JKHPDAKBFEF;

	public RepeatedField<uint> CNKEAGKMOAI => FJFCEHGPLHI;

	[DebuggerNonUserCode]
	public POONAAGGGOL()
	{
	}

	[DebuggerNonUserCode]
	public POONAAGGGOL Clone()
	{
		return new POONAAGGGOL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(POONAAGGGOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FDOPMODOLCC != FAGMGGJEEDO.FDOPMODOLCC)
		{
			return false;
		}
		if (FMIHLENKECH != FAGMGGJEEDO.FMIHLENKECH)
		{
			return false;
		}
		if (JCAHLIIKFFG != FAGMGGJEEDO.JCAHLIIKFFG)
		{
			return false;
		}
		if (BIFJEPIABDH != FAGMGGJEEDO.BIFJEPIABDH)
		{
			return false;
		}
		if (!MBFIJAHOOKD.Equals(FAGMGGJEEDO.MBFIJAHOOKD))
		{
			return false;
		}
		if (!ELEAMLMELCB.Equals(FAGMGGJEEDO.ELEAMLMELCB))
		{
			return false;
		}
		if (!OCGDBOFONCO.Equals(FAGMGGJEEDO.OCGDBOFONCO))
		{
			return false;
		}
		if (!IKIEJPNMOGD.Equals(FAGMGGJEEDO.IKIEJPNMOGD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POONAAGGGOL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FDOPMODOLCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDOPMODOLCC);
		}
		if (FMIHLENKECH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMIHLENKECH);
		}
		if (JCAHLIIKFFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCAHLIIKFFG);
		}
		if (BIFJEPIABDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIFJEPIABDH);
		}
		num += PANCCNCJDJO.CalculateSize(GIJBODKPMHE);
		num += ELEAMLMELCB.CalculateSize(NOAPEGGPFBH);
		num += OCGDBOFONCO.CalculateSize(EAOOAKPFFFC);
		return num + IKIEJPNMOGD.CalculateSize(JDKHLMIPEFM);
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
		if (FDOPMODOLCC != 0)
		{
			num ^= FDOPMODOLCC.GetHashCode();
		}
		if (FMIHLENKECH != 0)
		{
			num ^= FMIHLENKECH.GetHashCode();
		}
		if (JCAHLIIKFFG != 0)
		{
			num ^= JCAHLIIKFFG.GetHashCode();
		}
		if (BIFJEPIABDH != 0)
		{
			num ^= BIFJEPIABDH.GetHashCode();
		}
		num ^= MBFIJAHOOKD.GetHashCode();
		num ^= ELEAMLMELCB.GetHashCode();
		num ^= OCGDBOFONCO.GetHashCode();
		return num ^ IKIEJPNMOGD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FDOPMODOLCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FDOPMODOLCC);
		}
		if (FMIHLENKECH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FMIHLENKECH);
		}
		if (JCAHLIIKFFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JCAHLIIKFFG);
		}
		if (BIFJEPIABDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BIFJEPIABDH);
		}
		PANCCNCJDJO.WriteTo(PIDKCNDGKEF, GIJBODKPMHE);
		ELEAMLMELCB.WriteTo(PIDKCNDGKEF, NOAPEGGPFBH);
		OCGDBOFONCO.WriteTo(PIDKCNDGKEF, EAOOAKPFFFC);
		IKIEJPNMOGD.WriteTo(PIDKCNDGKEF, JDKHLMIPEFM);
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
				FDOPMODOLCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FMIHLENKECH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JCAHLIIKFFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BIFJEPIABDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				PANCCNCJDJO.AddEntriesFrom(NJLELAOLJLP, GIJBODKPMHE);
				break;
			case 50u:
				ELEAMLMELCB.AddEntriesFrom(NJLELAOLJLP, NOAPEGGPFBH);
				break;
			case 56u:
			case 58u:
				OCGDBOFONCO.AddEntriesFrom(NJLELAOLJLP, EAOOAKPFFFC);
				break;
			case 64u:
			case 66u:
				IKIEJPNMOGD.AddEntriesFrom(NJLELAOLJLP, JDKHLMIPEFM);
				break;
			}
		}
	}

	public override long GetID()
	{
		return FDOPMODOLCC;
	}

	[DebuggerNonUserCode]
	public POONAAGGGOL(POONAAGGGOL FAGMGGJEEDO)
		: this()
	{
		OBKEFPHKLDC = FAGMGGJEEDO.OBKEFPHKLDC;
		FCCMJEOFCAH = FAGMGGJEEDO.FCCMJEOFCAH;
		JDIPOJPEMKO = FAGMGGJEEDO.JDIPOJPEMKO;
		GBNIJBHIIJM = FAGMGGJEEDO.GBNIJBHIIJM;
		PANCCNCJDJO = FAGMGGJEEDO.PANCCNCJDJO.Clone();
		ELEAMLMELCB = FAGMGGJEEDO.ELEAMLMELCB.Clone();
		OCGDBOFONCO = FAGMGGJEEDO.OCGDBOFONCO.Clone();
		IKIEJPNMOGD = FAGMGGJEEDO.IKIEJPNMOGD.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POONAAGGGOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FDOPMODOLCC != 0)
			{
				FDOPMODOLCC = FAGMGGJEEDO.FDOPMODOLCC;
			}
			if (FAGMGGJEEDO.FMIHLENKECH != 0)
			{
				FMIHLENKECH = FAGMGGJEEDO.FMIHLENKECH;
			}
			if (FAGMGGJEEDO.JCAHLIIKFFG != 0)
			{
				JCAHLIIKFFG = FAGMGGJEEDO.JCAHLIIKFFG;
			}
			if (FAGMGGJEEDO.BIFJEPIABDH != 0)
			{
				BIFJEPIABDH = FAGMGGJEEDO.BIFJEPIABDH;
			}
			PANCCNCJDJO.Add(FAGMGGJEEDO.PANCCNCJDJO);
			ELEAMLMELCB.Add(FAGMGGJEEDO.ELEAMLMELCB);
			OCGDBOFONCO.Add(FAGMGGJEEDO.OCGDBOFONCO);
			IKIEJPNMOGD.Add(FAGMGGJEEDO.IKIEJPNMOGD);
		}
	}
}
