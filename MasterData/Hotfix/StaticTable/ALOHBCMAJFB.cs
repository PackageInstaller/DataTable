using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALOHBCMAJFB : FNJFJGIKAEC, IMessage<ALOHBCMAJFB>, IMessage, IEquatable<ALOHBCMAJFB>, IDeepCloneable<ALOHBCMAJFB>
{
	private static readonly MessageParser<ALOHBCMAJFB> MMNJJHHIGGP = new MessageParser<ALOHBCMAJFB>(() => new ALOHBCMAJFB());

	public const int EODJNNLMFGI = 1;

	private uint FHKFMLLFEGD;

	public const int NHNFCKPBKPE = 2;

	private static readonly FieldCodec<uint> HKBKKEGKJDF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PIDHLGNHPMO = new RepeatedField<uint>();

	public const int GBEKHBCNMEK = 3;

	private static readonly FieldCodec<uint> DHNKNFEGGGP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GJHPDOADIFC = new RepeatedField<uint>();

	public const int DNEGDJNINGI = 4;

	private static readonly FieldCodec<uint> JDGGGHFMKNM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> NOGBJNJBNEJ = new RepeatedField<uint>();

	public const int KPACDDFNNJK = 5;

	private static readonly FieldCodec<uint> DEHKONFPIJE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> FNPBKKAKJHF = new RepeatedField<uint>();

	public const int COGEPNCIEPK = 6;

	private uint AMHONHIPPNE;

	public const int PKADMABOBEE = 7;

	private uint IMBHFCPPJBJ;

	public const int KPFGDIALJHG = 8;

	private static readonly FieldCodec<double> PPGJIIPFADH = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> IDBDKMDOEKD = new RepeatedField<double>();

	public const int FCIGNKFLFFO = 9;

	private double PKMIFFKNIIP;

	public const int KGLEGDKCDFD = 10;

	private string CMBECOEIGEJ = "";

	public const int PGGAIALDBJB = 11;

	private static readonly FieldCodec<double> PMPNNPPEBCG = FieldCodec.ForDouble(90u);

	private readonly RepeatedField<double> KAKCKPAAFPB = new RepeatedField<double>();

	public const int PPFMHJOJAIN = 12;

	private static readonly FieldCodec<double> ADFEBNMBEDC = FieldCodec.ForDouble(98u);

	private readonly RepeatedField<double> FMJGMJFANIA = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<ALOHBCMAJFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNodePhotoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JNIGANCLIJH
	{
		get
		{
			return FHKFMLLFEGD;
		}
		set
		{
			FHKFMLLFEGD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HGODGBKMEAA => PIDHLGNHPMO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FICLOHNCLIK => GJHPDOADIFC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ELCAPHFDIFO => NOGBJNJBNEJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FEKJJCFJLIK => FNPBKKAKJHF;

	[DebuggerNonUserCode]
	public uint BDFMNNPAMGO
	{
		get
		{
			return AMHONHIPPNE;
		}
		set
		{
			AMHONHIPPNE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBPMLJJFFLI
	{
		get
		{
			return IMBHFCPPJBJ;
		}
		set
		{
			IMBHFCPPJBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> JIPNGFAHFBD => IDBDKMDOEKD;

	[DebuggerNonUserCode]
	public double IKHHIGMHKBE
	{
		get
		{
			return PKMIFFKNIIP;
		}
		set
		{
			PKMIFFKNIIP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BBGNPLHACDB
	{
		get
		{
			return CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> PKKFAJGFFIN => KAKCKPAAFPB;

	[DebuggerNonUserCode]
	public RepeatedField<double> KOPMNJPBIEM => FMJGMJFANIA;

	public uint FHIIGNKPNNE => JNIGANCLIJH;

	public RepeatedField<uint> FFLFBIJDGMO => HGODGBKMEAA;

	public RepeatedField<uint> ILDINNNMKMA => FICLOHNCLIK;

	public RepeatedField<uint> LJIAIPECFGL => ELCAPHFDIFO;

	public RepeatedField<uint> MHAPHFCOJCB => FEKJJCFJLIK;

	public uint CGCLPCPBEOF => BDFMNNPAMGO;

	public uint NGJBFHDOCNJ => LBPMLJJFFLI;

	public RepeatedField<double> EAJMIOICNJC => JIPNGFAHFBD;

	public double PNCCEFNAMCC => IKHHIGMHKBE;

	public string JGFKLLAKFCA => BBGNPLHACDB;

	public RepeatedField<double> EHGGIOANMIF => PKKFAJGFFIN;

	public RepeatedField<double> JLDCJIGHLJG => KOPMNJPBIEM;

	[DebuggerNonUserCode]
	public ALOHBCMAJFB(ALOHBCMAJFB FAGMGGJEEDO)
		: this()
	{
		FHKFMLLFEGD = FAGMGGJEEDO.FHKFMLLFEGD;
		PIDHLGNHPMO = FAGMGGJEEDO.PIDHLGNHPMO.Clone();
		GJHPDOADIFC = FAGMGGJEEDO.GJHPDOADIFC.Clone();
		NOGBJNJBNEJ = FAGMGGJEEDO.NOGBJNJBNEJ.Clone();
		FNPBKKAKJHF = FAGMGGJEEDO.FNPBKKAKJHF.Clone();
		AMHONHIPPNE = FAGMGGJEEDO.AMHONHIPPNE;
		IMBHFCPPJBJ = FAGMGGJEEDO.IMBHFCPPJBJ;
		IDBDKMDOEKD = FAGMGGJEEDO.IDBDKMDOEKD.Clone();
		PKMIFFKNIIP = FAGMGGJEEDO.PKMIFFKNIIP;
		CMBECOEIGEJ = FAGMGGJEEDO.CMBECOEIGEJ;
		KAKCKPAAFPB = FAGMGGJEEDO.KAKCKPAAFPB.Clone();
		FMJGMJFANIA = FAGMGGJEEDO.FMJGMJFANIA.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALOHBCMAJFB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNIGANCLIJH != 0)
		{
			num ^= JNIGANCLIJH.GetHashCode();
		}
		num ^= PIDHLGNHPMO.GetHashCode();
		num ^= GJHPDOADIFC.GetHashCode();
		num ^= NOGBJNJBNEJ.GetHashCode();
		num ^= FNPBKKAKJHF.GetHashCode();
		if (BDFMNNPAMGO != 0)
		{
			num ^= BDFMNNPAMGO.GetHashCode();
		}
		if (LBPMLJJFFLI != 0)
		{
			num ^= LBPMLJJFFLI.GetHashCode();
		}
		num ^= IDBDKMDOEKD.GetHashCode();
		if (IKHHIGMHKBE != 0.0)
		{
			num ^= IKHHIGMHKBE.GetHashCode();
		}
		if (BBGNPLHACDB.Length != 0)
		{
			num ^= BBGNPLHACDB.GetHashCode();
		}
		num ^= KAKCKPAAFPB.GetHashCode();
		return num ^ FMJGMJFANIA.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALOHBCMAJFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JNIGANCLIJH != 0)
			{
				JNIGANCLIJH = FAGMGGJEEDO.JNIGANCLIJH;
			}
			PIDHLGNHPMO.Add(FAGMGGJEEDO.PIDHLGNHPMO);
			GJHPDOADIFC.Add(FAGMGGJEEDO.GJHPDOADIFC);
			NOGBJNJBNEJ.Add(FAGMGGJEEDO.NOGBJNJBNEJ);
			FNPBKKAKJHF.Add(FAGMGGJEEDO.FNPBKKAKJHF);
			if (FAGMGGJEEDO.BDFMNNPAMGO != 0)
			{
				BDFMNNPAMGO = FAGMGGJEEDO.BDFMNNPAMGO;
			}
			if (FAGMGGJEEDO.LBPMLJJFFLI != 0)
			{
				LBPMLJJFFLI = FAGMGGJEEDO.LBPMLJJFFLI;
			}
			IDBDKMDOEKD.Add(FAGMGGJEEDO.IDBDKMDOEKD);
			if (FAGMGGJEEDO.IKHHIGMHKBE != 0.0)
			{
				IKHHIGMHKBE = FAGMGGJEEDO.IKHHIGMHKBE;
			}
			if (FAGMGGJEEDO.BBGNPLHACDB.Length != 0)
			{
				BBGNPLHACDB = FAGMGGJEEDO.BBGNPLHACDB;
			}
			KAKCKPAAFPB.Add(FAGMGGJEEDO.KAKCKPAAFPB);
			FMJGMJFANIA.Add(FAGMGGJEEDO.FMJGMJFANIA);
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
				JNIGANCLIJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PIDHLGNHPMO.AddEntriesFrom(NJLELAOLJLP, HKBKKEGKJDF);
				break;
			case 24u:
			case 26u:
				GJHPDOADIFC.AddEntriesFrom(NJLELAOLJLP, DHNKNFEGGGP);
				break;
			case 32u:
			case 34u:
				NOGBJNJBNEJ.AddEntriesFrom(NJLELAOLJLP, JDGGGHFMKNM);
				break;
			case 40u:
			case 42u:
				FNPBKKAKJHF.AddEntriesFrom(NJLELAOLJLP, DEHKONFPIJE);
				break;
			case 48u:
				BDFMNNPAMGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LBPMLJJFFLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 65u:
			case 66u:
				IDBDKMDOEKD.AddEntriesFrom(NJLELAOLJLP, PPGJIIPFADH);
				break;
			case 73u:
				IKHHIGMHKBE = NJLELAOLJLP.ReadDouble();
				break;
			case 82u:
				BBGNPLHACDB = NJLELAOLJLP.ReadString();
				break;
			case 89u:
			case 90u:
				KAKCKPAAFPB.AddEntriesFrom(NJLELAOLJLP, PMPNNPPEBCG);
				break;
			case 97u:
			case 98u:
				FMJGMJFANIA.AddEntriesFrom(NJLELAOLJLP, ADFEBNMBEDC);
				break;
			}
		}
	}

	public override long GetID()
	{
		return JNIGANCLIJH;
	}

	[DebuggerNonUserCode]
	public ALOHBCMAJFB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ALOHBCMAJFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JNIGANCLIJH != FAGMGGJEEDO.JNIGANCLIJH)
		{
			return false;
		}
		if (!PIDHLGNHPMO.Equals(FAGMGGJEEDO.PIDHLGNHPMO))
		{
			return false;
		}
		if (!GJHPDOADIFC.Equals(FAGMGGJEEDO.GJHPDOADIFC))
		{
			return false;
		}
		if (!NOGBJNJBNEJ.Equals(FAGMGGJEEDO.NOGBJNJBNEJ))
		{
			return false;
		}
		if (!FNPBKKAKJHF.Equals(FAGMGGJEEDO.FNPBKKAKJHF))
		{
			return false;
		}
		if (BDFMNNPAMGO != FAGMGGJEEDO.BDFMNNPAMGO)
		{
			return false;
		}
		if (LBPMLJJFFLI != FAGMGGJEEDO.LBPMLJJFFLI)
		{
			return false;
		}
		if (!IDBDKMDOEKD.Equals(FAGMGGJEEDO.IDBDKMDOEKD))
		{
			return false;
		}
		if (IKHHIGMHKBE != FAGMGGJEEDO.IKHHIGMHKBE)
		{
			return false;
		}
		if (BBGNPLHACDB != FAGMGGJEEDO.BBGNPLHACDB)
		{
			return false;
		}
		if (!KAKCKPAAFPB.Equals(FAGMGGJEEDO.KAKCKPAAFPB))
		{
			return false;
		}
		if (!FMJGMJFANIA.Equals(FAGMGGJEEDO.FMJGMJFANIA))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JNIGANCLIJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JNIGANCLIJH);
		}
		PIDHLGNHPMO.WriteTo(PIDKCNDGKEF, HKBKKEGKJDF);
		GJHPDOADIFC.WriteTo(PIDKCNDGKEF, DHNKNFEGGGP);
		NOGBJNJBNEJ.WriteTo(PIDKCNDGKEF, JDGGGHFMKNM);
		FNPBKKAKJHF.WriteTo(PIDKCNDGKEF, DEHKONFPIJE);
		if (BDFMNNPAMGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BDFMNNPAMGO);
		}
		if (LBPMLJJFFLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LBPMLJJFFLI);
		}
		IDBDKMDOEKD.WriteTo(PIDKCNDGKEF, PPGJIIPFADH);
		if (IKHHIGMHKBE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(73);
			PIDKCNDGKEF.WriteDouble(IKHHIGMHKBE);
		}
		if (BBGNPLHACDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BBGNPLHACDB);
		}
		KAKCKPAAFPB.WriteTo(PIDKCNDGKEF, PMPNNPPEBCG);
		FMJGMJFANIA.WriteTo(PIDKCNDGKEF, ADFEBNMBEDC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JNIGANCLIJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNIGANCLIJH);
		}
		num += PIDHLGNHPMO.CalculateSize(HKBKKEGKJDF);
		num += GJHPDOADIFC.CalculateSize(DHNKNFEGGGP);
		num += NOGBJNJBNEJ.CalculateSize(JDGGGHFMKNM);
		num += FNPBKKAKJHF.CalculateSize(DEHKONFPIJE);
		if (BDFMNNPAMGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFMNNPAMGO);
		}
		if (LBPMLJJFFLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBPMLJJFFLI);
		}
		num += IDBDKMDOEKD.CalculateSize(PPGJIIPFADH);
		if (IKHHIGMHKBE != 0.0)
		{
			num += 9;
		}
		if (BBGNPLHACDB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBGNPLHACDB);
		}
		num += KAKCKPAAFPB.CalculateSize(PMPNNPPEBCG);
		return num + FMJGMJFANIA.CalculateSize(ADFEBNMBEDC);
	}

	[DebuggerNonUserCode]
	public ALOHBCMAJFB Clone()
	{
		return new ALOHBCMAJFB(this);
	}
}
