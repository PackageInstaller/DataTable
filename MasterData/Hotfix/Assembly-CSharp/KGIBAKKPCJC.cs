using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGIBAKKPCJC
{
	private static readonly int ONCJFBALJDC = Animator.StringToHash("FadeIn");

	private static readonly int CMODPDAPGJN = Animator.StringToHash("FadeOut");

	private static readonly int OGMMIEPGGHE = Animator.StringToHash("FadeIn01");

	private static readonly int KEFCCCKKLGD = Animator.StringToHash("FadeOut01");

	private static readonly int KOEBHNEGABE = Animator.StringToHash("Recover");

	private GFSpineUI ANKAOONOMAO;

	private Material OBJNEANBNOE;

	private Vector3 FHICNINLHFG;

	private Action PCFDOOKIFOA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HFDBCEHBAKL;

	private RectTransform EGFOEKJGMEJ;

	private RectTransform PMABDJPOHOI;

	private GFButton HAGLGCPPMND;

	private RectTransform FPDPBIBMOHK;

	private Animator IIELBLPBLKC;

	private RectTransform ANADFCGOMEG;

	public void MAOHDNBAEIH(GFGKMHNLLOF DCNCKLOKFJM)
	{
		if (!(ANKAOONOMAO == null))
		{
			switch (DCNCKLOKFJM)
			{
			case GFGKMHNLLOF.Idle:
				ANKAOONOMAO.PADJHECFOCO("wait", EIJJJNEBLLN: true);
				break;
			case GFGKMHNLLOF.Move:
				ANKAOONOMAO.PADJHECFOCO("move", EIJJJNEBLLN: true);
				break;
			case GFGKMHNLLOF.Fight:
				ANKAOONOMAO.PADJHECFOCO("attack", EIJJJNEBLLN: true);
				break;
			}
		}
	}

	public void FOKMGMKDJDB()
	{
		if (ANKAOONOMAO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ANKAOONOMAO.gameObject);
			ANKAOONOMAO = null;
		}
	}

	public Vector3 DEANHMHHMCN()
	{
		return EGFOEKJGMEJ.position;
	}

	public void MHEEICBDOEE()
	{
		if (ANKAOONOMAO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ANKAOONOMAO.gameObject);
			ANKAOONOMAO = null;
		}
		PMABDJPOHOI.localScale = FHICNINLHFG;
		if (IIELBLPBLKC != null)
		{
			IIELBLPBLKC.Rebind();
		}
		MHCKECCEIAH.DCCGIKDBLPO(HAGLGCPPMND).onClick = null;
		PCFDOOKIFOA = null;
		if (OBJNEANBNOE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OBJNEANBNOE);
			OBJNEANBNOE = null;
		}
	}

	public void HFFHGNKNHEB(bool DADJBNGMMCL)
	{
		FPDPBIBMOHK.KJKHOEOBEPE(DADJBNGMMCL);
	}

	public void EALHMHBGLLI(float MAFGBGEHLBJ)
	{
		if (!(ANKAOONOMAO == null))
		{
			if (MAFGBGEHLBJ > 0f)
			{
				ANKAOONOMAO.HACOGMHEFEM = false;
			}
			else if (MAFGBGEHLBJ < 0f)
			{
				ANKAOONOMAO.HACOGMHEFEM = true;
			}
		}
	}

	public void HNKBPNMPMJN(bool BLHNANEHGND, Action NBMEINEPCOJ = null)
	{
		if (IIELBLPBLKC == null)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		IIELBLPBLKC.SetTrigger(BLHNANEHGND ? KEFCCCKKLGD : CMODPDAPGJN);
		if (NBMEINEPCOJ != null)
		{
			AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, NBMEINEPCOJ);
		}
	}

	public void LEFDDGLBGBL(bool IDJOLHPECMD)
	{
		ANADFCGOMEG.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void EOLGDPLKNEC(bool BLHNANEHGND, Action NBMEINEPCOJ = null)
	{
		if (IIELBLPBLKC == null)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		IIELBLPBLKC.Rebind();
		IIELBLPBLKC.SetTrigger(BLHNANEHGND ? OGMMIEPGGHE : ONCJFBALJDC);
		if (NBMEINEPCOJ != null)
		{
			AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, NBMEINEPCOJ);
		}
	}

	private void ELLONLDKBPA(GameObject ILBHDFODPJI)
	{
		PCFDOOKIFOA?.Invoke();
	}

	public KGIBAKKPCJC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FHICNINLHFG = PMABDJPOHOI.localScale;
		MHCKECCEIAH.DCCGIKDBLPO(HAGLGCPPMND).onClick = ELLONLDKBPA;
		OBJNEANBNOE = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>("Assets/_UI/Guild/Main/Material/GuildWarSpineOutline.mat");
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		if (ANKAOONOMAO != null)
		{
			if (JGOFOKFGDKI)
			{
				ANKAOONOMAO.PNNBBKOJALF(Color.red);
			}
			else
			{
				ANKAOONOMAO.HAAIFIPANFC();
			}
		}
	}

	public void NMJBENFMHEF(float NLEPJEHDPIN)
	{
		PMABDJPOHOI.localScale = new Vector3(FHICNINLHFG.x * NLEPJEHDPIN, FHICNINLHFG.y * NLEPJEHDPIN, 1f);
	}

	public void MEOBMMEDMFO(Action NBMEINEPCOJ = null)
	{
		if (IIELBLPBLKC == null)
		{
			NBMEINEPCOJ?.Invoke();
			return;
		}
		IIELBLPBLKC.SetTrigger(KOEBHNEGABE);
		if (NBMEINEPCOJ != null)
		{
			AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, NBMEINEPCOJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFDBCEHBAKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine");
		EGFOEKJGMEJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LineRoot");
		PMABDJPOHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineRoot");
		HAGLGCPPMND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Spine");
		FPDPBIBMOHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActionEnd");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		ANADFCGOMEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffEffect");
	}

	public void CMMNJGFPGFI(Action JJKNCOLEFOO)
	{
		PCFDOOKIFOA = JJKNCOLEFOO;
	}

	public bool KLAIIFMEPLE()
	{
		return ANKAOONOMAO != null;
	}

	public void PKBOPPHBMCE(string MIMDHGGICOM, GFSpineUI BBIPIEJEIIF)
	{
		if (!(BBIPIEJEIIF == null))
		{
			FOKMGMKDJDB();
			ANKAOONOMAO = BBIPIEJEIIF;
			Transform transform = ANKAOONOMAO.transform;
			transform.SetParent(HFDBCEHBAKL, worldPositionStays: false);
			transform.localPosition = Vector3.zero;
			ANKAOONOMAO.DJIOLGHPPHJ = false;
			ANKAOONOMAO.spine.enabled = true;
			ANKAOONOMAO.DFGBMGNIAOB(NMBFAHLNFFF: false);
			ANKAOONOMAO.EJAFPONFMIG(OBJNEANBNOE);
			try
			{
				ANKAOONOMAO.PBEDHJLFBHF(MIMDHGGICOM);
			}
			catch (Exception)
			{
				ANKAOONOMAO.PBEDHJLFBHF("default");
			}
			MAOHDNBAEIH(GFGKMHNLLOF.Idle);
		}
	}
}
