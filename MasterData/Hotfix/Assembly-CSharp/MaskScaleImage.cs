using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MaskScaleImage : MonoBehaviour
{
	[Range(0f, 100f)]
	public float curPercent;

	[Range(0f, 100f)]
	public float startPercent;

	[Range(0f, 100f)]
	public float endPercent = 100f;

	public const float cMinSize = 0f;

	public const float cMaxSize = 2.5f;

	private RawImage IDDEGFINOOH;

	private Material LCGNJMLILGL;

	private const string AHCABGGECOD = "_Size";

	private const string DEBDCKMOKON = "_ScreenRatio";

	private float NPAIDGAFKCF;

	private float ALOPDJDECOA()
	{
		return NPAIDGAFKCF;
	}

	private void Update()
	{
		if (NPAIDGAFKCF != curPercent)
		{
			DGPHNEHPODO(curPercent);
		}
	}

	private void IAKHIFGELJH()
	{
		((Tween)LCGNJMLILGL.DOFloat(0f, "_Size", 1f)).OnComplete((TweenCallback)POEIHCLJJDC);
	}

	public void Start()
	{
		IDDEGFINOOH = GetComponent<RawImage>();
		if (IDDEGFINOOH == null)
		{
			IDDEGFINOOH = gameObject.AddComponent<RawImage>();
		}
		if (IDDEGFINOOH != null)
		{
			LCGNJMLILGL = IDDEGFINOOH.material;
		}
		IAKHIFGELJH();
		DGPHNEHPODO(curPercent);
	}

	private void POEIHCLJJDC()
	{
		LCGNJMLILGL = null;
		Object.Destroy(gameObject);
	}

	private void JFIDHEBICCG(float AOPMPPOEJKC)
	{
		LCGNJMLILGL.SetFloat("_Size", Mathf.Lerp(0f, 2.5f, 1f - AOPMPPOEJKC / 100f));
	}

	private void DGPHNEHPODO(float AOPMPPOEJKC)
	{
		curPercent = AOPMPPOEJKC;
		NPAIDGAFKCF = AOPMPPOEJKC;
		JFIDHEBICCG(NPAIDGAFKCF);
	}
}
