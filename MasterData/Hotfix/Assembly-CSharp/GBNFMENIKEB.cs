using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GBNFMENIKEB
{
	private static readonly int PGHGCHDMOKB = Animator.StringToHash("Base");

	private static readonly int ONPEEJBPGNJ = Animator.StringToHash("Switch");

	private const int BJOIJNNHHPH = 0;

	private const int PKJAFLNHDMA = 1;

	private const int PKGCJACBLPD = 2;

	private const int KFIJDIBBFFI = 3;

	private const int FLGJDBEJJJG = 4;

	private const int OBIIBLCBKGE = 5;

	private float HLCCLMHONGE;

	private MDOOOEFIHNC LNLEGADNEEJ;

	private Vector3? AIAELOIDJHJ;

	private RectTransform AJCPPGBMDJO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator KNLOEPNJDIK;

	private RectTransform MJNHLHOIFMD
	{
		get
		{
			if (AJCPPGBMDJO == null)
			{
				AJCPPGBMDJO = IIOABMACGMK.GetComponent<RectTransform>();
			}
			return AJCPPGBMDJO;
		}
	}

	protected void FANJFGBMDJN(Vector3 CBPMPKEOGPA, Camera NKAPEHMHMDB)
	{
		float num = Math.Abs(CBPMPKEOGPA.y - NKAPEHMHMDB.transform.position.y);
		if (num < 1f)
		{
			num = 1f;
		}
		float num2 = 16.5f / num;
		if ((double)num2 > 1.45)
		{
			num2 = 1.45f;
		}
		MJNHLHOIFMD.localScale = Vector3.one * num2;
	}

	public bool PKCIKMMAODB(float PBJNMIALFIJ, Camera NKAPEHMHMDB)
	{
		HLCCLMHONGE += PBJNMIALFIJ;
		if (HLCCLMHONGE > 2f)
		{
			return true;
		}
		Vector3 vector = AHDFDOLBNHN();
		FANJFGBMDJN(vector, NKAPEHMHMDB);
		RectTransform component = MJNHLHOIFMD.parent.GetComponent<RectTransform>();
		HNPDKPBBNJF.IHNJBBGADJC(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, vector, component, MJNHLHOIFMD, NKAPEHMHMDB);
		return false;
	}

	public void JHPBPHNNDNB()
	{
		IIOABMACGMK.gameObject.SetActive(value: true);
		KNLOEPNJDIK.enabled = true;
		HLCCLMHONGE = 0f;
		AIAELOIDJHJ = null;
		LNLEGADNEEJ = null;
	}

	public void LIKDJPIGFAF(MDOOOEFIHNC DKCCIKDMMLJ, string FCMKJABEDAA, OLCOOAIMEIK DIFLCPNCKEC)
	{
		JHPBPHNNDNB();
		LNLEGADNEEJ = DKCCIKDMMLJ;
		PKCIKMMAODB(0f, Camera.main);
		ALECGJNLLNK.text = FCMKJABEDAA;
		KNLOEPNJDIK.SetTrigger(PGHGCHDMOKB);
		switch (DIFLCPNCKEC)
		{
		case OLCOOAIMEIK.Normal:
			KNLOEPNJDIK.SetInteger(ONPEEJBPGNJ, 1);
			break;
		case OLCOOAIMEIK.Fx:
			KNLOEPNJDIK.SetInteger(ONPEEJBPGNJ, 3);
			break;
		case OLCOOAIMEIK.Real:
			KNLOEPNJDIK.SetInteger(ONPEEJBPGNJ, 4);
			break;
		case OLCOOAIMEIK.Immunity:
			KNLOEPNJDIK.SetInteger(ONPEEJBPGNJ, 5);
			break;
		case OLCOOAIMEIK.Critical:
			KNLOEPNJDIK.SetInteger(ONPEEJBPGNJ, 2);
			break;
		case OLCOOAIMEIK.Health:
			KNLOEPNJDIK.SetInteger(ONPEEJBPGNJ, 0);
			break;
		}
	}

	private Vector3 AHDFDOLBNHN()
	{
		if (!AIAELOIDJHJ.HasValue)
		{
			HPKFHINNGDB hPKFHINNGDB = LNLEGADNEEJ.HFDJAMHIMAA<HPKFHINNGDB>();
			AIAELOIDJHJ = hPKFHINNGDB.GNGLOGNENCG("hp_bar").position;
			AIAELOIDJHJ += Vector3.up * 0.2f;
		}
		return AIAELOIDJHJ.Value;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		HLCCLMHONGE = 0f;
		LNLEGADNEEJ = null;
	}

	public void ILLIIPANEOH()
	{
		KNLOEPNJDIK.ResetTrigger(PGHGCHDMOKB);
		KNLOEPNJDIK.ResetTrigger(ONPEEJBPGNJ);
		IIOABMACGMK.gameObject.SetActive(value: false);
		KNLOEPNJDIK.enabled = false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public GBNFMENIKEB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
