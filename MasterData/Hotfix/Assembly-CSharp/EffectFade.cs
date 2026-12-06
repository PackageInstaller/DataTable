using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Audio.Component;
using UnityEngine;

public class EffectFade : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class OGBEBPNGABN
	{
		public Action<object> callback;

		internal void OJBAJKANDDJ(object o)
		{
			callback(null);
		}

		public OGBEBPNGABN()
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

	[CompilerGenerated]
	private sealed class KGICLJMEKJI
	{
		public Action<object> callback;

		public KGICLJMEKJI()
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

		internal void OOMOMKMJENP(object o)
		{
			callback(null);
		}
	}

	[Header("淡入时间(限制最大为1s)")]
	[Range(0f, 1f)]
	public float fadeInTime = 0.3f;

	[Range(0f, 1f)]
	[Header("淡出时间(限制最大为1s)")]
	public float fadeOutTime = 0.3f;

	private List<TweenerCore<float, float, FloatOptions>> IGNBDDKDDHM;

	private ParticleSystem[] FPEHKEJKHBB;

	private AJKNCHEJGEA HCHMMFHGMEM;

	private Color[] GCNGOPBEEBN;

	private int[] AONMDCCLLFC;

	private int LCCNNMINBEG;

	private AJKNCHEJGEA EHJLKNBDHJL;

	private bool KLNNOCLJCDN = true;

	private Transform GFNPAGLLMBF;

	private int ICFCJPEFBNF;

	private OMCBEMACJMG MBDIOIFNEMC;

	private string LJOKKHADJFE;

	private AudioComponent[] GMALEMFFENK;

	public string LPKNPCOLKDJ
	{
		get
		{
			return LJOKKHADJFE;
		}
		set
		{
			LJOKKHADJFE = value;
		}
	}

	private void Start()
	{
		LPGHBBNLIFA();
	}

	public void LPGHBBNLIFA()
	{
		if (FPEHKEJKHBB == null)
		{
			FPEHKEJKHBB = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
			if (GCNGOPBEEBN == null)
			{
				GCNGOPBEEBN = new Color[FPEHKEJKHBB.Length];
				for (int i = 0; i < FPEHKEJKHBB.Length; i++)
				{
					GCNGOPBEEBN[i] = FPEHKEJKHBB[i].main.startColor.color;
				}
			}
			if (AONMDCCLLFC == null)
			{
				AONMDCCLLFC = new int[FPEHKEJKHBB.Length];
				for (int j = 0; j < FPEHKEJKHBB.Length; j++)
				{
					Renderer component = FPEHKEJKHBB[j].GetComponent<Renderer>();
					if (!(component == null))
					{
						AONMDCCLLFC[j] = component.sortingOrder;
						component.sortingOrder = AONMDCCLLFC[j] + LCCNNMINBEG;
					}
				}
			}
		}
		if (IGNBDDKDDHM == null)
		{
			IGNBDDKDDHM = new List<TweenerCore<float, float, FloatOptions>>();
		}
		if (GMALEMFFENK == null)
		{
			GMALEMFFENK = GetComponentsInChildren<AudioComponent>(includeInactive: true);
		}
	}

	public void CCLCEKDNPIB(Action<object> JJKNCOLEFOO = null)
	{
		OGBEBPNGABN CS_0024_003C_003E8__locals3 = new OGBEBPNGABN();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		LPGHBBNLIFA();
		FHODCLEFDJP();
		for (int i = 0; i < FPEHKEJKHBB.Length; i++)
		{
			IGNBDDKDDHM.Add(FLDPHCBCHLC.BDIMANPCCIJ(GCNGOPBEEBN[i].a, FPEHKEJKHBB[i], fadeInTime));
		}
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			PCIKKIOHMNI();
			EHJLKNBDHJL = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(fadeInTime, (object o) =>
			{
				CS_0024_003C_003E8__locals3.callback(null);
			});
		}
		IHNPDDCHHHN();
	}

	public void IHNPDDCHHHN()
	{
		if (FPEHKEJKHBB != null)
		{
			for (int i = 0; i < FPEHKEJKHBB.Length; i++)
			{
				FPEHKEJKHBB[i].Simulate(0f);
				FPEHKEJKHBB[i].Play();
			}
			AudioComponent[] gMALEMFFENK = GMALEMFFENK;
			for (int j = 0; j < gMALEMFFENK.Length; j++)
			{
				gMALEMFFENK[j].PADJHECFOCO();
			}
		}
	}

	public void GHODBLCONNH(bool KLNNOCLJCDN, Transform IEELGIJIDAL, OMCBEMACJMG MBDIOIFNEMC, string LJOKKHADJFE, bool KJFLDNAKMOA)
	{
		this.KLNNOCLJCDN = KLNNOCLJCDN;
		this.MBDIOIFNEMC = MBDIOIFNEMC;
		ICFCJPEFBNF = 1;
		Vector3 localScale = transform.localScale;
		if (KJFLDNAKMOA && IEELGIJIDAL.localScale.x * localScale.x < 0f)
		{
			localScale.x *= -1f;
			transform.localScale = localScale;
		}
		GFNPAGLLMBF = IEELGIJIDAL;
		this.LJOKKHADJFE = LJOKKHADJFE;
	}

	public void FHODCLEFDJP()
	{
		if (IGNBDDKDDHM != null)
		{
			for (int i = 0; i < IGNBDDKDDHM.Count; i++)
			{
				DOTween.Kill(IGNBDDKDDHM.get_Item(i));
			}
			IGNBDDKDDHM.Clear();
		}
	}

	public void KMMMELPMOIP(Action<object> JJKNCOLEFOO)
	{
		KGICLJMEKJI CS_0024_003C_003E8__locals2 = new KGICLJMEKJI();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		LPGHBBNLIFA();
		FHODCLEFDJP();
		for (int i = 0; i < FPEHKEJKHBB.Length; i++)
		{
			IGNBDDKDDHM.Add(FLDPHCBCHLC.KDECONGDIHL(GCNGOPBEEBN[i].a, FPEHKEJKHBB[i], fadeOutTime));
		}
		PCIKKIOHMNI();
		HCHMMFHGMEM = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(fadeOutTime, (object o) =>
		{
			CS_0024_003C_003E8__locals2.callback(null);
		});
	}

	public void FFCMNMGOOHN(int LCCNNMINBEG)
	{
		this.LCCNNMINBEG = LCCNNMINBEG;
	}

	private void Update()
	{
		if (KLNNOCLJCDN && GFNPAGLLMBF != null)
		{
			int num = ((transform.localScale.x > 0f) ? 1 : (-1));
			int num2 = ((GFNPAGLLMBF.localScale.x > 0f) ? 1 : (-1));
			if (num * num2 != ICFCJPEFBNF)
			{
				Vector3 localScale = transform.localScale;
				localScale.x *= -1f;
				transform.localScale = localScale;
			}
		}
	}

	public void PCIKKIOHMNI()
	{
		if (HCHMMFHGMEM != null)
		{
			HCHMMFHGMEM.OFCHJEBIIKP();
			HCHMMFHGMEM = null;
		}
		if (EHJLKNBDHJL != null)
		{
			EHJLKNBDHJL.OFCHJEBIIKP();
			EHJLKNBDHJL = null;
		}
	}
}
