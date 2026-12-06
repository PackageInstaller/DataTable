using GF.DarKov.ECS;
using UI.MultiPlatform;
using UnityEngine;

public class OMGIFHODOJB : global::ABGCCGFOAND<IPCOMFDABAH>
{
	public override void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
		base.OKGJPLHBPJC(IMKMEEMFBJP);
		IDNGEBLOCMA(IMKMEEMFBJP);
		OHMLDNAMKAL(IMKMEEMFBJP);
	}

	private void IDNGEBLOCMA(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP != null && IMKMEEMFBJP.KABMFOHBPCK<EsGuideBindMono>(out var COAFHLEADCK) && COAFHLEADCK != null)
		{
			Texture aOADCNPBNJH = PBBDCHLHEGL.EOOJPPCBNLE<Texture>("Assets/ArtsResource/Scene/ES_DynamicInteractObject/Guide/Textures/" + DDFILLABJKL.POCDOGDOJGI + ".png");
			string eFAOABPGIJN = HOMJKCMHFCE.OEFJKLGKDEC(DDFILLABJKL.MOMEFAKPFBL);
			EsGuideBindMono[] array = COAFHLEADCK;
			foreach (EsGuideBindMono obj in array)
			{
				obj.GDLOFMJIAKO(aOADCNPBNJH);
				obj.MEGBENKDIPG(eFAOABPGIJN);
			}
		}
	}

	private void OHMLDNAMKAL(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP != null && IMKMEEMFBJP.KABMFOHBPCK<UIElementSwitch>(out var COAFHLEADCK) && COAFHLEADCK != null)
		{
			UIElementSwitch[] array = COAFHLEADCK;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GGKJCGLJEKO();
			}
		}
	}
}
