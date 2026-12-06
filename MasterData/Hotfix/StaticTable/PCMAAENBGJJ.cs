using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PCMAAENBGJJ : FNJFJGIKAEC, IMessage<PCMAAENBGJJ>, IMessage, IEquatable<PCMAAENBGJJ>, IDeepCloneable<PCMAAENBGJJ>
{
	private static readonly MessageParser<PCMAAENBGJJ> MMNJJHHIGGP = new MessageParser<PCMAAENBGJJ>(() => new PCMAAENBGJJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CCBFJGJCHBN = 2;

	private uint GMIPOBICKMA;

	public const int OBDIPCJGLJA = 3;

	private uint PBBLJHPHCPP;

	public const int EHMGDBJBADD = 4;

	private long LEGHPOFNCCE;

	public const int HFHNEBICPML = 5;

	private long ILNECKEJFMM;

	public const int IJAEKDHIDEM = 6;

	private string IDJKKBHFBOD = "";

	public const int BKGIHMNMJNB = 7;

	private JPKBLHJDOAI MIMAPACFCKE;

	public const int OPCOIBMPIIH = 8;

	private uint FHJCBNKIKBD;

	[DebuggerNonUserCode]
	public static MessageParser<PCMAAENBGJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothpartRecommendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AGGCOGFMJDJ
	{
		get
		{
			return GMIPOBICKMA;
		}
		set
		{
			GMIPOBICKMA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EEONJILHNMF
	{
		get
		{
			return PBBLJHPHCPP;
		}
		set
		{
			PBBLJHPHCPP = value;
		}
	}

	[DebuggerNonUserCode]
	public long MACDBCOMCLN
	{
		get
		{
			return LEGHPOFNCCE;
		}
		set
		{
			LEGHPOFNCCE = value;
		}
	}

	[DebuggerNonUserCode]
	public long LKHOJFPFBAF
	{
		get
		{
			return ILNECKEJFMM;
		}
		set
		{
			ILNECKEJFMM = value;
		}
	}

	[DebuggerNonUserCode]
	public string JLIOINNMGFA
	{
		get
		{
			return IDJKKBHFBOD;
		}
		set
		{
			IDJKKBHFBOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PDPNEJMLFAC
	{
		get
		{
			return MIMAPACFCKE;
		}
		set
		{
			MIMAPACFCKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFHBIMLPHPG
	{
		get
		{
			return FHJCBNKIKBD;
		}
		set
		{
			FHJCBNKIKBD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KPADBLELODA => AGGCOGFMJDJ;

	public uint NDAEOMFGCGE => EEONJILHNMF;

	public long MOJBCELMCFH => MACDBCOMCLN;

	public long FAGLEFNDPLG => LKHOJFPFBAF;

	public string FHIFPJMHLKC => JLIOINNMGFA;

	public JPKBLHJDOAI KDNLFKHNGFD => PDPNEJMLFAC;

	public uint DHGNJLHHIJN => NFHBIMLPHPG;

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
			case 16u:
				AGGCOGFMJDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EEONJILHNMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MACDBCOMCLN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				LKHOJFPFBAF = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				JLIOINNMGFA = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (MIMAPACFCKE == null)
				{
					MIMAPACFCKE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MIMAPACFCKE);
				break;
			case 64u:
				NFHBIMLPHPG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AGGCOGFMJDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGGCOGFMJDJ);
		}
		if (EEONJILHNMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEONJILHNMF);
		}
		if (MACDBCOMCLN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LKHOJFPFBAF);
		}
		if (JLIOINNMGFA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JLIOINNMGFA);
		}
		if (MIMAPACFCKE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PDPNEJMLFAC);
		}
		if (NFHBIMLPHPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFHBIMLPHPG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PCMAAENBGJJ FAGMGGJEEDO)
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
		if (AGGCOGFMJDJ != FAGMGGJEEDO.AGGCOGFMJDJ)
		{
			return false;
		}
		if (EEONJILHNMF != FAGMGGJEEDO.EEONJILHNMF)
		{
			return false;
		}
		if (MACDBCOMCLN != FAGMGGJEEDO.MACDBCOMCLN)
		{
			return false;
		}
		if (LKHOJFPFBAF != FAGMGGJEEDO.LKHOJFPFBAF)
		{
			return false;
		}
		if (JLIOINNMGFA != FAGMGGJEEDO.JLIOINNMGFA)
		{
			return false;
		}
		if (!object.Equals(PDPNEJMLFAC, FAGMGGJEEDO.PDPNEJMLFAC))
		{
			return false;
		}
		if (NFHBIMLPHPG != FAGMGGJEEDO.NFHBIMLPHPG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PCMAAENBGJJ(PCMAAENBGJJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GMIPOBICKMA = FAGMGGJEEDO.GMIPOBICKMA;
		PBBLJHPHCPP = FAGMGGJEEDO.PBBLJHPHCPP;
		LEGHPOFNCCE = FAGMGGJEEDO.LEGHPOFNCCE;
		ILNECKEJFMM = FAGMGGJEEDO.ILNECKEJFMM;
		IDJKKBHFBOD = FAGMGGJEEDO.IDJKKBHFBOD;
		PDPNEJMLFAC = ((FAGMGGJEEDO.MIMAPACFCKE != null) ? FAGMGGJEEDO.PDPNEJMLFAC.Clone() : null);
		FHJCBNKIKBD = FAGMGGJEEDO.FHJCBNKIKBD;
	}

	[DebuggerNonUserCode]
	public PCMAAENBGJJ Clone()
	{
		return new PCMAAENBGJJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AGGCOGFMJDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AGGCOGFMJDJ);
		}
		if (EEONJILHNMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EEONJILHNMF);
		}
		if (MACDBCOMCLN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(MACDBCOMCLN);
		}
		if (LKHOJFPFBAF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(LKHOJFPFBAF);
		}
		if (JLIOINNMGFA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JLIOINNMGFA);
		}
		if (MIMAPACFCKE != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PDPNEJMLFAC);
		}
		if (NFHBIMLPHPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NFHBIMLPHPG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PCMAAENBGJJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PCMAAENBGJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AGGCOGFMJDJ != 0)
		{
			AGGCOGFMJDJ = FAGMGGJEEDO.AGGCOGFMJDJ;
		}
		if (FAGMGGJEEDO.EEONJILHNMF != 0)
		{
			EEONJILHNMF = FAGMGGJEEDO.EEONJILHNMF;
		}
		if (FAGMGGJEEDO.MACDBCOMCLN != 0L)
		{
			MACDBCOMCLN = FAGMGGJEEDO.MACDBCOMCLN;
		}
		if (FAGMGGJEEDO.LKHOJFPFBAF != 0L)
		{
			LKHOJFPFBAF = FAGMGGJEEDO.LKHOJFPFBAF;
		}
		if (FAGMGGJEEDO.JLIOINNMGFA.Length != 0)
		{
			JLIOINNMGFA = FAGMGGJEEDO.JLIOINNMGFA;
		}
		if (FAGMGGJEEDO.MIMAPACFCKE != null)
		{
			if (MIMAPACFCKE == null)
			{
				MIMAPACFCKE = new JPKBLHJDOAI();
			}
			PDPNEJMLFAC.MergeFrom(FAGMGGJEEDO.PDPNEJMLFAC);
		}
		if (FAGMGGJEEDO.NFHBIMLPHPG != 0)
		{
			NFHBIMLPHPG = FAGMGGJEEDO.NFHBIMLPHPG;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCMAAENBGJJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AGGCOGFMJDJ != 0)
		{
			num ^= AGGCOGFMJDJ.GetHashCode();
		}
		if (EEONJILHNMF != 0)
		{
			num ^= EEONJILHNMF.GetHashCode();
		}
		if (MACDBCOMCLN != 0L)
		{
			num ^= MACDBCOMCLN.GetHashCode();
		}
		if (LKHOJFPFBAF != 0L)
		{
			num ^= LKHOJFPFBAF.GetHashCode();
		}
		if (JLIOINNMGFA.Length != 0)
		{
			num ^= JLIOINNMGFA.GetHashCode();
		}
		if (MIMAPACFCKE != null)
		{
			num ^= PDPNEJMLFAC.GetHashCode();
		}
		if (NFHBIMLPHPG != 0)
		{
			num ^= NFHBIMLPHPG.GetHashCode();
		}
		return num;
	}
}
