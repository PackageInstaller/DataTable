using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NDNNJNFBIOM : IMessage<NDNNJNFBIOM>, IMessage, IEquatable<NDNNJNFBIOM>, IDeepCloneable<NDNNJNFBIOM>, IBufferMessage
{
	public enum CDGHHJIPIMG
	{
		None = 0,
		Amo = 2,
		Back = 3,
		StageFight = 4,
		CardFlip = 5,
		CandyCatch = 6,
		Amo3D = 7,
		GuildWar = 8,
		EndlessTower = 9
	}

	private static readonly MessageParser<NDNNJNFBIOM> MMNJJHHIGGP = new MessageParser<NDNNJNFBIOM>(() => new NDNNJNFBIOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GNGCLDBIEGD = 1;

	private uint KFONFHDDGJP;

	public const int MPEHCKCOKNB = 2;

	public const int KCOKEIOGKFI = 3;

	public const int OKKICAOJDEE = 4;

	public const int EIJDCLCEACI = 5;

	public const int JCJFCBPGDJN = 6;

	public const int BPIGNMPPFKA = 7;

	public const int IDGKKGOEMHM = 8;

	public const int NKIBJLDMJKI = 9;

	private object EFMBBMABNCH;

	private CDGHHJIPIMG IHGOEENIBHD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NDNNJNFBIOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DIAOCBNCOLB
	{
		get
		{
			return KFONFHDDGJP;
		}
		set
		{
			KFONFHDDGJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BFBHGBACPNM NKOAIOIFDGG
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.Amo)
			{
				return null;
			}
			return (BFBHGBACPNM)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.Amo : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PFBMJKKPOLK KOEODCJFJFN
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.Back)
			{
				return null;
			}
			return (PFBMJKKPOLK)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.Back : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAJJKCIHFPE JDAGDLKAOOG
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.StageFight)
			{
				return null;
			}
			return (FAJJKCIHFPE)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.StageFight : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJACFHILIML DDOLBPDKLFN
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.CardFlip)
			{
				return null;
			}
			return (KJACFHILIML)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.CardFlip : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGPPKFLFFKO OILFOMOCDLP
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.CandyCatch)
			{
				return null;
			}
			return (CGPPKFLFFKO)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.CandyCatch : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLMEEOCOEFM BLAJJHJCIAG
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.Amo3D)
			{
				return null;
			}
			return (DLMEEOCOEFM)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.Amo3D : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPEDLJIAMGE FNBPNBPBPOC
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.GuildWar)
			{
				return null;
			}
			return (BPEDLJIAMGE)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.GuildWar : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGGGLHILBBH IKPHJOHAFBD
	{
		get
		{
			if (IHGOEENIBHD != CDGHHJIPIMG.EndlessTower)
			{
				return null;
			}
			return (EGGGLHILBBH)EFMBBMABNCH;
		}
		set
		{
			EFMBBMABNCH = value;
			IHGOEENIBHD = ((value != null) ? CDGHHJIPIMG.EndlessTower : CDGHHJIPIMG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDGHHJIPIMG EMGMEGJBKEA => IHGOEENIBHD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void HJEGPHPPPDC()
	{
		IHGOEENIBHD = CDGHHJIPIMG.None;
		EFMBBMABNCH = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DIAOCBNCOLB != 0)
		{
			num ^= DIAOCBNCOLB.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Amo)
		{
			num ^= NKOAIOIFDGG.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Back)
		{
			num ^= KOEODCJFJFN.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.StageFight)
		{
			num ^= JDAGDLKAOOG.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.CardFlip)
		{
			num ^= DDOLBPDKLFN.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.CandyCatch)
		{
			num ^= OILFOMOCDLP.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Amo3D)
		{
			num ^= BLAJJHJCIAG.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.GuildWar)
		{
			num ^= FNBPNBPBPOC.GetHashCode();
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.EndlessTower)
		{
			num ^= IKPHJOHAFBD.GetHashCode();
		}
		num ^= (int)IHGOEENIBHD;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 8u:
				DIAOCBNCOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
			{
				BFBHGBACPNM bFBHGBACPNM = new BFBHGBACPNM();
				if (IHGOEENIBHD == CDGHHJIPIMG.Amo)
				{
					bFBHGBACPNM.MergeFrom(NKOAIOIFDGG);
				}
				NJLELAOLJLP.ReadMessage(bFBHGBACPNM);
				NKOAIOIFDGG = bFBHGBACPNM;
				break;
			}
			case 26u:
			{
				PFBMJKKPOLK pFBMJKKPOLK = new PFBMJKKPOLK();
				if (IHGOEENIBHD == CDGHHJIPIMG.Back)
				{
					pFBMJKKPOLK.MergeFrom(KOEODCJFJFN);
				}
				NJLELAOLJLP.ReadMessage(pFBMJKKPOLK);
				KOEODCJFJFN = pFBMJKKPOLK;
				break;
			}
			case 34u:
			{
				FAJJKCIHFPE fAJJKCIHFPE = new FAJJKCIHFPE();
				if (IHGOEENIBHD == CDGHHJIPIMG.StageFight)
				{
					fAJJKCIHFPE.MergeFrom(JDAGDLKAOOG);
				}
				NJLELAOLJLP.ReadMessage(fAJJKCIHFPE);
				JDAGDLKAOOG = fAJJKCIHFPE;
				break;
			}
			case 42u:
			{
				KJACFHILIML kJACFHILIML = new KJACFHILIML();
				if (IHGOEENIBHD == CDGHHJIPIMG.CardFlip)
				{
					kJACFHILIML.MergeFrom(DDOLBPDKLFN);
				}
				NJLELAOLJLP.ReadMessage(kJACFHILIML);
				DDOLBPDKLFN = kJACFHILIML;
				break;
			}
			case 50u:
			{
				CGPPKFLFFKO cGPPKFLFFKO = new CGPPKFLFFKO();
				if (IHGOEENIBHD == CDGHHJIPIMG.CandyCatch)
				{
					cGPPKFLFFKO.MergeFrom(OILFOMOCDLP);
				}
				NJLELAOLJLP.ReadMessage(cGPPKFLFFKO);
				OILFOMOCDLP = cGPPKFLFFKO;
				break;
			}
			case 58u:
			{
				DLMEEOCOEFM dLMEEOCOEFM = new DLMEEOCOEFM();
				if (IHGOEENIBHD == CDGHHJIPIMG.Amo3D)
				{
					dLMEEOCOEFM.MergeFrom(BLAJJHJCIAG);
				}
				NJLELAOLJLP.ReadMessage(dLMEEOCOEFM);
				BLAJJHJCIAG = dLMEEOCOEFM;
				break;
			}
			case 66u:
			{
				BPEDLJIAMGE bPEDLJIAMGE = new BPEDLJIAMGE();
				if (IHGOEENIBHD == CDGHHJIPIMG.GuildWar)
				{
					bPEDLJIAMGE.MergeFrom(FNBPNBPBPOC);
				}
				NJLELAOLJLP.ReadMessage(bPEDLJIAMGE);
				FNBPNBPBPOC = bPEDLJIAMGE;
				break;
			}
			case 74u:
			{
				EGGGLHILBBH eGGGLHILBBH = new EGGGLHILBBH();
				if (IHGOEENIBHD == CDGHHJIPIMG.EndlessTower)
				{
					eGGGLHILBBH.MergeFrom(IKPHJOHAFBD);
				}
				NJLELAOLJLP.ReadMessage(eGGGLHILBBH);
				IKPHJOHAFBD = eGGGLHILBBH;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NDNNJNFBIOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DIAOCBNCOLB != FAGMGGJEEDO.DIAOCBNCOLB)
		{
			return false;
		}
		if (!object.Equals(NKOAIOIFDGG, FAGMGGJEEDO.NKOAIOIFDGG))
		{
			return false;
		}
		if (!object.Equals(KOEODCJFJFN, FAGMGGJEEDO.KOEODCJFJFN))
		{
			return false;
		}
		if (!object.Equals(JDAGDLKAOOG, FAGMGGJEEDO.JDAGDLKAOOG))
		{
			return false;
		}
		if (!object.Equals(DDOLBPDKLFN, FAGMGGJEEDO.DDOLBPDKLFN))
		{
			return false;
		}
		if (!object.Equals(OILFOMOCDLP, FAGMGGJEEDO.OILFOMOCDLP))
		{
			return false;
		}
		if (!object.Equals(BLAJJHJCIAG, FAGMGGJEEDO.BLAJJHJCIAG))
		{
			return false;
		}
		if (!object.Equals(FNBPNBPBPOC, FAGMGGJEEDO.FNBPNBPBPOC))
		{
			return false;
		}
		if (!object.Equals(IKPHJOHAFBD, FAGMGGJEEDO.IKPHJOHAFBD))
		{
			return false;
		}
		if (EMGMEGJBKEA != FAGMGGJEEDO.EMGMEGJBKEA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DIAOCBNCOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DIAOCBNCOLB);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Amo)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NKOAIOIFDGG);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Back)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KOEODCJFJFN);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.StageFight)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JDAGDLKAOOG);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.CardFlip)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DDOLBPDKLFN);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.CandyCatch)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OILFOMOCDLP);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Amo3D)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(BLAJJHJCIAG);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.GuildWar)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(FNBPNBPBPOC);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.EndlessTower)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(IKPHJOHAFBD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DIAOCBNCOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIAOCBNCOLB);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Amo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NKOAIOIFDGG);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Back)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOEODCJFJFN);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.StageFight)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JDAGDLKAOOG);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.CardFlip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDOLBPDKLFN);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.CandyCatch)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OILFOMOCDLP);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.Amo3D)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLAJJHJCIAG);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.GuildWar)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FNBPNBPBPOC);
		}
		if (IHGOEENIBHD == CDGHHJIPIMG.EndlessTower)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IKPHJOHAFBD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDNNJNFBIOM()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDNNJNFBIOM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NDNNJNFBIOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DIAOCBNCOLB != 0)
		{
			DIAOCBNCOLB = FAGMGGJEEDO.DIAOCBNCOLB;
		}
		switch (FAGMGGJEEDO.EMGMEGJBKEA)
		{
		case CDGHHJIPIMG.Amo:
			if (NKOAIOIFDGG == null)
			{
				NKOAIOIFDGG = new BFBHGBACPNM();
			}
			NKOAIOIFDGG.MergeFrom(FAGMGGJEEDO.NKOAIOIFDGG);
			break;
		case CDGHHJIPIMG.Back:
			if (KOEODCJFJFN == null)
			{
				KOEODCJFJFN = new PFBMJKKPOLK();
			}
			KOEODCJFJFN.MergeFrom(FAGMGGJEEDO.KOEODCJFJFN);
			break;
		case CDGHHJIPIMG.StageFight:
			if (JDAGDLKAOOG == null)
			{
				JDAGDLKAOOG = new FAJJKCIHFPE();
			}
			JDAGDLKAOOG.MergeFrom(FAGMGGJEEDO.JDAGDLKAOOG);
			break;
		case CDGHHJIPIMG.CardFlip:
			if (DDOLBPDKLFN == null)
			{
				DDOLBPDKLFN = new KJACFHILIML();
			}
			DDOLBPDKLFN.MergeFrom(FAGMGGJEEDO.DDOLBPDKLFN);
			break;
		case CDGHHJIPIMG.CandyCatch:
			if (OILFOMOCDLP == null)
			{
				OILFOMOCDLP = new CGPPKFLFFKO();
			}
			OILFOMOCDLP.MergeFrom(FAGMGGJEEDO.OILFOMOCDLP);
			break;
		case CDGHHJIPIMG.Amo3D:
			if (BLAJJHJCIAG == null)
			{
				BLAJJHJCIAG = new DLMEEOCOEFM();
			}
			BLAJJHJCIAG.MergeFrom(FAGMGGJEEDO.BLAJJHJCIAG);
			break;
		case CDGHHJIPIMG.GuildWar:
			if (FNBPNBPBPOC == null)
			{
				FNBPNBPBPOC = new BPEDLJIAMGE();
			}
			FNBPNBPBPOC.MergeFrom(FAGMGGJEEDO.FNBPNBPBPOC);
			break;
		case CDGHHJIPIMG.EndlessTower:
			if (IKPHJOHAFBD == null)
			{
				IKPHJOHAFBD = new EGGGLHILBBH();
			}
			IKPHJOHAFBD.MergeFrom(FAGMGGJEEDO.IKPHJOHAFBD);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDNNJNFBIOM Clone()
	{
		return new NDNNJNFBIOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDNNJNFBIOM(NDNNJNFBIOM FAGMGGJEEDO)
		: this()
	{
		KFONFHDDGJP = FAGMGGJEEDO.KFONFHDDGJP;
		switch (FAGMGGJEEDO.EMGMEGJBKEA)
		{
		case CDGHHJIPIMG.Amo:
			NKOAIOIFDGG = FAGMGGJEEDO.NKOAIOIFDGG.Clone();
			break;
		case CDGHHJIPIMG.Back:
			KOEODCJFJFN = FAGMGGJEEDO.KOEODCJFJFN.Clone();
			break;
		case CDGHHJIPIMG.StageFight:
			JDAGDLKAOOG = FAGMGGJEEDO.JDAGDLKAOOG.Clone();
			break;
		case CDGHHJIPIMG.CardFlip:
			DDOLBPDKLFN = FAGMGGJEEDO.DDOLBPDKLFN.Clone();
			break;
		case CDGHHJIPIMG.CandyCatch:
			OILFOMOCDLP = FAGMGGJEEDO.OILFOMOCDLP.Clone();
			break;
		case CDGHHJIPIMG.Amo3D:
			BLAJJHJCIAG = FAGMGGJEEDO.BLAJJHJCIAG.Clone();
			break;
		case CDGHHJIPIMG.GuildWar:
			FNBPNBPBPOC = FAGMGGJEEDO.FNBPNBPBPOC.Clone();
			break;
		case CDGHHJIPIMG.EndlessTower:
			IKPHJOHAFBD = FAGMGGJEEDO.IKPHJOHAFBD.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
