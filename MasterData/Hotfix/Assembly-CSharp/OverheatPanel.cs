using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class OverheatPanel : MonoSingleton<OverheatPanel>
{
	private Image HOLIGFLIEDK;

	private Color OHFLGCPPJBK;

	public void FMBECOGEAMO()
	{
		HOLIGFLIEDK.DOFade(0f, 0.5f);
	}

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
}
