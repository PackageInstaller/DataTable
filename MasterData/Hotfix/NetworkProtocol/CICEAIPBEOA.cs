using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CICEAIPBEOA : IMessage<CICEAIPBEOA>, IMessage, IEquatable<CICEAIPBEOA>, IDeepCloneable<CICEAIPBEOA>, IBufferMessage
{
	public enum JPGJHNPEMJN
	{
		None = 0,
		EsExploreWeatherLog = 100,
		EsExploreOptLog = 101,
		EsExplorePoiLog = 102,
		EsExploreEnemyLog = 103,
		EsExploreInteractiveLog = 104,
		EsExploreEventLog = 105,
		EsExploreItemOptLog = 106,
		EsBlackMarketLog = 109
	}

	private static readonly MessageParser<CICEAIPBEOA> MMNJJHHIGGP = new MessageParser<CICEAIPBEOA>(() => new CICEAIPBEOA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int GEAIPNDJKKB = 2;

	private long PEIIPFJCHDD;

	public const int DAFDCECEMIG = 100;

	public const int FBGAJJECNNP = 101;

	public const int EJEGBLCGFMK = 102;

	public const int HDLLPPLGFAN = 103;

	public const int NEFNEIGAGEG = 104;

	public const int PAAJOHMHKHG = 105;

	public const int LDFGAKOFBNA = 106;

	public const int JLLLLEAMFCG = 109;

	private object DLPCJFDKIJE;

	private JPGJHNPEMJN AHBLBCPDILL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CICEAIPBEOA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssDarkzoneReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MGDDGOKJCKG
	{
		get
		{
			return PEIIPFJCHDD;
		}
		set
		{
			PEIIPFJCHDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLEAMLPDDFE NJBKLLEIGJG
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExploreWeatherLog)
			{
				return null;
			}
			return (FLEAMLPDDFE)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExploreWeatherLog : JPGJHNPEMJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GNJHPKDHNBK AGLNKHHEHKN
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExploreOptLog)
			{
				return null;
			}
			return (GNJHPKDHNBK)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExploreOptLog : JPGJHNPEMJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GIJAIAFHOCH CBEJBPIEFFK
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExplorePoiLog)
			{
				return null;
			}
			return (GIJAIAFHOCH)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExplorePoiLog : JPGJHNPEMJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMCGEBLNNHI KKHALHOALIK
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExploreEnemyLog)
			{
				return null;
			}
			return (HMCGEBLNNHI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExploreEnemyLog : JPGJHNPEMJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEPCAPJOKFP CHHBDKKGBNF
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExploreInteractiveLog)
			{
				return null;
			}
			return (KEPCAPJOKFP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExploreInteractiveLog : JPGJHNPEMJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAKEGJPHMHN MOEGFILOJBB
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExploreEventLog)
			{
				return null;
			}
			return (KAKEGJPHMHN)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExploreEventLog : JPGJHNPEMJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHJDGOFMPJI JOPOHNKPDFN
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsExploreItemOptLog)
			{
				return null;
			}
			return (BHJDGOFMPJI)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsExploreItemOptLog : JPGJHNPEMJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KNAMDKIPKHP PGLGLGINHIC
	{
		get
		{
			if (AHBLBCPDILL != JPGJHNPEMJN.EsBlackMarketLog)
			{
				return null;
			}
			return (KNAMDKIPKHP)DLPCJFDKIJE;
		}
		set
		{
			DLPCJFDKIJE = value;
			AHBLBCPDILL = ((value != null) ? JPGJHNPEMJN.EsBlackMarketLog : JPGJHNPEMJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPGJHNPEMJN IHBCKEAHHBA => AHBLBCPDILL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CICEAIPBEOA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CICEAIPBEOA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (MGDDGOKJCKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(MGDDGOKJCKG);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreWeatherLog)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(NJBKLLEIGJG);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(AGLNKHHEHKN);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExplorePoiLog)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(CBEJBPIEFFK);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEnemyLog)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(KKHALHOALIK);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreInteractiveLog)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(CHHBDKKGBNF);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEventLog)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(MOEGFILOJBB);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreItemOptLog)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(JOPOHNKPDFN);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsBlackMarketLog)
		{
			PIDKCNDGKEF.WriteRawTag(234, 6);
			PIDKCNDGKEF.WriteMessage(PGLGLGINHIC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CICEAIPBEOA(CICEAIPBEOA FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		PEIIPFJCHDD = FAGMGGJEEDO.PEIIPFJCHDD;
		switch (FAGMGGJEEDO.IHBCKEAHHBA)
		{
		case JPGJHNPEMJN.EsExploreWeatherLog:
			NJBKLLEIGJG = FAGMGGJEEDO.NJBKLLEIGJG.Clone();
			break;
		case JPGJHNPEMJN.EsExploreOptLog:
			AGLNKHHEHKN = FAGMGGJEEDO.AGLNKHHEHKN.Clone();
			break;
		case JPGJHNPEMJN.EsExplorePoiLog:
			CBEJBPIEFFK = FAGMGGJEEDO.CBEJBPIEFFK.Clone();
			break;
		case JPGJHNPEMJN.EsExploreEnemyLog:
			KKHALHOALIK = FAGMGGJEEDO.KKHALHOALIK.Clone();
			break;
		case JPGJHNPEMJN.EsExploreInteractiveLog:
			CHHBDKKGBNF = FAGMGGJEEDO.CHHBDKKGBNF.Clone();
			break;
		case JPGJHNPEMJN.EsExploreEventLog:
			MOEGFILOJBB = FAGMGGJEEDO.MOEGFILOJBB.Clone();
			break;
		case JPGJHNPEMJN.EsExploreItemOptLog:
			JOPOHNKPDFN = FAGMGGJEEDO.JOPOHNKPDFN.Clone();
			break;
		case JPGJHNPEMJN.EsBlackMarketLog:
			PGLGLGINHIC = FAGMGGJEEDO.PGLGLGINHIC.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void LJKDIGIGALB()
	{
		AHBLBCPDILL = JPGJHNPEMJN.None;
		DLPCJFDKIJE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (MGDDGOKJCKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MGDDGOKJCKG);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreWeatherLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NJBKLLEIGJG);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(AGLNKHHEHKN);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExplorePoiLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CBEJBPIEFFK);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEnemyLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKHALHOALIK);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreInteractiveLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CHHBDKKGBNF);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEventLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MOEGFILOJBB);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreItemOptLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JOPOHNKPDFN);
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsBlackMarketLog)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PGLGLGINHIC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CICEAIPBEOA Clone()
	{
		return new CICEAIPBEOA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MGDDGOKJCKG = NJLELAOLJLP.ReadInt64();
				break;
			case 802u:
			{
				FLEAMLPDDFE fLEAMLPDDFE = new FLEAMLPDDFE();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreWeatherLog)
				{
					fLEAMLPDDFE.MergeFrom(NJBKLLEIGJG);
				}
				NJLELAOLJLP.ReadMessage(fLEAMLPDDFE);
				NJBKLLEIGJG = fLEAMLPDDFE;
				break;
			}
			case 810u:
			{
				GNJHPKDHNBK gNJHPKDHNBK = new GNJHPKDHNBK();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreOptLog)
				{
					gNJHPKDHNBK.MergeFrom(AGLNKHHEHKN);
				}
				NJLELAOLJLP.ReadMessage(gNJHPKDHNBK);
				AGLNKHHEHKN = gNJHPKDHNBK;
				break;
			}
			case 818u:
			{
				GIJAIAFHOCH gIJAIAFHOCH = new GIJAIAFHOCH();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExplorePoiLog)
				{
					gIJAIAFHOCH.MergeFrom(CBEJBPIEFFK);
				}
				NJLELAOLJLP.ReadMessage(gIJAIAFHOCH);
				CBEJBPIEFFK = gIJAIAFHOCH;
				break;
			}
			case 826u:
			{
				HMCGEBLNNHI hMCGEBLNNHI = new HMCGEBLNNHI();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEnemyLog)
				{
					hMCGEBLNNHI.MergeFrom(KKHALHOALIK);
				}
				NJLELAOLJLP.ReadMessage(hMCGEBLNNHI);
				KKHALHOALIK = hMCGEBLNNHI;
				break;
			}
			case 834u:
			{
				KEPCAPJOKFP kEPCAPJOKFP = new KEPCAPJOKFP();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreInteractiveLog)
				{
					kEPCAPJOKFP.MergeFrom(CHHBDKKGBNF);
				}
				NJLELAOLJLP.ReadMessage(kEPCAPJOKFP);
				CHHBDKKGBNF = kEPCAPJOKFP;
				break;
			}
			case 842u:
			{
				KAKEGJPHMHN kAKEGJPHMHN = new KAKEGJPHMHN();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEventLog)
				{
					kAKEGJPHMHN.MergeFrom(MOEGFILOJBB);
				}
				NJLELAOLJLP.ReadMessage(kAKEGJPHMHN);
				MOEGFILOJBB = kAKEGJPHMHN;
				break;
			}
			case 850u:
			{
				BHJDGOFMPJI bHJDGOFMPJI = new BHJDGOFMPJI();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreItemOptLog)
				{
					bHJDGOFMPJI.MergeFrom(JOPOHNKPDFN);
				}
				NJLELAOLJLP.ReadMessage(bHJDGOFMPJI);
				JOPOHNKPDFN = bHJDGOFMPJI;
				break;
			}
			case 874u:
			{
				KNAMDKIPKHP kNAMDKIPKHP = new KNAMDKIPKHP();
				if (AHBLBCPDILL == JPGJHNPEMJN.EsBlackMarketLog)
				{
					kNAMDKIPKHP.MergeFrom(PGLGLGINHIC);
				}
				NJLELAOLJLP.ReadMessage(kNAMDKIPKHP);
				PGLGLGINHIC = kNAMDKIPKHP;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CICEAIPBEOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (MGDDGOKJCKG != FAGMGGJEEDO.MGDDGOKJCKG)
		{
			return false;
		}
		if (!object.Equals(NJBKLLEIGJG, FAGMGGJEEDO.NJBKLLEIGJG))
		{
			return false;
		}
		if (!object.Equals(AGLNKHHEHKN, FAGMGGJEEDO.AGLNKHHEHKN))
		{
			return false;
		}
		if (!object.Equals(CBEJBPIEFFK, FAGMGGJEEDO.CBEJBPIEFFK))
		{
			return false;
		}
		if (!object.Equals(KKHALHOALIK, FAGMGGJEEDO.KKHALHOALIK))
		{
			return false;
		}
		if (!object.Equals(CHHBDKKGBNF, FAGMGGJEEDO.CHHBDKKGBNF))
		{
			return false;
		}
		if (!object.Equals(MOEGFILOJBB, FAGMGGJEEDO.MOEGFILOJBB))
		{
			return false;
		}
		if (!object.Equals(JOPOHNKPDFN, FAGMGGJEEDO.JOPOHNKPDFN))
		{
			return false;
		}
		if (!object.Equals(PGLGLGINHIC, FAGMGGJEEDO.PGLGLGINHIC))
		{
			return false;
		}
		if (IHBCKEAHHBA != FAGMGGJEEDO.IHBCKEAHHBA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (MGDDGOKJCKG != 0L)
		{
			num ^= MGDDGOKJCKG.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreWeatherLog)
		{
			num ^= NJBKLLEIGJG.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreOptLog)
		{
			num ^= AGLNKHHEHKN.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExplorePoiLog)
		{
			num ^= CBEJBPIEFFK.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEnemyLog)
		{
			num ^= KKHALHOALIK.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreInteractiveLog)
		{
			num ^= CHHBDKKGBNF.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreEventLog)
		{
			num ^= MOEGFILOJBB.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsExploreItemOptLog)
		{
			num ^= JOPOHNKPDFN.GetHashCode();
		}
		if (AHBLBCPDILL == JPGJHNPEMJN.EsBlackMarketLog)
		{
			num ^= PGLGLGINHIC.GetHashCode();
		}
		num ^= (int)AHBLBCPDILL;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CICEAIPBEOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.MGDDGOKJCKG != 0L)
		{
			MGDDGOKJCKG = FAGMGGJEEDO.MGDDGOKJCKG;
		}
		switch (FAGMGGJEEDO.IHBCKEAHHBA)
		{
		case JPGJHNPEMJN.EsExploreWeatherLog:
			if (NJBKLLEIGJG == null)
			{
				NJBKLLEIGJG = new FLEAMLPDDFE();
			}
			NJBKLLEIGJG.MergeFrom(FAGMGGJEEDO.NJBKLLEIGJG);
			break;
		case JPGJHNPEMJN.EsExploreOptLog:
			if (AGLNKHHEHKN == null)
			{
				AGLNKHHEHKN = new GNJHPKDHNBK();
			}
			AGLNKHHEHKN.MergeFrom(FAGMGGJEEDO.AGLNKHHEHKN);
			break;
		case JPGJHNPEMJN.EsExplorePoiLog:
			if (CBEJBPIEFFK == null)
			{
				CBEJBPIEFFK = new GIJAIAFHOCH();
			}
			CBEJBPIEFFK.MergeFrom(FAGMGGJEEDO.CBEJBPIEFFK);
			break;
		case JPGJHNPEMJN.EsExploreEnemyLog:
			if (KKHALHOALIK == null)
			{
				KKHALHOALIK = new HMCGEBLNNHI();
			}
			KKHALHOALIK.MergeFrom(FAGMGGJEEDO.KKHALHOALIK);
			break;
		case JPGJHNPEMJN.EsExploreInteractiveLog:
			if (CHHBDKKGBNF == null)
			{
				CHHBDKKGBNF = new KEPCAPJOKFP();
			}
			CHHBDKKGBNF.MergeFrom(FAGMGGJEEDO.CHHBDKKGBNF);
			break;
		case JPGJHNPEMJN.EsExploreEventLog:
			if (MOEGFILOJBB == null)
			{
				MOEGFILOJBB = new KAKEGJPHMHN();
			}
			MOEGFILOJBB.MergeFrom(FAGMGGJEEDO.MOEGFILOJBB);
			break;
		case JPGJHNPEMJN.EsExploreItemOptLog:
			if (JOPOHNKPDFN == null)
			{
				JOPOHNKPDFN = new BHJDGOFMPJI();
			}
			JOPOHNKPDFN.MergeFrom(FAGMGGJEEDO.JOPOHNKPDFN);
			break;
		case JPGJHNPEMJN.EsBlackMarketLog:
			if (PGLGLGINHIC == null)
			{
				PGLGLGINHIC = new KNAMDKIPKHP();
			}
			PGLGLGINHIC.MergeFrom(FAGMGGJEEDO.PGLGLGINHIC);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
