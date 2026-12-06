using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimatorParamCache : MonoBehaviour
{
	private enum ICOBMKILIJJ
	{
		Int,
		Float,
		Bool,
		Trigger,
		ResetTrigger
	}

	private struct FAKIBCILCOO
	{
		public ICOBMKILIJJ PAPJDGEPNMB;

		public int KJAJPCGLPDK;

		public float OCEDDNPAPIL;

		public bool JMIBNMKGBCH;
	}

	private Animator IOLNINABNNA;

	private readonly Dictionary<int, FAKIBCILCOO> CHKLBPEMAAL = new Dictionary<int, FAKIBCILCOO>();

	public static AnimatorParamCache GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		if (PJIBLJBPEAO == null)
		{
			return null;
		}
		AnimatorParamCache animatorParamCache = PJIBLJBPEAO.GetComponent<AnimatorParamCache>();
		if (animatorParamCache == null)
		{
			animatorParamCache = PJIBLJBPEAO.AddComponent<AnimatorParamCache>();
		}
		return animatorParamCache;
	}

	public void DMKMKOGNDMA()
	{
		Animator animator = HLAGFBCMFPI();
		if (animator == null || CHKLBPEMAAL.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, FAKIBCILCOO> item in CHKLBPEMAAL)
		{
			IDLJEBCBEED(animator, item.Key, item.Value);
		}
	}

	public void AJCJJBBPHFH(string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		AJCJJBBPHFH(Animator.StringToHash(LOFOELMBDBM), IMBDBDFDNLH);
	}

	public void CIAEDPEJOJI(int KMIPOIEIBOB)
	{
		FEFCMDCNIAL(KMIPOIEIBOB, new FAKIBCILCOO
		{
			PAPJDGEPNMB = ICOBMKILIJJ.Trigger
		});
	}

	public bool IFJABGMAMOB(string LOFOELMBDBM)
	{
		return IFJABGMAMOB(Animator.StringToHash(LOFOELMBDBM));
	}

	public bool IFJABGMAMOB(int KMIPOIEIBOB)
	{
		return CHKLBPEMAAL.ContainsKey(KMIPOIEIBOB);
	}

	public void DCGPGFKGHKK(int KMIPOIEIBOB)
	{
		CHKLBPEMAAL.Remove(KMIPOIEIBOB);
	}

	private void OnEnable()
	{
		DMKMKOGNDMA();
	}

	public void EHMDJBPDNHP(string LOFOELMBDBM)
	{
		EHMDJBPDNHP(Animator.StringToHash(LOFOELMBDBM));
	}

	private void Awake()
	{
		IOLNINABNNA = GetComponent<Animator>();
	}

	public void MGHDDJJGMBG(int KMIPOIEIBOB, float IMBDBDFDNLH)
	{
		FEFCMDCNIAL(KMIPOIEIBOB, new FAKIBCILCOO
		{
			PAPJDGEPNMB = ICOBMKILIJJ.Float,
			OCEDDNPAPIL = IMBDBDFDNLH
		});
	}

	public void GEHJGFDABCI()
	{
		CHKLBPEMAAL.Clear();
	}

	public void DCGPGFKGHKK(string LOFOELMBDBM)
	{
		DCGPGFKGHKK(Animator.StringToHash(LOFOELMBDBM));
	}

	private void FEFCMDCNIAL(int KMIPOIEIBOB, FAKIBCILCOO AKOPIEPIMGE)
	{
		CHKLBPEMAAL.set_Item(KMIPOIEIBOB, AKOPIEPIMGE);
		if (gameObject.activeInHierarchy)
		{
			Animator animator = HLAGFBCMFPI();
			if (animator != null)
			{
				IDLJEBCBEED(animator, KMIPOIEIBOB, AKOPIEPIMGE);
			}
		}
	}

	public void AJCJJBBPHFH(int KMIPOIEIBOB, int IMBDBDFDNLH)
	{
		FEFCMDCNIAL(KMIPOIEIBOB, new FAKIBCILCOO
		{
			PAPJDGEPNMB = ICOBMKILIJJ.Int,
			KJAJPCGLPDK = IMBDBDFDNLH
		});
	}

	public void HOFNHGOGACB(int KMIPOIEIBOB, bool IMBDBDFDNLH)
	{
		FEFCMDCNIAL(KMIPOIEIBOB, new FAKIBCILCOO
		{
			PAPJDGEPNMB = ICOBMKILIJJ.Bool,
			JMIBNMKGBCH = IMBDBDFDNLH
		});
	}

	public void HOFNHGOGACB(string LOFOELMBDBM, bool IMBDBDFDNLH)
	{
		HOFNHGOGACB(Animator.StringToHash(LOFOELMBDBM), IMBDBDFDNLH);
	}

	public void EHMDJBPDNHP(int KMIPOIEIBOB)
	{
		FEFCMDCNIAL(KMIPOIEIBOB, new FAKIBCILCOO
		{
			PAPJDGEPNMB = ICOBMKILIJJ.ResetTrigger
		});
	}

	private Animator HLAGFBCMFPI()
	{
		if (IOLNINABNNA == null)
		{
			IOLNINABNNA = GetComponent<Animator>();
		}
		return IOLNINABNNA;
	}

	public void MGHDDJJGMBG(string LOFOELMBDBM, float IMBDBDFDNLH)
	{
		MGHDDJJGMBG(Animator.StringToHash(LOFOELMBDBM), IMBDBDFDNLH);
	}

	public static AnimatorParamCache GMBACJEEACH(Component AAKDAINNPBB)
	{
		if (!(AAKDAINNPBB == null))
		{
			return GMBACJEEACH(AAKDAINNPBB.gameObject);
		}
		return null;
	}

	public void CIAEDPEJOJI(string LOFOELMBDBM)
	{
		CIAEDPEJOJI(Animator.StringToHash(LOFOELMBDBM));
	}

	private static void IDLJEBCBEED(Animator JODIKCJCEIP, int KMIPOIEIBOB, FAKIBCILCOO AKOPIEPIMGE)
	{
		switch (AKOPIEPIMGE.PAPJDGEPNMB)
		{
		case ICOBMKILIJJ.Int:
			JODIKCJCEIP.SetInteger(KMIPOIEIBOB, AKOPIEPIMGE.KJAJPCGLPDK);
			break;
		case ICOBMKILIJJ.Float:
			JODIKCJCEIP.SetFloat(KMIPOIEIBOB, AKOPIEPIMGE.OCEDDNPAPIL);
			break;
		case ICOBMKILIJJ.Bool:
			JODIKCJCEIP.SetBool(KMIPOIEIBOB, AKOPIEPIMGE.JMIBNMKGBCH);
			break;
		case ICOBMKILIJJ.Trigger:
			JODIKCJCEIP.SetTrigger(KMIPOIEIBOB);
			break;
		case ICOBMKILIJJ.ResetTrigger:
			JODIKCJCEIP.ResetTrigger(KMIPOIEIBOB);
			break;
		}
	}
}
