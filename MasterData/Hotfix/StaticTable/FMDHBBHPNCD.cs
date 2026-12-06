using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMDHBBHPNCD : FNJFJGIKAEC, IMessage<FMDHBBHPNCD>, IMessage, IEquatable<FMDHBBHPNCD>, IDeepCloneable<FMDHBBHPNCD>
{
	private static readonly MessageParser<FMDHBBHPNCD> MMNJJHHIGGP = new MessageParser<FMDHBBHPNCD>(() => new FMDHBBHPNCD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OPKBONJNBNL = 2;

	private JPKBLHJDOAI FNMGGMNNHDC;

	public const int KLJBEIMLPIE = 3;

	private static readonly FieldCodec<uint> CFFCKDIBABE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LOEMAHPHFKO = new RepeatedField<uint>();

	public const int HHPEGGPGEPA = 4;

	private uint LFDKDOLLICI;

	public const int MEGBLEEICNG = 5;

	private string MPIPIGJJJFJ = "";

	public const int AMCNFBDMKMA = 6;

	private uint FBDENKDHBED;

	public const int NGHLNDKGCCN = 7;

	private uint HKBJOCOLCHD;

	public const int FACGIPCFECM = 8;

	private static readonly FieldCodec<uint> IOAIFIFAPFM = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> GFCPDDIADMN = new RepeatedField<uint>();

	public const int BGPLCJGGFJP = 9;

	private static readonly FieldCodec<uint> FENOKJEONLN = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> LJHKBDLOFLA = new RepeatedField<uint>();

	public const int LIDGHMKALJK = 10;

	private string LKBPLDFMPEO = "";

	public const int PFECLJDPMBJ = 11;

	private static readonly FieldCodec<uint> CEPPFHOPOEA = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> LMHDHHHGNCE = new RepeatedField<uint>();

	public const int PGAAEHKINJC = 12;

	private static readonly FieldCodec<uint> GMHJLDKDPPE = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> JAAMDPGNMDI = new RepeatedField<uint>();

	public const int COMAMDBPLAK = 13;

	private uint GNGCGBNIOMB;

	[DebuggerNonUserCode]
	public static MessageParser<FMDHBBHPNCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCellReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GFDNJKLMELG
	{
		get
		{
			return FNMGGMNNHDC;
		}
		set
		{
			FNMGGMNNHDC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFJDGJKAABE => LOEMAHPHFKO;

	[DebuggerNonUserCode]
	public uint FODFFADPLDA
	{
		get
		{
			return LFDKDOLLICI;
		}
		set
		{
			LFDKDOLLICI = value;
		}
	}

	[DebuggerNonUserCode]
	public string IOHBHNAEPAO
	{
		get
		{
			return MPIPIGJJJFJ;
		}
		set
		{
			MPIPIGJJJFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GNDAGOGJMON
	{
		get
		{
			return FBDENKDHBED;
		}
		set
		{
			FBDENKDHBED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCFDBNMEALH
	{
		get
		{
			return HKBJOCOLCHD;
		}
		set
		{
			HKBJOCOLCHD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BKKGNJFELDE => GFCPDDIADMN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HECKLMHMFAJ => LJHKBDLOFLA;

	[DebuggerNonUserCode]
	public string OJAPPDNHOEN
	{
		get
		{
			return LKBPLDFMPEO;
		}
		set
		{
			LKBPLDFMPEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> APODGNMKILB => LMHDHHHGNCE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HMPPCEPNKFM => JAAMDPGNMDI;

	[DebuggerNonUserCode]
	public uint AKGLKHCFCON
	{
		get
		{
			return GNGCGBNIOMB;
		}
		set
		{
			GNGCGBNIOMB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NBAIOLMDMDJ => GFDNJKLMELG;

	public RepeatedField<uint> HGGCCCKDCOB => HFJDGJKAABE;

	public uint EFBLGJLCGBE => FODFFADPLDA;

	public string FBIPKLDHDGD => IOHBHNAEPAO;

	public uint JFANGOHBFBP => GNDAGOGJMON;

	public uint LLADLGDKHBF => OCFDBNMEALH;

	public RepeatedField<uint> HCAJNKDNGAK => BKKGNJFELDE;

	public RepeatedField<uint> IJPPJGNGJHE => HECKLMHMFAJ;

	public string FAGLLDCGCED => OJAPPDNHOEN;

	public RepeatedField<uint> AJKHJPHNGNO => APODGNMKILB;

	public RepeatedField<uint> BOEDPBGDEFB => HMPPCEPNKFM;

	public uint GOEDMAHPIDF => AKGLKHCFCON;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMDHBBHPNCD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FNMGGMNNHDC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GFDNJKLMELG);
		}
		num += LOEMAHPHFKO.CalculateSize(CFFCKDIBABE);
		if (FODFFADPLDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FODFFADPLDA);
		}
		if (IOHBHNAEPAO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IOHBHNAEPAO);
		}
		if (GNDAGOGJMON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNDAGOGJMON);
		}
		if (OCFDBNMEALH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCFDBNMEALH);
		}
		num += GFCPDDIADMN.CalculateSize(IOAIFIFAPFM);
		num += LJHKBDLOFLA.CalculateSize(FENOKJEONLN);
		if (OJAPPDNHOEN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJAPPDNHOEN);
		}
		num += LMHDHHHGNCE.CalculateSize(CEPPFHOPOEA);
		num += JAAMDPGNMDI.CalculateSize(GMHJLDKDPPE);
		if (AKGLKHCFCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKGLKHCFCON);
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
			case 18u:
				if (FNMGGMNNHDC == null)
				{
					FNMGGMNNHDC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FNMGGMNNHDC);
				break;
			case 24u:
			case 26u:
				LOEMAHPHFKO.AddEntriesFrom(NJLELAOLJLP, CFFCKDIBABE);
				break;
			case 32u:
				FODFFADPLDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				IOHBHNAEPAO = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				GNDAGOGJMON = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OCFDBNMEALH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				GFCPDDIADMN.AddEntriesFrom(NJLELAOLJLP, IOAIFIFAPFM);
				break;
			case 72u:
			case 74u:
				LJHKBDLOFLA.AddEntriesFrom(NJLELAOLJLP, FENOKJEONLN);
				break;
			case 82u:
				OJAPPDNHOEN = NJLELAOLJLP.ReadString();
				break;
			case 88u:
			case 90u:
				LMHDHHHGNCE.AddEntriesFrom(NJLELAOLJLP, CEPPFHOPOEA);
				break;
			case 96u:
			case 98u:
				JAAMDPGNMDI.AddEntriesFrom(NJLELAOLJLP, GMHJLDKDPPE);
				break;
			case 104u:
				AKGLKHCFCON = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FMDHBBHPNCD()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FMDHBBHPNCD(FMDHBBHPNCD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GFDNJKLMELG = ((FAGMGGJEEDO.FNMGGMNNHDC != null) ? FAGMGGJEEDO.GFDNJKLMELG.Clone() : null);
		LOEMAHPHFKO = FAGMGGJEEDO.LOEMAHPHFKO.Clone();
		LFDKDOLLICI = FAGMGGJEEDO.LFDKDOLLICI;
		MPIPIGJJJFJ = FAGMGGJEEDO.MPIPIGJJJFJ;
		FBDENKDHBED = FAGMGGJEEDO.FBDENKDHBED;
		HKBJOCOLCHD = FAGMGGJEEDO.HKBJOCOLCHD;
		GFCPDDIADMN = FAGMGGJEEDO.GFCPDDIADMN.Clone();
		LJHKBDLOFLA = FAGMGGJEEDO.LJHKBDLOFLA.Clone();
		LKBPLDFMPEO = FAGMGGJEEDO.LKBPLDFMPEO;
		LMHDHHHGNCE = FAGMGGJEEDO.LMHDHHHGNCE.Clone();
		JAAMDPGNMDI = FAGMGGJEEDO.JAAMDPGNMDI.Clone();
		GNGCGBNIOMB = FAGMGGJEEDO.GNGCGBNIOMB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMDHBBHPNCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FNMGGMNNHDC != null)
		{
			if (FNMGGMNNHDC == null)
			{
				FNMGGMNNHDC = new JPKBLHJDOAI();
			}
			GFDNJKLMELG.MergeFrom(FAGMGGJEEDO.GFDNJKLMELG);
		}
		LOEMAHPHFKO.Add(FAGMGGJEEDO.LOEMAHPHFKO);
		if (FAGMGGJEEDO.FODFFADPLDA != 0)
		{
			FODFFADPLDA = FAGMGGJEEDO.FODFFADPLDA;
		}
		if (FAGMGGJEEDO.IOHBHNAEPAO.Length != 0)
		{
			IOHBHNAEPAO = FAGMGGJEEDO.IOHBHNAEPAO;
		}
		if (FAGMGGJEEDO.GNDAGOGJMON != 0)
		{
			GNDAGOGJMON = FAGMGGJEEDO.GNDAGOGJMON;
		}
		if (FAGMGGJEEDO.OCFDBNMEALH != 0)
		{
			OCFDBNMEALH = FAGMGGJEEDO.OCFDBNMEALH;
		}
		GFCPDDIADMN.Add(FAGMGGJEEDO.GFCPDDIADMN);
		LJHKBDLOFLA.Add(FAGMGGJEEDO.LJHKBDLOFLA);
		if (FAGMGGJEEDO.OJAPPDNHOEN.Length != 0)
		{
			OJAPPDNHOEN = FAGMGGJEEDO.OJAPPDNHOEN;
		}
		LMHDHHHGNCE.Add(FAGMGGJEEDO.LMHDHHHGNCE);
		JAAMDPGNMDI.Add(FAGMGGJEEDO.JAAMDPGNMDI);
		if (FAGMGGJEEDO.AKGLKHCFCON != 0)
		{
			AKGLKHCFCON = FAGMGGJEEDO.AKGLKHCFCON;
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
		if (FNMGGMNNHDC != null)
		{
			num ^= GFDNJKLMELG.GetHashCode();
		}
		num ^= LOEMAHPHFKO.GetHashCode();
		if (FODFFADPLDA != 0)
		{
			num ^= FODFFADPLDA.GetHashCode();
		}
		if (IOHBHNAEPAO.Length != 0)
		{
			num ^= IOHBHNAEPAO.GetHashCode();
		}
		if (GNDAGOGJMON != 0)
		{
			num ^= GNDAGOGJMON.GetHashCode();
		}
		if (OCFDBNMEALH != 0)
		{
			num ^= OCFDBNMEALH.GetHashCode();
		}
		num ^= GFCPDDIADMN.GetHashCode();
		num ^= LJHKBDLOFLA.GetHashCode();
		if (OJAPPDNHOEN.Length != 0)
		{
			num ^= OJAPPDNHOEN.GetHashCode();
		}
		num ^= LMHDHHHGNCE.GetHashCode();
		num ^= JAAMDPGNMDI.GetHashCode();
		if (AKGLKHCFCON != 0)
		{
			num ^= AKGLKHCFCON.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FMDHBBHPNCD Clone()
	{
		return new FMDHBBHPNCD(this);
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
		if (FNMGGMNNHDC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GFDNJKLMELG);
		}
		LOEMAHPHFKO.WriteTo(PIDKCNDGKEF, CFFCKDIBABE);
		if (FODFFADPLDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FODFFADPLDA);
		}
		if (IOHBHNAEPAO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IOHBHNAEPAO);
		}
		if (GNDAGOGJMON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GNDAGOGJMON);
		}
		if (OCFDBNMEALH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OCFDBNMEALH);
		}
		GFCPDDIADMN.WriteTo(PIDKCNDGKEF, IOAIFIFAPFM);
		LJHKBDLOFLA.WriteTo(PIDKCNDGKEF, FENOKJEONLN);
		if (OJAPPDNHOEN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(OJAPPDNHOEN);
		}
		LMHDHHHGNCE.WriteTo(PIDKCNDGKEF, CEPPFHOPOEA);
		JAAMDPGNMDI.WriteTo(PIDKCNDGKEF, GMHJLDKDPPE);
		if (AKGLKHCFCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(AKGLKHCFCON);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FMDHBBHPNCD FAGMGGJEEDO)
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
		if (!object.Equals(GFDNJKLMELG, FAGMGGJEEDO.GFDNJKLMELG))
		{
			return false;
		}
		if (!LOEMAHPHFKO.Equals(FAGMGGJEEDO.LOEMAHPHFKO))
		{
			return false;
		}
		if (FODFFADPLDA != FAGMGGJEEDO.FODFFADPLDA)
		{
			return false;
		}
		if (IOHBHNAEPAO != FAGMGGJEEDO.IOHBHNAEPAO)
		{
			return false;
		}
		if (GNDAGOGJMON != FAGMGGJEEDO.GNDAGOGJMON)
		{
			return false;
		}
		if (OCFDBNMEALH != FAGMGGJEEDO.OCFDBNMEALH)
		{
			return false;
		}
		if (!GFCPDDIADMN.Equals(FAGMGGJEEDO.GFCPDDIADMN))
		{
			return false;
		}
		if (!LJHKBDLOFLA.Equals(FAGMGGJEEDO.LJHKBDLOFLA))
		{
			return false;
		}
		if (OJAPPDNHOEN != FAGMGGJEEDO.OJAPPDNHOEN)
		{
			return false;
		}
		if (!LMHDHHHGNCE.Equals(FAGMGGJEEDO.LMHDHHHGNCE))
		{
			return false;
		}
		if (!JAAMDPGNMDI.Equals(FAGMGGJEEDO.JAAMDPGNMDI))
		{
			return false;
		}
		if (AKGLKHCFCON != FAGMGGJEEDO.AKGLKHCFCON)
		{
			return false;
		}
		return true;
	}
}
