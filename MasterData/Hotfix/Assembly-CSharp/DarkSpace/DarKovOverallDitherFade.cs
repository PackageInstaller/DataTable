using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using DG.Tweening;
using GF.DarKov;
using UnityEngine;

namespace DarkSpace;

[DisallowMultipleComponent]
public sealed class DarKovOverallDitherFade : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GPGAONBHKHD
	{
		public DarKovOverallDitherFade _003C_003E4__this;

		public float targetFade;

		public GPGAONBHKHD()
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

		internal void PNCIPMDFJGL(float value)
		{
			_003C_003E4__this.currentFade = value;
			_003C_003E4__this.HAGLILAOCKB(KOIOGLNOFPH: false);
		}

		internal float IBHFBKFDDJG()
		{
			return _003C_003E4__this.currentFade;
		}

		internal void BEPGFBBFLGD()
		{
			_003C_003E4__this.JHPEJMNIFPH = null;
			_003C_003E4__this.currentFade = targetFade;
			_003C_003E4__this.HAGLILAOCKB(KOIOGLNOFPH: true);
		}
	}

	[Header("Targets")]
	[SerializeField]
	private bool includeInactive = true;

	[SerializeField]
	private List<Renderer> renderers = new List<Renderer>();

	[Range(0f, 1f)]
	[Header("Fade Settings")]
	[SerializeField]
	private float visibleFade;

	[Range(0f, 1f)]
	[SerializeField]
	private float hiddenFade = 1f;

	[SerializeField]
	private float defaultFullDuration = 0.5f;

	[Range(0f, 1f)]
	[SerializeField]
	[Header("Current State")]
	private float currentFade;

	private readonly HashSet<Component> BNAPCPAGKID = new HashSet<Component>();

	private readonly HashSet<Component> LBPPGDHAHLL = new HashSet<Component>();

	private Tween JHPEJMNIFPH;

	private bool COFLMJHLKME;

	private bool DKJLMAKPMEF;

	private bool KHIEFONOCEP;

	private readonly List<Renderer> MKAPMDMNKBN = new List<Renderer>();

	private static readonly HashSet<DarKovOverallDitherFade> MDFIFLPGBID = new HashSet<DarKovOverallDitherFade>();

	private static readonly HashSet<DarKovOverallDitherFade> GGIILBIDOAN = new HashSet<DarKovOverallDitherFade>();

	private static readonly List<DarKovOverallDitherFade> KBAKKPAFFFK = new List<DarKovOverallDitherFade>();

	private static DFBFPIPEODI CKHFMIMDOJF;

	private static readonly Dictionary<Renderer, HashSet<DarKovOverallDitherFade>> JDJHJDAHJOM = new Dictionary<Renderer, HashSet<DarKovOverallDitherFade>>();

	public IReadOnlyList<Renderer> KOGDDPLFAPL => renderers;

	public float OCGJHAJEFMA => currentFade;

	public void KOJNJOKBGAA(float BFAOCPFBOGM)
	{
		MCNJLJJLONN();
		currentFade = Mathf.Clamp01(BFAOCPFBOGM);
		HAGLILAOCKB(KOIOGLNOFPH: true);
	}

	private void NKJBEGCGGCG()
	{
		for (int num = renderers.Count - 1; num >= 0; num--)
		{
			if (renderers.get_Item(num) == null)
			{
				renderers.RemoveAt(num);
			}
		}
	}

	public void EBJOMCIIPIJ(Component IMJEPJKHLDA, bool ECACABAAFDJ)
	{
		if (!(IMJEPJKHLDA == null) && (ECACABAAFDJ ? LBPPGDHAHLL.Add(IMJEPJKHLDA) : LBPPGDHAHLL.Remove(IMJEPJKHLDA)))
		{
			GJANNMOJJFF(KOIOGLNOFPH: false);
		}
	}

	public void GMGIBHMEAIM()
	{
		StringBuilder stringBuilder = new StringBuilder("[DarKovOverallDitherFade] ").Append(name);
		foreach (Component item in BNAPCPAGKID)
		{
			stringBuilder.Append("\nHide: ").Append(item);
		}
		foreach (Component item2 in LBPPGDHAHLL)
		{
			stringBuilder.Append("\nDisable: ").Append(item2);
		}
		DFBFPIPEODI dFBFPIPEODI = DFBFPIPEODI.IMEHFOJFKKB;
		if (dFBFPIPEODI != null)
		{
			stringBuilder.Append("\nHeightGroups=").Append(dFBFPIPEODI.KFLOPBAMPCG).Append(", UngroupedRenderers=")
				.Append(dFBFPIPEODI.GLEHOMNCEHN)
				.Append(", MaterialSources=")
				.Append(dFBFPIPEODI.AJNGANBGLMG)
				.Append(", MaterialVariants=")
				.Append(dFBFPIPEODI.DOKCENDCALI)
				.Append(", RequestDisable=")
				.Append(DKJLMAKPMEF);
			for (int i = 0; i < renderers.Count; i++)
			{
				stringBuilder.Append("\n").Append(renderers.get_Item(i)).Append(": ")
					.Append(dFBFPIPEODI.NBFJBNDFKMB(renderers.get_Item(i)));
			}
		}
		Debug.Log(stringBuilder.ToString(), this);
	}

	private void ADHKCGDADNK(float ABICDKPMEBI, float MJNBGKNAPEL)
	{
		GPGAONBHKHD CS_0024_003C_003E8__locals16 = new GPGAONBHKHD();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.targetFade = ABICDKPMEBI;
		CS_0024_003C_003E8__locals16.targetFade = Mathf.Clamp01(CS_0024_003C_003E8__locals16.targetFade);
		MJNBGKNAPEL = Mathf.Max(0f, MJNBGKNAPEL);
		MCNJLJJLONN();
		if (Mathf.Approximately(currentFade, CS_0024_003C_003E8__locals16.targetFade))
		{
			currentFade = CS_0024_003C_003E8__locals16.targetFade;
			HAGLILAOCKB(KOIOGLNOFPH: true);
			return;
		}
		float num = Mathf.Abs(CS_0024_003C_003E8__locals16.targetFade - currentFade);
		float num2 = MJNBGKNAPEL * num;
		if (num2 <= 0f)
		{
			currentFade = CS_0024_003C_003E8__locals16.targetFade;
			HAGLILAOCKB(KOIOGLNOFPH: true);
			return;
		}
		JHPEJMNIFPH = DOTween.To(() => CS_0024_003C_003E8__locals16._003C_003E4__this.currentFade, (float value) =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.currentFade = value;
			CS_0024_003C_003E8__locals16._003C_003E4__this.HAGLILAOCKB(KOIOGLNOFPH: false);
		}, CS_0024_003C_003E8__locals16.targetFade, num2).SetEase(Ease.Linear).SetTarget(this)
			.OnComplete(() =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.JHPEJMNIFPH = null;
				CS_0024_003C_003E8__locals16._003C_003E4__this.currentFade = CS_0024_003C_003E8__locals16.targetFade;
				CS_0024_003C_003E8__locals16._003C_003E4__this.HAGLILAOCKB(KOIOGLNOFPH: true);
			});
	}

	private void MCNJLJJLONN()
	{
		if (JHPEJMNIFPH != null)
		{
			if (JHPEJMNIFPH.IsActive())
			{
				JHPEJMNIFPH.Kill();
			}
			JHPEJMNIFPH = null;
		}
	}

	private void ADBLEDLKIJB()
	{
		MDAEFPMBGEF();
		if (!DFBFPIPEODI.IIIIEDEGGIB)
		{
			return;
		}
		DFBFPIPEODI dFBFPIPEODI = DFBFPIPEODI.IMEHFOJFKKB;
		for (int i = 0; i < renderers.Count; i++)
		{
			if (!dFBFPIPEODI.IHCFAMMIIEG(renderers.get_Item(i)))
			{
				dFBFPIPEODI.OJALOFIHCPA(renderers.get_Item(i), DHLPDGCONAB: false);
			}
		}
	}

	public void DHDDIAKBKOB(bool LECKKOBJBPK)
	{
		DHDDIAKBKOB(LECKKOBJBPK, defaultFullDuration);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetPendingRequests()
	{
		MDFIFLPGBID.Clear();
		GGIILBIDOAN.Clear();
		KBAKKPAFFFK.Clear();
		CKHFMIMDOJF = null;
		JDJHJDAHJOM.Clear();
	}

	public void AGHPPJKMKIN()
	{
		MCNJLJJLONN();
		currentFade = visibleFade;
		HAGLILAOCKB(KOIOGLNOFPH: true);
	}

	private void OnEnable()
	{
		MDFIFLPGBID.Add(this);
		KHIEFONOCEP = true;
		ADBLEDLKIJB();
		HAGLILAOCKB(KOIOGLNOFPH: true);
		DarKovSceneOcclusionCulling.DIJCDDDCIFC(this);
		DarKovBuildingOcclusion.OPPANLFBBAN();
		GGIILBIDOAN.Add(this);
	}

	private void HAGLILAOCKB(bool KOIOGLNOFPH)
	{
		if (DFBFPIPEODI.IIIIEDEGGIB && renderers != null && renderers.Count != 0)
		{
			DFBFPIPEODI.IMEHFOJFKKB.PAAJBCFPBFD(renderers, currentFade);
		}
	}

	public void GDOJDEOLDCL(Component IMJEPJKHLDA, bool ECACABAAFDJ)
	{
		if (!(IMJEPJKHLDA == null) && (ECACABAAFDJ ? BNAPCPAGKID.Add(IMJEPJKHLDA) : BNAPCPAGKID.Remove(IMJEPJKHLDA)))
		{
			GJANNMOJJFF(KOIOGLNOFPH: false);
		}
	}

	private void OnDestroy()
	{
		MCNJLJJLONN();
		KDIAGMPLNAN();
		BNAPCPAGKID.Clear();
		LBPPGDHAHLL.Clear();
		DarKovBuildingOcclusion.OPPANLFBBAN();
	}

	public void IOCCFPHNMLN()
	{
		HAGLILAOCKB(KOIOGLNOFPH: true);
	}

	public void JCJEFAPGMEP()
	{
		MCNJLJJLONN();
		currentFade = hiddenFade;
		HAGLILAOCKB(KOIOGLNOFPH: true);
	}

	private void OnDisable()
	{
		MCNJLJJLONN();
		BNAPCPAGKID.Clear();
		LBPPGDHAHLL.Clear();
		MDFIFLPGBID.Remove(this);
		GGIILBIDOAN.Remove(this);
		COFLMJHLKME = false;
		DKJLMAKPMEF = false;
		KDIAGMPLNAN();
	}

	internal static void OKPBJDBIEOP(Renderer PIKMELFJMGI)
	{
		if (JDJHJDAHJOM.TryGetValue(PIKMELFJMGI, out var value))
		{
			GGIILBIDOAN.UnionWith(value);
		}
	}

	internal static void EJPFEDIAIMD()
	{
		DFBFPIPEODI dFBFPIPEODI = DFBFPIPEODI.IMEHFOJFKKB;
		if (dFBFPIPEODI != CKHFMIMDOJF)
		{
			GGIILBIDOAN.UnionWith(MDFIFLPGBID);
		}
		KBAKKPAFFFK.Clear();
		KBAKKPAFFFK.AddRange(GGIILBIDOAN);
		GGIILBIDOAN.Clear();
		for (int i = 0; i < KBAKKPAFFFK.Count; i++)
		{
			DarKovOverallDitherFade darKovOverallDitherFade = KBAKKPAFFFK.get_Item(i);
			if (darKovOverallDitherFade == null || !darKovOverallDitherFade.isActiveAndEnabled)
			{
				continue;
			}
			darKovOverallDitherFade.BNAPCPAGKID.RemoveWhere((Component source) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			darKovOverallDitherFade.LBPPGDHAHLL.RemoveWhere((Component source) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			darKovOverallDitherFade.ADBLEDLKIJB();
			darKovOverallDitherFade.GJANNMOJJFF(darKovOverallDitherFade.KHIEFONOCEP, ANEFPMBFJBL: true);
			darKovOverallDitherFade.KHIEFONOCEP = false;
			darKovOverallDitherFade.HAGLILAOCKB(KOIOGLNOFPH: true);
			GGIILBIDOAN.Remove(darKovOverallDitherFade);
		}
		KBAKKPAFFFK.Clear();
		CKHFMIMDOJF = dFBFPIPEODI;
	}

	private void KDIAGMPLNAN()
	{
		DFBFPIPEODI dFBFPIPEODI = DFBFPIPEODI.IMEHFOJFKKB;
		for (int i = 0; i < MKAPMDMNKBN.Count; i++)
		{
			Renderer renderer = MKAPMDMNKBN.get_Item(i);
			if ((object)renderer == null)
			{
				continue;
			}
			dFBFPIPEODI?.HGFPKJBCKMM(renderer, this, EJFIDFBKJKB: false);
			dFBFPIPEODI?.MAKDJKDKDAO(renderer, visibleFade);
			if (JDJHJDAHJOM.TryGetValue(renderer, out var value))
			{
				value.Remove(this);
				if (value.Count == 0)
				{
					JDJHJDAHJOM.Remove(renderer);
				}
			}
		}
		MKAPMDMNKBN.Clear();
	}

	public void CFILFAFFKMO()
	{
		if (Application.isPlaying)
		{
			KDIAGMPLNAN();
		}
		if (renderers == null)
		{
			renderers = new List<Renderer>();
		}
		renderers.Clear();
		GetComponentsInChildren(includeInactive, renderers);
		NKJBEGCGGCG();
		DarKovBuildingOcclusion.OPPANLFBBAN();
		if (Application.isPlaying)
		{
			GGIILBIDOAN.Add(this);
		}
	}

	public void IIGFJFOKPIL(Component IMJEPJKHLDA, bool NBFLLOOIEMA, bool PPHIDOPBEJG)
	{
		if ((object)IMJEPJKHLDA != null && ((NBFLLOOIEMA ? BNAPCPAGKID.Add(IMJEPJKHLDA) : BNAPCPAGKID.Remove(IMJEPJKHLDA)) | (PPHIDOPBEJG ? LBPPGDHAHLL.Add(IMJEPJKHLDA) : LBPPGDHAHLL.Remove(IMJEPJKHLDA))))
		{
			GGIILBIDOAN.Add(this);
		}
	}

	private void MDKJKLPAFFH(bool EJFIDFBKJKB, bool IEKENHGJGHD)
	{
		DFBFPIPEODI dFBFPIPEODI = DFBFPIPEODI.IMEHFOJFKKB;
		if (dFBFPIPEODI != null && renderers != null)
		{
			for (int i = 0; i < renderers.Count; i++)
			{
				dFBFPIPEODI.HGFPKJBCKMM(renderers.get_Item(i), this, EJFIDFBKJKB, IEKENHGJGHD);
			}
		}
	}

	private void OnValidate()
	{
		visibleFade = Mathf.Clamp01(visibleFade);
		hiddenFade = Mathf.Clamp01(hiddenFade);
		currentFade = Mathf.Clamp01(currentFade);
		defaultFullDuration = Mathf.Max(0f, defaultFullDuration);
		if (!Application.isPlaying)
		{
			DarKovBuildingOcclusion.OPPANLFBBAN();
			return;
		}
		GGIILBIDOAN.Add(this);
		DarKovBuildingOcclusion.OPPANLFBBAN();
		HAGLILAOCKB(KOIOGLNOFPH: false);
	}

	private void GJANNMOJJFF(bool KOIOGLNOFPH, bool ANEFPMBFJBL = false)
	{
		if (isActiveAndEnabled)
		{
			bool flag = LBPPGDHAHLL.Count > 0;
			bool flag2 = !flag && BNAPCPAGKID.Count > 0;
			MDKJKLPAFFH(flag, !ANEFPMBFJBL);
			bool num = KOIOGLNOFPH || COFLMJHLKME != flag2;
			DKJLMAKPMEF = flag;
			COFLMJHLKME = flag2;
			if (num)
			{
				DHDDIAKBKOB(flag2);
			}
		}
	}

	public void MCNCNPFABHI(Component IMJEPJKHLDA)
	{
		if (!(IMJEPJKHLDA == null) && (0u | (BNAPCPAGKID.Remove(IMJEPJKHLDA) ? 1u : 0u) | (LBPPGDHAHLL.Remove(IMJEPJKHLDA) ? 1u : 0u)) != 0)
		{
			GJANNMOJJFF(KOIOGLNOFPH: false);
		}
	}

	private void Awake()
	{
		if (renderers == null || renderers.Count == 0)
		{
			CFILFAFFKMO();
		}
		ADBLEDLKIJB();
		HAGLILAOCKB(KOIOGLNOFPH: true);
	}

	public void DHDDIAKBKOB(bool LECKKOBJBPK, float MJNBGKNAPEL)
	{
		float aBICDKPMEBI = (LECKKOBJBPK ? hiddenFade : visibleFade);
		ADHKCGDADNK(aBICDKPMEBI, MJNBGKNAPEL);
	}

	private void MDAEFPMBGEF()
	{
		bool flag = MKAPMDMNKBN.Count == renderers.Count;
		int num = 0;
		while (flag && num < renderers.Count)
		{
			flag = MKAPMDMNKBN.get_Item(num) == renderers.get_Item(num);
			num++;
		}
		if (flag)
		{
			return;
		}
		KDIAGMPLNAN();
		MKAPMDMNKBN.AddRange(renderers);
		for (int i = 0; i < MKAPMDMNKBN.Count; i++)
		{
			Renderer renderer = MKAPMDMNKBN.get_Item(i);
			if (!(renderer == null))
			{
				if (!JDJHJDAHJOM.TryGetValue(renderer, out var value))
				{
					JDJHJDAHJOM.Add(renderer, value = new HashSet<DarKovOverallDitherFade>());
				}
				value.Add(this);
			}
		}
	}

	public void IPAAKNKHELH(List<Renderer> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		if (renderers != null && renderers.Count > 0)
		{
			PLDNADKNAIA.AddRange(renderers);
		}
		else
		{
			GetComponentsInChildren(includeInactive, PLDNADKNAIA);
		}
	}
}
