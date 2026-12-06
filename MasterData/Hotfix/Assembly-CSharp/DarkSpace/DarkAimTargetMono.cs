using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace DarkSpace;

public class DarkAimTargetMono : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CCGOLJDJHEL
	{
		public RectTransform tempUI;

		internal void KFHDGMBIFNL()
		{
			tempUI.gameObject.SetActive(value: false);
		}

		public CCGOLJDJHEL()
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
	}

	public RectTransform aimUI;

	private AniTime OAGNBAODFEO;

	public LineRenderer chestAimLine;

	public RectTransform dotUI;

	private RectTransform DINGIBIDNNF;

	private int MHGNJAKJIFD = 6;

	private float BDLBHGNDLHA = 1f;

	private bool PBKIFHNHAEO;

	public bool IsFree = true;

	private bool KMNPBCLHIDM;

	private BDMBBEEBBJP IMJEPJKHLDA;

	private BDMBBEEBBJP IEELGIJIDAL;

	private Animation CMOFOHFMLFE;

	private void LateUpdate()
	{
		if (IsFree || NKKIJGDCLGA.NKAPEHMHMDB == null || IEELGIJIDAL == null || IMJEPJKHLDA == null || !IEELGIJIDAL.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE) || !IMJEPJKHLDA.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE2) || DBJOIDADKOE == null || DBJOIDADKOE2 == null)
		{
			return;
		}
		if (KMNPBCLHIDM)
		{
			if (chestAimLine != null)
			{
				for (int i = 0; i < MHGNJAKJIFD; i++)
				{
					chestAimLine.SetPosition(i, Vector3.Lerp(DBJOIDADKOE2.position, DBJOIDADKOE.position, BDLBHGNDLHA * (float)i));
				}
			}
			if (null != aimUI)
			{
				aimUI.anchoredPosition = DMAIBPDOCDD.CNEGNMJOJDI.NLALKPGGFMI(DBJOIDADKOE.position, DINGIBIDNNF);
			}
			return;
		}
		bool flag = false;
		if (dotUI != null)
		{
			flag = dotUI.gameObject.activeSelf;
		}
		bool pBKIFHNHAEO = PBKIFHNHAEO;
		if (flag != pBKIFHNHAEO)
		{
			if (!pBKIFHNHAEO && CMOFOHFMLFE != null)
			{
				CMOFOHFMLFE.Stop();
				CMOFOHFMLFE.clip.SampleAnimation(CMOFOHFMLFE.gameObject, 0f);
			}
			if (dotUI != null)
			{
				dotUI.gameObject.SetActive(pBKIFHNHAEO);
			}
		}
		if (pBKIFHNHAEO && dotUI != null)
		{
			dotUI.anchoredPosition = DMAIBPDOCDD.CNEGNMJOJDI.NLALKPGGFMI(DBJOIDADKOE.position, DINGIBIDNNF);
		}
	}

	public void KCMBLJEFCKF()
	{
		IsFree = true;
		if (chestAimLine != null)
		{
			chestAimLine.gameObject.SetActive(value: false);
		}
		if (dotUI != null)
		{
			dotUI.gameObject.SetActive(value: false);
		}
		if (null != aimUI)
		{
			aimUI.gameObject.SetActive(value: false);
			aimUI = null;
		}
		IMJEPJKHLDA = null;
		IEELGIJIDAL = null;
		PBKIFHNHAEO = false;
	}

	private bool ADMOABGKIKB()
	{
		if (!KMNPBCLHIDM)
		{
			return PBKIFHNHAEO;
		}
		return false;
	}

	public void FKFFIEMHIBP(BDMBBEEBBJP IMJEPJKHLDA, BDMBBEEBBJP IEELGIJIDAL, bool KMNPBCLHIDM)
	{
		IsFree = false;
		this.IMJEPJKHLDA = IMJEPJKHLDA;
		this.IEELGIJIDAL = IEELGIJIDAL;
		this.KMNPBCLHIDM = KMNPBCLHIDM;
		PBKIFHNHAEO = false;
		if (chestAimLine != null)
		{
			chestAimLine.gameObject.SetActive(MNFCECKPHHE());
		}
		if (null != aimUI)
		{
			aimUI.gameObject.SetActive(KMNPBCLHIDM);
		}
		bool active = ADMOABGKIKB();
		if (dotUI != null)
		{
			dotUI.gameObject.SetActive(active);
		}
	}

	private bool MNFCECKPHHE()
	{
		if (KMNPBCLHIDM)
		{
			return PBKIFHNHAEO;
		}
		return false;
	}

	public DarkAimTargetMono LOANODCLBNA(Gradient DOKLODAKENF)
	{
		if (chestAimLine != null)
		{
			chestAimLine.colorGradient = DOKLODAKENF;
		}
		return this;
	}

	public void LPGHBBNLIFA(RectTransform GJEBMJAABAF)
	{
		if (GJEBMJAABAF != null)
		{
			GJEBMJAABAF.name = "DotUI";
			dotUI = GJEBMJAABAF;
			GJEBMJAABAF.gameObject.SetActive(value: false);
			DINGIBIDNNF = GJEBMJAABAF.transform.parent.GetComponent<RectTransform>();
			CMOFOHFMLFE = GJEBMJAABAF.gameObject.GetComponent<Animation>();
		}
		chestAimLine = new GameObject().AddComponent<LineRenderer>();
		chestAimLine.positionCount = MHGNJAKJIFD;
		BDLBHGNDLHA = 1f / (float)(MHGNJAKJIFD - 1);
		chestAimLine.useWorldSpace = true;
		chestAimLine.gameObject.transform.parent = transform;
		chestAimLine.widthMultiplier = 0.04f;
		chestAimLine.shadowCastingMode = ShadowCastingMode.Off;
		chestAimLine.receiveShadows = false;
		chestAimLine.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		chestAimLine.textureMode = LineTextureMode.Tile;
		chestAimLine.sortingOrder = 999;
		chestAimLine.gameObject.SetActive(value: false);
	}

	public void OBOONDNMPED(bool KMNPBCLHIDM)
	{
		this.KMNPBCLHIDM = KMNPBCLHIDM;
		if (chestAimLine != null)
		{
			chestAimLine.gameObject.SetActive(MNFCECKPHHE());
		}
		if (null != aimUI)
		{
			if (PBKIFHNHAEO & KMNPBCLHIDM)
			{
				OAGNBAODFEO = aimUI.GetComponentInChildren<AniTime>();
				if (OAGNBAODFEO != null)
				{
					OAGNBAODFEO.StopAllCoroutines();
				}
				aimUI.gameObject.SetActive(value: false);
				aimUI.gameObject.SetActive(value: true);
			}
			else
			{
				aimUI.gameObject.SetActive(value: false);
			}
		}
		bool active = ADMOABGKIKB();
		if (dotUI != null)
		{
			dotUI.gameObject.SetActive(active);
		}
	}

	public DarkAimTargetMono LJLPKEDMAOL(RectTransform JBBCFCHIKPM)
	{
		if (aimUI != null)
		{
			CCGOLJDJHEL CS_0024_003C_003E8__locals2 = new CCGOLJDJHEL();
			CS_0024_003C_003E8__locals2.tempUI = aimUI;
			if (OAGNBAODFEO != null && OAGNBAODFEO.gameObject.activeInHierarchy)
			{
				OAGNBAODFEO.NLDOADIGHNG("FadeOut", () =>
				{
					CS_0024_003C_003E8__locals2.tempUI.gameObject.SetActive(value: false);
				});
			}
		}
		aimUI = JBBCFCHIKPM;
		PBKIFHNHAEO = null != JBBCFCHIKPM;
		if (PBKIFHNHAEO && KMNPBCLHIDM)
		{
			OAGNBAODFEO = JBBCFCHIKPM.GetComponentInChildren<AniTime>();
			if (OAGNBAODFEO != null)
			{
				OAGNBAODFEO.StopAllCoroutines();
			}
			JBBCFCHIKPM.gameObject.SetActive(value: false);
			JBBCFCHIKPM.gameObject.SetActive(value: true);
		}
		if (chestAimLine != null)
		{
			chestAimLine.gameObject.SetActive(MNFCECKPHHE());
		}
		return this;
	}

	public DarkAimTargetMono GHALNHOGHDG(Material DJJEAPHOLIM)
	{
		if (chestAimLine != null)
		{
			chestAimLine.material = DJJEAPHOLIM;
		}
		return this;
	}
}
