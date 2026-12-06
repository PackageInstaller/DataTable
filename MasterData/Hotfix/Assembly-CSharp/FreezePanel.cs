using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FreezePanel : MonoSingleton<FreezePanel>
{
	private Image HOLIGFLIEDK;

	private Color OHFLGCPPJBK;

	public override void Awake()
	{
		base.Awake();
		HOLIGFLIEDK = GetComponent<Image>();
		OHFLGCPPJBK = HOLIGFLIEDK.color;
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		HOLIGFLIEDK.color = new Color(OHFLGCPPJBK.r, OHFLGCPPJBK.g, OHFLGCPPJBK.b, NCAKKBGLALN);
	}

	public void FMBECOGEAMO()
	{
		if (HOLIGFLIEDK.color.a != 0f)
		{
			HOLIGFLIEDK.DOFade(0f, 0.5f);
		}
	}
}
