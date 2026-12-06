using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class PGHMEHNFAPP
{
	private RectTransform BOGKEDKIPFJ;

	private GameObject GMDJLEEAEKI;

	private GameObject LONIPPAFNCI;

	private Transform CDHFCLFIHBJ;

	private RectTransform ENAPEONDPDA;

	private RectTransform JLPNGIBILIO;

	private RectTransform AGGBLKHHBGE;

	private RectTransform IDJPHDNCBHG;

	private GameObject JGCJHGJMDEL;

	private List<RectTransform> LPPGOEEKAAF = new List<RectTransform>(16);

	public List<float> LDFFHOKOEDE = new List<float>(16);

	private float FGCMPAFPBJP;

	private float MGPCMPDKKIA;

	private float LNMKCJNHPID = 1000f;

	private float LGGKIMPBOHE = 1000f;

	private float ODGJABCEEAA = 1000f;

	private float GBHKJCACEBA(float ELFOJIEKEDK, float DHGMFPJDFNG)
	{
		float num = (ELFOJIEKEDK - DHGMFPJDFNG) * MGPCMPDKKIA;
		if (num < -0.5f * FGCMPAFPBJP)
		{
			num += FGCMPAFPBJP;
		}
		else if (num >= 0.5f * FGCMPAFPBJP)
		{
			num -= FGCMPAFPBJP;
		}
		return num;
	}

	public bool IOGKIIDMBLJ(float ELFOJIEKEDK, Vector3 HIBJHKBGELE)
	{
		if (Mathf.Approximately(LNMKCJNHPID, ELFOJIEKEDK) && Mathf.Approximately(LGGKIMPBOHE, HIBJHKBGELE.x))
		{
			return !Mathf.Approximately(ODGJABCEEAA, HIBJHKBGELE.z);
		}
		return true;
	}

	public void HEPMBFNDECB(float ELFOJIEKEDK, Vector3 HIBJHKBGELE)
	{
		LNMKCJNHPID = ELFOJIEKEDK;
		LGGKIMPBOHE = HIBJHKBGELE.x;
		ODGJABCEEAA = HIBJHKBGELE.z;
		for (int i = 0; i < LPPGOEEKAAF.Count; i++)
		{
			LPPGOEEKAAF.get_Item(i).gameObject.SetActive(value: false);
		}
		for (int j = 0; j < LDFFHOKOEDE.Count; j++)
		{
			if (j == LPPGOEEKAAF.Count)
			{
				GameObject gameObject = Object.Instantiate(JGCJHGJMDEL);
				gameObject.transform.SetParent(CDHFCLFIHBJ);
				gameObject.transform.localScale = Vector3.one;
				LPPGOEEKAAF.Add(gameObject.GetComponent<RectTransform>());
			}
			LPPGOEEKAAF.get_Item(j).gameObject.SetActive(value: true);
			LPPGOEEKAAF.get_Item(j).localPosition = new Vector3(GBHKJCACEBA(ELFOJIEKEDK, LDFFHOKOEDE.get_Item(j)), 0f, 0f);
		}
		ENAPEONDPDA.localPosition = new Vector3(GBHKJCACEBA(ELFOJIEKEDK, 0f), 0f, 0f);
		JLPNGIBILIO.localPosition = new Vector3(GBHKJCACEBA(ELFOJIEKEDK, -90f), 0f, 0f);
		AGGBLKHHBGE.localPosition = new Vector3(GBHKJCACEBA(ELFOJIEKEDK, -180f), 0f, 0f);
		IDJPHDNCBHG.localPosition = new Vector3(GBHKJCACEBA(ELFOJIEKEDK, 90f), 0f, 0f);
		if (ELFOJIEKEDK < 0f)
		{
			ELFOJIEKEDK += 360f;
		}
		float num = ((ELFOJIEKEDK + 22.5f) % 45f - 22.5f) * MGPCMPDKKIA;
		BOGKEDKIPFJ.localPosition = new Vector3(num, 0f, 0f);
		GMDJLEEAEKI.SetActive(num >= 0f);
		LONIPPAFNCI.SetActive(num < 0f);
	}

	public void LPGHBBNLIFA(Transform KMJIHGABOMM)
	{
		JGCJHGJMDEL = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("ShootMessage/EnemySign.prefab");
		BOGKEDKIPFJ = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(KMJIHGABOMM, "UI_OtherViewPanel/UI_Ruler/RulerSign");
		GMDJLEEAEKI = KMJIHGABOMM.Find("UI_OtherViewPanel/UI_Ruler/RulerSign/RulerSignL180").gameObject;
		LONIPPAFNCI = KMJIHGABOMM.Find("UI_OtherViewPanel/UI_Ruler/RulerSign/RulerSignR180").gameObject;
		CDHFCLFIHBJ = KMJIHGABOMM.Find("UI_OtherViewPanel/UI_Trans_Enemy/UI_HLayout_EnemyList");
		ENAPEONDPDA = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(KMJIHGABOMM, "UI_OtherViewPanel/UI_Ruler/SignE");
		JLPNGIBILIO = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(KMJIHGABOMM, "UI_OtherViewPanel/UI_Ruler/SignS");
		AGGBLKHHBGE = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(KMJIHGABOMM, "UI_OtherViewPanel/UI_Ruler/SignW");
		IDJPHDNCBHG = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(KMJIHGABOMM, "UI_OtherViewPanel/UI_Ruler/SignN");
		FGCMPAFPBJP = LONIPPAFNCI.transform.localPosition.x - GMDJLEEAEKI.transform.localPosition.x;
		MGPCMPDKKIA = FGCMPAFPBJP / 360f;
	}
}
