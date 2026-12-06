using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEJOBBHMBNI : FNJFJGIKAEC, IMessage<BEJOBBHMBNI>, IMessage, IEquatable<BEJOBBHMBNI>, IDeepCloneable<BEJOBBHMBNI>
{
	private static readonly MessageParser<BEJOBBHMBNI> MMNJJHHIGGP = new MessageParser<BEJOBBHMBNI>(() => new BEJOBBHMBNI());

	public const int FGEAEPNKLPM = 1;

	private uint PMMOFOEGPKB;

	public const int KOKDELKPCPH = 2;

	private uint FMGABIGFDCE;

	public const int PNFKLKFGBPF = 3;

	private static readonly FieldCodec<uint> ENNHGNDGHCL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BIPDFCNLNBN = new RepeatedField<uint>();

	public const int FKFBJPHJJGN = 4;

	private string IANPFHJFPBE = "";

	public const int BHHBNJPKJCF = 5;

	private bool MNCMLCODDME;

	public const int EMAAHGNNBAO = 6;

	private string JNCLEAKPEOC = "";

	public const int MBKDANLEPDK = 7;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 8;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OFKGPDNNLBP = 9;

	private static readonly FieldCodec<double> FCOEGLMKBPE = FieldCodec.ForDouble(74u);

	private readonly RepeatedField<double> ODIMHGKHINB = new RepeatedField<double>();

	public const int GMLKJPCLAPO = 10;

	private static readonly FieldCodec<double> ODJPMJMFLOG = FieldCodec.ForDouble(82u);

	private readonly RepeatedField<double> KOOHDJNMFKI = new RepeatedField<double>();

	public const int LOJCDFOCEGK = 11;

	private double BBNPIENFHFO;

	public const int PMABACFOMFB = 12;

	private double DMMJKJCDKJD;

	public const int KGGKLCNKNKE = 13;

	private bool FGOMENIBLJA;

	public const int KLPBKAHNNLM = 14;

	private uint ABJEMJGLBPJ;

	public const int CKFLEHJEEDG = 15;

	private static readonly FieldCodec<uint> HAFAIIIDOOD = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> NNCLPKLECEF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BEJOBBHMBNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCustomwallReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HIJHNIKPIGO
	{
		get
		{
			return PMMOFOEGPKB;
		}
		set
		{
			PMMOFOEGPKB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGDCIDANMCL
	{
		get
		{
			return FMGABIGFDCE;
		}
		set
		{
			FMGABIGFDCE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JPDIJJDMJDN => BIPDFCNLNBN;

	[DebuggerNonUserCode]
	public string IFPMPLJBFFC
	{
		get
		{
			return IANPFHJFPBE;
		}
		set
		{
			IANPFHJFPBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool LOKCGPJKDHA
	{
		get
		{
			return MNCMLCODDME;
		}
		set
		{
			MNCMLCODDME = value;
		}
	}

	[DebuggerNonUserCode]
	public string PFLOKIFPBEC
	{
		get
		{
			return JNCLEAKPEOC;
		}
		set
		{
			JNCLEAKPEOC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<double> PFNMMNOCEDL => ODIMHGKHINB;

	[DebuggerNonUserCode]
	public RepeatedField<double> MIJBGGNJFIC => KOOHDJNMFKI;

	[DebuggerNonUserCode]
	public double GCDEELHDMBN
	{
		get
		{
			return BBNPIENFHFO;
		}
		set
		{
			BBNPIENFHFO = value;
		}
	}

	[DebuggerNonUserCode]
	public double HNAIIEJPLEL
	{
		get
		{
			return DMMJKJCDKJD;
		}
		set
		{
			DMMJKJCDKJD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool FPEABFGCDNL
	{
		get
		{
			return FGOMENIBLJA;
		}
		set
		{
			FGOMENIBLJA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CAGCPLLIHIE
	{
		get
		{
			return ABJEMJGLBPJ;
		}
		set
		{
			ABJEMJGLBPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> COEOLHAMEBA => NNCLPKLECEF;

	public uint HJPHJMMIAGJ => HIJHNIKPIGO;

	public uint ONFNKGIOIAH => HGDCIDANMCL;

	public RepeatedField<uint> ACGJHBKHKPJ => JPDIJJDMJDN;

	public string GMEOJEANOLH => IFPMPLJBFFC;

	public bool HMIKCKAJHOM => LOKCGPJKDHA;

	public string JHKPFIEGKGD => PFLOKIFPBEC;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<double> OOKLCMJGCLA => PFNMMNOCEDL;

	public RepeatedField<double> AAGMOAFGJPH => MIJBGGNJFIC;

	public double OFFKMIPILKK => GCDEELHDMBN;

	public double HNHPBGHEDKC => HNAIIEJPLEL;

	public bool DLKBBCBHPCM => FPEABFGCDNL;

	public uint NDFDOOJLPEO => CAGCPLLIHIE;

	public RepeatedField<uint> DFGPENLNEMA => COEOLHAMEBA;

	[DebuggerNonUserCode]
	public BEJOBBHMBNI Clone()
	{
		return new BEJOBBHMBNI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HIJHNIKPIGO != 0)
		{
			num ^= HIJHNIKPIGO.GetHashCode();
		}
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		num ^= BIPDFCNLNBN.GetHashCode();
		if (IFPMPLJBFFC.Length != 0)
		{
			num ^= IFPMPLJBFFC.GetHashCode();
		}
		if (LOKCGPJKDHA)
		{
			num ^= LOKCGPJKDHA.GetHashCode();
		}
		if (PFLOKIFPBEC.Length != 0)
		{
			num ^= PFLOKIFPBEC.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= ODIMHGKHINB.GetHashCode();
		num ^= KOOHDJNMFKI.GetHashCode();
		if (GCDEELHDMBN != 0.0)
		{
			num ^= GCDEELHDMBN.GetHashCode();
		}
		if (HNAIIEJPLEL != 0.0)
		{
			num ^= HNAIIEJPLEL.GetHashCode();
		}
		if (FPEABFGCDNL)
		{
			num ^= FPEABFGCDNL.GetHashCode();
		}
		if (CAGCPLLIHIE != 0)
		{
			num ^= CAGCPLLIHIE.GetHashCode();
		}
		return num ^ NNCLPKLECEF.GetHashCode();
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
				HIJHNIKPIGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				BIPDFCNLNBN.AddEntriesFrom(NJLELAOLJLP, ENNHGNDGHCL);
				break;
			case 34u:
				IFPMPLJBFFC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LOKCGPJKDHA = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				PFLOKIFPBEC = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 73u:
			case 74u:
				ODIMHGKHINB.AddEntriesFrom(NJLELAOLJLP, FCOEGLMKBPE);
				break;
			case 81u:
			case 82u:
				KOOHDJNMFKI.AddEntriesFrom(NJLELAOLJLP, ODJPMJMFLOG);
				break;
			case 89u:
				GCDEELHDMBN = NJLELAOLJLP.ReadDouble();
				break;
			case 97u:
				HNAIIEJPLEL = NJLELAOLJLP.ReadDouble();
				break;
			case 104u:
				FPEABFGCDNL = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				CAGCPLLIHIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				NNCLPKLECEF.AddEntriesFrom(NJLELAOLJLP, HAFAIIIDOOD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BEJOBBHMBNI(BEJOBBHMBNI FAGMGGJEEDO)
		: this()
	{
		PMMOFOEGPKB = FAGMGGJEEDO.PMMOFOEGPKB;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
		BIPDFCNLNBN = FAGMGGJEEDO.BIPDFCNLNBN.Clone();
		IANPFHJFPBE = FAGMGGJEEDO.IANPFHJFPBE;
		MNCMLCODDME = FAGMGGJEEDO.MNCMLCODDME;
		JNCLEAKPEOC = FAGMGGJEEDO.JNCLEAKPEOC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ODIMHGKHINB = FAGMGGJEEDO.ODIMHGKHINB.Clone();
		KOOHDJNMFKI = FAGMGGJEEDO.KOOHDJNMFKI.Clone();
		BBNPIENFHFO = FAGMGGJEEDO.BBNPIENFHFO;
		DMMJKJCDKJD = FAGMGGJEEDO.DMMJKJCDKJD;
		FGOMENIBLJA = FAGMGGJEEDO.FGOMENIBLJA;
		ABJEMJGLBPJ = FAGMGGJEEDO.ABJEMJGLBPJ;
		NNCLPKLECEF = FAGMGGJEEDO.NNCLPKLECEF.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEJOBBHMBNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HIJHNIKPIGO != 0)
		{
			HIJHNIKPIGO = FAGMGGJEEDO.HIJHNIKPIGO;
		}
		if (FAGMGGJEEDO.HGDCIDANMCL != 0)
		{
			HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
		}
		BIPDFCNLNBN.Add(FAGMGGJEEDO.BIPDFCNLNBN);
		if (FAGMGGJEEDO.IFPMPLJBFFC.Length != 0)
		{
			IFPMPLJBFFC = FAGMGGJEEDO.IFPMPLJBFFC;
		}
		if (FAGMGGJEEDO.LOKCGPJKDHA)
		{
			LOKCGPJKDHA = FAGMGGJEEDO.LOKCGPJKDHA;
		}
		if (FAGMGGJEEDO.PFLOKIFPBEC.Length != 0)
		{
			PFLOKIFPBEC = FAGMGGJEEDO.PFLOKIFPBEC;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		ODIMHGKHINB.Add(FAGMGGJEEDO.ODIMHGKHINB);
		KOOHDJNMFKI.Add(FAGMGGJEEDO.KOOHDJNMFKI);
		if (FAGMGGJEEDO.GCDEELHDMBN != 0.0)
		{
			GCDEELHDMBN = FAGMGGJEEDO.GCDEELHDMBN;
		}
		if (FAGMGGJEEDO.HNAIIEJPLEL != 0.0)
		{
			HNAIIEJPLEL = FAGMGGJEEDO.HNAIIEJPLEL;
		}
		if (FAGMGGJEEDO.FPEABFGCDNL)
		{
			FPEABFGCDNL = FAGMGGJEEDO.FPEABFGCDNL;
		}
		if (FAGMGGJEEDO.CAGCPLLIHIE != 0)
		{
			CAGCPLLIHIE = FAGMGGJEEDO.CAGCPLLIHIE;
		}
		NNCLPKLECEF.Add(FAGMGGJEEDO.NNCLPKLECEF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HIJHNIKPIGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIJHNIKPIGO);
		}
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		num += BIPDFCNLNBN.CalculateSize(ENNHGNDGHCL);
		if (IFPMPLJBFFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFPMPLJBFFC);
		}
		if (LOKCGPJKDHA)
		{
			num += 2;
		}
		if (PFLOKIFPBEC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PFLOKIFPBEC);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += ODIMHGKHINB.CalculateSize(FCOEGLMKBPE);
		num += KOOHDJNMFKI.CalculateSize(ODJPMJMFLOG);
		if (GCDEELHDMBN != 0.0)
		{
			num += 9;
		}
		if (HNAIIEJPLEL != 0.0)
		{
			num += 9;
		}
		if (FPEABFGCDNL)
		{
			num += 2;
		}
		if (CAGCPLLIHIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAGCPLLIHIE);
		}
		return num + NNCLPKLECEF.CalculateSize(HAFAIIIDOOD);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEJOBBHMBNI);
	}

	[DebuggerNonUserCode]
	public bool Equals(BEJOBBHMBNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HIJHNIKPIGO != FAGMGGJEEDO.HIJHNIKPIGO)
		{
			return false;
		}
		if (HGDCIDANMCL != FAGMGGJEEDO.HGDCIDANMCL)
		{
			return false;
		}
		if (!BIPDFCNLNBN.Equals(FAGMGGJEEDO.BIPDFCNLNBN))
		{
			return false;
		}
		if (IFPMPLJBFFC != FAGMGGJEEDO.IFPMPLJBFFC)
		{
			return false;
		}
		if (LOKCGPJKDHA != FAGMGGJEEDO.LOKCGPJKDHA)
		{
			return false;
		}
		if (PFLOKIFPBEC != FAGMGGJEEDO.PFLOKIFPBEC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!ODIMHGKHINB.Equals(FAGMGGJEEDO.ODIMHGKHINB))
		{
			return false;
		}
		if (!KOOHDJNMFKI.Equals(FAGMGGJEEDO.KOOHDJNMFKI))
		{
			return false;
		}
		if (GCDEELHDMBN != FAGMGGJEEDO.GCDEELHDMBN)
		{
			return false;
		}
		if (HNAIIEJPLEL != FAGMGGJEEDO.HNAIIEJPLEL)
		{
			return false;
		}
		if (FPEABFGCDNL != FAGMGGJEEDO.FPEABFGCDNL)
		{
			return false;
		}
		if (CAGCPLLIHIE != FAGMGGJEEDO.CAGCPLLIHIE)
		{
			return false;
		}
		if (!NNCLPKLECEF.Equals(FAGMGGJEEDO.NNCLPKLECEF))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return HIJHNIKPIGO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HIJHNIKPIGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HIJHNIKPIGO);
		}
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
		BIPDFCNLNBN.WriteTo(PIDKCNDGKEF, ENNHGNDGHCL);
		if (IFPMPLJBFFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(IFPMPLJBFFC);
		}
		if (LOKCGPJKDHA)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(LOKCGPJKDHA);
		}
		if (PFLOKIFPBEC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(PFLOKIFPBEC);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		ODIMHGKHINB.WriteTo(PIDKCNDGKEF, FCOEGLMKBPE);
		KOOHDJNMFKI.WriteTo(PIDKCNDGKEF, ODJPMJMFLOG);
		if (GCDEELHDMBN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(89);
			PIDKCNDGKEF.WriteDouble(GCDEELHDMBN);
		}
		if (HNAIIEJPLEL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(97);
			PIDKCNDGKEF.WriteDouble(HNAIIEJPLEL);
		}
		if (FPEABFGCDNL)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(FPEABFGCDNL);
		}
		if (CAGCPLLIHIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(CAGCPLLIHIE);
		}
		NNCLPKLECEF.WriteTo(PIDKCNDGKEF, HAFAIIIDOOD);
	}

	[DebuggerNonUserCode]
	public BEJOBBHMBNI()
	{
	}
}
