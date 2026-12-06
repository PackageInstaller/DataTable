using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DFEIFKEFNDM : FNJFJGIKAEC, IMessage<DFEIFKEFNDM>, IMessage, IEquatable<DFEIFKEFNDM>, IDeepCloneable<DFEIFKEFNDM>
{
	private static readonly MessageParser<DFEIFKEFNDM> MMNJJHHIGGP = new MessageParser<DFEIFKEFNDM>(() => new DFEIFKEFNDM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 3;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int LHGPHGCBADB = 4;

	private JPKBLHJDOAI JOOJFPNGENP;

	public const int KPKNHBOFNKJ = 5;

	private string ICBMAKDANBF = "";

	public const int JGONOEEPKFB = 6;

	private string EJPGCNFNDAK = "";

	public const int JFGCFIKHGCG = 7;

	private string HOCPPMJILGA = "";

	public const int GKIGJNIHDFO = 8;

	private string LAPFGOEJDAB = "";

	public const int JEGJONGGDEA = 9;

	private string BNDEKPEHFGJ = "";

	public const int OJNKAGLAKHB = 10;

	private JPKBLHJDOAI ABONJJEDPGM;

	public const int BEPHEGOPNLN = 11;

	private JPKBLHJDOAI KFNHOFPDADN;

	[DebuggerNonUserCode]
	public static MessageParser<DFEIFKEFNDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageAdditionalGridInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KKNBBONEELM
	{
		get
		{
			return EJPGCNFNDAK;
		}
		set
		{
			EJPGCNFNDAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OPGMMCKPDLJ
	{
		get
		{
			return HOCPPMJILGA;
		}
		set
		{
			HOCPPMJILGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CNMIBIGOFIM
	{
		get
		{
			return LAPFGOEJDAB;
		}
		set
		{
			LAPFGOEJDAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HMHCOFKFNLO
	{
		get
		{
			return BNDEKPEHFGJ;
		}
		set
		{
			BNDEKPEHFGJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EFDKONBCKGP
	{
		get
		{
			return ABONJJEDPGM;
		}
		set
		{
			ABONJJEDPGM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FEJDIFPNLOP
	{
		get
		{
			return KFNHOFPDADN;
		}
		set
		{
			KFNHOFPDADN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public JPKBLHJDOAI PEHPKKFOKGN => LHDBHFGNLEJ;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public string GKKPGLELODG => KKNBBONEELM;

	public string FGKOPCBALLI => OPGMMCKPDLJ;

	public string IGDFCOAGHEB => CNMIBIGOFIM;

	public string NABOMIBIFIO => HMHCOFKFNLO;

	public JPKBLHJDOAI IGFOELMFLOP => EFDKONBCKGP;

	public JPKBLHJDOAI BHHHEMEGFNE => FEJDIFPNLOP;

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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (JOOJFPNGENP != null)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (KKNBBONEELM.Length != 0)
		{
			num ^= KKNBBONEELM.GetHashCode();
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num ^= OPGMMCKPDLJ.GetHashCode();
		}
		if (CNMIBIGOFIM.Length != 0)
		{
			num ^= CNMIBIGOFIM.GetHashCode();
		}
		if (HMHCOFKFNLO.Length != 0)
		{
			num ^= HMHCOFKFNLO.GetHashCode();
		}
		if (ABONJJEDPGM != null)
		{
			num ^= EFDKONBCKGP.GetHashCode();
		}
		if (KFNHOFPDADN != null)
		{
			num ^= FEJDIFPNLOP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DFEIFKEFNDM FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (!object.Equals(LHDBHFGNLEJ, FAGMGGJEEDO.LHDBHFGNLEJ))
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (KKNBBONEELM != FAGMGGJEEDO.KKNBBONEELM)
		{
			return false;
		}
		if (OPGMMCKPDLJ != FAGMGGJEEDO.OPGMMCKPDLJ)
		{
			return false;
		}
		if (CNMIBIGOFIM != FAGMGGJEEDO.CNMIBIGOFIM)
		{
			return false;
		}
		if (HMHCOFKFNLO != FAGMGGJEEDO.HMHCOFKFNLO)
		{
			return false;
		}
		if (!object.Equals(EFDKONBCKGP, FAGMGGJEEDO.EFDKONBCKGP))
		{
			return false;
		}
		if (!object.Equals(FEJDIFPNLOP, FAGMGGJEEDO.FEJDIFPNLOP))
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (JOOJFPNGENP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LHDBHFGNLEJ);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		if (KKNBBONEELM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KKNBBONEELM);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPGMMCKPDLJ);
		}
		if (CNMIBIGOFIM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CNMIBIGOFIM);
		}
		if (HMHCOFKFNLO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMHCOFKFNLO);
		}
		if (ABONJJEDPGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EFDKONBCKGP);
		}
		if (KFNHOFPDADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEJDIFPNLOP);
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 34u:
				if (JOOJFPNGENP == null)
				{
					JOOJFPNGENP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JOOJFPNGENP);
				break;
			case 42u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				KKNBBONEELM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				OPGMMCKPDLJ = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				CNMIBIGOFIM = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				HMHCOFKFNLO = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (ABONJJEDPGM == null)
				{
					ABONJJEDPGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ABONJJEDPGM);
				break;
			case 90u:
				if (KFNHOFPDADN == null)
				{
					KFNHOFPDADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KFNHOFPDADN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFEIFKEFNDM);
	}

	[DebuggerNonUserCode]
	public DFEIFKEFNDM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (JOOJFPNGENP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LHDBHFGNLEJ);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		if (KKNBBONEELM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KKNBBONEELM);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(OPGMMCKPDLJ);
		}
		if (CNMIBIGOFIM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CNMIBIGOFIM);
		}
		if (HMHCOFKFNLO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HMHCOFKFNLO);
		}
		if (ABONJJEDPGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(EFDKONBCKGP);
		}
		if (KFNHOFPDADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(FEJDIFPNLOP);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DFEIFKEFNDM(DFEIFKEFNDM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		LHDBHFGNLEJ = ((FAGMGGJEEDO.JOOJFPNGENP != null) ? FAGMGGJEEDO.LHDBHFGNLEJ.Clone() : null);
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		EJPGCNFNDAK = FAGMGGJEEDO.EJPGCNFNDAK;
		HOCPPMJILGA = FAGMGGJEEDO.HOCPPMJILGA;
		LAPFGOEJDAB = FAGMGGJEEDO.LAPFGOEJDAB;
		BNDEKPEHFGJ = FAGMGGJEEDO.BNDEKPEHFGJ;
		EFDKONBCKGP = ((FAGMGGJEEDO.ABONJJEDPGM != null) ? FAGMGGJEEDO.EFDKONBCKGP.Clone() : null);
		FEJDIFPNLOP = ((FAGMGGJEEDO.KFNHOFPDADN != null) ? FAGMGGJEEDO.FEJDIFPNLOP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public DFEIFKEFNDM Clone()
	{
		return new DFEIFKEFNDM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFEIFKEFNDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.JOOJFPNGENP != null)
		{
			if (JOOJFPNGENP == null)
			{
				JOOJFPNGENP = new JPKBLHJDOAI();
			}
			LHDBHFGNLEJ.MergeFrom(FAGMGGJEEDO.LHDBHFGNLEJ);
		}
		if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
		{
			JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
		}
		if (FAGMGGJEEDO.KKNBBONEELM.Length != 0)
		{
			KKNBBONEELM = FAGMGGJEEDO.KKNBBONEELM;
		}
		if (FAGMGGJEEDO.OPGMMCKPDLJ.Length != 0)
		{
			OPGMMCKPDLJ = FAGMGGJEEDO.OPGMMCKPDLJ;
		}
		if (FAGMGGJEEDO.CNMIBIGOFIM.Length != 0)
		{
			CNMIBIGOFIM = FAGMGGJEEDO.CNMIBIGOFIM;
		}
		if (FAGMGGJEEDO.HMHCOFKFNLO.Length != 0)
		{
			HMHCOFKFNLO = FAGMGGJEEDO.HMHCOFKFNLO;
		}
		if (FAGMGGJEEDO.ABONJJEDPGM != null)
		{
			if (ABONJJEDPGM == null)
			{
				ABONJJEDPGM = new JPKBLHJDOAI();
			}
			EFDKONBCKGP.MergeFrom(FAGMGGJEEDO.EFDKONBCKGP);
		}
		if (FAGMGGJEEDO.KFNHOFPDADN != null)
		{
			if (KFNHOFPDADN == null)
			{
				KFNHOFPDADN = new JPKBLHJDOAI();
			}
			FEJDIFPNLOP.MergeFrom(FAGMGGJEEDO.FEJDIFPNLOP);
		}
	}
}
