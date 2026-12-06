using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNIAJFAHOHP : FNJFJGIKAEC, IMessage<NNIAJFAHOHP>, IMessage, IEquatable<NNIAJFAHOHP>, IDeepCloneable<NNIAJFAHOHP>
{
	private static readonly MessageParser<NNIAJFAHOHP> MMNJJHHIGGP = new MessageParser<NNIAJFAHOHP>(() => new NNIAJFAHOHP());

	public const int LACHCCLLKKC = 1;

	private uint AMMKCOEOMAA;

	public const int ILOJCLAGIHA = 2;

	private uint JPFICOBMOJH;

	public const int EHJPNHBEBHO = 3;

	private bool GDHLAGKHBAE;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int HIKHBDAEHBC = 5;

	private JPKBLHJDOAI EEMFJGEEEHA;

	public const int CJHHJHPEPHH = 6;

	private static readonly FieldCodec<uint> JEHKDMAKCOA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> FLFKPGGMLOK = new RepeatedField<uint>();

	public const int FBMELGGHDHA = 7;

	private uint FLFOEKPLICD;

	public const int IICKFJMAJPL = 8;

	private string LBCLLGCEHPF = "";

	public const int DGOOMCBIMKG = 9;

	private uint JNFMEJGKGBE;

	public const int NOJJNELNDDC = 10;

	private bool MAMOELOAAKC;

	public const int LOJELAMKNOM = 11;

	private static readonly FieldCodec<double> KMPDKPJAKEO = FieldCodec.ForDouble(90u);

	private readonly RepeatedField<double> FHPEHLLFAIP = new RepeatedField<double>();

	public const int OMCECJLKAKA = 12;

	private uint AOJEBELKCGG;

	[DebuggerNonUserCode]
	public static MessageParser<NNIAJFAHOHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDailyHeatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CPLJJJNJKNJ
	{
		get
		{
			return AMMKCOEOMAA;
		}
		set
		{
			AMMKCOEOMAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBNJPGBDLNH
	{
		get
		{
			return JPFICOBMOJH;
		}
		set
		{
			JPFICOBMOJH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NFPCBJLKFBL
	{
		get
		{
			return GDHLAGKHBAE;
		}
		set
		{
			GDHLAGKHBAE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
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
	public JPKBLHJDOAI EIMFKKINHMG
	{
		get
		{
			return EEMFJGEEEHA;
		}
		set
		{
			EEMFJGEEEHA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EJOEJOKBFHH => FLFKPGGMLOK;

	[DebuggerNonUserCode]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PINLGLCKJEC
	{
		get
		{
			return MAMOELOAAKC;
		}
		set
		{
			MAMOELOAAKC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> FAEPOOMPFPB => FHPEHLLFAIP;

	[DebuggerNonUserCode]
	public uint KLOAHFAOKCP
	{
		get
		{
			return AOJEBELKCGG;
		}
		set
		{
			AOJEBELKCGG = value;
		}
	}

	public uint KIMMPFJAFIM => CPLJJJNJKNJ;

	public uint DFNKCDEELBF => CBNJPGBDLNH;

	public bool MBIAKEALKEN => NFPCBJLKFBL;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI NHIJNFCHPLL => EIMFKKINHMG;

	public RepeatedField<uint> FDKMFJFIDEI => EJOEJOKBFHH;

	public uint CCFNJIAIHMB => PLOJGEPEHHL;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public uint ELICMKOKKFL => CCDBPPIJCDF;

	public bool GNOJAGDFLEL => PINLGLCKJEC;

	public RepeatedField<double> BDBGBONBKBI => FAEPOOMPFPB;

	public uint ALIEKLKFKJL => KLOAHFAOKCP;

	[DebuggerNonUserCode]
	public NNIAJFAHOHP Clone()
	{
		return new NNIAJFAHOHP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNIAJFAHOHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CPLJJJNJKNJ != 0)
		{
			CPLJJJNJKNJ = FAGMGGJEEDO.CPLJJJNJKNJ;
		}
		if (FAGMGGJEEDO.CBNJPGBDLNH != 0)
		{
			CBNJPGBDLNH = FAGMGGJEEDO.CBNJPGBDLNH;
		}
		if (FAGMGGJEEDO.NFPCBJLKFBL)
		{
			NFPCBJLKFBL = FAGMGGJEEDO.NFPCBJLKFBL;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.EEMFJGEEEHA != null)
		{
			if (EEMFJGEEEHA == null)
			{
				EEMFJGEEEHA = new JPKBLHJDOAI();
			}
			EIMFKKINHMG.MergeFrom(FAGMGGJEEDO.EIMFKKINHMG);
		}
		FLFKPGGMLOK.Add(FAGMGGJEEDO.FLFKPGGMLOK);
		if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
		{
			PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
		{
			CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
		}
		if (FAGMGGJEEDO.PINLGLCKJEC)
		{
			PINLGLCKJEC = FAGMGGJEEDO.PINLGLCKJEC;
		}
		FHPEHLLFAIP.Add(FAGMGGJEEDO.FHPEHLLFAIP);
		if (FAGMGGJEEDO.KLOAHFAOKCP != 0)
		{
			KLOAHFAOKCP = FAGMGGJEEDO.KLOAHFAOKCP;
		}
	}

	[DebuggerNonUserCode]
	public NNIAJFAHOHP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CPLJJJNJKNJ != 0)
		{
			num ^= CPLJJJNJKNJ.GetHashCode();
		}
		if (CBNJPGBDLNH != 0)
		{
			num ^= CBNJPGBDLNH.GetHashCode();
		}
		if (NFPCBJLKFBL)
		{
			num ^= NFPCBJLKFBL.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EEMFJGEEEHA != null)
		{
			num ^= EIMFKKINHMG.GetHashCode();
		}
		num ^= FLFKPGGMLOK.GetHashCode();
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		if (PINLGLCKJEC)
		{
			num ^= PINLGLCKJEC.GetHashCode();
		}
		num ^= FHPEHLLFAIP.GetHashCode();
		if (KLOAHFAOKCP != 0)
		{
			num ^= KLOAHFAOKCP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CPLJJJNJKNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CPLJJJNJKNJ);
		}
		if (CBNJPGBDLNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBNJPGBDLNH);
		}
		if (NFPCBJLKFBL)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(NFPCBJLKFBL);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (EEMFJGEEEHA != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(EIMFKKINHMG);
		}
		FLFKPGGMLOK.WriteTo(PIDKCNDGKEF, JEHKDMAKCOA);
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
		if (PINLGLCKJEC)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(PINLGLCKJEC);
		}
		FHPEHLLFAIP.WriteTo(PIDKCNDGKEF, KMPDKPJAKEO);
		if (KLOAHFAOKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KLOAHFAOKCP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return CPLJJJNJKNJ;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNIAJFAHOHP);
	}

	[DebuggerNonUserCode]
	public NNIAJFAHOHP(NNIAJFAHOHP FAGMGGJEEDO)
		: this()
	{
		AMMKCOEOMAA = FAGMGGJEEDO.AMMKCOEOMAA;
		JPFICOBMOJH = FAGMGGJEEDO.JPFICOBMOJH;
		GDHLAGKHBAE = FAGMGGJEEDO.GDHLAGKHBAE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		EIMFKKINHMG = ((FAGMGGJEEDO.EEMFJGEEEHA != null) ? FAGMGGJEEDO.EIMFKKINHMG.Clone() : null);
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK.Clone();
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
		MAMOELOAAKC = FAGMGGJEEDO.MAMOELOAAKC;
		FHPEHLLFAIP = FAGMGGJEEDO.FHPEHLLFAIP.Clone();
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG;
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
				CPLJJJNJKNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBNJPGBDLNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NFPCBJLKFBL = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (EEMFJGEEEHA == null)
				{
					EEMFJGEEEHA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EEMFJGEEEHA);
				break;
			case 48u:
			case 50u:
				FLFKPGGMLOK.AddEntriesFrom(NJLELAOLJLP, JEHKDMAKCOA);
				break;
			case 56u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PINLGLCKJEC = NJLELAOLJLP.ReadBool();
				break;
			case 89u:
			case 90u:
				FHPEHLLFAIP.AddEntriesFrom(NJLELAOLJLP, KMPDKPJAKEO);
				break;
			case 96u:
				KLOAHFAOKCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NNIAJFAHOHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CPLJJJNJKNJ != FAGMGGJEEDO.CPLJJJNJKNJ)
		{
			return false;
		}
		if (CBNJPGBDLNH != FAGMGGJEEDO.CBNJPGBDLNH)
		{
			return false;
		}
		if (NFPCBJLKFBL != FAGMGGJEEDO.NFPCBJLKFBL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(EIMFKKINHMG, FAGMGGJEEDO.EIMFKKINHMG))
		{
			return false;
		}
		if (!FLFKPGGMLOK.Equals(FAGMGGJEEDO.FLFKPGGMLOK))
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
		{
			return false;
		}
		if (PINLGLCKJEC != FAGMGGJEEDO.PINLGLCKJEC)
		{
			return false;
		}
		if (!FHPEHLLFAIP.Equals(FAGMGGJEEDO.FHPEHLLFAIP))
		{
			return false;
		}
		if (KLOAHFAOKCP != FAGMGGJEEDO.KLOAHFAOKCP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CPLJJJNJKNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPLJJJNJKNJ);
		}
		if (CBNJPGBDLNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNJPGBDLNH);
		}
		if (NFPCBJLKFBL)
		{
			num += 2;
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (EEMFJGEEEHA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIMFKKINHMG);
		}
		num += FLFKPGGMLOK.CalculateSize(JEHKDMAKCOA);
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
		}
		if (PINLGLCKJEC)
		{
			num += 2;
		}
		num += FHPEHLLFAIP.CalculateSize(KMPDKPJAKEO);
		if (KLOAHFAOKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLOAHFAOKCP);
		}
		return num;
	}
}
