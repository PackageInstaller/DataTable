using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IPNPKHACNNM : IMessage<IPNPKHACNNM>, IMessage, IEquatable<IPNPKHACNNM>, IDeepCloneable<IPNPKHACNNM>, IBufferMessage, DJNHOCIIBMF
{
	public enum DIJBHEJPLBJ
	{
		None = 0,
		Difficulty = 2,
		Sect = 3,
		Gun = 4,
		Chip = 5,
		Precious = 6,
		Reopen = 7,
		GiveUp = 8,
		Start = 9
	}

	private static readonly MessageParser<IPNPKHACNNM> MMNJJHHIGGP = new MessageParser<IPNPKHACNNM>(() => new IPNPKHACNNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int DLGLBLBPFNP = 2;

	public const int AMDJDNMCBDJ = 3;

	public const int IJCMNFHNIKP = 4;

	public const int IEFOCOABIPB = 5;

	public const int BEDLFONJJDG = 6;

	public const int GIDDIBNCGNG = 7;

	public const int BIHMIDCIFJF = 8;

	public const int MLHNPMKKCGL = 9;

	private object OHFEHAPNGJM;

	private DIJBHEJPLBJ CLNMPJFHLOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IPNPKHACNNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.AMEDCHEOCHH MMDABBJGEAC
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Difficulty)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.AMEDCHEOCHH)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Difficulty : DIJBHEJPLBJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.KOGJMMDMFEG GFNLJFPHGHP
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Sect)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.KOGJMMDMFEG)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Sect : DIJBHEJPLBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI AFALBEJNOGK
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Gun)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Gun : DIJBHEJPLBJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC ONOMAMFCGBM
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Chip)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Chip : DIJBHEJPLBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH GDGDELMJCPI
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Precious)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Precious : DIJBHEJPLBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.PJCNCPMDLGA ENAKCOAMIHK
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Reopen)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.PJCNCPMDLGA)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Reopen : DIJBHEJPLBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.ANFLGALLNDG OHENKKNONHP
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.GiveUp)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.ANFLGALLNDG)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.GiveUp : DIJBHEJPLBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.DGLGNPDJDFO GKAJGGPDEPI
	{
		get
		{
			if (CLNMPJFHLOM != DIJBHEJPLBJ.Start)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.DGLGNPDJDFO)OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
			CLNMPJFHLOM = ((value != null) ? DIJBHEJPLBJ.Start : DIJBHEJPLBJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DIJBHEJPLBJ OPDOCCMGEPB => CLNMPJFHLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IPNPKHACNNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(MMDABBJGEAC, FAGMGGJEEDO.MMDABBJGEAC))
		{
			return false;
		}
		if (!object.Equals(GFNLJFPHGHP, FAGMGGJEEDO.GFNLJFPHGHP))
		{
			return false;
		}
		if (!object.Equals(AFALBEJNOGK, FAGMGGJEEDO.AFALBEJNOGK))
		{
			return false;
		}
		if (!object.Equals(ONOMAMFCGBM, FAGMGGJEEDO.ONOMAMFCGBM))
		{
			return false;
		}
		if (!object.Equals(GDGDELMJCPI, FAGMGGJEEDO.GDGDELMJCPI))
		{
			return false;
		}
		if (!object.Equals(ENAKCOAMIHK, FAGMGGJEEDO.ENAKCOAMIHK))
		{
			return false;
		}
		if (!object.Equals(OHENKKNONHP, FAGMGGJEEDO.OHENKKNONHP))
		{
			return false;
		}
		if (!object.Equals(GKAJGGPDEPI, FAGMGGJEEDO.GKAJGGPDEPI))
		{
			return false;
		}
		if (OPDOCCMGEPB != FAGMGGJEEDO.OPDOCCMGEPB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPNPKHACNNM()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Difficulty)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Sect)
		{
			num ^= GFNLJFPHGHP.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Gun)
		{
			num ^= AFALBEJNOGK.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Chip)
		{
			num ^= ONOMAMFCGBM.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Precious)
		{
			num ^= GDGDELMJCPI.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Reopen)
		{
			num ^= ENAKCOAMIHK.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.GiveUp)
		{
			num ^= OHENKKNONHP.GetHashCode();
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Start)
		{
			num ^= GKAJGGPDEPI.GetHashCode();
		}
		num ^= (int)CLNMPJFHLOM;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 24106u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPNPKHACNNM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IPNPKHACNNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case DIJBHEJPLBJ.Difficulty:
			if (MMDABBJGEAC == null)
			{
				MMDABBJGEAC = new AOBKBGLJFOB.GAGJJIHPMCP.AMEDCHEOCHH();
			}
			MMDABBJGEAC.MergeFrom(FAGMGGJEEDO.MMDABBJGEAC);
			break;
		case DIJBHEJPLBJ.Sect:
			if (GFNLJFPHGHP == null)
			{
				GFNLJFPHGHP = new AOBKBGLJFOB.GAGJJIHPMCP.KOGJMMDMFEG();
			}
			GFNLJFPHGHP.MergeFrom(FAGMGGJEEDO.GFNLJFPHGHP);
			break;
		case DIJBHEJPLBJ.Gun:
			if (AFALBEJNOGK == null)
			{
				AFALBEJNOGK = new AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI();
			}
			AFALBEJNOGK.MergeFrom(FAGMGGJEEDO.AFALBEJNOGK);
			break;
		case DIJBHEJPLBJ.Chip:
			if (ONOMAMFCGBM == null)
			{
				ONOMAMFCGBM = new AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC();
			}
			ONOMAMFCGBM.MergeFrom(FAGMGGJEEDO.ONOMAMFCGBM);
			break;
		case DIJBHEJPLBJ.Precious:
			if (GDGDELMJCPI == null)
			{
				GDGDELMJCPI = new AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH();
			}
			GDGDELMJCPI.MergeFrom(FAGMGGJEEDO.GDGDELMJCPI);
			break;
		case DIJBHEJPLBJ.Reopen:
			if (ENAKCOAMIHK == null)
			{
				ENAKCOAMIHK = new AOBKBGLJFOB.GAGJJIHPMCP.PJCNCPMDLGA();
			}
			ENAKCOAMIHK.MergeFrom(FAGMGGJEEDO.ENAKCOAMIHK);
			break;
		case DIJBHEJPLBJ.GiveUp:
			if (OHENKKNONHP == null)
			{
				OHENKKNONHP = new AOBKBGLJFOB.GAGJJIHPMCP.ANFLGALLNDG();
			}
			OHENKKNONHP.MergeFrom(FAGMGGJEEDO.OHENKKNONHP);
			break;
		case DIJBHEJPLBJ.Start:
			if (GKAJGGPDEPI == null)
			{
				GKAJGGPDEPI = new AOBKBGLJFOB.GAGJJIHPMCP.DGLGNPDJDFO();
			}
			GKAJGGPDEPI.MergeFrom(FAGMGGJEEDO.GKAJGGPDEPI);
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
	public void LPPKEJLDFIF()
	{
		CLNMPJFHLOM = DIJBHEJPLBJ.None;
		OHFEHAPNGJM = null;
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.AMEDCHEOCHH aMEDCHEOCHH = new AOBKBGLJFOB.GAGJJIHPMCP.AMEDCHEOCHH();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Difficulty)
				{
					aMEDCHEOCHH.MergeFrom(MMDABBJGEAC);
				}
				NJLELAOLJLP.ReadMessage(aMEDCHEOCHH);
				MMDABBJGEAC = aMEDCHEOCHH;
				break;
			}
			case 26u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.KOGJMMDMFEG kOGJMMDMFEG = new AOBKBGLJFOB.GAGJJIHPMCP.KOGJMMDMFEG();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Sect)
				{
					kOGJMMDMFEG.MergeFrom(GFNLJFPHGHP);
				}
				NJLELAOLJLP.ReadMessage(kOGJMMDMFEG);
				GFNLJFPHGHP = kOGJMMDMFEG;
				break;
			}
			case 34u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI hMFFGAECPOI = new AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Gun)
				{
					hMFFGAECPOI.MergeFrom(AFALBEJNOGK);
				}
				NJLELAOLJLP.ReadMessage(hMFFGAECPOI);
				AFALBEJNOGK = hMFFGAECPOI;
				break;
			}
			case 42u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC bJAAHNBMOJC = new AOBKBGLJFOB.GAGJJIHPMCP.BJAAHNBMOJC();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Chip)
				{
					bJAAHNBMOJC.MergeFrom(ONOMAMFCGBM);
				}
				NJLELAOLJLP.ReadMessage(bJAAHNBMOJC);
				ONOMAMFCGBM = bJAAHNBMOJC;
				break;
			}
			case 50u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH mBIOCEBIGBH = new AOBKBGLJFOB.GAGJJIHPMCP.MBIOCEBIGBH();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Precious)
				{
					mBIOCEBIGBH.MergeFrom(GDGDELMJCPI);
				}
				NJLELAOLJLP.ReadMessage(mBIOCEBIGBH);
				GDGDELMJCPI = mBIOCEBIGBH;
				break;
			}
			case 58u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.PJCNCPMDLGA pJCNCPMDLGA = new AOBKBGLJFOB.GAGJJIHPMCP.PJCNCPMDLGA();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Reopen)
				{
					pJCNCPMDLGA.MergeFrom(ENAKCOAMIHK);
				}
				NJLELAOLJLP.ReadMessage(pJCNCPMDLGA);
				ENAKCOAMIHK = pJCNCPMDLGA;
				break;
			}
			case 66u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.ANFLGALLNDG aNFLGALLNDG = new AOBKBGLJFOB.GAGJJIHPMCP.ANFLGALLNDG();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.GiveUp)
				{
					aNFLGALLNDG.MergeFrom(OHENKKNONHP);
				}
				NJLELAOLJLP.ReadMessage(aNFLGALLNDG);
				OHENKKNONHP = aNFLGALLNDG;
				break;
			}
			case 74u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.DGLGNPDJDFO dGLGNPDJDFO = new AOBKBGLJFOB.GAGJJIHPMCP.DGLGNPDJDFO();
				if (CLNMPJFHLOM == DIJBHEJPLBJ.Start)
				{
					dGLGNPDJDFO.MergeFrom(GKAJGGPDEPI);
				}
				NJLELAOLJLP.ReadMessage(dGLGNPDJDFO);
				GKAJGGPDEPI = dGLGNPDJDFO;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Difficulty)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MMDABBJGEAC);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Sect)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GFNLJFPHGHP);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Gun)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(AFALBEJNOGK);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Chip)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ONOMAMFCGBM);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Precious)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GDGDELMJCPI);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Reopen)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(ENAKCOAMIHK);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.GiveUp)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OHENKKNONHP);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Start)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(GKAJGGPDEPI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPNPKHACNNM Clone()
	{
		return new IPNPKHACNNM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPNPKHACNNM(IPNPKHACNNM FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		switch (FAGMGGJEEDO.OPDOCCMGEPB)
		{
		case DIJBHEJPLBJ.Difficulty:
			MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC.Clone();
			break;
		case DIJBHEJPLBJ.Sect:
			GFNLJFPHGHP = FAGMGGJEEDO.GFNLJFPHGHP.Clone();
			break;
		case DIJBHEJPLBJ.Gun:
			AFALBEJNOGK = FAGMGGJEEDO.AFALBEJNOGK.Clone();
			break;
		case DIJBHEJPLBJ.Chip:
			ONOMAMFCGBM = FAGMGGJEEDO.ONOMAMFCGBM.Clone();
			break;
		case DIJBHEJPLBJ.Precious:
			GDGDELMJCPI = FAGMGGJEEDO.GDGDELMJCPI.Clone();
			break;
		case DIJBHEJPLBJ.Reopen:
			ENAKCOAMIHK = FAGMGGJEEDO.ENAKCOAMIHK.Clone();
			break;
		case DIJBHEJPLBJ.GiveUp:
			OHENKKNONHP = FAGMGGJEEDO.OHENKKNONHP.Clone();
			break;
		case DIJBHEJPLBJ.Start:
			GKAJGGPDEPI = FAGMGGJEEDO.GKAJGGPDEPI.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Difficulty)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMDABBJGEAC);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Sect)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GFNLJFPHGHP);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Gun)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFALBEJNOGK);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Chip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONOMAMFCGBM);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Precious)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDGDELMJCPI);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Reopen)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ENAKCOAMIHK);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.GiveUp)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OHENKKNONHP);
		}
		if (CLNMPJFHLOM == DIJBHEJPLBJ.Start)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKAJGGPDEPI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
