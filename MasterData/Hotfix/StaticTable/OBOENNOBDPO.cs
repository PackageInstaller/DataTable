using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBOENNOBDPO : FNJFJGIKAEC, IMessage<OBOENNOBDPO>, IMessage, IEquatable<OBOENNOBDPO>, IDeepCloneable<OBOENNOBDPO>
{
	private static readonly MessageParser<OBOENNOBDPO> MMNJJHHIGGP = new MessageParser<OBOENNOBDPO>(() => new OBOENNOBDPO());

	public const int HIMPMFHIGOA = 1;

	private uint EEPJEONBCLO;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int CPHKEINOPMA = 4;

	private JPKBLHJDOAI NBHPKCKFIOI;

	public const int JGBKCDDACBN = 5;

	private uint IABHDFGEIKK;

	public const int DLIDOPPJGDH = 6;

	private string HCBJODBMHIK = "";

	public const int LIJKCACCFCP = 7;

	private uint NJGEHGGPOOM;

	public const int DLJDGAPEAFE = 8;

	private uint IFLOMEEHCMI;

	public const int JIELDBMMFDE = 9;

	private static readonly MapField<uint, uint>.Codec FFJIDJFJPEP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> KBIEABFCLHA = new MapField<uint, uint>();

	public const int DANDACDKDPK = 10;

	private JPKBLHJDOAI CPLEIDJBGDK;

	public const int DMBLANODMLL = 11;

	private uint AKOBLLEIPPI;

	public const int COKEFKMAEED = 12;

	private string INHKHJHLFGH = "";

	public const int CHDNMLDBLOC = 13;

	private static readonly FieldCodec<uint> AJIGKEKPGDI = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> HMOBFOEIENF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OBOENNOBDPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2TalentReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MEHKCJEJPLI
	{
		get
		{
			return EEPJEONBCLO;
		}
		set
		{
			EEPJEONBCLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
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
	public JPKBLHJDOAI BPDBEANFOED
	{
		get
		{
			return NBHPKCKFIOI;
		}
		set
		{
			NBHPKCKFIOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJCCLPHJJGB
	{
		get
		{
			return IABHDFGEIKK;
		}
		set
		{
			IABHDFGEIKK = value;
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OHCDDHKABLP
	{
		get
		{
			return NJGEHGGPOOM;
		}
		set
		{
			NJGEHGGPOOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIGPGGGFPLH
	{
		get
		{
			return IFLOMEEHCMI;
		}
		set
		{
			IFLOMEEHCMI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HCEMFPJIGPB => KBIEABFCLHA;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CCNFHFPPPOB
	{
		get
		{
			return CPLEIDJBGDK;
		}
		set
		{
			CPLEIDJBGDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKKGFNKMKEH
	{
		get
		{
			return INHKHJHLFGH;
		}
		set
		{
			INHKHJHLFGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OPHHLFEIINH => HMOBFOEIENF;

	public uint GNHLOGBGEIM => MEHKCJEJPLI;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI HMBHHBPCHIP => BPDBEANFOED;

	public uint ICMBLMOGINJ => OJCCLPHJJGB;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public uint ACFCFDPDKEH => OHCDDHKABLP;

	public uint CNAOKJFCGIG => CIGPGGGFPLH;

	public MapField<uint, uint> PHLAJNMOBMF => HCEMFPJIGPB;

	public JPKBLHJDOAI GGLKJNFIDLG => CCNFHFPPPOB;

	public uint KPLBBCMGMKJ => MBDABOECGJH;

	public string AEBKKCMDGII => EKKGFNKMKEH;

	public RepeatedField<uint> JHKALBHFGFN => OPHHLFEIINH;

	[DebuggerNonUserCode]
	public OBOENNOBDPO()
	{
	}

	public override long GetID()
	{
		return MEHKCJEJPLI;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEHKCJEJPLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MEHKCJEJPLI);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NBHPKCKFIOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BPDBEANFOED);
		}
		if (OJCCLPHJJGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OJCCLPHJJGB);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (OHCDDHKABLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OHCDDHKABLP);
		}
		if (CIGPGGGFPLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIGPGGGFPLH);
		}
		KBIEABFCLHA.WriteTo(PIDKCNDGKEF, FFJIDJFJPEP);
		if (CPLEIDJBGDK != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(CCNFHFPPPOB);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(EKKGFNKMKEH);
		}
		HMOBFOEIENF.WriteTo(PIDKCNDGKEF, AJIGKEKPGDI);
	}

	[DebuggerNonUserCode]
	public bool Equals(OBOENNOBDPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEHKCJEJPLI != FAGMGGJEEDO.MEHKCJEJPLI)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(BPDBEANFOED, FAGMGGJEEDO.BPDBEANFOED))
		{
			return false;
		}
		if (OJCCLPHJJGB != FAGMGGJEEDO.OJCCLPHJJGB)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (OHCDDHKABLP != FAGMGGJEEDO.OHCDDHKABLP)
		{
			return false;
		}
		if (CIGPGGGFPLH != FAGMGGJEEDO.CIGPGGGFPLH)
		{
			return false;
		}
		if (!HCEMFPJIGPB.Equals(FAGMGGJEEDO.HCEMFPJIGPB))
		{
			return false;
		}
		if (!object.Equals(CCNFHFPPPOB, FAGMGGJEEDO.CCNFHFPPPOB))
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		if (EKKGFNKMKEH != FAGMGGJEEDO.EKKGFNKMKEH)
		{
			return false;
		}
		if (!HMOBFOEIENF.Equals(FAGMGGJEEDO.HMOBFOEIENF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBOENNOBDPO);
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
				MEHKCJEJPLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (NBHPKCKFIOI == null)
				{
					NBHPKCKFIOI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NBHPKCKFIOI);
				break;
			case 40u:
				OJCCLPHJJGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				OHCDDHKABLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CIGPGGGFPLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				KBIEABFCLHA.AddEntriesFrom(NJLELAOLJLP, FFJIDJFJPEP);
				break;
			case 82u:
				if (CPLEIDJBGDK == null)
				{
					CPLEIDJBGDK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CPLEIDJBGDK);
				break;
			case 88u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				EKKGFNKMKEH = NJLELAOLJLP.ReadString();
				break;
			case 104u:
			case 106u:
				HMOBFOEIENF.AddEntriesFrom(NJLELAOLJLP, AJIGKEKPGDI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OBOENNOBDPO(OBOENNOBDPO FAGMGGJEEDO)
		: this()
	{
		EEPJEONBCLO = FAGMGGJEEDO.EEPJEONBCLO;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BPDBEANFOED = ((FAGMGGJEEDO.NBHPKCKFIOI != null) ? FAGMGGJEEDO.BPDBEANFOED.Clone() : null);
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		NJGEHGGPOOM = FAGMGGJEEDO.NJGEHGGPOOM;
		IFLOMEEHCMI = FAGMGGJEEDO.IFLOMEEHCMI;
		KBIEABFCLHA = FAGMGGJEEDO.KBIEABFCLHA.Clone();
		CCNFHFPPPOB = ((FAGMGGJEEDO.CPLEIDJBGDK != null) ? FAGMGGJEEDO.CCNFHFPPPOB.Clone() : null);
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		INHKHJHLFGH = FAGMGGJEEDO.INHKHJHLFGH;
		HMOBFOEIENF = FAGMGGJEEDO.HMOBFOEIENF.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEHKCJEJPLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEHKCJEJPLI);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NBHPKCKFIOI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BPDBEANFOED);
		}
		if (OJCCLPHJJGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJCCLPHJJGB);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (OHCDDHKABLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHCDDHKABLP);
		}
		if (CIGPGGGFPLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIGPGGGFPLH);
		}
		num += KBIEABFCLHA.CalculateSize(FFJIDJFJPEP);
		if (CPLEIDJBGDK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CCNFHFPPPOB);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKKGFNKMKEH);
		}
		return num + HMOBFOEIENF.CalculateSize(AJIGKEKPGDI);
	}

	[DebuggerNonUserCode]
	public OBOENNOBDPO Clone()
	{
		return new OBOENNOBDPO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBOENNOBDPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MEHKCJEJPLI != 0)
		{
			MEHKCJEJPLI = FAGMGGJEEDO.MEHKCJEJPLI;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.NBHPKCKFIOI != null)
		{
			if (NBHPKCKFIOI == null)
			{
				NBHPKCKFIOI = new JPKBLHJDOAI();
			}
			BPDBEANFOED.MergeFrom(FAGMGGJEEDO.BPDBEANFOED);
		}
		if (FAGMGGJEEDO.OJCCLPHJJGB != 0)
		{
			OJCCLPHJJGB = FAGMGGJEEDO.OJCCLPHJJGB;
		}
		if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
		{
			DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
		}
		if (FAGMGGJEEDO.OHCDDHKABLP != 0)
		{
			OHCDDHKABLP = FAGMGGJEEDO.OHCDDHKABLP;
		}
		if (FAGMGGJEEDO.CIGPGGGFPLH != 0)
		{
			CIGPGGGFPLH = FAGMGGJEEDO.CIGPGGGFPLH;
		}
		KBIEABFCLHA.Add(FAGMGGJEEDO.KBIEABFCLHA);
		if (FAGMGGJEEDO.CPLEIDJBGDK != null)
		{
			if (CPLEIDJBGDK == null)
			{
				CPLEIDJBGDK = new JPKBLHJDOAI();
			}
			CCNFHFPPPOB.MergeFrom(FAGMGGJEEDO.CCNFHFPPPOB);
		}
		if (FAGMGGJEEDO.MBDABOECGJH != 0)
		{
			MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
		}
		if (FAGMGGJEEDO.EKKGFNKMKEH.Length != 0)
		{
			EKKGFNKMKEH = FAGMGGJEEDO.EKKGFNKMKEH;
		}
		HMOBFOEIENF.Add(FAGMGGJEEDO.HMOBFOEIENF);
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
		if (MEHKCJEJPLI != 0)
		{
			num ^= MEHKCJEJPLI.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NBHPKCKFIOI != null)
		{
			num ^= BPDBEANFOED.GetHashCode();
		}
		if (OJCCLPHJJGB != 0)
		{
			num ^= OJCCLPHJJGB.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (OHCDDHKABLP != 0)
		{
			num ^= OHCDDHKABLP.GetHashCode();
		}
		if (CIGPGGGFPLH != 0)
		{
			num ^= CIGPGGGFPLH.GetHashCode();
		}
		num ^= HCEMFPJIGPB.GetHashCode();
		if (CPLEIDJBGDK != null)
		{
			num ^= CCNFHFPPPOB.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num ^= EKKGFNKMKEH.GetHashCode();
		}
		return num ^ HMOBFOEIENF.GetHashCode();
	}
}
