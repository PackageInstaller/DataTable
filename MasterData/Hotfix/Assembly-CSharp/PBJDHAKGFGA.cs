using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PBJDHAKGFGA : NNMDFGDHBIO
{
	public class GIMKKFBJEPB
	{
		public float KNCJIHMDLII;

		public GIMKKFBJEPB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public static GIMKKFBJEPB CPHAJOBJLKL(float CPNBFNGJGGM)
		{
			return new GIMKKFBJEPB
			{
				KNCJIHMDLII = CPNBFNGJGGM
			};
		}

		public static GIMKKFBJEPB KFEPNBEHGIC()
		{
			return new GIMKKFBJEPB
			{
				KNCJIHMDLII = float.MaxValue
			};
		}
	}

	[CompilerGenerated]
	private sealed class LFABGMBFFOP
	{
		public Func<bool> canBeginInput;

		public PBJDHAKGFGA _003C_003E4__this;

		public GBCMECOLOGJ fsm;

		public EventTriggerListener listener;

		internal void HMPGKHFNAGC(GameObject go)
		{
			if (NLIJLLJDDNG || _003C_003E4__this.NGBPFPGGMBA.Contains(fsm))
			{
				fsm.GHNPBJBDBLI();
			}
			else
			{
				fsm.KBCBLMDHENN(go);
			}
		}

		public LFABGMBFFOP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void DJNGJCLJKIF(GameObject _)
		{
			fsm.GHNPBJBDBLI();
		}

		internal void EDFBANPKEJC(GameObject _)
		{
			if (NLIJLLJDDNG || (canBeginInput != null && !canBeginInput()))
			{
				_003C_003E4__this.NGBPFPGGMBA.Add(fsm);
				listener.FMBIDEALODJ();
			}
			else
			{
				_003C_003E4__this.NGBPFPGGMBA.Remove(fsm);
				fsm.JCFOHGPFPIK();
			}
		}

		internal void GCOCNKGGGIA(GameObject go)
		{
			if (!NLIJLLJDDNG && !_003C_003E4__this.NGBPFPGGMBA.Contains(fsm))
			{
				fsm.IABMEGMKBPA(go);
			}
		}

		internal void MAAEKAGJBPD(object param, GameObject go, PointerEventData data)
		{
			if (!NLIJLLJDDNG && !_003C_003E4__this.NGBPFPGGMBA.Contains(fsm))
			{
				fsm.OnDrag(param, go, data);
			}
		}

		internal void EILEJCACLIO(GameObject go)
		{
			if (!NLIJLLJDDNG && !_003C_003E4__this.NGBPFPGGMBA.Contains(fsm))
			{
				fsm.LFOBCGNGCPB(go);
			}
		}
	}

	private NOIBENINIII BLGNDMEIIHG;

	private readonly HashSet<GBCMECOLOGJ> NGBPFPGGMBA = new HashSet<GBCMECOLOGJ>();

	private readonly List<GBCMECOLOGJ> AONMLPHKOAA = new List<GBCMECOLOGJ>();

	private readonly Dictionary<GBCMECOLOGJ, EventTriggerListener> DFADMILANGC = new Dictionary<GBCMECOLOGJ, EventTriggerListener>();

	private static bool NLIJLLJDDNG => DMAIBPDOCDD.LCCKJLDEKND?.MEHMJEPCHEE ?? false;

	private void CFCMJGGLPCI(MBEJKDHHKPO LIGNEHLDCCF)
	{
		for (int i = 0; i < AONMLPHKOAA.Count; i++)
		{
			GBCMECOLOGJ gBCMECOLOGJ = AONMLPHKOAA.get_Item(i);
			MBEJKDHHKPO[] array = gBCMECOLOGJ.BFKHNNMJJPK();
			if (array == null)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == LIGNEHLDCCF)
				{
					gBCMECOLOGJ.FIIGKKMPIFF(null);
					break;
				}
			}
		}
	}

	public override void HFDIIEGCJFF()
	{
		PLDDPIBLMPD.CAGAPPFJLPO -= MICNMEGOAFN;
		if (BLGNDMEIIHG != null && BLGNDMEIIHG.LJLGPNJMHOH != null)
		{
			BLGNDMEIIHG.LJLGPNJMHOH.CFCMJGGLPCI.MODICEEOPPK(CFCMJGGLPCI);
		}
		GBCMECOLOGJ[] array = AONMLPHKOAA.ToArray();
		AONMLPHKOAA.Clear();
		foreach (GBCMECOLOGJ gBCMECOLOGJ in array)
		{
			gBCMECOLOGJ.GHNPBJBDBLI();
			KHMOCMNBCPO(BLGNDMEIIHG, gBCMECOLOGJ);
			if (DFADMILANGC.TryGetValue(gBCMECOLOGJ, out var value) && value != null)
			{
				CPNFLFBKPAJ(value);
			}
			gBCMECOLOGJ.BGEOHDGJPOC();
		}
		DFADMILANGC.Clear();
		NGBPFPGGMBA.Clear();
		BLGNDMEIIHG = null;
		(DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK)?.JFCDJJLOEBD.MODICEEOPPK(IBKNIEKDFLH);
	}

	private void KHMOCMNBCPO(NOIBENINIII DKCCIKDMMLJ, GBCMECOLOGJ FFFGAJGEOLP)
	{
		if (DKCCIKDMMLJ == null)
		{
			return;
		}
		string[] array = FFFGAJGEOLP.IIPICIKGKGI();
		if (array != null)
		{
			string[] array2 = array;
			foreach (string jJHIEGJDPCP in array2)
			{
				DKCCIKDMMLJ.HPMHAMDGPII.JMPFMEIHELG.MODICEEOPPK(jJHIEGJDPCP, FFFGAJGEOLP.FIIGKKMPIFF);
			}
		}
	}

	public void MAJIBFHNFPA()
	{
		GBCMECOLOGJ[] array = AONMLPHKOAA.ToArray();
		foreach (GBCMECOLOGJ gBCMECOLOGJ in array)
		{
			if (!DFADMILANGC.TryGetValue(gBCMECOLOGJ, out var value))
			{
				continue;
			}
			if (value != null && value.GDEAAECALBA)
			{
				NGBPFPGGMBA.Add(gBCMECOLOGJ);
			}
			try
			{
				gBCMECOLOGJ.GHNPBJBDBLI();
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Perform] Button input interruption failed: {arg}");
			}
			finally
			{
				value?.FMBIDEALODJ();
			}
		}
	}

	private static void CPNFLFBKPAJ(EventTriggerListener FGNENDIPBHM)
	{
		FGNENDIPBHM.onDown = null;
		FGNENDIPBHM.onPress = null;
		FGNENDIPBHM.onDrag = null;
		FGNENDIPBHM.onPressEnd = null;
		FGNENDIPBHM.onPressCancel = null;
		FGNENDIPBHM.onClick = null;
		FGNENDIPBHM.FMBIDEALODJ();
		FGNENDIPBHM.pressPointer = null;
	}

	private void JIKOADGJPBH(NOIBENINIII DKCCIKDMMLJ, GBCMECOLOGJ FFFGAJGEOLP)
	{
		if (DKCCIKDMMLJ == null)
		{
			return;
		}
		string[] array = FFFGAJGEOLP.IIPICIKGKGI();
		if (array != null)
		{
			string[] array2 = array;
			foreach (string jJHIEGJDPCP in array2)
			{
				DKCCIKDMMLJ.HPMHAMDGPII.JMPFMEIHELG.BKLNOBHICGJ(jJHIEGJDPCP, FFFGAJGEOLP.FIIGKKMPIFF);
			}
		}
	}

	private void IBKNIEKDFLH(NOIBENINIII LHNLBNABPBD)
	{
		if (BLGNDMEIIHG != null)
		{
			GBCMECOLOGJ[] array = AONMLPHKOAA.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (BLGNDMEIIHG != LHNLBNABPBD)
				{
					array[i].GHNPBJBDBLI();
					if (DFADMILANGC.TryGetValue(array[i], out var value))
					{
						value?.FMBIDEALODJ();
					}
				}
				KHMOCMNBCPO(BLGNDMEIIHG, array[i]);
			}
			if (BLGNDMEIIHG.LJLGPNJMHOH != null)
			{
				BLGNDMEIIHG.LJLGPNJMHOH.CFCMJGGLPCI.MODICEEOPPK(CFCMJGGLPCI);
			}
		}
		BLGNDMEIIHG = LHNLBNABPBD;
		for (int j = 0; j < AONMLPHKOAA.Count; j++)
		{
			JIKOADGJPBH(BLGNDMEIIHG, AONMLPHKOAA.get_Item(j));
		}
		if (BLGNDMEIIHG != null && BLGNDMEIIHG.LJLGPNJMHOH != null)
		{
			BLGNDMEIIHG.LJLGPNJMHOH.CFCMJGGLPCI.BKLNOBHICGJ(CFCMJGGLPCI);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		GBCMECOLOGJ[] array = AONMLPHKOAA.ToArray();
		foreach (GBCMECOLOGJ gBCMECOLOGJ in array)
		{
			if (!AONMLPHKOAA.Contains(gBCMECOLOGJ))
			{
				continue;
			}
			if (gBCMECOLOGJ.MKBACBHADCP)
			{
				gBCMECOLOGJ.DMIMFOOJOOL();
			}
			if (AONMLPHKOAA.Contains(gBCMECOLOGJ))
			{
				IEFEMBDAAII iEFEMBDAAII = DMAIBPDOCDD.LCCKJLDEKND;
				if (iEFEMBDAAII != null && iEFEMBDAAII.HPCDKOOPMHD && !NGBPFPGGMBA.Contains(gBCMECOLOGJ))
				{
					gBCMECOLOGJ.Update(PHLIBECGKMO, Time.unscaledDeltaTime);
				}
			}
		}
	}

	public override void BIAFEHHDHEF()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK;
		if (pMNDGJJMIOH != null)
		{
			pMNDGJJMIOH.JFCDJJLOEBD.BKLNOBHICGJ(IBKNIEKDFLH);
			PLDDPIBLMPD.CAGAPPFJLPO += MICNMEGOAFN;
		}
	}

	public override void DMACILDKJIL()
	{
	}

	public void OPFAHFAFDFH(GFButton ILBHDFODPJI, GBCMECOLOGJ FFFGAJGEOLP, GIMKKFBJEPB DGFNBMMFGMO = null, Func<bool> GAGHCLNECLK = null)
	{
		LFABGMBFFOP CS_0024_003C_003E8__locals45 = new LFABGMBFFOP();
		CS_0024_003C_003E8__locals45.canBeginInput = GAGHCLNECLK;
		CS_0024_003C_003E8__locals45._003C_003E4__this = this;
		CS_0024_003C_003E8__locals45.fsm = FFFGAJGEOLP;
		if (ILBHDFODPJI == null || CS_0024_003C_003E8__locals45.fsm == null)
		{
			return;
		}
		if (DGFNBMMFGMO == null)
		{
			DGFNBMMFGMO = GIMKKFBJEPB.KFEPNBEHGIC();
		}
		if (DFADMILANGC.ContainsKey(CS_0024_003C_003E8__locals45.fsm))
		{
			FFMJGKPBHGK(CS_0024_003C_003E8__locals45.fsm);
		}
		CS_0024_003C_003E8__locals45.listener = EventTriggerListener.LKBIGFIIAOP(ILBHDFODPJI.gameObject, null);
		CS_0024_003C_003E8__locals45.listener.FMBIDEALODJ();
		CS_0024_003C_003E8__locals45.fsm.BIHDECHKAAG.GGMBBFPLMHH();
		CS_0024_003C_003E8__locals45.listener.pressPointer = CS_0024_003C_003E8__locals45.fsm.BIHDECHKAAG;
		CS_0024_003C_003E8__locals45.listener.paramData = null;
		CS_0024_003C_003E8__locals45.listener.onDown = (GameObject _) =>
		{
			if (NLIJLLJDDNG || (CS_0024_003C_003E8__locals45.canBeginInput != null && !CS_0024_003C_003E8__locals45.canBeginInput()))
			{
				CS_0024_003C_003E8__locals45._003C_003E4__this.NGBPFPGGMBA.Add(CS_0024_003C_003E8__locals45.fsm);
				CS_0024_003C_003E8__locals45.listener.FMBIDEALODJ();
			}
			else
			{
				CS_0024_003C_003E8__locals45._003C_003E4__this.NGBPFPGGMBA.Remove(CS_0024_003C_003E8__locals45.fsm);
				CS_0024_003C_003E8__locals45.fsm.JCFOHGPFPIK();
			}
		};
		CS_0024_003C_003E8__locals45.listener.onPress = (GameObject go) =>
		{
			if (!NLIJLLJDDNG && !CS_0024_003C_003E8__locals45._003C_003E4__this.NGBPFPGGMBA.Contains(CS_0024_003C_003E8__locals45.fsm))
			{
				CS_0024_003C_003E8__locals45.fsm.IABMEGMKBPA(go);
			}
		};
		CS_0024_003C_003E8__locals45.listener.onDrag = (object param, GameObject go, PointerEventData data) =>
		{
			if (!NLIJLLJDDNG && !CS_0024_003C_003E8__locals45._003C_003E4__this.NGBPFPGGMBA.Contains(CS_0024_003C_003E8__locals45.fsm))
			{
				CS_0024_003C_003E8__locals45.fsm.OnDrag(param, go, data);
			}
		};
		CS_0024_003C_003E8__locals45.listener.onPressEnd = (GameObject go) =>
		{
			if (NLIJLLJDDNG || CS_0024_003C_003E8__locals45._003C_003E4__this.NGBPFPGGMBA.Contains(CS_0024_003C_003E8__locals45.fsm))
			{
				CS_0024_003C_003E8__locals45.fsm.GHNPBJBDBLI();
			}
			else
			{
				CS_0024_003C_003E8__locals45.fsm.KBCBLMDHENN(go);
			}
		};
		CS_0024_003C_003E8__locals45.listener.onPressCancel = (GameObject _) =>
		{
			CS_0024_003C_003E8__locals45.fsm.GHNPBJBDBLI();
		};
		CS_0024_003C_003E8__locals45.listener.onClick = (GameObject go) =>
		{
			if (!NLIJLLJDDNG && !CS_0024_003C_003E8__locals45._003C_003E4__this.NGBPFPGGMBA.Contains(CS_0024_003C_003E8__locals45.fsm))
			{
				CS_0024_003C_003E8__locals45.fsm.LFOBCGNGCPB(go);
			}
		};
		CS_0024_003C_003E8__locals45.listener.JEHGONCPPOB(DGFNBMMFGMO.KNCJIHMDLII);
		AONMLPHKOAA.Add(CS_0024_003C_003E8__locals45.fsm);
		DFADMILANGC.set_Item(CS_0024_003C_003E8__locals45.fsm, CS_0024_003C_003E8__locals45.listener);
		JIKOADGJPBH(BLGNDMEIIHG, CS_0024_003C_003E8__locals45.fsm);
	}

	public void FFMJGKPBHGK(GBCMECOLOGJ FFFGAJGEOLP)
	{
		if (FFFGAJGEOLP != null)
		{
			FFFGAJGEOLP.GHNPBJBDBLI();
			KHMOCMNBCPO(BLGNDMEIIHG, FFFGAJGEOLP);
			if (DFADMILANGC.TryGetValue(FFFGAJGEOLP, out var value) && value != null)
			{
				CPNFLFBKPAJ(value);
			}
			NGBPFPGGMBA.Remove(FFFGAJGEOLP);
			DFADMILANGC.Remove(FFFGAJGEOLP);
			AONMLPHKOAA.Remove(FFFGAJGEOLP);
		}
	}

	private void MICNMEGOAFN()
	{
		for (int i = 0; i < AONMLPHKOAA.Count; i++)
		{
			GBCMECOLOGJ gBCMECOLOGJ = AONMLPHKOAA.get_Item(i);
			if (gBCMECOLOGJ.EHICIBDHHFP())
			{
				gBCMECOLOGJ.FIIGKKMPIFF(null);
			}
		}
	}
}
