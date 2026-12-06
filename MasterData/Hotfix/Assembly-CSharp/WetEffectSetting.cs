using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class WetEffectSetting : MonoBehaviour, ADONOKEGLCA
{
	[CompilerGenerated]
	private sealed class ICCDEFPDFME
	{
		public Action onComplete;

		internal void LANJNECKACK()
		{
			onComplete?.Invoke();
		}

		public ICCDEFPDFME()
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

	[Tooltip("目标角色根节点[为空则为当前节点]")]
	[SerializeField]
	private GameObject m_CharacterRoot;

	public bool isRain;

	[Range(0f, 1f)]
	public float m_Moisture = 0.9f;

	[Range(0f, 4f)]
	public float m_WetFlowStrength = 1f;

	[Range(0f, 1f)]
	public float m_WetTraceStrength = 1f;

	[Range(0f, 40f)]
	public float m_WetFlowSpeed = 0.2f;

	[Range(10f, 40f)]
	public float m_WetFlowSize = 20f;

	public List<Renderer> m_ExcludeRenderers = new List<Renderer>();

	private MaterialListHolder DMBECMNOECE;

	private bool LGGOMCFAHNC;

	private TweenerCore<float, float, FloatOptions> AAIPLHJIJGG;

	public void DAIKNLPJHPG()
	{
		HCMIFHAGIBM();
	}

	public float LGACOENOIFG()
	{
		return m_Moisture;
	}

	public void GDIBHDCKNEP(GameObject FPGEFLMBLHH)
	{
		AMBIGLCEAHC(FPGEFLMBLHH);
	}

	private void Update()
	{
		APNGOKOPEDD();
	}

	public void AMBIGLCEAHC(GameObject IIHMKDNGOAA)
	{
		if (DMBECMNOECE != null && DMBECMNOECE.gameObject != IIHMKDNGOAA)
		{
			if (LGGOMCFAHNC)
			{
				DMBECMNOECE.CIEECAOIDGC();
				LGGOMCFAHNC = false;
			}
			APNGOKOPEDD(CEIAJEDOMGL: true);
			m_CharacterRoot = IIHMKDNGOAA;
			HCMIFHAGIBM();
		}
		else
		{
			m_CharacterRoot = IIHMKDNGOAA;
			HCMIFHAGIBM();
		}
		if (!LGGOMCFAHNC && DMBECMNOECE != null)
		{
			DMBECMNOECE.HFMBHHHPKMM();
			LGGOMCFAHNC = true;
		}
		APNGOKOPEDD();
	}

	public void EOGHOFEODMG(float PPOHPBNCOJC)
	{
		m_Moisture = PPOHPBNCOJC;
		APNGOKOPEDD();
	}

	private void OnEnable()
	{
		HCMIFHAGIBM();
		if (!LGGOMCFAHNC && DMBECMNOECE != null)
		{
			DMBECMNOECE.HFMBHHHPKMM();
			LGGOMCFAHNC = true;
		}
		APNGOKOPEDD();
	}

	public void APNGOKOPEDD(bool CEIAJEDOMGL = false)
	{
		if (DMBECMNOECE == null)
		{
			return;
		}
		List<Material> materials = DMBECMNOECE.materials;
		bool flag = !CEIAJEDOMGL && isRain;
		for (int i = 0; i < materials.Count; i++)
		{
			if ((bool)materials.get_Item(i))
			{
				if (flag)
				{
					materials.get_Item(i).EnableKeyword(GGHGJJOLADO.OOLJLHPGDKP);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.FGMHEIFFEDB, m_Moisture);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.NJGNPBBNPDO, m_WetFlowStrength);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.PBCGBEPMLKH, m_WetTraceStrength);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.OOOLKBJFAJF, m_WetFlowSpeed);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.DDJLJGFCKFO, m_WetFlowSize);
				}
				else
				{
					materials.get_Item(i).SetFloat(POFNDIAEJJE.FGMHEIFFEDB, 0f);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.NJGNPBBNPDO, 0f);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.PBCGBEPMLKH, 0f);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.OOOLKBJFAJF, 0f);
					materials.get_Item(i).SetFloat(POFNDIAEJJE.DDJLJGFCKFO, 0f);
					materials.get_Item(i).DisableKeyword(GGHGJJOLADO.OOLJLHPGDKP);
				}
			}
		}
	}

	private void HCMIFHAGIBM()
	{
		GameObject gameObject = ((m_CharacterRoot != null) ? m_CharacterRoot : base.gameObject);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			DMBECMNOECE = gameObject.GGIKAPJFCNL<MaterialListHolder>();
			DMBECMNOECE.ELKABBELELG(componentsInChildren, m_ExcludeRenderers);
		}
	}

	private void OnDisable()
	{
		AAIPLHJIJGG?.Kill();
		if (LGGOMCFAHNC && DMBECMNOECE != null)
		{
			DMBECMNOECE.CIEECAOIDGC();
			LGGOMCFAHNC = false;
		}
	}

	public void MANFADCBLOA(float GMOBBPEAJFL, float MKLGCENPBKL, bool MKHDLMMIPJG = false, Action NBMEINEPCOJ = null)
	{
		ICCDEFPDFME CS_0024_003C_003E8__locals2 = new ICCDEFPDFME();
		CS_0024_003C_003E8__locals2.onComplete = NBMEINEPCOJ;
		if (enabled)
		{
			AAIPLHJIJGG?.Kill(MKHDLMMIPJG);
			AAIPLHJIJGG = DOTween.To(LGACOENOIFG, EOGHOFEODMG, GMOBBPEAJFL, MKLGCENPBKL).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals2.onComplete?.Invoke();
			});
		}
	}
}
