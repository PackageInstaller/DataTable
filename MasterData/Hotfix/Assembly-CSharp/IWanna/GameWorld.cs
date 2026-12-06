using System.Collections.Generic;
using UnityEngine;

namespace IWanna;

public class GameWorld : MonoBehaviour
{
	public static GameObject Root;

	public static GameWorld Instance;

	private CEGJEFDDHMG PFBGLCLALOI;

	private KPDPAEHDFBD DDMMHFMIOCO;

	private MBBBKJALPHC AOOFHNOFACE;

	private KNMCDFIADBI EPPANHABDHP;

	private HGKKDKBDJID GKHLPKEDLOA;

	private AJHAJPBFAOM FOOEADODAOE;

	private LLFGBDBOFJL JAMIINJFPOP;

	private List<IDEGBFGGJLH> DOOLJANIKBO = new List<IDEGBFGGJLH>();

	private bool GEINPHBFHEO;

	public KPDPAEHDFBD KNLOOMDIMED => DDMMHFMIOCO;

	public unsafe bool MIFMHGIDJOE
	{
		get
		{
			if (*(long*)(nint)/*Error near IL_0001: Stack underflow*/ != 0L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0x78*/;
		}
	}

	public static void FANBMNGPLKC()
	{
		MBBBKJALPHC.IMEHFOJFKKB?.FANBMNGPLKC(KCILNKKMMAA: true);
		CEGJEFDDHMG.IMEHFOJFKKB?.FANBMNGPLKC(KCILNKKMMAA: true);
		foreach (IDEGBFGGJLH item in Instance.DOOLJANIKBO)
		{
			item.FANBMNGPLKC(MPPODPFAKAE: true);
		}
	}

	public static void MABAKADPOBA()
	{
		MBBBKJALPHC.IMEHFOJFKKB?.FANBMNGPLKC(KCILNKKMMAA: false);
		CEGJEFDDHMG.IMEHFOJFKKB?.FANBMNGPLKC(KCILNKKMMAA: false);
		foreach (IDEGBFGGJLH item in Instance.DOOLJANIKBO)
		{
			item.FANBMNGPLKC(MPPODPFAKAE: false);
		}
	}

	public static GameWorld JPMJBDBCNOO()
	{
		Root = new GameObject("GameWorld");
		Object.DontDestroyOnLoad(Root);
		GameWorld gameWorld = Root.AddComponent<GameWorld>();
		gameWorld.DKIAHAAPOOJ();
		Instance = gameWorld;
		gameWorld.GEINPHBFHEO = false;
		return gameWorld;
	}

	public void HHBGOHMOGNK(IDEGBFGGJLH HLIPHBIPNJE)
	{
		DOOLJANIKBO.Add(HLIPHBIPNJE);
		HLIPHBIPNJE.LPGHBBNLIFA();
	}

	private void FixedUpdate()
	{
		if (GEINPHBFHEO)
		{
			return;
		}
		AOOFHNOFACE.CCBJPKCINHA();
		foreach (IDEGBFGGJLH item in DOOLJANIKBO)
		{
			item.CCBJPKCINHA();
		}
	}

	public void FKBEHNIDJED()
	{
		MNOCHOCIJAC();
		GEINPHBFHEO = true;
		FOOEADODAOE.FKBEHNIDJED();
		FOOEADODAOE = null;
		JAMIINJFPOP.FKBEHNIDJED();
		JAMIINJFPOP = null;
		GKHLPKEDLOA.FKBEHNIDJED();
		GKHLPKEDLOA = null;
		EPPANHABDHP.NIJCKENBIHJ();
		EPPANHABDHP = null;
		AOOFHNOFACE.FKBEHNIDJED();
		AOOFHNOFACE = null;
		PFBGLCLALOI.FKBEHNIDJED();
		PFBGLCLALOI = null;
		DDMMHFMIOCO.FKBEHNIDJED();
		DDMMHFMIOCO = null;
		BFBOFABHFJK.KGMHJINBNED();
		Object.DestroyImmediate(gameObject);
		Instance = null;
	}

	private void LateUpdate()
	{
		if (GEINPHBFHEO)
		{
			return;
		}
		AOOFHNOFACE.BECDHHLDAPL();
		foreach (IDEGBFGGJLH item in DOOLJANIKBO)
		{
			item.BECDHHLDAPL();
		}
	}

	public void Update()
	{
		if (GEINPHBFHEO)
		{
			return;
		}
		GKHLPKEDLOA.DJDHCBOKDCK();
		FOOEADODAOE.OKLKJLAPMGP();
		PFBGLCLALOI.OKLKJLAPMGP();
		EPPANHABDHP.OKLKJLAPMGP(Time.deltaTime);
		AOOFHNOFACE.OKLKJLAPMGP();
		foreach (IDEGBFGGJLH item in DOOLJANIKBO)
		{
			item.OKLKJLAPMGP();
		}
	}

	private void DKIAHAAPOOJ()
	{
		DDMMHFMIOCO = new KPDPAEHDFBD();
		DDMMHFMIOCO.LPGHBBNLIFA();
		BFBOFABHFJK.LPGHBBNLIFA();
		JAMIINJFPOP = new LLFGBDBOFJL();
		JAMIINJFPOP.LPGHBBNLIFA();
		EPPANHABDHP = new KNMCDFIADBI();
		EPPANHABDHP.LPGHBBNLIFA();
		PFBGLCLALOI = new CEGJEFDDHMG();
		PFBGLCLALOI.LPGHBBNLIFA();
		AOOFHNOFACE = new MBBBKJALPHC();
		AOOFHNOFACE.LPGHBBNLIFA();
		GKHLPKEDLOA = new HGKKDKBDJID();
		GKHLPKEDLOA.LPGHBBNLIFA();
		FOOEADODAOE = new AJHAJPBFAOM();
		FOOEADODAOE.LPGHBBNLIFA();
		foreach (IDEGBFGGJLH item in DOOLJANIKBO)
		{
			item.LPGHBBNLIFA();
		}
	}

	public void MNOCHOCIJAC()
	{
		foreach (IDEGBFGGJLH item in DOOLJANIKBO)
		{
			item.FKBEHNIDJED();
		}
		DOOLJANIKBO.Clear();
	}
}
