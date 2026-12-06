using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPGHLAKJKEL : FNJFJGIKAEC, IMessage<DPGHLAKJKEL>, IMessage, IEquatable<DPGHLAKJKEL>, IDeepCloneable<DPGHLAKJKEL>
{
	private static readonly MessageParser<DPGHLAKJKEL> MMNJJHHIGGP = new MessageParser<DPGHLAKJKEL>(() => new DPGHLAKJKEL());

	public const int PBHANGOPDPO = 1;

	private uint FBCANIIOPFD;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PGBEPHMLAHB = 3;

	private uint GCOPAPDHFMH;

	public const int NNIACEFCOFE = 4;

	private string IPCJOKIAEFJ = "";

	public const int BBICGJAEEOJ = 5;

	private uint OOPCICFBGLO;

	public const int MKCBGJIIGOI = 6;

	private uint CLPCHHENAMK;

	public const int CJNAAJNBDDD = 7;

	private uint NIIEPDKCAGH;

	public const int OIONIHMKMEF = 8;

	private uint BFNDBGCGNCH;

	public const int AJEELKEBKOM = 9;

	private uint HGJDICMMJOP;

	public const int BNGFCJEEPBO = 10;

	private string HHMOKIFGNHJ = "";

	public const int KJIGEIEDHPK = 11;

	private uint AIDLLFENHFK;

	public const int KHLNGIMMMNC = 12;

	private uint INCNBFOGNKJ;

	public const int EOBMEKMDPLJ = 13;

	private uint AIDPCPCBMJH;

	public const int OILBJNLOKMD = 14;

	private static readonly MapField<uint, uint>.Codec GIIAOBGLEBC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 114u);

	private readonly MapField<uint, uint> FMFHJDPOOBO = new MapField<uint, uint>();

	public const int FLAKFIFMIJO = 15;

	private static readonly FieldCodec<uint> OFEONPBAEFF = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> GHOODEDOFNC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DPGHLAKJKEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DCDKMMAOHKO
	{
		get
		{
			return FBCANIIOPFD;
		}
		set
		{
			FBCANIIOPFD = value;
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
	public uint DOFBDHPABJD
	{
		get
		{
			return GCOPAPDHFMH;
		}
		set
		{
			GCOPAPDHFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JFALKJFCCDE
	{
		get
		{
			return IPCJOKIAEFJ;
		}
		set
		{
			IPCJOKIAEFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OCJHLDHJBDC
	{
		get
		{
			return OOPCICFBGLO;
		}
		set
		{
			OOPCICFBGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHNKHJBCFJM
	{
		get
		{
			return CLPCHHENAMK;
		}
		set
		{
			CLPCHHENAMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPDDDFABMGH
	{
		get
		{
			return BFNDBGCGNCH;
		}
		set
		{
			BFNDBGCGNCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBKJMJBEAHI
	{
		get
		{
			return HGJDICMMJOP;
		}
		set
		{
			HGJDICMMJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string ACHFPLGHAMM
	{
		get
		{
			return HHMOKIFGNHJ;
		}
		set
		{
			HHMOKIFGNHJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NIKNOIOPIFK
	{
		get
		{
			return AIDLLFENHFK;
		}
		set
		{
			AIDLLFENHFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KIDKGMADPCF
	{
		get
		{
			return INCNBFOGNKJ;
		}
		set
		{
			INCNBFOGNKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BMINIEEMPPI
	{
		get
		{
			return AIDPCPCBMJH;
		}
		set
		{
			AIDPCPCBMJH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JPGFLFFGBDP => FMFHJDPOOBO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MLJDAPMPBOO => GHOODEDOFNC;

	public uint DOGBJHGDLCP => DCDKMMAOHKO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint LGKIOPEAFFL => DOFBDHPABJD;

	public string EKONGNFEAPF => JFALKJFCCDE;

	public uint OLLHGAKAMBF => OCJHLDHJBDC;

	public uint KIAHDDCCKFI => JHNKHJBCFJM;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public uint BFDGHMIKELJ => JPDDDFABMGH;

	public uint OCFFOEAMHPL => MBKJMJBEAHI;

	public string NAOFKIBJAAD => ACHFPLGHAMM;

	public uint KGEOKDBMMCM => NIKNOIOPIFK;

	public uint KGDAABCFGNH => KIDKGMADPCF;

	public uint BECFPODMHFC => BMINIEEMPPI;

	public MapField<uint, uint> NNPCEJCEHNE => JPGFLFFGBDP;

	public RepeatedField<uint> BEFJEGNCFIP => MLJDAPMPBOO;

	[DebuggerNonUserCode]
	public bool Equals(DPGHLAKJKEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DCDKMMAOHKO != FAGMGGJEEDO.DCDKMMAOHKO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (DOFBDHPABJD != FAGMGGJEEDO.DOFBDHPABJD)
		{
			return false;
		}
		if (JFALKJFCCDE != FAGMGGJEEDO.JFALKJFCCDE)
		{
			return false;
		}
		if (OCJHLDHJBDC != FAGMGGJEEDO.OCJHLDHJBDC)
		{
			return false;
		}
		if (JHNKHJBCFJM != FAGMGGJEEDO.JHNKHJBCFJM)
		{
			return false;
		}
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (JPDDDFABMGH != FAGMGGJEEDO.JPDDDFABMGH)
		{
			return false;
		}
		if (MBKJMJBEAHI != FAGMGGJEEDO.MBKJMJBEAHI)
		{
			return false;
		}
		if (ACHFPLGHAMM != FAGMGGJEEDO.ACHFPLGHAMM)
		{
			return false;
		}
		if (NIKNOIOPIFK != FAGMGGJEEDO.NIKNOIOPIFK)
		{
			return false;
		}
		if (KIDKGMADPCF != FAGMGGJEEDO.KIDKGMADPCF)
		{
			return false;
		}
		if (BMINIEEMPPI != FAGMGGJEEDO.BMINIEEMPPI)
		{
			return false;
		}
		if (!JPGFLFFGBDP.Equals(FAGMGGJEEDO.JPGFLFFGBDP))
		{
			return false;
		}
		if (!GHOODEDOFNC.Equals(FAGMGGJEEDO.GHOODEDOFNC))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return DCDKMMAOHKO;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPGHLAKJKEL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DCDKMMAOHKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DCDKMMAOHKO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (DOFBDHPABJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DOFBDHPABJD);
		}
		if (JFALKJFCCDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JFALKJFCCDE);
		}
		if (OCJHLDHJBDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OCJHLDHJBDC);
		}
		if (JHNKHJBCFJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JHNKHJBCFJM);
		}
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (JPDDDFABMGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JPDDDFABMGH);
		}
		if (MBKJMJBEAHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MBKJMJBEAHI);
		}
		if (ACHFPLGHAMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(ACHFPLGHAMM);
		}
		if (NIKNOIOPIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NIKNOIOPIFK);
		}
		if (KIDKGMADPCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KIDKGMADPCF);
		}
		if (BMINIEEMPPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(BMINIEEMPPI);
		}
		FMFHJDPOOBO.WriteTo(PIDKCNDGKEF, GIIAOBGLEBC);
		GHOODEDOFNC.WriteTo(PIDKCNDGKEF, OFEONPBAEFF);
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
				DCDKMMAOHKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				DOFBDHPABJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JFALKJFCCDE = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				OCJHLDHJBDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JHNKHJBCFJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JPDDDFABMGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MBKJMJBEAHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				ACHFPLGHAMM = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				NIKNOIOPIFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				KIDKGMADPCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				BMINIEEMPPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				FMFHJDPOOBO.AddEntriesFrom(NJLELAOLJLP, GIIAOBGLEBC);
				break;
			case 120u:
			case 122u:
				GHOODEDOFNC.AddEntriesFrom(NJLELAOLJLP, OFEONPBAEFF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DPGHLAKJKEL()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DCDKMMAOHKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCDKMMAOHKO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (DOFBDHPABJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOFBDHPABJD);
		}
		if (JFALKJFCCDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFALKJFCCDE);
		}
		if (OCJHLDHJBDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCJHLDHJBDC);
		}
		if (JHNKHJBCFJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNKHJBCFJM);
		}
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (JPDDDFABMGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPDDDFABMGH);
		}
		if (MBKJMJBEAHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBKJMJBEAHI);
		}
		if (ACHFPLGHAMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ACHFPLGHAMM);
		}
		if (NIKNOIOPIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIKNOIOPIFK);
		}
		if (KIDKGMADPCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIDKGMADPCF);
		}
		if (BMINIEEMPPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMINIEEMPPI);
		}
		num += FMFHJDPOOBO.CalculateSize(GIIAOBGLEBC);
		return num + GHOODEDOFNC.CalculateSize(OFEONPBAEFF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPGHLAKJKEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DCDKMMAOHKO != 0)
		{
			DCDKMMAOHKO = FAGMGGJEEDO.DCDKMMAOHKO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.DOFBDHPABJD != 0)
		{
			DOFBDHPABJD = FAGMGGJEEDO.DOFBDHPABJD;
		}
		if (FAGMGGJEEDO.JFALKJFCCDE.Length != 0)
		{
			JFALKJFCCDE = FAGMGGJEEDO.JFALKJFCCDE;
		}
		if (FAGMGGJEEDO.OCJHLDHJBDC != 0)
		{
			OCJHLDHJBDC = FAGMGGJEEDO.OCJHLDHJBDC;
		}
		if (FAGMGGJEEDO.JHNKHJBCFJM != 0)
		{
			JHNKHJBCFJM = FAGMGGJEEDO.JHNKHJBCFJM;
		}
		if (FAGMGGJEEDO.JIIEFKICIIB != 0)
		{
			JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
		}
		if (FAGMGGJEEDO.JPDDDFABMGH != 0)
		{
			JPDDDFABMGH = FAGMGGJEEDO.JPDDDFABMGH;
		}
		if (FAGMGGJEEDO.MBKJMJBEAHI != 0)
		{
			MBKJMJBEAHI = FAGMGGJEEDO.MBKJMJBEAHI;
		}
		if (FAGMGGJEEDO.ACHFPLGHAMM.Length != 0)
		{
			ACHFPLGHAMM = FAGMGGJEEDO.ACHFPLGHAMM;
		}
		if (FAGMGGJEEDO.NIKNOIOPIFK != 0)
		{
			NIKNOIOPIFK = FAGMGGJEEDO.NIKNOIOPIFK;
		}
		if (FAGMGGJEEDO.KIDKGMADPCF != 0)
		{
			KIDKGMADPCF = FAGMGGJEEDO.KIDKGMADPCF;
		}
		if (FAGMGGJEEDO.BMINIEEMPPI != 0)
		{
			BMINIEEMPPI = FAGMGGJEEDO.BMINIEEMPPI;
		}
		FMFHJDPOOBO.Add(FAGMGGJEEDO.FMFHJDPOOBO);
		GHOODEDOFNC.Add(FAGMGGJEEDO.GHOODEDOFNC);
	}

	[DebuggerNonUserCode]
	public DPGHLAKJKEL(DPGHLAKJKEL FAGMGGJEEDO)
		: this()
	{
		FBCANIIOPFD = FAGMGGJEEDO.FBCANIIOPFD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCOPAPDHFMH = FAGMGGJEEDO.GCOPAPDHFMH;
		IPCJOKIAEFJ = FAGMGGJEEDO.IPCJOKIAEFJ;
		OOPCICFBGLO = FAGMGGJEEDO.OOPCICFBGLO;
		CLPCHHENAMK = FAGMGGJEEDO.CLPCHHENAMK;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		BFNDBGCGNCH = FAGMGGJEEDO.BFNDBGCGNCH;
		HGJDICMMJOP = FAGMGGJEEDO.HGJDICMMJOP;
		HHMOKIFGNHJ = FAGMGGJEEDO.HHMOKIFGNHJ;
		AIDLLFENHFK = FAGMGGJEEDO.AIDLLFENHFK;
		INCNBFOGNKJ = FAGMGGJEEDO.INCNBFOGNKJ;
		AIDPCPCBMJH = FAGMGGJEEDO.AIDPCPCBMJH;
		FMFHJDPOOBO = FAGMGGJEEDO.FMFHJDPOOBO.Clone();
		GHOODEDOFNC = FAGMGGJEEDO.GHOODEDOFNC.Clone();
	}

	[DebuggerNonUserCode]
	public DPGHLAKJKEL Clone()
	{
		return new DPGHLAKJKEL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCDKMMAOHKO != 0)
		{
			num ^= DCDKMMAOHKO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DOFBDHPABJD != 0)
		{
			num ^= DOFBDHPABJD.GetHashCode();
		}
		if (JFALKJFCCDE.Length != 0)
		{
			num ^= JFALKJFCCDE.GetHashCode();
		}
		if (OCJHLDHJBDC != 0)
		{
			num ^= OCJHLDHJBDC.GetHashCode();
		}
		if (JHNKHJBCFJM != 0)
		{
			num ^= JHNKHJBCFJM.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (JPDDDFABMGH != 0)
		{
			num ^= JPDDDFABMGH.GetHashCode();
		}
		if (MBKJMJBEAHI != 0)
		{
			num ^= MBKJMJBEAHI.GetHashCode();
		}
		if (ACHFPLGHAMM.Length != 0)
		{
			num ^= ACHFPLGHAMM.GetHashCode();
		}
		if (NIKNOIOPIFK != 0)
		{
			num ^= NIKNOIOPIFK.GetHashCode();
		}
		if (KIDKGMADPCF != 0)
		{
			num ^= KIDKGMADPCF.GetHashCode();
		}
		if (BMINIEEMPPI != 0)
		{
			num ^= BMINIEEMPPI.GetHashCode();
		}
		num ^= JPGFLFFGBDP.GetHashCode();
		return num ^ GHOODEDOFNC.GetHashCode();
	}
}
