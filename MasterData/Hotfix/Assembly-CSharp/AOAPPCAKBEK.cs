using System.Collections.Generic;
using CommonFrameWork;
using ProtoObject;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOAPPCAKBEK
{
	private Transform EHLLMICIJJN;

	private Transform BOIOAHEHOLO;

	private Button GPACEAMHELC;

	private Text OMADLALJNJK;

	private readonly Dictionary<uint, DFLJOLCMNIK> AKEBPKMLDIM = new Dictionary<uint, DFLJOLCMNIK>();

	private CMNMBFLLOEL LEFLGEOKKOM;

	private bool PJNEOMIAOBP;

	public void OFFDPIBJJCN(uint PAPNJOHELJJ, uint JJDBINEHHEK)
	{
	}

	public void PDCKHFEAIMD(CPKNBNPMLNJ NBMJLJKCNKL, bool EECHJBEKAJE = false)
	{
		if (NBMJLJKCNKL != null)
		{
			if (!AKEBPKMLDIM.ContainsKey(NBMJLJKCNKL.IJNFOGCCCBH))
			{
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/CombatStageStepItemV2.prefab");
				gameObject.transform.SetParent(EHLLMICIJJN, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				bool bLFLDCCDJPK = !(Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE is IMACBEIAMOK.NHGMNAJDMOM);
				AKEBPKMLDIM.Add(NBMJLJKCNKL.IJNFOGCCCBH, new DFLJOLCMNIK(gameObject, NBMJLJKCNKL.IJNFOGCCCBH, DFLJOLCMNIK.CPKPGJEFLLP.WeeklyPoints, bLFLDCCDJPK));
			}
			AKEBPKMLDIM.get_Item(NBMJLJKCNKL.IJNFOGCCCBH).DAICJNFOHJJ(NBMJLJKCNKL, EECHJBEKAJE);
			EDCPAHMMPKP();
		}
	}

	public AOAPPCAKBEK(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		EHLLMICIJJN = component.GMBACJEEACH<Transform>("mStageStepListRoot");
		BOIOAHEHOLO = component.GMBACJEEACH<Transform>("mTransDZRoundEvent");
		LuaBindingNew component2 = BOIOAHEHOLO.GetComponent<LuaBindingNew>();
		GPACEAMHELC = component2.GMBACJEEACH<Button>("mBtn_Event");
		OMADLALJNJK = component2.GMBACJEEACH<Text>("mText_Num");
		GPACEAMHELC.onClick.AddListener(GKEPMGKKPGO);
		BOIOAHEHOLO.gameObject.SetActive(value: false);
	}

	public void EDCPAHMMPKP()
	{
		foreach (KeyValuePair<uint, DFLJOLCMNIK> item in AKEBPKMLDIM)
		{
			item.Value.EDCPAHMMPKP();
		}
	}

	public void MHEEICBDOEE()
	{
		foreach (KeyValuePair<uint, DFLJOLCMNIK> item in AKEBPKMLDIM)
		{
			item.Value.GCOIBHGFMOC();
		}
		AKEBPKMLDIM.Clear();
		GPACEAMHELC.onClick.RemoveListener(GKEPMGKKPGO);
	}

	public void BGLBDDJEEEP(uint CDOCBGKIHDE, bool PHPBDKPAJNO)
	{
		if (AKEBPKMLDIM.TryGetValue(CDOCBGKIHDE, out var value))
		{
			value.BJACJPNJDLN(PHPBDKPAJNO);
		}
	}

	public void GMCEPLEFJKA()
	{
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (!oGNDAJIEOHA.CKLEBMNFDDA)
		{
			return;
		}
		IABCJINPGJE iABCJINPGJE = oGNDAJIEOHA.APKALADMIMI;
		if (iABCJINPGJE != null)
		{
			List<StageBattle.Types.SLGAddtionalEvent> list = iABCJINPGJE.EEJDOMEICDN.HGLKFMHHMKL;
			if (list != null && !(BOIOAHEHOLO == null))
			{
				BOIOAHEHOLO.gameObject.SetActive(list.Count > 0);
				OMADLALJNJK.text = list.Count.ToString();
			}
		}
	}

	public void LJAMNBINMGL(EGKBNGKGBDA NBMJLJKCNKL)
	{
		if (NBMJLJKCNKL != null && AKEBPKMLDIM.TryGetValue(NBMJLJKCNKL.IJNFOGCCCBH, out var value))
		{
			value.DAICJNFOHJJ(NBMJLJKCNKL);
		}
	}

	public void GKEPMGKKPGO()
	{
		StageBattle.Types.SLGAddtionalEvent lCHDHKPOFMB = Singleton<OGNDAJIEOHA>.Instance.HLCAGMFLHHD;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDZBuffCtrlPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void BKDJKDFBCPO(Queue<DHJEDKBKDOD> MFIPHBHMODA)
	{
		Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>(MFIPHBHMODA.Count);
		foreach (DHJEDKBKDOD MFIPHBHMODum in MFIPHBHMODA)
		{
			dictionary.set_Item(MFIPHBHMODum.IJNFOGCCCBH, true);
		}
		foreach (uint item in new List<uint>(AKEBPKMLDIM.Keys))
		{
			if (!dictionary.ContainsKey(item) || AKEBPKMLDIM.get_Item(item).KELAGKMBLLE)
			{
				AKEBPKMLDIM.get_Item(item).GCOIBHGFMOC();
				AKEBPKMLDIM.Remove(item);
			}
			else
			{
				AKEBPKMLDIM.get_Item(item).GONMDIAFIKN();
			}
		}
		foreach (DHJEDKBKDOD MFIPHBHMODum2 in MFIPHBHMODA)
		{
			if (MFIPHBHMODum2 is JAGNALFBOEH lPFHIDOKDBM)
			{
				KHCCDLLLGNI(lPFHIDOKDBM, EECHJBEKAJE: true);
			}
			else if (MFIPHBHMODum2 is CPKNBNPMLNJ nBMJLJKCNKL)
			{
				PDCKHFEAIMD(nBMJLJKCNKL);
			}
			else if (MFIPHBHMODum2 is MAGEJHIEKHI mAGEJHIEKHI)
			{
				BGLBDDJEEEP(mAGEJHIEKHI.IJNFOGCCCBH, PHPBDKPAJNO: true);
			}
			else if (MFIPHBHMODum2 is EGKBNGKGBDA nBMJLJKCNKL2)
			{
				LJAMNBINMGL(nBMJLJKCNKL2);
			}
		}
		MFIPHBHMODA.Clear();
		if (LEFLGEOKKOM != null)
		{
			LEFLGEOKKOM.LDNBEOPGFEJ();
		}
	}

	public void KHCCDLLLGNI(JAGNALFBOEH LPFHIDOKDBM, bool EECHJBEKAJE = false)
	{
		uint num = LPFHIDOKDBM.IJNFOGCCCBH;
		if (num != 0)
		{
			if (!AKEBPKMLDIM.ContainsKey(num))
			{
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/CombatStageStepItemV2.prefab");
				gameObject.transform.SetParent(EHLLMICIJJN, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				bool bLFLDCCDJPK = !(Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE is IMACBEIAMOK.NHGMNAJDMOM);
				AKEBPKMLDIM.Add(num, new DFLJOLCMNIK(gameObject, LPFHIDOKDBM.IJNFOGCCCBH, DFLJOLCMNIK.CPKPGJEFLLP.Normal, bLFLDCCDJPK));
			}
			AKEBPKMLDIM.get_Item(num).DAICJNFOHJJ(LPFHIDOKDBM, EECHJBEKAJE);
		}
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (LEFLGEOKKOM == null)
		{
			LEFLGEOKKOM = new CMNMBFLLOEL(EHLLMICIJJN.gameObject, BNNFHJFCMOF: false);
		}
		if (ECACABAAFDJ)
		{
			LEFLGEOKKOM.FJCKNDEFDKB(!PJNEOMIAOBP);
			foreach (KeyValuePair<uint, DFLJOLCMNIK> item in AKEBPKMLDIM)
			{
				item.Value.OOBMAFNFHCM();
			}
			GMCEPLEFJKA();
		}
		else
		{
			LEFLGEOKKOM.AKPGFBCHOBE();
			BOIOAHEHOLO.gameObject.SetActive(value: false);
		}
		PJNEOMIAOBP = ECACABAAFDJ;
		for (int i = 0; i < EHLLMICIJJN.childCount; i++)
		{
			Animator component = EHLLMICIJJN.GetChild(i).transform.GetComponent<Animator>();
			if (component != null)
			{
				int value = ((!ECACABAAFDJ) ? 1 : 0);
				component.SetInteger("Switch", value);
			}
		}
	}

	public void HCBMGOFIGLH()
	{
		for (int i = 0; i < EHLLMICIJJN.childCount; i++)
		{
			Animator component = EHLLMICIJJN.GetChild(i).transform.GetComponent<Animator>();
			if (component != null)
			{
				component.Rebind();
			}
		}
	}
}
