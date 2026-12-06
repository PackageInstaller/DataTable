using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class PEHGFFHIHEA
{
	[CompilerGenerated]
	private GameObject BNCHIOJPNOP__BackingField;

	private Transform AHHGAMHGMAJ;

	private Transform OKBMOFFGNKL;

	private Transform LCDHEBHIIFC;

	private Transform GAOFEAIHNFC;

	private Transform CCCAKDGEPNG;

	private Button EFEIGJBNILN;

	private Button HNKBGNPFLHK;

	private List<uint> OAPBCIMJGOG;

	private List<uint> PCMAPCLHLIH;

	public GameObject LLJMDMEOLKJ
	{
		[CompilerGenerated]
		get
		{
			return BNCHIOJPNOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNCHIOJPNOP__BackingField = value;
		}
	}

	public void KMNAGAIHDGG(List<uint> HFEFEINFMKI, List<uint> DKINIKMPIMD)
	{
		OAPBCIMJGOG = HFEFEINFMKI;
		PCMAPCLHLIH = DKINIKMPIMD;
		AHHGAMHGMAJ.gameObject.SetActive(value: true);
		OKBMOFFGNKL.gameObject.SetActive(value: false);
		LCDHEBHIIFC.gameObject.SetActive(value: false);
		CCCAKDGEPNG.gameObject.SetActive(value: false);
		GAOFEAIHNFC.gameObject.SetActive(value: false);
	}

	public PEHGFFHIHEA(Transform KMJIHGABOMM)
	{
		LLJMDMEOLKJ = KMJIHGABOMM.gameObject;
		LCDHEBHIIFC = KMJIHGABOMM.Find("UI_Trans_StageTaskComplete");
		CCCAKDGEPNG = KMJIHGABOMM.Find("UI_Trans_StageTaskUnComplete");
		AHHGAMHGMAJ = KMJIHGABOMM.Find("UI_Trans_MythicStageBuffTask");
		GAOFEAIHNFC = KMJIHGABOMM.Find("UI_Trans_StageGoal");
		EFEIGJBNILN = BJELBPNBMGF.HFDJAMHIMAA<Button>(AHHGAMHGMAJ, "Btn_BuffInf");
		EFEIGJBNILN.onClick.AddListener(KJHJINKCMGJ);
		OKBMOFFGNKL = KMJIHGABOMM.Find("UI_Trans_MythicStageWordsTask");
		HNKBGNPFLHK = BJELBPNBMGF.HFDJAMHIMAA<Button>(OKBMOFFGNKL, "Btn_BuffInf");
		HNKBGNPFLHK.onClick.AddListener(ELCOBBKGDEH);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
	}

	private void ELCOBBKGDEH()
	{
		AFIHDDICFAF aFIHDDICFAF = new AFIHDDICFAF();
		aFIHDDICFAF.NCKJEFLCKJB = 2;
		aFIHDDICFAF.KNHKCIKNFBP = OAPBCIMJGOG;
		aFIHDDICFAF.LAMKDAJGJKH = PCMAPCLHLIH;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(12, aFIHDDICFAF, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void KJHJINKCMGJ()
	{
		AFIHDDICFAF aFIHDDICFAF = new AFIHDDICFAF();
		aFIHDDICFAF.NCKJEFLCKJB = 1;
		aFIHDDICFAF.KNHKCIKNFBP = OAPBCIMJGOG;
		aFIHDDICFAF.LAMKDAJGJKH = PCMAPCLHLIH;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(12, aFIHDDICFAF, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void PDNPKPJBPBE(List<uint> HFEFEINFMKI, List<uint> DKINIKMPIMD)
	{
		OAPBCIMJGOG = HFEFEINFMKI;
		PCMAPCLHLIH = DKINIKMPIMD;
		AHHGAMHGMAJ.gameObject.SetActive(value: false);
		OKBMOFFGNKL.gameObject.SetActive(value: true);
		LCDHEBHIIFC.gameObject.SetActive(value: false);
		CCCAKDGEPNG.gameObject.SetActive(value: false);
		GAOFEAIHNFC.gameObject.SetActive(value: false);
	}
}
