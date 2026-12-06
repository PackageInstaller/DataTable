using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIFPOHOJJMN
{
	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AMFPGGLMNAH;

	private Animator KNLOEPNJDIK;

	private RectTransform NJKJPPMNIDG;

	private Text MDPHBEDHNFI;

	private CanvasGroup OEPLPHLIFCK;

	public GameObject FENIPBMIGHL;

	private static readonly int GPADLACGPFJ = Animator.StringToHash("SweepLight");

	private static readonly int JKPOJKJHLAM = Animator.StringToHash("Done");

	private bool OEBOEDOPCPJ;

	public void MHEEICBDOEE()
	{
	}

	private void FENFPOOBKEK(bool PIOLGGEOKDC)
	{
		AMFPGGLMNAH.KJKHOEOBEPE(!PIOLGGEOKDC);
	}

	public void PEFPIKNIMCM()
	{
		AMFPGGLMNAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		OEBOEDOPCPJ = false;
		KNLOEPNJDIK.Rebind();
	}

	private void EFNODPDPDBH(uint IKNKJODOIIB, uint CKOJMDAONBB, bool BACKHGONOHO = false)
	{
		if (IKNKJODOIIB >= CKOJMDAONBB)
		{
			if (!OEBOEDOPCPJ & BACKHGONOHO)
			{
				KNLOEPNJDIK.SetTrigger(GPADLACGPFJ);
				OEBOEDOPCPJ = true;
			}
			else
			{
				KNLOEPNJDIK.SetTrigger(JKPOJKJHLAM);
			}
		}
		if (AMFPGGLMNAH.IsActive())
		{
			AMFPGGLMNAH.text = IKNKJODOIIB + "/" + CKOJMDAONBB;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB, uint HNPMAKOFEGO, Dictionary<uint, uint> KGFJJAMOKCK)
	{
		MOODOJDJEEL dataById = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(HNPMAKOFEGO);
		if (dataById == null)
		{
			Debug.LogError("controlFightTaskData == null");
			return;
		}
		uint num = 0u;
		uint num2 = dataById.JANBCAGKDBA;
		if (KGFJJAMOKCK.ContainsKey(HNPMAKOFEGO))
		{
			num = KGFJJAMOKCK.get_Item(HNPMAKOFEGO);
			if (num >= num2)
			{
				FENFPOOBKEK(PIOLGGEOKDC: true);
			}
			else
			{
				FENFPOOBKEK(PIOLGGEOKDC: false);
			}
		}
		else
		{
			JIOGEJPBIEP jIOGEJPBIEP = Singleton<JIOGEJPBIEP>.Instance;
			num = jIOGEJPBIEP.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, HNPMAKOFEGO);
			if (jIOGEJPBIEP.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, HNPMAKOFEGO))
			{
				FENFPOOBKEK(PIOLGGEOKDC: true);
			}
			else
			{
				FENFPOOBKEK(PIOLGGEOKDC: false);
			}
		}
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CBKAMNBKFLA);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		EFNODPDPDBH(num, num2, BACKHGONOHO: true);
	}

	public LIFPOHOJJMN(Transform NMMILDIJDLE)
	{
		IIOABMACGMK = NMMILDIJDLE;
		if (IIOABMACGMK.TryGetComponent<LuaBindingNew>(out EBPOFLJGDIC))
		{
			DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
			AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
			KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
			MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
			NJKJPPMNIDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScoreFinished");
			OEPLPHLIFCK = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ScoreFinished");
		}
	}

	public void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB, uint HNPMAKOFEGO, Dictionary<uint, uint> KGFJJAMOKCK, Dictionary<uint, bool> BOCLMPOPODO)
	{
		MOODOJDJEEL dataById = LKPKEOCIFAI.JCNDBCDOOBC.GetDataById(HNPMAKOFEGO);
		if (dataById == null)
		{
			Debug.LogError("controlFightTaskData == null");
			return;
		}
		uint num = 0u;
		uint num2 = dataById.JANBCAGKDBA;
		bool bACKHGONOHO = BOCLMPOPODO.ContainsKey(HNPMAKOFEGO) && BOCLMPOPODO.get_Item(HNPMAKOFEGO);
		if (KGFJJAMOKCK.ContainsKey(HNPMAKOFEGO))
		{
			num = KGFJJAMOKCK.get_Item(HNPMAKOFEGO);
			if (num >= num2)
			{
				FENFPOOBKEK(PIOLGGEOKDC: true);
			}
			else
			{
				FENFPOOBKEK(PIOLGGEOKDC: false);
			}
		}
		else
		{
			JIOGEJPBIEP jIOGEJPBIEP = Singleton<JIOGEJPBIEP>.Instance;
			num = jIOGEJPBIEP.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, HNPMAKOFEGO);
			if (jIOGEJPBIEP.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, HNPMAKOFEGO))
			{
				FENFPOOBKEK(PIOLGGEOKDC: true);
			}
			else
			{
				FENFPOOBKEK(PIOLGGEOKDC: false);
			}
		}
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CBKAMNBKFLA);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		EFNODPDPDBH(num, num2, bACKHGONOHO);
	}
}
