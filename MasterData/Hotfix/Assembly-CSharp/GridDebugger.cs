using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GridDebugger : MonoBehaviour
{
	public enum NMMJJGFKLEO
	{
		eSelect,
		eConnect
	}

	public bool allgrid;

	private Color[] NKJICGNACGN = new Color[2]
	{
		new Color(0f, 1f, 0f, 0.5f),
		new Color(0f, 0f, 1f, 0.5f)
	};

	private Dictionary<NMMJJGFKLEO, List<NCNLJOAEJGK>> OMKJJEBPLON = new Dictionary<NMMJJGFKLEO, List<NCNLJOAEJGK>>();

	private GridDebugger()
	{
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<NMMJJGFKLEO, List<NCNLJOAEJGK>> item in OMKJJEBPLON)
		{
			if (item.Value != null)
			{
				global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(item.Value);
			}
		}
		OMKJJEBPLON.Clear();
	}

	private void OnDestroy()
	{
	}

	public void EMDFOFJKDJB(NMMJJGFKLEO PAPJDGEPNMB, NCNLJOAEJGK NGCHFFCCENI)
	{
		if (!OMKJJEBPLON.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
			OMKJJEBPLON.Add(PAPJDGEPNMB, value);
		}
		else
		{
			value.Clear();
		}
		if (NGCHFFCCENI != null)
		{
			value.Add(NGCHFFCCENI);
		}
	}

	private void EOOCDDHPHCI()
	{
		Gizmos.color = Color.white;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE != null)
		{
			pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		}
		else if (LevelEditTool.Instance != null)
		{
			pJMCJFAEDFP = LevelEditTool.Instance.LMIIDBEPPIF;
		}
		if (pJMCJFAEDFP == null)
		{
			return;
		}
		for (int i = pJMCJFAEDFP.OCOKJBLDFFD; i <= pJMCJFAEDFP.KCEBGBAJOJJ; i++)
		{
			for (int j = pJMCJFAEDFP.BEMNKOPKJAG; j <= pJMCJFAEDFP.AFLNLPINBHC; j++)
			{
				Gizmos.DrawLine(new Vector3((float)(int)pJMCJFAEDFP.OCOKJBLDFFD * 1.8f, 0f, (float)j * 1.8f), new Vector3((float)i * 1.8f, 0f, (float)j * 1.8f));
				Gizmos.DrawLine(new Vector3((float)i * 1.8f, 0f, (float)(int)pJMCJFAEDFP.BEMNKOPKJAG * 1.8f), new Vector3((float)i * 1.8f, 0f, (float)j * 1.8f));
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (Application.isPlaying)
		{
			return;
		}
		if (allgrid)
		{
			EOOCDDHPHCI();
		}
		foreach (KeyValuePair<NMMJJGFKLEO, List<NCNLJOAEJGK>> item in OMKJJEBPLON)
		{
			if (item.Value == null)
			{
				continue;
			}
			Gizmos.color = NKJICGNACGN[(int)item.Key];
			for (int i = 0; i < item.Value.Count; i++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = item.Value.get_Item(i);
				if (nCNLJOAEJGK != null)
				{
					Gizmos.DrawCube(nCNLJOAEJGK.DNDDFBCEICN, new Vector3(OEOECJDKKGM.IBODMENCKFG.AEGDKGKFIEC(), 0.01f, OEOECJDKKGM.IBODMENCKFG.AEGDKGKFIEC()));
				}
			}
		}
	}

	public void KIGNGFIDDDN(NMMJJGFKLEO PAPJDGEPNMB, List<NCNLJOAEJGK> MOPECJCFGMG)
	{
		if (OMKJJEBPLON.TryGetValue(PAPJDGEPNMB, out var value))
		{
			if (value != null)
			{
				global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(value);
			}
			OMKJJEBPLON.set_Item(PAPJDGEPNMB, MOPECJCFGMG);
		}
		else
		{
			OMKJJEBPLON.Add(PAPJDGEPNMB, MOPECJCFGMG);
		}
	}
}
