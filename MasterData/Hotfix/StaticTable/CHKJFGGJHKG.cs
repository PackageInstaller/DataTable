using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHKJFGGJHKG : FNJFJGIKAEC, IMessage<CHKJFGGJHKG>, IMessage, IEquatable<CHKJFGGJHKG>, IDeepCloneable<CHKJFGGJHKG>
{
	private static readonly MessageParser<CHKJFGGJHKG> MMNJJHHIGGP = new MessageParser<CHKJFGGJHKG>(() => new CHKJFGGJHKG());

	public const int PMLNJHKPEAH = 1;

	private static readonly FieldCodec<uint> FICMININKGK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> BKCFLAFKGDC = new RepeatedField<uint>();

	public const int KOCKPIJHGPJ = 2;

	private uint BGPICPBOELA;

	public const int GDBAFJBKGHG = 3;

	private string HKFCGIKBOOD = "";

	public const int MAFFNAJODHH = 4;

	private string OKGDDFGDHGF = "";

	public const int OHJFEJJMJOJ = 5;

	private string LFMIKFCAAPG = "";

	public const int NGAHFHOGKHD = 6;

	private string GNLKODOLHMM = "";

	public const int APIDKJELNFM = 7;

	private string AODOBMACCBE = "";

	public const int KKNMLBILBBE = 8;

	private string EIIGBMNDKFI = "";

	public const int HENOGHFKOIL = 9;

	private string IJHAMPEMHMI = "";

	public const int HIEPOIMKMOE = 10;

	private string DKPKOHBJFBA = "";

	[DebuggerNonUserCode]
	public static MessageParser<CHKJFGGJHKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GlobalCharacterReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBBBINPAADO => BKCFLAFKGDC;

	[DebuggerNonUserCode]
	public uint NMNOIKMOOOB
	{
		get
		{
			return BGPICPBOELA;
		}
		set
		{
			BGPICPBOELA = value;
		}
	}

	[DebuggerNonUserCode]
	public string PBMFGKOCPAB
	{
		get
		{
			return HKFCGIKBOOD;
		}
		set
		{
			HKFCGIKBOOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EGJPNHIHMNK
	{
		get
		{
			return OKGDDFGDHGF;
		}
		set
		{
			OKGDDFGDHGF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OAAMHDIBHPM
	{
		get
		{
			return LFMIKFCAAPG;
		}
		set
		{
			LFMIKFCAAPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HOKHDMNEOPM
	{
		get
		{
			return GNLKODOLHMM;
		}
		set
		{
			GNLKODOLHMM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NCFLAPAJBKE
	{
		get
		{
			return AODOBMACCBE;
		}
		set
		{
			AODOBMACCBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JOKNANAINJC
	{
		get
		{
			return EIIGBMNDKFI;
		}
		set
		{
			EIIGBMNDKFI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PJLJNJMGGJL
	{
		get
		{
			return IJHAMPEMHMI;
		}
		set
		{
			IJHAMPEMHMI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OGECBIMGOBM
	{
		get
		{
			return DKPKOHBJFBA;
		}
		set
		{
			DKPKOHBJFBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHKJFGGJHKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BKCFLAFKGDC.Add(FAGMGGJEEDO.BKCFLAFKGDC);
			if (FAGMGGJEEDO.NMNOIKMOOOB != 0)
			{
				NMNOIKMOOOB = FAGMGGJEEDO.NMNOIKMOOOB;
			}
			if (FAGMGGJEEDO.PBMFGKOCPAB.Length != 0)
			{
				PBMFGKOCPAB = FAGMGGJEEDO.PBMFGKOCPAB;
			}
			if (FAGMGGJEEDO.EGJPNHIHMNK.Length != 0)
			{
				EGJPNHIHMNK = FAGMGGJEEDO.EGJPNHIHMNK;
			}
			if (FAGMGGJEEDO.OAAMHDIBHPM.Length != 0)
			{
				OAAMHDIBHPM = FAGMGGJEEDO.OAAMHDIBHPM;
			}
			if (FAGMGGJEEDO.HOKHDMNEOPM.Length != 0)
			{
				HOKHDMNEOPM = FAGMGGJEEDO.HOKHDMNEOPM;
			}
			if (FAGMGGJEEDO.NCFLAPAJBKE.Length != 0)
			{
				NCFLAPAJBKE = FAGMGGJEEDO.NCFLAPAJBKE;
			}
			if (FAGMGGJEEDO.JOKNANAINJC.Length != 0)
			{
				JOKNANAINJC = FAGMGGJEEDO.JOKNANAINJC;
			}
			if (FAGMGGJEEDO.PJLJNJMGGJL.Length != 0)
			{
				PJLJNJMGGJL = FAGMGGJEEDO.PJLJNJMGGJL;
			}
			if (FAGMGGJEEDO.OGECBIMGOBM.Length != 0)
			{
				OGECBIMGOBM = FAGMGGJEEDO.OGECBIMGOBM;
			}
		}
	}

	[DebuggerNonUserCode]
	public CHKJFGGJHKG Clone()
	{
		return new CHKJFGGJHKG(this);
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
		num += BKCFLAFKGDC.CalculateSize(FICMININKGK);
		if (NMNOIKMOOOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNOIKMOOOB);
		}
		if (PBMFGKOCPAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PBMFGKOCPAB);
		}
		if (EGJPNHIHMNK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EGJPNHIHMNK);
		}
		if (OAAMHDIBHPM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAAMHDIBHPM);
		}
		if (HOKHDMNEOPM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HOKHDMNEOPM);
		}
		if (NCFLAPAJBKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NCFLAPAJBKE);
		}
		if (JOKNANAINJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JOKNANAINJC);
		}
		if (PJLJNJMGGJL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PJLJNJMGGJL);
		}
		if (OGECBIMGOBM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OGECBIMGOBM);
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
			case 10u:
				BKCFLAFKGDC.AddEntriesFrom(NJLELAOLJLP, FICMININKGK);
				break;
			case 16u:
				NMNOIKMOOOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PBMFGKOCPAB = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				EGJPNHIHMNK = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				OAAMHDIBHPM = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				HOKHDMNEOPM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NCFLAPAJBKE = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				JOKNANAINJC = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				PJLJNJMGGJL = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				OGECBIMGOBM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CHKJFGGJHKG(CHKJFGGJHKG FAGMGGJEEDO)
		: this()
	{
		BKCFLAFKGDC = FAGMGGJEEDO.BKCFLAFKGDC.Clone();
		BGPICPBOELA = FAGMGGJEEDO.BGPICPBOELA;
		HKFCGIKBOOD = FAGMGGJEEDO.HKFCGIKBOOD;
		OKGDDFGDHGF = FAGMGGJEEDO.OKGDDFGDHGF;
		LFMIKFCAAPG = FAGMGGJEEDO.LFMIKFCAAPG;
		GNLKODOLHMM = FAGMGGJEEDO.GNLKODOLHMM;
		AODOBMACCBE = FAGMGGJEEDO.AODOBMACCBE;
		EIIGBMNDKFI = FAGMGGJEEDO.EIIGBMNDKFI;
		IJHAMPEMHMI = FAGMGGJEEDO.IJHAMPEMHMI;
		DKPKOHBJFBA = FAGMGGJEEDO.DKPKOHBJFBA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		BKCFLAFKGDC.WriteTo(PIDKCNDGKEF, FICMININKGK);
		if (NMNOIKMOOOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NMNOIKMOOOB);
		}
		if (PBMFGKOCPAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PBMFGKOCPAB);
		}
		if (EGJPNHIHMNK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EGJPNHIHMNK);
		}
		if (OAAMHDIBHPM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OAAMHDIBHPM);
		}
		if (HOKHDMNEOPM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HOKHDMNEOPM);
		}
		if (NCFLAPAJBKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NCFLAPAJBKE);
		}
		if (JOKNANAINJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(JOKNANAINJC);
		}
		if (PJLJNJMGGJL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(PJLJNJMGGJL);
		}
		if (OGECBIMGOBM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(OGECBIMGOBM);
		}
	}

	[DebuggerNonUserCode]
	public CHKJFGGJHKG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHKJFGGJHKG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BKCFLAFKGDC.GetHashCode();
		if (NMNOIKMOOOB != 0)
		{
			num ^= NMNOIKMOOOB.GetHashCode();
		}
		if (PBMFGKOCPAB.Length != 0)
		{
			num ^= PBMFGKOCPAB.GetHashCode();
		}
		if (EGJPNHIHMNK.Length != 0)
		{
			num ^= EGJPNHIHMNK.GetHashCode();
		}
		if (OAAMHDIBHPM.Length != 0)
		{
			num ^= OAAMHDIBHPM.GetHashCode();
		}
		if (HOKHDMNEOPM.Length != 0)
		{
			num ^= HOKHDMNEOPM.GetHashCode();
		}
		if (NCFLAPAJBKE.Length != 0)
		{
			num ^= NCFLAPAJBKE.GetHashCode();
		}
		if (JOKNANAINJC.Length != 0)
		{
			num ^= JOKNANAINJC.GetHashCode();
		}
		if (PJLJNJMGGJL.Length != 0)
		{
			num ^= PJLJNJMGGJL.GetHashCode();
		}
		if (OGECBIMGOBM.Length != 0)
		{
			num ^= OGECBIMGOBM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public bool Equals(CHKJFGGJHKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BKCFLAFKGDC.Equals(FAGMGGJEEDO.BKCFLAFKGDC))
		{
			return false;
		}
		if (NMNOIKMOOOB != FAGMGGJEEDO.NMNOIKMOOOB)
		{
			return false;
		}
		if (PBMFGKOCPAB != FAGMGGJEEDO.PBMFGKOCPAB)
		{
			return false;
		}
		if (EGJPNHIHMNK != FAGMGGJEEDO.EGJPNHIHMNK)
		{
			return false;
		}
		if (OAAMHDIBHPM != FAGMGGJEEDO.OAAMHDIBHPM)
		{
			return false;
		}
		if (HOKHDMNEOPM != FAGMGGJEEDO.HOKHDMNEOPM)
		{
			return false;
		}
		if (NCFLAPAJBKE != FAGMGGJEEDO.NCFLAPAJBKE)
		{
			return false;
		}
		if (JOKNANAINJC != FAGMGGJEEDO.JOKNANAINJC)
		{
			return false;
		}
		if (PJLJNJMGGJL != FAGMGGJEEDO.PJLJNJMGGJL)
		{
			return false;
		}
		if (OGECBIMGOBM != FAGMGGJEEDO.OGECBIMGOBM)
		{
			return false;
		}
		return true;
	}
}
