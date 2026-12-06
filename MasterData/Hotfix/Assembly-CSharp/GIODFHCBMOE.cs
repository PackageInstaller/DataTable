using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using IWanna;
using IWanna.EditorMono;
using UnityEngine;

public class GIODFHCBMOE : IWannaStage
{
	[CompilerGenerated]
	private sealed class LOKINMNCPMO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GIODFHCBMOE _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			}
		}

		[DebuggerHidden]
		public LOKINMNCPMO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			GIODFHCBMOE gIODFHCBMOE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = gIODFHCBMOE.HLFGEPBBDKN();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				gIODFHCBMOE.IMGJCKONECM.FLPIEJAFENE = FNOAEGPOJKD.KBHGDMJNMBN(null);
				gIODFHCBMOE.IMGJCKONECM.FLPIEJAFENE.name = "StageRoot";
				gIODFHCBMOE.IMGJCKONECM.IAGBMBEDEGG = FNOAEGPOJKD.KBHGDMJNMBN(null);
				gIODFHCBMOE.IMGJCKONECM.IAGBMBEDEGG.name = "ActorRoot";
				gIODFHCBMOE.IMGJCKONECM.LFCNCMBIFOC = FNOAEGPOJKD.KBHGDMJNMBN(null);
				gIODFHCBMOE.IMGJCKONECM.LFCNCMBIFOC.name = "PointRoot";
				gIODFHCBMOE.IMGJCKONECM.DJOMCMALKNC = FNOAEGPOJKD.KBHGDMJNMBN(null);
				gIODFHCBMOE.IMGJCKONECM.DJOMCMALKNC.name = "TriggerRoot";
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 3;
				return true;
			case 3:
			{
				_003C_003E1__state = -1;
				DNDNFPPOBKL(gIODFHCBMOE.StageId, gIODFHCBMOE.IMGJCKONECM);
				PolygonCollider2D componentInChildren = gIODFHCBMOE.IMGJCKONECM.FLPIEJAFENE.GetComponentInChildren<PolygonCollider2D>();
				gIODFHCBMOE.EMLIFKNOFMP.JHAGODECEDK("STAGE_BOUNDARY_COLLIDER", componentInChildren);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 4;
				return true;
			}
			case 4:
			{
				_003C_003E1__state = -1;
				IWannaGameStartPointActor wannaGameStartPointActor = gIODFHCBMOE.EMLIFKNOFMP.FFIDBACBGBP<IWannaGameStartPointActor>("STAGE_GAME_START_CHECKPOINT");
				if (wannaGameStartPointActor != null)
				{
					IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.JCOAMEFCCJG<IWannaActorBase>(JCBJLMJPPFG.IWannaPlayer, -1, gIODFHCBMOE.IMGJCKONECM.IAGBMBEDEGG);
					DLEPKJLPABH dLEPKJLPABH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<DLEPKJLPABH>();
					dLEPKJLPABH.AFEANGCIHIP = wannaGameStartPointActor.transform.position;
					wannaActorBase.MLPLHOKHBLE(dLEPKJLPABH);
					IEEHBFBHAKP iEEHBFBHAKP = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<IEEHBFBHAKP>();
					iEEHBFBHAKP.IJANCPEJPBA = "Basti";
					wannaActorBase.MLPLHOKHBLE(iEEHBFBHAKP);
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 5;
				return true;
			}
			case 5:
			{
				_003C_003E1__state = -1;
				IWannaPlayerCameraActor wannaPlayerCameraActor = MBBBKJALPHC.IMEHFOJFKKB.JCOAMEFCCJG<IWannaPlayerCameraActor>(JCBJLMJPPFG.IWannaPlayerCamera, -1, gIODFHCBMOE.IMGJCKONECM.IAGBMBEDEGG);
				GHMEMCOIBJM eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GHMEMCOIBJM>();
				wannaPlayerCameraActor.MLPLHOKHBLE(eKKHGACDHMG);
				DBHKOJJELHM eKKHGACDHMG2 = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<DBHKOJJELHM>();
				wannaPlayerCameraActor.MLPLHOKHBLE(eKKHGACDHMG2);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 6;
				return true;
			}
			case 6:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public PIFEFKIGMGN IMGJCKONECM => mStageDB.FFIDBACBGBP<object>("STAGE_USERDATA") as PIFEFKIGMGN;

	public DEOIBHBBLMJ EMLIFKNOFMP
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void KAGOHILGKCA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF9*/;
	}

	public new static void FHPNPHLHFCB(bool CNGDKBAHIJF)
	{
		if (!(AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ is GIODFHCBMOE { IMGJCKONECM: var pIFEFKIGMGN, StageId: var pAPNJOHELJJ }))
		{
			return;
		}
		POBFEFOLLCG pOBFEFOLLCG = new POBFEFOLLCG(MIJJLCBJDGH.Editor, pIFEFKIGMGN.AAGBDEECPHJ);
		pOBFEFOLLCG.PHNKPIEFNDK(pAPNJOHELJJ);
		List<BOEIJKNDKFP> list = pOBFEFOLLCG.DPAMBCHCEKO(pAPNJOHELJJ);
		HFOOOIFCDGM hFOOOIFCDGM = new HFOOOIFCDGM
		{
			HFNHLPHPGOP = pIFEFKIGMGN
		};
		foreach (BOEIJKNDKFP item in list)
		{
			hFOOOIFCDGM.NIJCKENBIHJ();
			hFOOOIFCDGM.CEGOMBCLFEM = item;
			if (item.BNDPOCLNIFP != JCBJLMJPPFG.IWannaPlayer && item.JILLNHKEAKG)
			{
				MBBBKJALPHC.JCOAMEFCCJG<IWannaActorBase>(item.BNDPOCLNIFP, item.EEIHHPDOLBF, pIFEFKIGMGN.IAGBMBEDEGG, item.BMPKMJAHGJB, item.OJCMHBFMPAM, Quaternion.Euler(item.MBBACMGANGM)).IDFLDEACODM(hFOOOIFCDGM);
			}
		}
	}

	public GIODFHCBMOE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public static GIFHNBFCAPB DNDNFPPOBKL(uint FNMDOLMDGED, PIFEFKIGMGN HFNHLPHPGOP, bool KAKPGKPKHFL = false)
	{
		POBFEFOLLCG pOBFEFOLLCG = new POBFEFOLLCG(MIJJLCBJDGH.Editor, HFNHLPHPGOP.AAGBDEECPHJ);
		HFNHLPHPGOP.AAGBDEECPHJ = pOBFEFOLLCG.BJFLNCNIJFM();
		GIFHNBFCAPB gIFHNBFCAPB = pOBFEFOLLCG.PHNKPIEFNDK(FNMDOLMDGED);
		List<BOEIJKNDKFP> list = pOBFEFOLLCG.DPAMBCHCEKO(FNMDOLMDGED);
		List<MEEEMHEENFP> list2 = pOBFEFOLLCG.FMBCMHKFOBP(FNMDOLMDGED);
		List<TriggerMono> list3 = new List<TriggerMono>();
		JOFLICKAFED jOFLICKAFED = new JOFLICKAFED
		{
			OJKMOLNEDOL = pOBFEFOLLCG,
			OBABGIKACIM = FNMDOLMDGED,
			HFNHLPHPGOP = HFNHLPHPGOP
		};
		foreach (MEEEMHEENFP item in list2)
		{
			jOFLICKAFED.NIJCKENBIHJ();
			jOFLICKAFED.CEGOMBCLFEM = item;
			jOFLICKAFED.DGMFPAGGODN = item.NLCEOGLCJCH;
			jOFLICKAFED.GPNEDNDNELJ = (uint)item.BJHIGAPDGBP;
			list3.Add(TriggerMono.JCOAMEFCCJG(jOFLICKAFED, HFNHLPHPGOP.DJOMCMALKNC, KAKPGKPKHFL));
		}
		HFOOOIFCDGM hFOOOIFCDGM = new HFOOOIFCDGM();
		hFOOOIFCDGM.HFNHLPHPGOP = HFNHLPHPGOP;
		foreach (BOEIJKNDKFP item2 in list)
		{
			hFOOOIFCDGM.NIJCKENBIHJ();
			hFOOOIFCDGM.CEGOMBCLFEM = item2;
			if (item2.BNDPOCLNIFP != JCBJLMJPPFG.IWannaPlayer)
			{
				MBBBKJALPHC.JCOAMEFCCJG<IWannaActorBase>(item2.BNDPOCLNIFP, item2.EEIHHPDOLBF, HFNHLPHPGOP.IAGBMBEDEGG, item2.BMPKMJAHGJB, item2.OJCMHBFMPAM, Quaternion.Euler(item2.MBBACMGANGM), null, KAKPGKPKHFL).IDFLDEACODM(hFOOOIFCDGM, KAKPGKPKHFL);
			}
		}
		foreach (TriggerMono item3 in list3)
		{
			item3?.trigger?.IHBEMBHOCNM();
		}
		KOGLNLCHMCH.DCNCAFPMDFH(gIFHNBFCAPB.IENFAKKIPEM, HFNHLPHPGOP.FLPIEJAFENE, KAKPGKPKHFL: true);
		KOGLNLCHMCH.KPMEGKFMPAN(HFNHLPHPGOP.FLPIEJAFENE, GridConfig.DMLNDJJNMFP(gIFHNBFCAPB.CEGOMBCLFEM));
		return gIFHNBFCAPB;
	}

	public override void IEONIJGJMNH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public override void OKLKJLAPMGP()
	{
		base.OKLKJLAPMGP();
	}

	public new static GIODFHCBMOE DOEAHBKNDEB(PIFEFKIGMGN FGFDEEDIBAO)
	{
		return AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<GIODFHCBMOE>(FGFDEEDIBAO);
	}

	[IteratorStateMachine(typeof(LOKINMNCPMO))]
	public override IEnumerator ICGJEAKGOKI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LOKINMNCPMO(0)
		{
			_003C_003E4__this = this
		};
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private IEnumerator HLFGEPBBDKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}
}
