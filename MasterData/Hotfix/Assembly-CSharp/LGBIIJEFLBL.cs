using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LGBIIJEFLBL : NNOCOMOKKFG
{
	private ContourOutlineEffectConfig[] JBINFMFIMLO;

	private bool DMEGMLIDEOP;

	private GOFMHFCEKDM DELECJICAMJ;

	public void NJLOFFMNKMH(GOFMHFCEKDM PAPJDGEPNMB)
	{
		if (!DMEGMLIDEOP)
		{
			LPGHBBNLIFA();
		}
		if (PAPJDGEPNMB >= GOFMHFCEKDM.len)
		{
			LoggerHelper.Error($"SetContourEffectType  设置了未知的类型 Current = {DELECJICAMJ} type = {PAPJDGEPNMB}");
			return;
		}
		JBINFMFIMLO[(int)PAPJDGEPNMB].PGHHINIHPGO();
		DELECJICAMJ = PAPJDGEPNMB;
	}

	public void PFLIEBLPNFI(float FGCMPAFPBJP)
	{
		ContourLineRenderPass.SetContourWidth(FGCMPAFPBJP);
	}

	private void LPGHBBNLIFA()
	{
		DELECJICAMJ = GOFMHFCEKDM.Default;
		int num = 9;
		if (JBINFMFIMLO == null)
		{
			JBINFMFIMLO = new ContourOutlineEffectConfig[num];
		}
		for (int i = 0; i < num; i++)
		{
			GOFMHFCEKDM gOFMHFCEKDM = (GOFMHFCEKDM)i;
			string oICLNGFHCKK = $"ContourEffectConfig_{gOFMHFCEKDM}";
			JBINFMFIMLO[i] = Singleton<JIHMNDGPNMF>.Instance.JDFJPJHJFCK(oICLNGFHCKK);
		}
		DMEGMLIDEOP = true;
	}

	protected override void OONPKLNIDAK()
	{
		if (JBINFMFIMLO == null)
		{
			return;
		}
		for (int num = JBINFMFIMLO.Length - 1; num >= 0; num--)
		{
			ContourOutlineEffectConfig contourOutlineEffectConfig = JBINFMFIMLO[num];
			if (!(null == contourOutlineEffectConfig))
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(contourOutlineEffectConfig);
				JBINFMFIMLO[num] = null;
			}
		}
		DMEGMLIDEOP = false;
		DELECJICAMJ = GOFMHFCEKDM.Default;
	}

	public void MHGDIKMILKB(float FGCMPAFPBJP, Color IKEGEMHHBDA, Color LNGFPOLKLOJ, bool DLAMNEDPMLG, float BCGKKALCKLI)
	{
		ContourLineRenderPass.SetContourColorAndWidth(FGCMPAFPBJP, IKEGEMHHBDA, LNGFPOLKLOJ, DLAMNEDPMLG, BCGKKALCKLI);
	}

	public void PMJGDODFJED(Color IKEGEMHHBDA)
	{
		ContourLineRenderPass.SetContourColor(IKEGEMHHBDA);
	}

	public void PMJGDODFJED(Color IKEGEMHHBDA, Color LNGFPOLKLOJ)
	{
		ContourLineRenderPass.SetContourColor(IKEGEMHHBDA, LNGFPOLKLOJ);
	}

	public override void FAGHHFMMNLH()
	{
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}
}
