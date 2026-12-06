using System.Collections.Generic;
using UnityEngine;

public class AccessoriesOutlineController : MonoBehaviour
{
	private Material BGIMEOIEOCB;

	private Material AONMKAKIPCA;

	private Renderer DNCNFKGFMGD;

	private List<InteractiveContourOutliner> LCINJBBCGAE = new List<InteractiveContourOutliner>();

	private bool LBLBLLLAGNF;

	private Color EIEDMMOJKJI;

	private float IHAECPLNDHG;

	public Color m_OutlineColor = new Color(1f, 0.5175361f, 0.1084906f);

	[Range(0f, 5f)]
	public float m_OutlineWidth = 5f;

	public float m_OutlineColorIntensity = 8f;

	public float m_OutlineOffset = 300f;

	private static int MCNJCALECBE = Shader.PropertyToID("_OutlineColor");

	private static int JLEMBGHJKGC = Shader.PropertyToID("_OutlineIntensity");

	private static int PHBNKGDGMPF = Shader.PropertyToID("_OutlineWidth");

	private static int DCFPHCAPOPD = Shader.PropertyToID("_StencilRefC");

	private static int GBBEHKHFGEA = Shader.PropertyToID("_OutlineOffset");

	private static int ADKGBFDMCEH = Shader.PropertyToID("_StencilWrite");

	public void MFKHGEONMMO()
	{
	}

	public void EPMCDDNDMJF(List<Renderer> OBLPNEONKKJ, bool NMAHIICDMAJ = false)
	{
		NMAHIICDMAJ = true;
		FKNAFGBAHGH();
		if (OBLPNEONKKJ == null || !NMAHIICDMAJ)
		{
			return;
		}
		LBLBLLLAGNF = true;
		LCINJBBCGAE.Clear();
		foreach (Renderer item in OBLPNEONKKJ)
		{
			InteractiveContourOutliner interactiveContourOutliner = item.GetComponent<InteractiveContourOutliner>();
			if (interactiveContourOutliner == null)
			{
				interactiveContourOutliner = item.gameObject.AddComponent<InteractiveContourOutliner>();
			}
			interactiveContourOutliner.enabled = true;
			LCINJBBCGAE.Add(interactiveContourOutliner);
		}
		DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.WeaponModel);
	}

	private void IIAFDHBKCOI()
	{
		if (!(BGIMEOIEOCB == null))
		{
			BGIMEOIEOCB.SetFloat(DCFPHCAPOPD, 210f);
			BGIMEOIEOCB.SetFloat(ADKGBFDMCEH, 0f);
			BGIMEOIEOCB.SetShaderPassEnabled("GFStencilBGOutline", enabled: true);
			BGIMEOIEOCB.SetShaderPassEnabled("GFStencilUnderBG", enabled: true);
			BGIMEOIEOCB.SetFloat(PHBNKGDGMPF, m_OutlineWidth);
			BGIMEOIEOCB.SetColor(MCNJCALECBE, m_OutlineColor);
			BGIMEOIEOCB.SetFloat(JLEMBGHJKGC, m_OutlineColorIntensity);
			BGIMEOIEOCB.SetFloat(GBBEHKHFGEA, m_OutlineOffset);
		}
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAD*/;
	}

	private void FKNAFGBAHGH()
	{
		if (LCINJBBCGAE.Count <= 0)
		{
			LBLBLLLAGNF = false;
			return;
		}
		foreach (InteractiveContourOutliner item in LCINJBBCGAE)
		{
			if ((bool)item)
			{
				item.enabled = false;
			}
		}
		LCINJBBCGAE.Clear();
	}
}
