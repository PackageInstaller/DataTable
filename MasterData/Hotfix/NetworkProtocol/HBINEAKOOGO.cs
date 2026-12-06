using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HBINEAKOOGO : IMessage<HBINEAKOOGO>, IMessage, IEquatable<HBINEAKOOGO>, IDeepCloneable<HBINEAKOOGO>, IBufferMessage
{
	public enum EAAMDLNBDLB
	{
		None = 0,
		DifficultStageInfo = 2,
		GuildBattleInfo = 3,
		PvpInfo = 7,
		WeaponModInfo = 8
	}

	private static readonly MessageParser<HBINEAKOOGO> MMNJJHHIGGP = new MessageParser<HBINEAKOOGO>(() => new HBINEAKOOGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOIEMAEMNMG = 4;

	private bool DBOPGPNFBIK;

	public const int GMIJBHMMJPH = 5;

	private uint JCBGFDPAJJD;

	public const int MBKDANLEPDK = 6;

	private uint GCMIOPOCHGH;

	public const int EKOEEJOKDLP = 2;

	public const int CIDFBPJIKJL = 3;

	public const int LODBMJAAJGE = 7;

	public const int ALNBHEENEAH = 8;

	private object NEOAFFKAGNG;

	private EAAMDLNBDLB KCKMMBDNHIC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HBINEAKOOGO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PMKKMFLEAFD
	{
		get
		{
			return DBOPGPNFBIK;
		}
		set
		{
			DBOPGPNFBIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIMPIBEONGO LILOEGPCCBE
	{
		get
		{
			if (KCKMMBDNHIC != EAAMDLNBDLB.DifficultStageInfo)
			{
				return null;
			}
			return (NIMPIBEONGO)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? EAAMDLNBDLB.DifficultStageInfo : EAAMDLNBDLB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMJKHGDIEMO BKENNDJMADP
	{
		get
		{
			if (KCKMMBDNHIC != EAAMDLNBDLB.GuildBattleInfo)
			{
				return null;
			}
			return (IMJKHGDIEMO)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? EAAMDLNBDLB.GuildBattleInfo : EAAMDLNBDLB.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFAAPLHFEKM CHKKFHNDLNA
	{
		get
		{
			if (KCKMMBDNHIC != EAAMDLNBDLB.PvpInfo)
			{
				return null;
			}
			return (OFAAPLHFEKM)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? EAAMDLNBDLB.PvpInfo : EAAMDLNBDLB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IODJGOCLLGP JEACPPPFBFN
	{
		get
		{
			if (KCKMMBDNHIC != EAAMDLNBDLB.WeaponModInfo)
			{
				return null;
			}
			return (IODJGOCLLGP)NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
			KCKMMBDNHIC = ((value != null) ? EAAMDLNBDLB.WeaponModInfo : EAAMDLNBDLB.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAAMDLNBDLB GMGDNHHGALM => KCKMMBDNHIC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMKKMFLEAFD)
		{
			num += 2;
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.DifficultStageInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LILOEGPCCBE);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.GuildBattleInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKENNDJMADP);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.PvpInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHKKFHNDLNA);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.WeaponModInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEACPPPFBFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBINEAKOOGO Clone()
	{
		return new HBINEAKOOGO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMKKMFLEAFD)
		{
			num ^= PMKKMFLEAFD.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.DifficultStageInfo)
		{
			num ^= LILOEGPCCBE.GetHashCode();
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.GuildBattleInfo)
		{
			num ^= BKENNDJMADP.GetHashCode();
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.PvpInfo)
		{
			num ^= CHKKFHNDLNA.GetHashCode();
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.WeaponModInfo)
		{
			num ^= JEACPPPFBFN.GetHashCode();
		}
		num ^= (int)KCKMMBDNHIC;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void AGMFHEIEBCA()
	{
		KCKMMBDNHIC = EAAMDLNBDLB.None;
		NEOAFFKAGNG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HBINEAKOOGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMKKMFLEAFD)
		{
			PMKKMFLEAFD = FAGMGGJEEDO.PMKKMFLEAFD;
		}
		if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
		{
			DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		switch (FAGMGGJEEDO.GMGDNHHGALM)
		{
		case EAAMDLNBDLB.DifficultStageInfo:
			if (LILOEGPCCBE == null)
			{
				LILOEGPCCBE = new NIMPIBEONGO();
			}
			LILOEGPCCBE.MergeFrom(FAGMGGJEEDO.LILOEGPCCBE);
			break;
		case EAAMDLNBDLB.GuildBattleInfo:
			if (BKENNDJMADP == null)
			{
				BKENNDJMADP = new IMJKHGDIEMO();
			}
			BKENNDJMADP.MergeFrom(FAGMGGJEEDO.BKENNDJMADP);
			break;
		case EAAMDLNBDLB.PvpInfo:
			if (CHKKFHNDLNA == null)
			{
				CHKKFHNDLNA = new OFAAPLHFEKM();
			}
			CHKKFHNDLNA.MergeFrom(FAGMGGJEEDO.CHKKFHNDLNA);
			break;
		case EAAMDLNBDLB.WeaponModInfo:
			if (JEACPPPFBFN == null)
			{
				JEACPPPFBFN = new IODJGOCLLGP();
			}
			JEACPPPFBFN.MergeFrom(FAGMGGJEEDO.JEACPPPFBFN);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KCKMMBDNHIC == EAAMDLNBDLB.DifficultStageInfo)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LILOEGPCCBE);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.GuildBattleInfo)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BKENNDJMADP);
		}
		if (PMKKMFLEAFD)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(PMKKMFLEAFD);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.PvpInfo)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CHKKFHNDLNA);
		}
		if (KCKMMBDNHIC == EAAMDLNBDLB.WeaponModInfo)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JEACPPPFBFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HBINEAKOOGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMKKMFLEAFD != FAGMGGJEEDO.PMKKMFLEAFD)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(LILOEGPCCBE, FAGMGGJEEDO.LILOEGPCCBE))
		{
			return false;
		}
		if (!object.Equals(BKENNDJMADP, FAGMGGJEEDO.BKENNDJMADP))
		{
			return false;
		}
		if (!object.Equals(CHKKFHNDLNA, FAGMGGJEEDO.CHKKFHNDLNA))
		{
			return false;
		}
		if (!object.Equals(JEACPPPFBFN, FAGMGGJEEDO.JEACPPPFBFN))
		{
			return false;
		}
		if (GMGDNHHGALM != FAGMGGJEEDO.GMGDNHHGALM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 18u:
			{
				NIMPIBEONGO nIMPIBEONGO = new NIMPIBEONGO();
				if (KCKMMBDNHIC == EAAMDLNBDLB.DifficultStageInfo)
				{
					nIMPIBEONGO.MergeFrom(LILOEGPCCBE);
				}
				NJLELAOLJLP.ReadMessage(nIMPIBEONGO);
				LILOEGPCCBE = nIMPIBEONGO;
				break;
			}
			case 26u:
			{
				IMJKHGDIEMO iMJKHGDIEMO = new IMJKHGDIEMO();
				if (KCKMMBDNHIC == EAAMDLNBDLB.GuildBattleInfo)
				{
					iMJKHGDIEMO.MergeFrom(BKENNDJMADP);
				}
				NJLELAOLJLP.ReadMessage(iMJKHGDIEMO);
				BKENNDJMADP = iMJKHGDIEMO;
				break;
			}
			case 32u:
				PMKKMFLEAFD = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
			{
				OFAAPLHFEKM oFAAPLHFEKM = new OFAAPLHFEKM();
				if (KCKMMBDNHIC == EAAMDLNBDLB.PvpInfo)
				{
					oFAAPLHFEKM.MergeFrom(CHKKFHNDLNA);
				}
				NJLELAOLJLP.ReadMessage(oFAAPLHFEKM);
				CHKKFHNDLNA = oFAAPLHFEKM;
				break;
			}
			case 66u:
			{
				IODJGOCLLGP iODJGOCLLGP = new IODJGOCLLGP();
				if (KCKMMBDNHIC == EAAMDLNBDLB.WeaponModInfo)
				{
					iODJGOCLLGP.MergeFrom(JEACPPPFBFN);
				}
				NJLELAOLJLP.ReadMessage(iODJGOCLLGP);
				JEACPPPFBFN = iODJGOCLLGP;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBINEAKOOGO(HBINEAKOOGO FAGMGGJEEDO)
		: this()
	{
		DBOPGPNFBIK = FAGMGGJEEDO.DBOPGPNFBIK;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.GMGDNHHGALM)
		{
		case EAAMDLNBDLB.DifficultStageInfo:
			LILOEGPCCBE = FAGMGGJEEDO.LILOEGPCCBE.Clone();
			break;
		case EAAMDLNBDLB.GuildBattleInfo:
			BKENNDJMADP = FAGMGGJEEDO.BKENNDJMADP.Clone();
			break;
		case EAAMDLNBDLB.PvpInfo:
			CHKKFHNDLNA = FAGMGGJEEDO.CHKKFHNDLNA.Clone();
			break;
		case EAAMDLNBDLB.WeaponModInfo:
			JEACPPPFBFN = FAGMGGJEEDO.JEACPPPFBFN.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBINEAKOOGO()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBINEAKOOGO);
	}
}
