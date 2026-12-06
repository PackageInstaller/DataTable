using CommonFrameWork;
using UnityEngine;

internal sealed class FOKONEHGMPK : KFPDKMLBJBA
{
	private Animator IOLNINABNNA;

	private int MEHNFHOPDMN;

	private int CPODOLACLPH;

	private bool ECHIFAELBNE;

	public bool CJMIODAMPAK => IOLNINABNNA != null;

	public bool EOLIJKFOMDE
	{
		get
		{
			if (IOLNINABNNA == null || MEHNFHOPDMN == 0)
			{
				return false;
			}
			if (IOLNINABNNA.IsInTransition(CPODOLACLPH))
			{
				return false;
			}
			AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(CPODOLACLPH);
			if (currentAnimatorStateInfo.shortNameHash != MEHNFHOPDMN || currentAnimatorStateInfo.length <= 0f)
			{
				return false;
			}
			return currentAnimatorStateInfo.normalizedTime >= 1f;
		}
	}

	public void MNHNFENKCPP(Vector2 OHONBAIHFMB)
	{
	}

	public void NNANHFAGKBI(float PHLIBECGKMO)
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.Update(PHLIBECGKMO);
		}
	}

	public FOKONEHGMPK()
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

	public bool PDOAHGJJJAM(GameObject IIHMKDNGOAA, FIPJHKEBDCN FPGEFLMBLHH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (IIHMKDNGOAA == null)
		{
			PGJKIKKCAPJ = "root is null";
			return false;
		}
		Animator componentInChildren = IIHMKDNGOAA.GetComponentInChildren<Animator>(includeInactive: true);
		if (componentInChildren == null)
		{
			PGJKIKKCAPJ = "no Animator";
			return false;
		}
		if (componentInChildren.runtimeAnimatorController == null)
		{
			if (string.IsNullOrEmpty(FPGEFLMBLHH.PPGCGCIKIIF))
			{
				PGJKIKKCAPJ = "no model code for controller";
				return false;
			}
			RuntimeAnimatorController runtimeAnimatorController = Singleton<JIHMNDGPNMF>.Instance.EEGHGOFIBPL(FPGEFLMBLHH.PPGCGCIKIIF, 2u);
			if (runtimeAnimatorController == null)
			{
				PGJKIKKCAPJ = "controller load failed " + FPGEFLMBLHH.PPGCGCIKIIF;
				return false;
			}
			componentInChildren.runtimeAnimatorController = runtimeAnimatorController;
			ECHIFAELBNE = true;
		}
		componentInChildren.Rebind();
		if (componentInChildren.isActiveAndEnabled)
		{
			componentInChildren.Update(0f);
		}
		IOLNINABNNA = componentInChildren;
		return true;
	}

	public void GCOIBHGFMOC()
	{
		if (ECHIFAELBNE && IOLNINABNNA != null && IOLNINABNNA.runtimeAnimatorController != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(IOLNINABNNA.runtimeAnimatorController);
			IOLNINABNNA.runtimeAnimatorController = null;
		}
		ECHIFAELBNE = false;
		IOLNINABNNA = null;
		MEHNFHOPDMN = 0;
		CPODOLACLPH = 0;
	}

	public void GLKFBGOLJFK()
	{
		if (!(IOLNINABNNA == null) && MEHNFHOPDMN != 0)
		{
			IOLNINABNNA.Play(MEHNFHOPDMN, CPODOLACLPH, 1f);
			if (IOLNINABNNA.isActiveAndEnabled)
			{
				IOLNINABNNA.Update(0f);
			}
		}
	}

	public void OHLHFBOOAHB()
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.fireEvents = false;
			IOLNINABNNA.enabled = false;
		}
	}

	public bool PADJHECFOCO(string MCIGEDGMPKK, int DBCJOJGIAGB, float JGKPMLJCJDL)
	{
		if (IOLNINABNNA == null || string.IsNullOrEmpty(MCIGEDGMPKK))
		{
			return false;
		}
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= IOLNINABNNA.layerCount)
		{
			return false;
		}
		int num = Animator.StringToHash(MCIGEDGMPKK);
		if (!IOLNINABNNA.HasState(DBCJOJGIAGB, num))
		{
			return false;
		}
		if (JGKPMLJCJDL > 0f)
		{
			IOLNINABNNA.CrossFadeInFixedTime(num, JGKPMLJCJDL, DBCJOJGIAGB, 0f);
		}
		else
		{
			IOLNINABNNA.Play(num, DBCJOJGIAGB, 0f);
		}
		MEHNFHOPDMN = num;
		CPODOLACLPH = DBCJOJGIAGB;
		return true;
	}

	public bool PMEANKAEGJI(string MCIGEDGMPKK, int DBCJOJGIAGB)
	{
		if (IOLNINABNNA != null && !string.IsNullOrEmpty(MCIGEDGMPKK) && DBCJOJGIAGB >= 0 && DBCJOJGIAGB < IOLNINABNNA.layerCount)
		{
			return IOLNINABNNA.HasState(DBCJOJGIAGB, Animator.StringToHash(MCIGEDGMPKK));
		}
		return false;
	}

	public bool LIJAHEOMMJB(string MCIGEDGMPKK, int DBCJOJGIAGB, float JGKPMLJCJDL, float GMLNMKJCLGK)
	{
		if (IOLNINABNNA != null && !string.IsNullOrEmpty(MCIGEDGMPKK) && CPODOLACLPH == DBCJOJGIAGB && MEHNFHOPDMN == Animator.StringToHash(MCIGEDGMPKK))
		{
			return true;
		}
		return PADJHECFOCO(MCIGEDGMPKK, DBCJOJGIAGB, JGKPMLJCJDL);
	}
}
