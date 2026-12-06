using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBMLPMNPIMG : IMessage<NBMLPMNPIMG>, IMessage, IEquatable<NBMLPMNPIMG>, IDeepCloneable<NBMLPMNPIMG>, IBufferMessage
{
	public enum CAMKOECMOKG
	{
		None = 0,
		BattleGridAITagSpecialTarget = 100,
		GridGroupSpecialTarget = 101,
		NPCEnemyGroupTarget = 102
	}

	private static readonly MessageParser<NBMLPMNPIMG> MMNJJHHIGGP = new MessageParser<NBMLPMNPIMG>(() => new NBMLPMNPIMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int EBDPHNPNLGJ = 2;

	private int ECAGPLHKDIE;

	public const int HKKKCBGPEBO = 3;

	private int FEJJBALAEIF;

	public const int IMKHJDLJJOA = 4;

	private int AMHDGPMMEFH;

	public const int CAFMACIOPKA = 5;

	private static readonly FieldCodec<int> BLGFGLJLGBM = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> FFPDLHJAGGK = new RepeatedField<int>();

	public const int LJPODJHOMMB = 6;

	private int DAGABEGIKGM;

	public const int DCPNIIOJOCH = 7;

	private uint APNMEOPBCKI;

	public const int LIMNAGOOMAA = 100;

	public const int ODEMMKPABPL = 101;

	public const int HAKJJGLMACG = 102;

	private object IFGEKNPHOLG;

	private CAMKOECMOKG NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBMLPMNPIMG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NCNLJOAEJGK
	{
		get
		{
			return ECAGPLHKDIE;
		}
		set
		{
			ECAGPLHKDIE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> ELOBPFBJANG => FFPDLHJAGGK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AOONHPOCBBJ
	{
		get
		{
			return DAGABEGIKGM;
		}
		set
		{
			DAGABEGIKGM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPMMDLALJLL JGEOMIMFECF
	{
		get
		{
			if (NFMKFPDAPIK != CAMKOECMOKG.BattleGridAITagSpecialTarget)
			{
				return null;
			}
			return (NPMMDLALJLL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? CAMKOECMOKG.BattleGridAITagSpecialTarget : CAMKOECMOKG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBEGCDDEMGL OONDDKPCABO
	{
		get
		{
			if (NFMKFPDAPIK != CAMKOECMOKG.GridGroupSpecialTarget)
			{
				return null;
			}
			return (MBEGCDDEMGL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? CAMKOECMOKG.GridGroupSpecialTarget : CAMKOECMOKG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPLPDJEAEKI ODFENAKCOAF
	{
		get
		{
			if (NFMKFPDAPIK != CAMKOECMOKG.NPCEnemyGroupTarget)
			{
				return null;
			}
			return (FPLPDJEAEKI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? CAMKOECMOKG.NPCEnemyGroupTarget : CAMKOECMOKG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAMKOECMOKG BMNIEEOHEIA => NFMKFPDAPIK;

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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				NCNLJOAEJGK = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
			case 42u:
				FFPDLHJAGGK.AddEntriesFrom(ref NJLELAOLJLP, BLGFGLJLGBM);
				break;
			case 48u:
				AOONHPOCBBJ = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 802u:
			{
				NPMMDLALJLL nPMMDLALJLL = new NPMMDLALJLL();
				if (NFMKFPDAPIK == CAMKOECMOKG.BattleGridAITagSpecialTarget)
				{
					nPMMDLALJLL.MergeFrom(JGEOMIMFECF);
				}
				NJLELAOLJLP.ReadMessage(nPMMDLALJLL);
				JGEOMIMFECF = nPMMDLALJLL;
				break;
			}
			case 810u:
			{
				MBEGCDDEMGL mBEGCDDEMGL = new MBEGCDDEMGL();
				if (NFMKFPDAPIK == CAMKOECMOKG.GridGroupSpecialTarget)
				{
					mBEGCDDEMGL.MergeFrom(OONDDKPCABO);
				}
				NJLELAOLJLP.ReadMessage(mBEGCDDEMGL);
				OONDDKPCABO = mBEGCDDEMGL;
				break;
			}
			case 818u:
			{
				FPLPDJEAEKI fPLPDJEAEKI = new FPLPDJEAEKI();
				if (NFMKFPDAPIK == CAMKOECMOKG.NPCEnemyGroupTarget)
				{
					fPLPDJEAEKI.MergeFrom(ODFENAKCOAF);
				}
				NJLELAOLJLP.ReadMessage(fPLPDJEAEKI);
				ODFENAKCOAF = fPLPDJEAEKI;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (NCNLJOAEJGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCNLJOAEJGK);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GMMDDKGEFAI);
		}
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		num += FFPDLHJAGGK.CalculateSize(BLGFGLJLGBM);
		if (AOONHPOCBBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AOONHPOCBBJ);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.BattleGridAITagSpecialTarget)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JGEOMIMFECF);
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.GridGroupSpecialTarget)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(OONDDKPCABO);
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.NPCEnemyGroupTarget)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ODFENAKCOAF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBMLPMNPIMG Clone()
	{
		return new NBMLPMNPIMG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBMLPMNPIMG(NBMLPMNPIMG FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		ECAGPLHKDIE = FAGMGGJEEDO.ECAGPLHKDIE;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		FFPDLHJAGGK = FAGMGGJEEDO.FFPDLHJAGGK.Clone();
		DAGABEGIKGM = FAGMGGJEEDO.DAGABEGIKGM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case CAMKOECMOKG.BattleGridAITagSpecialTarget:
			JGEOMIMFECF = FAGMGGJEEDO.JGEOMIMFECF.Clone();
			break;
		case CAMKOECMOKG.GridGroupSpecialTarget:
			OONDDKPCABO = FAGMGGJEEDO.OONDDKPCABO.Clone();
			break;
		case CAMKOECMOKG.NPCEnemyGroupTarget:
			ODFENAKCOAF = FAGMGGJEEDO.ODFENAKCOAF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NBMLPMNPIMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.NCNLJOAEJGK != 0)
		{
			NCNLJOAEJGK = FAGMGGJEEDO.NCNLJOAEJGK;
		}
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
		if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
		{
			HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
		}
		FFPDLHJAGGK.Add(FAGMGGJEEDO.FFPDLHJAGGK);
		if (FAGMGGJEEDO.AOONHPOCBBJ != 0)
		{
			AOONHPOCBBJ = FAGMGGJEEDO.AOONHPOCBBJ;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case CAMKOECMOKG.BattleGridAITagSpecialTarget:
			if (JGEOMIMFECF == null)
			{
				JGEOMIMFECF = new NPMMDLALJLL();
			}
			JGEOMIMFECF.MergeFrom(FAGMGGJEEDO.JGEOMIMFECF);
			break;
		case CAMKOECMOKG.GridGroupSpecialTarget:
			if (OONDDKPCABO == null)
			{
				OONDDKPCABO = new MBEGCDDEMGL();
			}
			OONDDKPCABO.MergeFrom(FAGMGGJEEDO.OONDDKPCABO);
			break;
		case CAMKOECMOKG.NPCEnemyGroupTarget:
			if (ODFENAKCOAF == null)
			{
				ODFENAKCOAF = new FPLPDJEAEKI();
			}
			ODFENAKCOAF.MergeFrom(FAGMGGJEEDO.ODFENAKCOAF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBMLPMNPIMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (NCNLJOAEJGK != FAGMGGJEEDO.NCNLJOAEJGK)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (!FFPDLHJAGGK.Equals(FAGMGGJEEDO.FFPDLHJAGGK))
		{
			return false;
		}
		if (AOONHPOCBBJ != FAGMGGJEEDO.AOONHPOCBBJ)
		{
			return false;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(JGEOMIMFECF, FAGMGGJEEDO.JGEOMIMFECF))
		{
			return false;
		}
		if (!object.Equals(OONDDKPCABO, FAGMGGJEEDO.OONDDKPCABO))
		{
			return false;
		}
		if (!object.Equals(ODFENAKCOAF, FAGMGGJEEDO.ODFENAKCOAF))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBMLPMNPIMG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (NCNLJOAEJGK != 0)
		{
			num ^= NCNLJOAEJGK.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		num ^= FFPDLHJAGGK.GetHashCode();
		if (AOONHPOCBBJ != 0)
		{
			num ^= AOONHPOCBBJ.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.BattleGridAITagSpecialTarget)
		{
			num ^= JGEOMIMFECF.GetHashCode();
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.GridGroupSpecialTarget)
		{
			num ^= OONDDKPCABO.GetHashCode();
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.NPCEnemyGroupTarget)
		{
			num ^= ODFENAKCOAF.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBMLPMNPIMG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = CAMKOECMOKG.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (NCNLJOAEJGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NCNLJOAEJGK);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(GMMDDKGEFAI);
		}
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		FFPDLHJAGGK.WriteTo(ref PIDKCNDGKEF, BLGFGLJLGBM);
		if (AOONHPOCBBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(AOONHPOCBBJ);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.BattleGridAITagSpecialTarget)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(JGEOMIMFECF);
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.GridGroupSpecialTarget)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(OONDDKPCABO);
		}
		if (NFMKFPDAPIK == CAMKOECMOKG.NPCEnemyGroupTarget)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(ODFENAKCOAF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
