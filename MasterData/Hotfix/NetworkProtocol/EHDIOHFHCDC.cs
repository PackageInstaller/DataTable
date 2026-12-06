using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EHDIOHFHCDC : IMessage<EHDIOHFHCDC>, IMessage, IEquatable<EHDIOHFHCDC>, IDeepCloneable<EHDIOHFHCDC>, IBufferMessage
{
	public enum FHKCBIEABLL
	{
		None = 0,
		ChangeStatisticRoleInfo = 100,
		StatisticAddRoleDead = 101,
		ChangeStatisticKillCount = 102,
		ChangeStatisticObjectInfo = 103,
		ChangeStatisticRoleState = 104,
		ChangeStatisticHoldInfoState = 105,
		ChangeStatisticScore = 106
	}

	private static readonly MessageParser<EHDIOHFHCDC> MMNJJHHIGGP = new MessageParser<EHDIOHFHCDC>(() => new EHDIOHFHCDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAGGADAOGG = 1;

	private long CFAEOJCHKFF;

	public const int MHFOFEKGOCJ = 100;

	public const int DBIGNIHDHJA = 101;

	public const int KCNDABILENB = 102;

	public const int LDJEAEELKBG = 103;

	public const int EFJBGGIHOPO = 104;

	public const int BPOCIBJMJCG = 105;

	public const int ABCPGNJFMBB = 106;

	private object IFGEKNPHOLG;

	private FHKCBIEABLL NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EHDIOHFHCDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(61);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IEBJBCIMBDM
	{
		get
		{
			return CFAEOJCHKFF;
		}
		set
		{
			CFAEOJCHKFF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KNDOCCFLNND KCCNGPLNDFA
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.ChangeStatisticRoleInfo)
			{
				return null;
			}
			return (KNDOCCFLNND)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.ChangeStatisticRoleInfo : FHKCBIEABLL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOKJFGEJPGI EFBFPCDDIDH
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.StatisticAddRoleDead)
			{
				return null;
			}
			return (HOKJFGEJPGI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.StatisticAddRoleDead : FHKCBIEABLL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBEDHBKMNIB ALDAHJOHANL
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.ChangeStatisticKillCount)
			{
				return null;
			}
			return (CBEDHBKMNIB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.ChangeStatisticKillCount : FHKCBIEABLL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNHFBAHGGKH APBLIAINAMO
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.ChangeStatisticObjectInfo)
			{
				return null;
			}
			return (PNHFBAHGGKH)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.ChangeStatisticObjectInfo : FHKCBIEABLL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFAPIIMJJHM JIMCMHNPPNC
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.ChangeStatisticRoleState)
			{
				return null;
			}
			return (NFAPIIMJJHM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.ChangeStatisticRoleState : FHKCBIEABLL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LNALBMBFDJK PCDGBKECFKN
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.ChangeStatisticHoldInfoState)
			{
				return null;
			}
			return (LNALBMBFDJK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.ChangeStatisticHoldInfoState : FHKCBIEABLL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MINACOIKMJK KGEHFMNLPED
	{
		get
		{
			if (NFMKFPDAPIK != FHKCBIEABLL.ChangeStatisticScore)
			{
				return null;
			}
			return (MINACOIKMJK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? FHKCBIEABLL.ChangeStatisticScore : FHKCBIEABLL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHKCBIEABLL BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHDIOHFHCDC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EHDIOHFHCDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEBJBCIMBDM != FAGMGGJEEDO.IEBJBCIMBDM)
		{
			return false;
		}
		if (!object.Equals(KCCNGPLNDFA, FAGMGGJEEDO.KCCNGPLNDFA))
		{
			return false;
		}
		if (!object.Equals(EFBFPCDDIDH, FAGMGGJEEDO.EFBFPCDDIDH))
		{
			return false;
		}
		if (!object.Equals(ALDAHJOHANL, FAGMGGJEEDO.ALDAHJOHANL))
		{
			return false;
		}
		if (!object.Equals(APBLIAINAMO, FAGMGGJEEDO.APBLIAINAMO))
		{
			return false;
		}
		if (!object.Equals(JIMCMHNPPNC, FAGMGGJEEDO.JIMCMHNPPNC))
		{
			return false;
		}
		if (!object.Equals(PCDGBKECFKN, FAGMGGJEEDO.PCDGBKECFKN))
		{
			return false;
		}
		if (!object.Equals(KGEHFMNLPED, FAGMGGJEEDO.KGEHFMNLPED))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHDIOHFHCDC Clone()
	{
		return new EHDIOHFHCDC(this);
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
				IEBJBCIMBDM = NJLELAOLJLP.ReadInt64();
				break;
			case 802u:
			{
				KNDOCCFLNND kNDOCCFLNND = new KNDOCCFLNND();
				if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleInfo)
				{
					kNDOCCFLNND.MergeFrom(KCCNGPLNDFA);
				}
				NJLELAOLJLP.ReadMessage(kNDOCCFLNND);
				KCCNGPLNDFA = kNDOCCFLNND;
				break;
			}
			case 810u:
			{
				HOKJFGEJPGI hOKJFGEJPGI = new HOKJFGEJPGI();
				if (NFMKFPDAPIK == FHKCBIEABLL.StatisticAddRoleDead)
				{
					hOKJFGEJPGI.MergeFrom(EFBFPCDDIDH);
				}
				NJLELAOLJLP.ReadMessage(hOKJFGEJPGI);
				EFBFPCDDIDH = hOKJFGEJPGI;
				break;
			}
			case 818u:
			{
				CBEDHBKMNIB cBEDHBKMNIB = new CBEDHBKMNIB();
				if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticKillCount)
				{
					cBEDHBKMNIB.MergeFrom(ALDAHJOHANL);
				}
				NJLELAOLJLP.ReadMessage(cBEDHBKMNIB);
				ALDAHJOHANL = cBEDHBKMNIB;
				break;
			}
			case 826u:
			{
				PNHFBAHGGKH pNHFBAHGGKH = new PNHFBAHGGKH();
				if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticObjectInfo)
				{
					pNHFBAHGGKH.MergeFrom(APBLIAINAMO);
				}
				NJLELAOLJLP.ReadMessage(pNHFBAHGGKH);
				APBLIAINAMO = pNHFBAHGGKH;
				break;
			}
			case 834u:
			{
				NFAPIIMJJHM nFAPIIMJJHM = new NFAPIIMJJHM();
				if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleState)
				{
					nFAPIIMJJHM.MergeFrom(JIMCMHNPPNC);
				}
				NJLELAOLJLP.ReadMessage(nFAPIIMJJHM);
				JIMCMHNPPNC = nFAPIIMJJHM;
				break;
			}
			case 842u:
			{
				LNALBMBFDJK lNALBMBFDJK = new LNALBMBFDJK();
				if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticHoldInfoState)
				{
					lNALBMBFDJK.MergeFrom(PCDGBKECFKN);
				}
				NJLELAOLJLP.ReadMessage(lNALBMBFDJK);
				PCDGBKECFKN = lNALBMBFDJK;
				break;
			}
			case 850u:
			{
				MINACOIKMJK mINACOIKMJK = new MINACOIKMJK();
				if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticScore)
				{
					mINACOIKMJK.MergeFrom(KGEHFMNLPED);
				}
				NJLELAOLJLP.ReadMessage(mINACOIKMJK);
				KGEHFMNLPED = mINACOIKMJK;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EHDIOHFHCDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IEBJBCIMBDM != 0L)
		{
			IEBJBCIMBDM = FAGMGGJEEDO.IEBJBCIMBDM;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case FHKCBIEABLL.ChangeStatisticRoleInfo:
			if (KCCNGPLNDFA == null)
			{
				KCCNGPLNDFA = new KNDOCCFLNND();
			}
			KCCNGPLNDFA.MergeFrom(FAGMGGJEEDO.KCCNGPLNDFA);
			break;
		case FHKCBIEABLL.StatisticAddRoleDead:
			if (EFBFPCDDIDH == null)
			{
				EFBFPCDDIDH = new HOKJFGEJPGI();
			}
			EFBFPCDDIDH.MergeFrom(FAGMGGJEEDO.EFBFPCDDIDH);
			break;
		case FHKCBIEABLL.ChangeStatisticKillCount:
			if (ALDAHJOHANL == null)
			{
				ALDAHJOHANL = new CBEDHBKMNIB();
			}
			ALDAHJOHANL.MergeFrom(FAGMGGJEEDO.ALDAHJOHANL);
			break;
		case FHKCBIEABLL.ChangeStatisticObjectInfo:
			if (APBLIAINAMO == null)
			{
				APBLIAINAMO = new PNHFBAHGGKH();
			}
			APBLIAINAMO.MergeFrom(FAGMGGJEEDO.APBLIAINAMO);
			break;
		case FHKCBIEABLL.ChangeStatisticRoleState:
			if (JIMCMHNPPNC == null)
			{
				JIMCMHNPPNC = new NFAPIIMJJHM();
			}
			JIMCMHNPPNC.MergeFrom(FAGMGGJEEDO.JIMCMHNPPNC);
			break;
		case FHKCBIEABLL.ChangeStatisticHoldInfoState:
			if (PCDGBKECFKN == null)
			{
				PCDGBKECFKN = new LNALBMBFDJK();
			}
			PCDGBKECFKN.MergeFrom(FAGMGGJEEDO.PCDGBKECFKN);
			break;
		case FHKCBIEABLL.ChangeStatisticScore:
			if (KGEHFMNLPED == null)
			{
				KGEHFMNLPED = new MINACOIKMJK();
			}
			KGEHFMNLPED.MergeFrom(FAGMGGJEEDO.KGEHFMNLPED);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHDIOHFHCDC(EHDIOHFHCDC FAGMGGJEEDO)
		: this()
	{
		CFAEOJCHKFF = FAGMGGJEEDO.CFAEOJCHKFF;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case FHKCBIEABLL.ChangeStatisticRoleInfo:
			KCCNGPLNDFA = FAGMGGJEEDO.KCCNGPLNDFA.Clone();
			break;
		case FHKCBIEABLL.StatisticAddRoleDead:
			EFBFPCDDIDH = FAGMGGJEEDO.EFBFPCDDIDH.Clone();
			break;
		case FHKCBIEABLL.ChangeStatisticKillCount:
			ALDAHJOHANL = FAGMGGJEEDO.ALDAHJOHANL.Clone();
			break;
		case FHKCBIEABLL.ChangeStatisticObjectInfo:
			APBLIAINAMO = FAGMGGJEEDO.APBLIAINAMO.Clone();
			break;
		case FHKCBIEABLL.ChangeStatisticRoleState:
			JIMCMHNPPNC = FAGMGGJEEDO.JIMCMHNPPNC.Clone();
			break;
		case FHKCBIEABLL.ChangeStatisticHoldInfoState:
			PCDGBKECFKN = FAGMGGJEEDO.PCDGBKECFKN.Clone();
			break;
		case FHKCBIEABLL.ChangeStatisticScore:
			KGEHFMNLPED = FAGMGGJEEDO.KGEHFMNLPED.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEBJBCIMBDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEBJBCIMBDM);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(KCCNGPLNDFA);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.StatisticAddRoleDead)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(EFBFPCDDIDH);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticKillCount)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(ALDAHJOHANL);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticObjectInfo)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(APBLIAINAMO);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleState)
		{
			PIDKCNDGKEF.WriteRawTag(194, 6);
			PIDKCNDGKEF.WriteMessage(JIMCMHNPPNC);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticHoldInfoState)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(PCDGBKECFKN);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticScore)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(KGEHFMNLPED);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEBJBCIMBDM != 0L)
		{
			num ^= IEBJBCIMBDM.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleInfo)
		{
			num ^= KCCNGPLNDFA.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.StatisticAddRoleDead)
		{
			num ^= EFBFPCDDIDH.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticKillCount)
		{
			num ^= ALDAHJOHANL.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticObjectInfo)
		{
			num ^= APBLIAINAMO.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleState)
		{
			num ^= JIMCMHNPPNC.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticHoldInfoState)
		{
			num ^= PCDGBKECFKN.GetHashCode();
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticScore)
		{
			num ^= KGEHFMNLPED.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEBJBCIMBDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEBJBCIMBDM);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KCCNGPLNDFA);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.StatisticAddRoleDead)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EFBFPCDDIDH);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticKillCount)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ALDAHJOHANL);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticObjectInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(APBLIAINAMO);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticRoleState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JIMCMHNPPNC);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticHoldInfoState)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PCDGBKECFKN);
		}
		if (NFMKFPDAPIK == FHKCBIEABLL.ChangeStatisticScore)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KGEHFMNLPED);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHDIOHFHCDC()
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
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = FHKCBIEABLL.None;
		IFGEKNPHOLG = null;
	}
}
