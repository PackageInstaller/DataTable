using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
[ExecuteInEditMode]
public class UICanvasAdapter : MonoBehaviour
{
	private static HashSet<UICanvasAdapter> FCIJEPJDMNF = new HashSet<UICanvasAdapter>();

	private CanvasScaler JCBGCLKPHIJ;

	private int KNOPJOEOJCB;

	private int PFPCFKNEAFJ;

	private JNPNBDMGFKB.JEJPLLIPMBJ MHKLKAGPPEL = JNPNBDMGFKB.JEJPLLIPMBJ.PC;

	private ScreenOrientation LOLDOAFEJJA;

	private void KHPOMBLNMMK()
	{
		NAEFDDILEHC();
	}

	private void OnDestroy()
	{
		FCIJEPJDMNF.Remove(this);
	}

	private void Awake()
	{
		FCIJEPJDMNF.Add(this);
		JCBGCLKPHIJ = GetComponent<CanvasScaler>();
		LOLDOAFEJJA = Screen.orientation;
		KHPOMBLNMMK();
	}

	public void NAEFDDILEHC()
	{
		Vector2 vector = new Vector2(0f, 0f);
		vector = new Vector2(1600f, 900f);
		float num = Screen.width;
		float num2 = Screen.height;
		float num3 = 0f;
		JCBGCLKPHIJ.referenceResolution = vector;
		float num4 = vector.x / vector.y;
		float num5 = num / num2;
		if (num4 >= 1f)
		{
			if (num5 - num4 > 0.001f)
			{
				num3 = num5 / num4;
			}
		}
		else if (num5 - num4 < 0.001f)
		{
			num3 = num5 / num4;
		}
		JCBGCLKPHIJ.matchWidthOrHeight = ((num3 != 0f) ? 1 : 0);
	}

	public static void ABNIEDHNPHP()
	{
		foreach (UICanvasAdapter item in FCIJEPJDMNF)
		{
			item.KHPOMBLNMMK();
		}
	}

	public void FOHPIPFKGBP(JNPNBDMGFKB.JEJPLLIPMBJ PAPJDGEPNMB)
	{
		Vector2 referenceResolution = new Vector2(0f, 0f);
		switch (PAPJDGEPNMB)
		{
		case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
			referenceResolution = new Vector2(1600f, 900f);
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.Mobile:
			referenceResolution = new Vector2(1280f, 720f);
			break;
		case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
			referenceResolution = new Vector2(1920f, 1080f);
			break;
		}
		JCBGCLKPHIJ.referenceResolution = referenceResolution;
	}

	private void Update()
	{
		JNPNBDMGFKB.JEJPLLIPMBJ jEJPLLIPMBJ = ((GameRoot.Instance != null) ? GameRoot.Instance.AdapterPlatform : JNPNBDMGFKB.JEJPLLIPMBJ.PC);
		if (KNOPJOEOJCB != Screen.width || PFPCFKNEAFJ != Screen.height || MHKLKAGPPEL != jEJPLLIPMBJ || LOLDOAFEJJA != Screen.orientation)
		{
			KNOPJOEOJCB = Screen.width;
			PFPCFKNEAFJ = Screen.height;
			MHKLKAGPPEL = jEJPLLIPMBJ;
			LOLDOAFEJJA = Screen.orientation;
			if (JCBGCLKPHIJ == null)
			{
				JCBGCLKPHIJ = GetComponent<CanvasScaler>();
			}
			KHPOMBLNMMK();
		}
	}
}
