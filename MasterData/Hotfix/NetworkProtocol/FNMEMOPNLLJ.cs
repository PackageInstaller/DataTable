using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNMEMOPNLLJ : IMessage<FNMEMOPNLLJ>, IMessage, IEquatable<FNMEMOPNLLJ>, IDeepCloneable<FNMEMOPNLLJ>, IBufferMessage
{
	public enum LAFOEDJNBLG
	{
		None = 0,
		BuffResult = 100,
		ChargeResult = 102,
		MovementResult = 103,
		MassTransmitResult = 105,
		BatchResult = 106,
		SelfTeleportResultPB = 107,
		CustomizedChargeResultPB = 108,
		AboardResult = 109,
		RotateResult = 110
	}

	private static readonly MessageParser<FNMEMOPNLLJ> MMNJJHHIGGP = new MessageParser<FNMEMOPNLLJ>(() => new FNMEMOPNLLJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CNILLFDEKME = 1;

	private int IHOPMBGELOL;

	public const int JOGMAEHJEGE = 2;

	private static readonly FieldCodec<GCENHIFKCIF> BCCCIJFPODM = FieldCodec.ForMessage(18u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> FMKGOLCJMLO = new RepeatedField<GCENHIFKCIF>();

	public const int OEBLAHGCOIK = 100;

	public const int BPNBLGABGJJ = 102;

	public const int EKHLLJHMKFF = 103;

	public const int OMNIDEAJHLO = 105;

	public const int LAKCDMPHDBK = 106;

	public const int FGPOHOKBIBD = 107;

	public const int FGBLKAPJKEF = 108;

	public const int KGLGGPNFOHC = 109;

	public const int HOBFJFEALGP = 110;

	private object IFGEKNPHOLG;

	private LAFOEDJNBLG NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FNMEMOPNLLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JNJMGPMMKMM
	{
		get
		{
			return IHOPMBGELOL;
		}
		set
		{
			IHOPMBGELOL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GCENHIFKCIF> DGHIFOILNPO => FMKGOLCJMLO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNLCCKMBEMN GHNIPGEEMII
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.BuffResult)
			{
				return null;
			}
			return (GNLCCKMBEMN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.BuffResult : LAFOEDJNBLG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGDAOKGJLOM LLPBAEMMHKK
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.ChargeResult)
			{
				return null;
			}
			return (AGDAOKGJLOM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.ChargeResult : LAFOEDJNBLG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCBFPNABIOG EECGLANFGAP
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.MovementResult)
			{
				return null;
			}
			return (NCBFPNABIOG)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.MovementResult : LAFOEDJNBLG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEJAFALBCFB BONCCEDJAIE
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.MassTransmitResult)
			{
				return null;
			}
			return (FEJAFALBCFB)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.MassTransmitResult : LAFOEDJNBLG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCHNIIDFKPL DLHONEBEKMH
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.BatchResult)
			{
				return null;
			}
			return (GCHNIIDFKPL)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.BatchResult : LAFOEDJNBLG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KGLDGJKODAC CEHHDHNFMAD
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.SelfTeleportResultPB)
			{
				return null;
			}
			return (KGLDGJKODAC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.SelfTeleportResultPB : LAFOEDJNBLG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEPCNBNNHLC NDMBEFFDCJN
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.CustomizedChargeResultPB)
			{
				return null;
			}
			return (HEPCNBNNHLC)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.CustomizedChargeResultPB : LAFOEDJNBLG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHJENMPDLOM GKKLJPAENAA
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.AboardResult)
			{
				return null;
			}
			return (MHJENMPDLOM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.AboardResult : LAFOEDJNBLG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLOILAHJBKM PIBKDLHGHEF
	{
		get
		{
			if (NFMKFPDAPIK != LAFOEDJNBLG.RotateResult)
			{
				return null;
			}
			return (MLOILAHJBKM)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? LAFOEDJNBLG.RotateResult : LAFOEDJNBLG.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LAFOEDJNBLG BMNIEEOHEIA => NFMKFPDAPIK;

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
				JNJMGPMMKMM = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				FMKGOLCJMLO.AddEntriesFrom(ref NJLELAOLJLP, BCCCIJFPODM);
				break;
			case 802u:
			{
				GNLCCKMBEMN gNLCCKMBEMN = new GNLCCKMBEMN();
				if (NFMKFPDAPIK == LAFOEDJNBLG.BuffResult)
				{
					gNLCCKMBEMN.MergeFrom(GHNIPGEEMII);
				}
				NJLELAOLJLP.ReadMessage(gNLCCKMBEMN);
				GHNIPGEEMII = gNLCCKMBEMN;
				break;
			}
			case 818u:
			{
				AGDAOKGJLOM aGDAOKGJLOM = new AGDAOKGJLOM();
				if (NFMKFPDAPIK == LAFOEDJNBLG.ChargeResult)
				{
					aGDAOKGJLOM.MergeFrom(LLPBAEMMHKK);
				}
				NJLELAOLJLP.ReadMessage(aGDAOKGJLOM);
				LLPBAEMMHKK = aGDAOKGJLOM;
				break;
			}
			case 826u:
			{
				NCBFPNABIOG nCBFPNABIOG = new NCBFPNABIOG();
				if (NFMKFPDAPIK == LAFOEDJNBLG.MovementResult)
				{
					nCBFPNABIOG.MergeFrom(EECGLANFGAP);
				}
				NJLELAOLJLP.ReadMessage(nCBFPNABIOG);
				EECGLANFGAP = nCBFPNABIOG;
				break;
			}
			case 842u:
			{
				FEJAFALBCFB fEJAFALBCFB = new FEJAFALBCFB();
				if (NFMKFPDAPIK == LAFOEDJNBLG.MassTransmitResult)
				{
					fEJAFALBCFB.MergeFrom(BONCCEDJAIE);
				}
				NJLELAOLJLP.ReadMessage(fEJAFALBCFB);
				BONCCEDJAIE = fEJAFALBCFB;
				break;
			}
			case 850u:
			{
				GCHNIIDFKPL gCHNIIDFKPL = new GCHNIIDFKPL();
				if (NFMKFPDAPIK == LAFOEDJNBLG.BatchResult)
				{
					gCHNIIDFKPL.MergeFrom(DLHONEBEKMH);
				}
				NJLELAOLJLP.ReadMessage(gCHNIIDFKPL);
				DLHONEBEKMH = gCHNIIDFKPL;
				break;
			}
			case 858u:
			{
				KGLDGJKODAC kGLDGJKODAC = new KGLDGJKODAC();
				if (NFMKFPDAPIK == LAFOEDJNBLG.SelfTeleportResultPB)
				{
					kGLDGJKODAC.MergeFrom(CEHHDHNFMAD);
				}
				NJLELAOLJLP.ReadMessage(kGLDGJKODAC);
				CEHHDHNFMAD = kGLDGJKODAC;
				break;
			}
			case 866u:
			{
				HEPCNBNNHLC hEPCNBNNHLC = new HEPCNBNNHLC();
				if (NFMKFPDAPIK == LAFOEDJNBLG.CustomizedChargeResultPB)
				{
					hEPCNBNNHLC.MergeFrom(NDMBEFFDCJN);
				}
				NJLELAOLJLP.ReadMessage(hEPCNBNNHLC);
				NDMBEFFDCJN = hEPCNBNNHLC;
				break;
			}
			case 874u:
			{
				MHJENMPDLOM mHJENMPDLOM = new MHJENMPDLOM();
				if (NFMKFPDAPIK == LAFOEDJNBLG.AboardResult)
				{
					mHJENMPDLOM.MergeFrom(GKKLJPAENAA);
				}
				NJLELAOLJLP.ReadMessage(mHJENMPDLOM);
				GKKLJPAENAA = mHJENMPDLOM;
				break;
			}
			case 882u:
			{
				MLOILAHJBKM mLOILAHJBKM = new MLOILAHJBKM();
				if (NFMKFPDAPIK == LAFOEDJNBLG.RotateResult)
				{
					mLOILAHJBKM.MergeFrom(PIBKDLHGHEF);
				}
				NJLELAOLJLP.ReadMessage(mLOILAHJBKM);
				PIBKDLHGHEF = mLOILAHJBKM;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNMEMOPNLLJ(FNMEMOPNLLJ FAGMGGJEEDO)
		: this()
	{
		IHOPMBGELOL = FAGMGGJEEDO.IHOPMBGELOL;
		FMKGOLCJMLO = FAGMGGJEEDO.FMKGOLCJMLO.Clone();
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case LAFOEDJNBLG.BuffResult:
			GHNIPGEEMII = FAGMGGJEEDO.GHNIPGEEMII.Clone();
			break;
		case LAFOEDJNBLG.ChargeResult:
			LLPBAEMMHKK = FAGMGGJEEDO.LLPBAEMMHKK.Clone();
			break;
		case LAFOEDJNBLG.MovementResult:
			EECGLANFGAP = FAGMGGJEEDO.EECGLANFGAP.Clone();
			break;
		case LAFOEDJNBLG.MassTransmitResult:
			BONCCEDJAIE = FAGMGGJEEDO.BONCCEDJAIE.Clone();
			break;
		case LAFOEDJNBLG.BatchResult:
			DLHONEBEKMH = FAGMGGJEEDO.DLHONEBEKMH.Clone();
			break;
		case LAFOEDJNBLG.SelfTeleportResultPB:
			CEHHDHNFMAD = FAGMGGJEEDO.CEHHDHNFMAD.Clone();
			break;
		case LAFOEDJNBLG.CustomizedChargeResultPB:
			NDMBEFFDCJN = FAGMGGJEEDO.NDMBEFFDCJN.Clone();
			break;
		case LAFOEDJNBLG.AboardResult:
			GKKLJPAENAA = FAGMGGJEEDO.GKKLJPAENAA.Clone();
			break;
		case LAFOEDJNBLG.RotateResult:
			PIBKDLHGHEF = FAGMGGJEEDO.PIBKDLHGHEF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FNMEMOPNLLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JNJMGPMMKMM != FAGMGGJEEDO.JNJMGPMMKMM)
		{
			return false;
		}
		if (!FMKGOLCJMLO.Equals(FAGMGGJEEDO.FMKGOLCJMLO))
		{
			return false;
		}
		if (!object.Equals(GHNIPGEEMII, FAGMGGJEEDO.GHNIPGEEMII))
		{
			return false;
		}
		if (!object.Equals(LLPBAEMMHKK, FAGMGGJEEDO.LLPBAEMMHKK))
		{
			return false;
		}
		if (!object.Equals(EECGLANFGAP, FAGMGGJEEDO.EECGLANFGAP))
		{
			return false;
		}
		if (!object.Equals(BONCCEDJAIE, FAGMGGJEEDO.BONCCEDJAIE))
		{
			return false;
		}
		if (!object.Equals(DLHONEBEKMH, FAGMGGJEEDO.DLHONEBEKMH))
		{
			return false;
		}
		if (!object.Equals(CEHHDHNFMAD, FAGMGGJEEDO.CEHHDHNFMAD))
		{
			return false;
		}
		if (!object.Equals(NDMBEFFDCJN, FAGMGGJEEDO.NDMBEFFDCJN))
		{
			return false;
		}
		if (!object.Equals(GKKLJPAENAA, FAGMGGJEEDO.GKKLJPAENAA))
		{
			return false;
		}
		if (!object.Equals(PIBKDLHGHEF, FAGMGGJEEDO.PIBKDLHGHEF))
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
		return Equals(FAGMGGJEEDO as FNMEMOPNLLJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNMEMOPNLLJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNMEMOPNLLJ Clone()
	{
		return new FNMEMOPNLLJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FNMEMOPNLLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JNJMGPMMKMM != 0)
		{
			JNJMGPMMKMM = FAGMGGJEEDO.JNJMGPMMKMM;
		}
		FMKGOLCJMLO.Add(FAGMGGJEEDO.FMKGOLCJMLO);
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case LAFOEDJNBLG.BuffResult:
			if (GHNIPGEEMII == null)
			{
				GHNIPGEEMII = new GNLCCKMBEMN();
			}
			GHNIPGEEMII.MergeFrom(FAGMGGJEEDO.GHNIPGEEMII);
			break;
		case LAFOEDJNBLG.ChargeResult:
			if (LLPBAEMMHKK == null)
			{
				LLPBAEMMHKK = new AGDAOKGJLOM();
			}
			LLPBAEMMHKK.MergeFrom(FAGMGGJEEDO.LLPBAEMMHKK);
			break;
		case LAFOEDJNBLG.MovementResult:
			if (EECGLANFGAP == null)
			{
				EECGLANFGAP = new NCBFPNABIOG();
			}
			EECGLANFGAP.MergeFrom(FAGMGGJEEDO.EECGLANFGAP);
			break;
		case LAFOEDJNBLG.MassTransmitResult:
			if (BONCCEDJAIE == null)
			{
				BONCCEDJAIE = new FEJAFALBCFB();
			}
			BONCCEDJAIE.MergeFrom(FAGMGGJEEDO.BONCCEDJAIE);
			break;
		case LAFOEDJNBLG.BatchResult:
			if (DLHONEBEKMH == null)
			{
				DLHONEBEKMH = new GCHNIIDFKPL();
			}
			DLHONEBEKMH.MergeFrom(FAGMGGJEEDO.DLHONEBEKMH);
			break;
		case LAFOEDJNBLG.SelfTeleportResultPB:
			if (CEHHDHNFMAD == null)
			{
				CEHHDHNFMAD = new KGLDGJKODAC();
			}
			CEHHDHNFMAD.MergeFrom(FAGMGGJEEDO.CEHHDHNFMAD);
			break;
		case LAFOEDJNBLG.CustomizedChargeResultPB:
			if (NDMBEFFDCJN == null)
			{
				NDMBEFFDCJN = new HEPCNBNNHLC();
			}
			NDMBEFFDCJN.MergeFrom(FAGMGGJEEDO.NDMBEFFDCJN);
			break;
		case LAFOEDJNBLG.AboardResult:
			if (GKKLJPAENAA == null)
			{
				GKKLJPAENAA = new MHJENMPDLOM();
			}
			GKKLJPAENAA.MergeFrom(FAGMGGJEEDO.GKKLJPAENAA);
			break;
		case LAFOEDJNBLG.RotateResult:
			if (PIBKDLHGHEF == null)
			{
				PIBKDLHGHEF = new MLOILAHJBKM();
			}
			PIBKDLHGHEF.MergeFrom(FAGMGGJEEDO.PIBKDLHGHEF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JNJMGPMMKMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JNJMGPMMKMM);
		}
		num += FMKGOLCJMLO.CalculateSize(BCCCIJFPODM);
		if (NFMKFPDAPIK == LAFOEDJNBLG.BuffResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GHNIPGEEMII);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.ChargeResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(LLPBAEMMHKK);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.MovementResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(EECGLANFGAP);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.MassTransmitResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BONCCEDJAIE);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.BatchResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DLHONEBEKMH);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.SelfTeleportResultPB)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(CEHHDHNFMAD);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.CustomizedChargeResultPB)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NDMBEFFDCJN);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.AboardResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(GKKLJPAENAA);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.RotateResult)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PIBKDLHGHEF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNJMGPMMKMM != 0)
		{
			num ^= JNJMGPMMKMM.GetHashCode();
		}
		num ^= FMKGOLCJMLO.GetHashCode();
		if (NFMKFPDAPIK == LAFOEDJNBLG.BuffResult)
		{
			num ^= GHNIPGEEMII.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.ChargeResult)
		{
			num ^= LLPBAEMMHKK.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.MovementResult)
		{
			num ^= EECGLANFGAP.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.MassTransmitResult)
		{
			num ^= BONCCEDJAIE.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.BatchResult)
		{
			num ^= DLHONEBEKMH.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.SelfTeleportResultPB)
		{
			num ^= CEHHDHNFMAD.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.CustomizedChargeResultPB)
		{
			num ^= NDMBEFFDCJN.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.AboardResult)
		{
			num ^= GKKLJPAENAA.GetHashCode();
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.RotateResult)
		{
			num ^= PIBKDLHGHEF.GetHashCode();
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
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = LAFOEDJNBLG.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JNJMGPMMKMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(JNJMGPMMKMM);
		}
		FMKGOLCJMLO.WriteTo(ref PIDKCNDGKEF, BCCCIJFPODM);
		if (NFMKFPDAPIK == LAFOEDJNBLG.BuffResult)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(GHNIPGEEMII);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.ChargeResult)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(LLPBAEMMHKK);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.MovementResult)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(EECGLANFGAP);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.MassTransmitResult)
		{
			PIDKCNDGKEF.WriteRawTag(202, 6);
			PIDKCNDGKEF.WriteMessage(BONCCEDJAIE);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.BatchResult)
		{
			PIDKCNDGKEF.WriteRawTag(210, 6);
			PIDKCNDGKEF.WriteMessage(DLHONEBEKMH);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.SelfTeleportResultPB)
		{
			PIDKCNDGKEF.WriteRawTag(218, 6);
			PIDKCNDGKEF.WriteMessage(CEHHDHNFMAD);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.CustomizedChargeResultPB)
		{
			PIDKCNDGKEF.WriteRawTag(226, 6);
			PIDKCNDGKEF.WriteMessage(NDMBEFFDCJN);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.AboardResult)
		{
			PIDKCNDGKEF.WriteRawTag(234, 6);
			PIDKCNDGKEF.WriteMessage(GKKLJPAENAA);
		}
		if (NFMKFPDAPIK == LAFOEDJNBLG.RotateResult)
		{
			PIDKCNDGKEF.WriteRawTag(242, 6);
			PIDKCNDGKEF.WriteMessage(PIBKDLHGHEF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
