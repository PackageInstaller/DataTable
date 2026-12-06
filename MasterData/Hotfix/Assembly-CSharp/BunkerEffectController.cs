using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class BunkerEffectController : MonoBehaviour
{
	private Material[] BOKEHAEIEGH;

	private Color[] PGPLNCMMEFF;

	private Renderer[] DPNHHLIOEKH;

	private Material CIFIHDPAOIC;

	private bool GBEMFFPEMNO;

	private float KFPENCBOHID;

	private float MOODHJBAIGF;

	private float EGPAFLAIMMP;

	private Action<BunkerEffectController> DNNBCNHFHEF;

	private Action<BunkerEffectController> HMFAECKMBIO;

	private static readonly int OJHKNOJKDKN = Shader.PropertyToID("_BaseColor");

	private static readonly int EAGMPPPGIAH = Shader.PropertyToID("_AdditionalAlpha");

	private static readonly int DEAKKGLGKOG = Shader.PropertyToID("_Mode");

	private void OBNIMKHPGEC(float HNCOOLDLPDC)
	{
		HNCOOLDLPDC = 2f * Mathf.Abs(HNCOOLDLPDC - 0.5f);
		float num = 0.05f;
		HNCOOLDLPDC = 1f - (1f - num) * HNCOOLDLPDC;
		for (int i = 0; i < DPNHHLIOEKH.Length; i++)
		{
			Color value = PGPLNCMMEFF[i];
			value.a = HNCOOLDLPDC;
			DPNHHLIOEKH[i].material.SetColor(OJHKNOJKDKN, value);
			if (HNCOOLDLPDC < num + 0.01f)
			{
				DPNHHLIOEKH[i].material.SetInt("_ZWrite", 0);
			}
			else
			{
				DPNHHLIOEKH[i].material.SetInt("_ZWrite", 1);
			}
		}
	}

	public void ICAOELBHGKJ()
	{
		for (int i = 0; i < DPNHHLIOEKH.Length; i++)
		{
			IAPMMJGCLGM(i, NMBFAHLNFFF: false);
			DPNHHLIOEKH[i].material = BOKEHAEIEGH[i];
			DPNHHLIOEKH[i].material.SetInt("_ZWrite", 1);
		}
	}

	private void IAPMMJGCLGM(int JFDBEBMJNEE, bool NMBFAHLNFFF)
	{
		Material material = DPNHHLIOEKH[JFDBEBMJNEE].material;
		if (NMBFAHLNFFF)
		{
			material.SetOverrideTag("RenderType", "Transparent");
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 10);
			material.SetInt("_ColorMask1", 7);
			material.DisableKeyword("_ALPHATEST_ON");
			material.EnableKeyword("_ALPHABLEND_ON");
			material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			material.renderQueue = 2750;
			material.SetShaderPassEnabled("ShadowCaster", enabled: false);
		}
		else
		{
			material.SetOverrideTag("RenderType", "");
			material.SetInt("_SrcBlend", 1);
			material.SetInt("_DstBlend", 0);
			material.SetInt("_ColorMask1", 15);
			material.DisableKeyword("_ALPHATEST_ON");
			material.DisableKeyword("_ALPHABLEND_ON");
			material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			material.renderQueue = 2000;
			material.SetShaderPassEnabled("ShadowCaster", enabled: true);
		}
	}

	public void GONMDIAFIKN()
	{
		KFPENCBOHID = 0f;
		EGPAFLAIMMP = 0f;
		MOODHJBAIGF = 0f;
		GBEMFFPEMNO = true;
		ICAOELBHGKJ();
	}

	[CompilerGenerated]
	private void JIGNHABENNJ(BunkerEffectController ACCGGGPIHAM)
	{
		KKFELCLEJPP(OLOGAJCFGGI());
	}

	private void ENICKJFAAEG(float HNCOOLDLPDC)
	{
		float num = 0.05f;
		HNCOOLDLPDC = 1f - (1f - num) * HNCOOLDLPDC;
		for (int i = 0; i < DPNHHLIOEKH.Length; i++)
		{
			Color value = PGPLNCMMEFF[i];
			value.a = HNCOOLDLPDC;
			DPNHHLIOEKH[i].material.SetColor(OJHKNOJKDKN, value);
			if (HNCOOLDLPDC < num + 0.01f)
			{
				DPNHHLIOEKH[i].material.SetInt("_ZWrite", 0);
			}
			else
			{
				DPNHHLIOEKH[i].material.SetInt("_ZWrite", 1);
			}
		}
	}

	private void KNOFLPNKKJC()
	{
		DPNHHLIOEKH = GetComponentsInChildren<Renderer>();
		BOKEHAEIEGH = new Material[DPNHHLIOEKH.Length];
		PGPLNCMMEFF = new Color[DPNHHLIOEKH.Length];
		for (int i = 0; i < DPNHHLIOEKH.Length; i++)
		{
			BOKEHAEIEGH[i] = DPNHHLIOEKH[i].material;
			PGPLNCMMEFF[i] = BOKEHAEIEGH[i].GetColor(OJHKNOJKDKN);
		}
	}

	[CompilerGenerated]
	private void KPBANIHGJHO(BunkerEffectController ACCGGGPIHAM)
	{
		OBBILCIFOFN(EGPAFLAIMMP, 0f, EBMLENFCGIP: false, BKEGLBIKEPA: false);
	}

	public void IOOPIGAPCJD(float HOLCGHOAPOK, bool EBMLENFCGIP = false)
	{
		if (EBMLENFCGIP)
		{
			IOOPIGAPCJD(HOLCGHOAPOK * 0.25f, 0f, EBMLENFCGIP: true);
		}
		else
		{
			IOOPIGAPCJD(HOLCGHOAPOK);
		}
	}

	[CompilerGenerated]
	private void LBIFFGEKIKC(BunkerEffectController ACCGGGPIHAM)
	{
		IOOPIGAPCJD(EGPAFLAIMMP, EGPAFLAIMMP, EBMLENFCGIP: true, BKEGLBIKEPA: false);
	}

	private float OLOGAJCFGGI()
	{
		if (KFPENCBOHID > MOODHJBAIGF)
		{
			return (KFPENCBOHID - MOODHJBAIGF) * 1f / EGPAFLAIMMP;
		}
		return 0f;
	}

	[CompilerGenerated]
	private void JDKDDMJAMCC(BunkerEffectController ACCGGGPIHAM)
	{
		OBNIMKHPGEC(OLOGAJCFGGI());
	}

	[CompilerGenerated]
	private void JJDFELEJIOA(BunkerEffectController ACCGGGPIHAM)
	{
		IOOPIGAPCJD(EGPAFLAIMMP, 0f, EBMLENFCGIP: false, BKEGLBIKEPA: false);
	}

	[CompilerGenerated]
	private void ICDNFMCEJMG(BunkerEffectController ACCGGGPIHAM)
	{
		IOOPIGAPCJD(2f * EGPAFLAIMMP, 2f * EGPAFLAIMMP, EBMLENFCGIP: true, BKEGLBIKEPA: false);
	}

	[CompilerGenerated]
	private void NFOCKPDAEIO(BunkerEffectController ACCGGGPIHAM)
	{
		ENICKJFAAEG(OLOGAJCFGGI());
	}

	private void Awake()
	{
		CIFIHDPAOIC = (Material)Singleton<JIHMNDGPNMF>.Instance.MBCEMMPGHIA("EnemyWarning/holographic_bunker");
		GBEMFFPEMNO = true;
		KNOFLPNKKJC();
	}

	public void OBBILCIFOFN(float HOLCGHOAPOK, bool EBMLENFCGIP = false)
	{
		if (EBMLENFCGIP)
		{
			OBBILCIFOFN(HOLCGHOAPOK * 0.5f, HOLCGHOAPOK * 0.25f, EBMLENFCGIP: true);
		}
		else
		{
			OBBILCIFOFN(HOLCGHOAPOK, 0f);
		}
	}

	private void LDDHMNPHBKE(float HNCOOLDLPDC, float BBKDMABBOGL = 0.15f)
	{
		HNCOOLDLPDC = (2f - 2f * BBKDMABBOGL) * Mathf.Abs(HNCOOLDLPDC - 0.5f) + BBKDMABBOGL;
		for (int i = 0; i < DPNHHLIOEKH.Length; i++)
		{
			Color value = PGPLNCMMEFF[i];
			value.a = HNCOOLDLPDC;
			DPNHHLIOEKH[i].material.SetColor(OJHKNOJKDKN, value);
		}
	}

	private void LHHNLIMKJJO(float GCNNILCAMAF)
	{
		if (GBEMFFPEMNO)
		{
			if (HMFAECKMBIO == null)
			{
				return;
			}
			HMFAECKMBIO(this);
		}
		KFPENCBOHID += GCNNILCAMAF;
		if (KFPENCBOHID - MOODHJBAIGF - EGPAFLAIMMP > 0f)
		{
			GBEMFFPEMNO = true;
		}
		if (DNNBCNHFHEF != null)
		{
			DNNBCNHFHEF(this);
		}
	}

	public BunkerEffectController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void KMGJEMDGABE(BunkerEffectController ACCGGGPIHAM)
	{
		OBBILCIFOFN(EGPAFLAIMMP, EGPAFLAIMMP, EBMLENFCGIP: true, BKEGLBIKEPA: false);
	}

	private void KKFELCLEJPP(float HNCOOLDLPDC)
	{
		HNCOOLDLPDC = 1f - 2f * Mathf.Abs(HNCOOLDLPDC - 0.5f);
		Renderer[] dPNHHLIOEKH = DPNHHLIOEKH;
		for (int i = 0; i < dPNHHLIOEKH.Length; i++)
		{
			dPNHHLIOEKH[i].material.SetFloat(EAGMPPPGIAH, HNCOOLDLPDC);
		}
	}

	private void OBBILCIFOFN(float HOLCGHOAPOK, float NEBCDGGKCNO, bool EBMLENFCGIP = false, bool BKEGLBIKEPA = true)
	{
		GBEMFFPEMNO = false;
		KFPENCBOHID = KFPENCBOHID - EGPAFLAIMMP - MOODHJBAIGF;
		MOODHJBAIGF = NEBCDGGKCNO;
		EGPAFLAIMMP = HOLCGHOAPOK;
		if (BKEGLBIKEPA)
		{
			Renderer[] dPNHHLIOEKH = DPNHHLIOEKH;
			for (int i = 0; i < dPNHHLIOEKH.Length; i++)
			{
				dPNHHLIOEKH[i].material = CIFIHDPAOIC;
			}
		}
		DNNBCNHFHEF = (BunkerEffectController ACCGGGPIHAM) =>
		{
			KKFELCLEJPP(OLOGAJCFGGI());
		};
		if (EBMLENFCGIP)
		{
			HMFAECKMBIO = (BunkerEffectController ACCGGGPIHAM) =>
			{
				OBBILCIFOFN(EGPAFLAIMMP, EGPAFLAIMMP, EBMLENFCGIP: true, BKEGLBIKEPA: false);
			};
		}
		else
		{
			HMFAECKMBIO = (BunkerEffectController ACCGGGPIHAM) =>
			{
				OBBILCIFOFN(EGPAFLAIMMP, 0f, EBMLENFCGIP: false, BKEGLBIKEPA: false);
			};
		}
	}

	[CompilerGenerated]
	private void LKBIJDEDPIK(BunkerEffectController ACCGGGPIHAM)
	{
		LDDHMNPHBKE(OLOGAJCFGGI());
	}

	private void IOOPIGAPCJD(float HOLCGHOAPOK, float NEBCDGGKCNO = 0f, bool EBMLENFCGIP = false, bool BKEGLBIKEPA = true)
	{
		GBEMFFPEMNO = false;
		KFPENCBOHID = KFPENCBOHID - EGPAFLAIMMP - MOODHJBAIGF;
		MOODHJBAIGF = NEBCDGGKCNO;
		EGPAFLAIMMP = HOLCGHOAPOK;
		if (BKEGLBIKEPA)
		{
			for (int i = 0; i < DPNHHLIOEKH.Length; i++)
			{
				IAPMMJGCLGM(i, NMBFAHLNFFF: true);
			}
		}
		if (EBMLENFCGIP)
		{
			if (BKEGLBIKEPA)
			{
				DNNBCNHFHEF = (BunkerEffectController ACCGGGPIHAM) =>
				{
					ENICKJFAAEG(OLOGAJCFGGI());
				};
				HMFAECKMBIO = (BunkerEffectController ACCGGGPIHAM) =>
				{
					IOOPIGAPCJD(2f * EGPAFLAIMMP, 2f * EGPAFLAIMMP, EBMLENFCGIP: true, BKEGLBIKEPA: false);
				};
			}
			else
			{
				DNNBCNHFHEF = (BunkerEffectController ACCGGGPIHAM) =>
				{
					OBNIMKHPGEC(OLOGAJCFGGI());
				};
				HMFAECKMBIO = (BunkerEffectController ACCGGGPIHAM) =>
				{
					IOOPIGAPCJD(EGPAFLAIMMP, EGPAFLAIMMP, EBMLENFCGIP: true, BKEGLBIKEPA: false);
				};
			}
		}
		else
		{
			DNNBCNHFHEF = (BunkerEffectController ACCGGGPIHAM) =>
			{
				LDDHMNPHBKE(OLOGAJCFGGI());
			};
			HMFAECKMBIO = (BunkerEffectController ACCGGGPIHAM) =>
			{
				IOOPIGAPCJD(EGPAFLAIMMP, 0f, EBMLENFCGIP: false, BKEGLBIKEPA: false);
			};
		}
	}

	private void Update()
	{
		LHHNLIMKJJO(Time.deltaTime);
	}
}
