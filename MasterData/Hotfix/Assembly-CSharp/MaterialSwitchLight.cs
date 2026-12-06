using System.Collections.Generic;
using UnityEngine;

public class MaterialSwitchLight : MonoBehaviour
{
	private struct JAIMNLPNIMM
	{
		public Material DJJEAPHOLIM;

		public Color PLJIPKMPECI;

		public string FALFMKDLGOP;
	}

	public List<Material> editMats;

	private List<JAIMNLPNIMM> LJIBHFJFCLC;

	public void FJMACDDPOMC()
	{
		LJIBHFJFCLC = new List<JAIMNLPNIMM>();
		foreach (Material editMat in editMats)
		{
			if (!(editMat == null))
			{
				if (editMat.shader.name == "gf_shader/scene/env_unlit")
				{
					JAIMNLPNIMM item = default;
					item.DJJEAPHOLIM = editMat;
					item.FALFMKDLGOP = "_BaseColor";
					item.PLJIPKMPECI = editMat.GetColor(item.FALFMKDLGOP);
					LJIBHFJFCLC.Add(item);
				}
				else if (editMat.shader.name == "gf_shader/scene/pbr_env_standard")
				{
					JAIMNLPNIMM item2 = default;
					item2.DJJEAPHOLIM = editMat;
					item2.FALFMKDLGOP = "_EmissionColor";
					item2.PLJIPKMPECI = editMat.GetColor(item2.FALFMKDLGOP);
					LJIBHFJFCLC.Add(item2);
				}
			}
		}
	}

	public void LIDKPKDDMFC()
	{
		EKKEMPJHGOD(CEHMKNNKPME: false);
	}

	public void JGILBMMCOOD()
	{
		EKKEMPJHGOD(CEHMKNNKPME: true);
	}

	public void EKKEMPJHGOD(bool CEHMKNNKPME)
	{
		foreach (JAIMNLPNIMM item in LJIBHFJFCLC)
		{
			if (CEHMKNNKPME)
			{
				item.DJJEAPHOLIM.SetColor(item.FALFMKDLGOP, item.PLJIPKMPECI);
			}
			else
			{
				item.DJJEAPHOLIM.SetColor(item.FALFMKDLGOP, Color.black);
			}
		}
	}

	public MaterialSwitchLight()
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

	private void OnEnable()
	{
		FJMACDDPOMC();
	}

	private void OnDestroy()
	{
		if (LJIBHFJFCLC == null)
		{
			return;
		}
		foreach (JAIMNLPNIMM item in LJIBHFJFCLC)
		{
			if (!(item.DJJEAPHOLIM == null))
			{
				item.DJJEAPHOLIM.SetColor(item.FALFMKDLGOP, item.PLJIPKMPECI);
			}
		}
	}
}
