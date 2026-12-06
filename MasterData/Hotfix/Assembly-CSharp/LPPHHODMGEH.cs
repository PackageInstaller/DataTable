using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using Google.Protobuf.Collections;
using IWanna;
using IWanna.EditorMono;
using UnityEngine;

public class LPPHHODMGEH : IWannaStage
{
	[CompilerGenerated]
	private sealed class GMPMPOEPDCK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LPPHHODMGEH _003C_003E4__this;

		private IWannaGameStartPointActor _003CstartPoint_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Expected native int or pointer, but got Obj
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(byte*)(nint)this))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Expected native int or pointer, but got Obj
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(byte*)(nint)this))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GMPMPOEPDCK(int _003C_003E1__state)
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
			LPPHHODMGEH lPPHHODMGEH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = lPPHHODMGEH.HLFGEPBBDKN();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 2;
				return true;
			case 2:
			{
				_003C_003E1__state = -1;
				lPPHHODMGEH.IMGJCKONECM.FLPIEJAFENE = FNOAEGPOJKD.KBHGDMJNMBN(null);
				lPPHHODMGEH.IMGJCKONECM.FLPIEJAFENE.name = "StageRoot";
				FNOAEGPOJKD.LOCIPCNFIHB(lPPHHODMGEH.IMGJCKONECM.FLPIEJAFENE.gameObject);
				lPPHHODMGEH.IMGJCKONECM.IAGBMBEDEGG = FNOAEGPOJKD.KBHGDMJNMBN(null);
				lPPHHODMGEH.IMGJCKONECM.IAGBMBEDEGG.name = "ActorRoot";
				lPPHHODMGEH.IMGJCKONECM.LFCNCMBIFOC = FNOAEGPOJKD.KBHGDMJNMBN(null);
				lPPHHODMGEH.IMGJCKONECM.LFCNCMBIFOC.name = "PointRoot";
				lPPHHODMGEH.IMGJCKONECM.DJOMCMALKNC = FNOAEGPOJKD.KBHGDMJNMBN(null);
				lPPHHODMGEH.IMGJCKONECM.DJOMCMALKNC.name = "TriggerRoot";
				lPPHHODMGEH.DNDNFPPOBKL();
				PolygonCollider2D componentInChildren = lPPHHODMGEH.IMGJCKONECM.FLPIEJAFENE.GetComponentInChildren<PolygonCollider2D>();
				lPPHHODMGEH.EMLIFKNOFMP.JHAGODECEDK("STAGE_BOUNDARY_COLLIDER", componentInChildren);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 3;
				return true;
			}
			case 3:
				_003C_003E1__state = -1;
				_003CstartPoint_003E5__2 = lPPHHODMGEH.EMLIFKNOFMP.FFIDBACBGBP<IWannaGameStartPointActor>("STAGE_GAME_START_CHECKPOINT");
				if (_003CstartPoint_003E5__2 != null)
				{
					IWannaActorBase wannaActorBase = MBBBKJALPHC.IMEHFOJFKKB.JCOAMEFCCJG<IWannaActorBase>(JCBJLMJPPFG.IWannaPlayer, -1, lPPHHODMGEH.IMGJCKONECM.IAGBMBEDEGG);
					wannaActorBase.LIDAOPJEMCN<IWannaPlayerBlackboard>().ShotEffectPos = AMKJOAKCHIP(wannaActorBase.PHAJDKIGDHM.GBMFGLEIGAA);
					IEEHBFBHAKP iEEHBFBHAKP = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<IEEHBFBHAKP>();
					iEEHBFBHAKP.IJANCPEJPBA = wannaActorBase.PHAJDKIGDHM.PEJHJCMIFHL;
					wannaActorBase.MLPLHOKHBLE(iEEHBFBHAKP);
					DLEPKJLPABH dLEPKJLPABH = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<DLEPKJLPABH>();
					dLEPKJLPABH.AFEANGCIHIP = lPPHHODMGEH.NAEOPEMABGD(_003CstartPoint_003E5__2.transform.position);
					wannaActorBase.MLPLHOKHBLE(dLEPKJLPABH);
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 4;
				return true;
			case 4:
			{
				_003C_003E1__state = -1;
				CinemachineBrain cinemachineBrain = Camera.main.GetComponent<CinemachineBrain>();
				if (cinemachineBrain == null)
				{
					cinemachineBrain = Camera.main.gameObject.AddComponent<CinemachineBrain>();
				}
				cinemachineBrain.m_UpdateMethod = CinemachineBrain.UpdateMethod.LateUpdate;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 5;
				return true;
			}
			case 5:
				_003C_003E1__state = -1;
				if (_003CstartPoint_003E5__2 != null)
				{
					IWannaPlayerCameraActor wannaPlayerCameraActor = MBBBKJALPHC.IMEHFOJFKKB.JCOAMEFCCJG<IWannaPlayerCameraActor>(JCBJLMJPPFG.IWannaPlayerCamera, -1, lPPHHODMGEH.IMGJCKONECM.IAGBMBEDEGG);
					GHMEMCOIBJM eKKHGACDHMG = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<GHMEMCOIBJM>();
					wannaPlayerCameraActor.MLPLHOKHBLE(eKKHGACDHMG);
					DBHKOJJELHM eKKHGACDHMG2 = KPDPAEHDFBD.IMEHFOJFKKB.CPHAJOBJLKL<DBHKOJJELHM>();
					wannaPlayerCameraActor.MLPLHOKHBLE(eKKHGACDHMG2);
				}
				lPPHHODMGEH.CEKGDKGPEMF();
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 6;
				return true;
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

	public new static void FHPNPHLHFCB(bool CNGDKBAHIJF = false)
	{
		if (!(AJHAJPBFAOM.IMEHFOJFKKB.BPMPMKBOPDJ is LPPHHODMGEH { IMGJCKONECM: var pIFEFKIGMGN, StageId: var num } lPPHHODMGEH))
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GDDMFGJNEFF.GetDataById(num).PEFEKEGHKIN;
		HFOOOIFCDGM hFOOOIFCDGM = new HFOOOIFCDGM
		{
			HFNHLPHPGOP = pIFEFKIGMGN
		};
		foreach (uint item in (IEnumerable<uint>)repeatedField)
		{
			MEGCAEFGOOC dataById = LKPKEOCIFAI.GIJBFKGIBBK.GetDataById(item);
			if (dataById != null)
			{
				hFOOOIFCDGM.NIJCKENBIHJ();
				hFOOOIFCDGM.CEGOMBCLFEM = dataById;
				if (dataById.NLCEOGLCJCH != 2 && (CNGDKBAHIJF || (dataById.JILLNHKEAKG == 1 && lPPHHODMGEH.SaveContext.OHMKHEEMAGD((int)dataById.MAGGIFBPLNC))))
				{
					MBBBKJALPHC.JCOAMEFCCJG<IWannaActorBase>((JCBJLMJPPFG)dataById.NLCEOGLCJCH, (int)dataById.MAGGIFBPLNC, pIFEFKIGMGN.IAGBMBEDEGG, OEGJIIGIFCE(dataById.OPADFCOKLIM), OEGJIIGIFCE(dataById.NLEPJEHDPIN), Quaternion.Euler(OEGJIIGIFCE(dataById.MBBACMGANGM))).IDFLDEACODM(hFOOOIFCDGM);
				}
			}
		}
	}

	[IteratorStateMachine(typeof(GMPMPOEPDCK))]
	public override IEnumerator ICGJEAKGOKI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GMPMPOEPDCK(0)
		{
			_003C_003E4__this = this
		};
	}

	private void DNDNFPPOBKL()
	{
		HOKCAPFLJLH dataById = LKPKEOCIFAI.GDDMFGJNEFF.GetDataById(StageId);
		IList<uint> list = dataById.PEFEKEGHKIN;
		RepeatedField<uint> repeatedField = dataById.KGCGOMHGGGG;
		JOFLICKAFED jOFLICKAFED = new JOFLICKAFED
		{
			OBABGIKACIM = StageId,
			HFNHLPHPGOP = IMGJCKONECM
		};
		foreach (uint item in (IEnumerable<uint>)repeatedField)
		{
			MEOGIPNKJPL dataById2 = LKPKEOCIFAI.NHJMKKDHMAM.GetDataById(item);
			jOFLICKAFED.NIJCKENBIHJ();
			jOFLICKAFED.CEGOMBCLFEM = dataById2;
			jOFLICKAFED.DGMFPAGGODN = (HFHNMKGMMKO)dataById2.NLCEOGLCJCH;
			jOFLICKAFED.GPNEDNDNELJ = dataById2.MAGGIFBPLNC;
			TriggerMono.JCOAMEFCCJG(jOFLICKAFED, IMGJCKONECM.DJOMCMALKNC);
		}
		HFOOOIFCDGM hFOOOIFCDGM = new HFOOOIFCDGM();
		hFOOOIFCDGM.HFNHLPHPGOP = IMGJCKONECM;
		foreach (uint item2 in list)
		{
			MEGCAEFGOOC dataById3 = LKPKEOCIFAI.GIJBFKGIBBK.GetDataById(item2);
			if (dataById3 != null)
			{
				hFOOOIFCDGM.NIJCKENBIHJ();
				hFOOOIFCDGM.CEGOMBCLFEM = dataById3;
				if (dataById3.NLCEOGLCJCH != 2 && SaveContext.OHMKHEEMAGD((int)dataById3.MAGGIFBPLNC))
				{
					MBBBKJALPHC.JCOAMEFCCJG<IWannaActorBase>((JCBJLMJPPFG)dataById3.NLCEOGLCJCH, (int)dataById3.MAGGIFBPLNC, IMGJCKONECM.IAGBMBEDEGG, OEGJIIGIFCE(dataById3.OPADFCOKLIM), OEGJIIGIFCE(dataById3.NLEPJEHDPIN), Quaternion.Euler(OEGJIIGIFCE(dataById3.MBBACMGANGM))).IDFLDEACODM(hFOOOIFCDGM);
				}
			}
		}
		KOGLNLCHMCH.DCNCAFPMDFH(dataById.IENFAKKIPEM, IMGJCKONECM.FLPIEJAFENE, KAKPGKPKHFL: false);
		KOGLNLCHMCH.KPMEGKFMPAN(IMGJCKONECM.FLPIEJAFENE, GridConfig.DMLNDJJNMFP(dataById.NEMCFNGIKKB));
	}

	private static Vector3 OEGJIIGIFCE(IList<double> PPJENIDCAOL)
	{
		Vector3 zero = Vector3.zero;
		if (PPJENIDCAOL.Count > 0)
		{
			zero.x = (float)PPJENIDCAOL.get_Item(0);
		}
		if (PPJENIDCAOL.Count > 1)
		{
			zero.y = (float)PPJENIDCAOL.get_Item(1);
		}
		if (PPJENIDCAOL.Count > 2)
		{
			zero.z = (float)PPJENIDCAOL.get_Item(2);
		}
		return zero;
	}

	public LPPHHODMGEH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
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
		if (HGKKDKBDJID.ONGAAHNPJDP(NLHHOAOBHNP.LHGGDFDCAMO))
		{
			BCEJMPBBNAB.IMEHFOJFKKB.DGPMOGANEAG();
		}
	}

	public static Vector2 AMKJOAKCHIP(string NJLELAOLJLP)
	{
		string[] array = NJLELAOLJLP.Split(',');
		if (array.Length != 2)
		{
			return Vector2.zero;
		}
		try
		{
			float x = float.Parse(array[0]);
			float y = float.Parse(array[1]);
			return new Vector2(x, y);
		}
		catch (Exception)
		{
			return Vector2.zero;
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

	public new static LPPHHODMGEH DOEAHBKNDEB(PIFEFKIGMGN FGFDEEDIBAO)
	{
		return AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<LPPHHODMGEH>(FGFDEEDIBAO);
	}

	[DebuggerHidden]
	[CompilerGenerated]
	private IEnumerator HLFGEPBBDKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}
}
