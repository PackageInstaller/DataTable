using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DPDLFJPGOEA : FNJFJGIKAEC, IMessage<DPDLFJPGOEA>, IMessage, IEquatable<DPDLFJPGOEA>, IDeepCloneable<DPDLFJPGOEA>
{
	private static readonly MessageParser<DPDLFJPGOEA> MMNJJHHIGGP = new MessageParser<DPDLFJPGOEA>(() => new DPDLFJPGOEA());

	public const int OKKDLCDMPNH = 1;

	private uint NGNAHNBJGNG;

	public const int ILGNCEKLDCI = 2;

	private uint JNLKMFNAODC;

	public const int JKDIFLCEFCE = 3;

	private uint AJCAOLCPKLJ;

	public const int FLFOIOBHBNG = 4;

	private uint KOFGMPLENHC;

	public const int NDAGJNOJBIP = 5;

	private uint KAELIFKAJMK;

	public const int GNKBFDBKOBP = 6;

	private uint GGEHBHAODEP;

	public const int LPDMKABEHLJ = 7;

	private string PPEKMLDDNND = "";

	public const int PBPHLOKBNAK = 8;

	private string LIKDOEKGPCA = "";

	public const int HGDPAEDOMCG = 9;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<DPDLFJPGOEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCompositeActionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PLICOCCGIGE
	{
		get
		{
			return NGNAHNBJGNG;
		}
		set
		{
			NGNAHNBJGNG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBEKEBJGJGJ
	{
		get
		{
			return KOFGMPLENHC;
		}
		set
		{
			KOFGMPLENHC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGFNEAKACDG
	{
		get
		{
			return KAELIFKAJMK;
		}
		set
		{
			KAELIFKAJMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPEILMDEOON
	{
		get
		{
			return GGEHBHAODEP;
		}
		set
		{
			GGEHBHAODEP = value;
		}
	}

	[DebuggerNonUserCode]
	public string OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBNKKFCMJAI
	{
		get
		{
			return LIKDOEKGPCA;
		}
		set
		{
			LIKDOEKGPCA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint NEFLNFPCDFO => PLICOCCGIGE;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public uint FDDMBOMMIPI => BDFOCHGIHLA;

	public uint ECLELPKIONA => BBEKEBJGJGJ;

	public uint GGJLKLIECAM => NGFNEAKACDG;

	public uint EHEMNOHPNOM => OPEILMDEOON;

	public string KOPEKKOAHAD => OMPKIALFHKL;

	public string AEFGIBDDDPM => CBNKKFCMJAI;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public bool Equals(DPDLFJPGOEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PLICOCCGIGE != FAGMGGJEEDO.PLICOCCGIGE)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		if (BBEKEBJGJGJ != FAGMGGJEEDO.BBEKEBJGJGJ)
		{
			return false;
		}
		if (NGFNEAKACDG != FAGMGGJEEDO.NGFNEAKACDG)
		{
			return false;
		}
		if (OPEILMDEOON != FAGMGGJEEDO.OPEILMDEOON)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CBNKKFCMJAI != FAGMGGJEEDO.CBNKKFCMJAI)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DPDLFJPGOEA()
	{
	}

	public override long GetID()
	{
		return PLICOCCGIGE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PLICOCCGIGE != 0)
		{
			num ^= PLICOCCGIGE.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (BBEKEBJGJGJ != 0)
		{
			num ^= BBEKEBJGJGJ.GetHashCode();
		}
		if (NGFNEAKACDG != 0)
		{
			num ^= NGFNEAKACDG.GetHashCode();
		}
		if (OPEILMDEOON != 0)
		{
			num ^= OPEILMDEOON.GetHashCode();
		}
		if (OMPKIALFHKL.Length != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CBNKKFCMJAI.Length != 0)
		{
			num ^= CBNKKFCMJAI.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DPDLFJPGOEA Clone()
	{
		return new DPDLFJPGOEA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPDLFJPGOEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PLICOCCGIGE != 0)
			{
				PLICOCCGIGE = FAGMGGJEEDO.PLICOCCGIGE;
			}
			if (FAGMGGJEEDO.LCGJGHODNLB != 0)
			{
				LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
			}
			if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
			{
				BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
			}
			if (FAGMGGJEEDO.BBEKEBJGJGJ != 0)
			{
				BBEKEBJGJGJ = FAGMGGJEEDO.BBEKEBJGJGJ;
			}
			if (FAGMGGJEEDO.NGFNEAKACDG != 0)
			{
				NGFNEAKACDG = FAGMGGJEEDO.NGFNEAKACDG;
			}
			if (FAGMGGJEEDO.OPEILMDEOON != 0)
			{
				OPEILMDEOON = FAGMGGJEEDO.OPEILMDEOON;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL.Length != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.CBNKKFCMJAI.Length != 0)
			{
				CBNKKFCMJAI = FAGMGGJEEDO.CBNKKFCMJAI;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PLICOCCGIGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PLICOCCGIGE);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		if (BBEKEBJGJGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BBEKEBJGJGJ);
		}
		if (NGFNEAKACDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NGFNEAKACDG);
		}
		if (OPEILMDEOON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OPEILMDEOON);
		}
		if (OMPKIALFHKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(OMPKIALFHKL);
		}
		if (CBNKKFCMJAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CBNKKFCMJAI);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PLICOCCGIGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLICOCCGIGE);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		if (BBEKEBJGJGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBEKEBJGJGJ);
		}
		if (NGFNEAKACDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGFNEAKACDG);
		}
		if (OPEILMDEOON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPEILMDEOON);
		}
		if (OMPKIALFHKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMPKIALFHKL);
		}
		if (CBNKKFCMJAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBNKKFCMJAI);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPDLFJPGOEA);
	}

	[DebuggerNonUserCode]
	public DPDLFJPGOEA(DPDLFJPGOEA FAGMGGJEEDO)
		: this()
	{
		NGNAHNBJGNG = FAGMGGJEEDO.NGNAHNBJGNG;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		KOFGMPLENHC = FAGMGGJEEDO.KOFGMPLENHC;
		KAELIFKAJMK = FAGMGGJEEDO.KAELIFKAJMK;
		GGEHBHAODEP = FAGMGGJEEDO.GGEHBHAODEP;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LIKDOEKGPCA = FAGMGGJEEDO.LIKDOEKGPCA;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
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
				PLICOCCGIGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BBEKEBJGJGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NGFNEAKACDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OPEILMDEOON = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OMPKIALFHKL = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				CBNKKFCMJAI = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
