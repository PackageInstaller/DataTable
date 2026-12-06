using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class MaskCutin : MonoBehaviour
{
	public Texture2D[] texMask;

	public float maskIndex;

	public Texture2D[] texBackground;

	public float backgroundIndex;

	public Texture2D[] texCutin;

	public float cutinIndex;

	private RawImage IDDEGFINOOH;

	private Material LCGNJMLILGL;

	private const string OPEKAHNKNGM = "_BackgroundTex";

	private const string MOABIPOGBPM = "_CutinTex";

	private int JBKGACCHIPL = -1;

	private int ECGCJECOACN = -1;

	private int IKJLMBHFLEG = -1;

	private void Update()
	{
		if (LCGNJMLILGL == null)
		{
			return;
		}
		int num = MPFADGJAKLH(maskIndex, JBKGACCHIPL);
		if (JBKGACCHIPL != num)
		{
			if (texMask != null && maskIndex >= 0f && maskIndex < (float)texMask.Length)
			{
				LCGNJMLILGL.mainTexture = texMask[num];
			}
			JBKGACCHIPL = num;
		}
		num = MPFADGJAKLH(backgroundIndex, ECGCJECOACN);
		if ((float)ECGCJECOACN != backgroundIndex)
		{
			if (texBackground != null && backgroundIndex >= 0f && backgroundIndex < (float)texBackground.Length)
			{
				LCGNJMLILGL.SetTexture("_BackgroundTex", texBackground[num]);
			}
			ECGCJECOACN = num;
		}
		num = MPFADGJAKLH(cutinIndex, IKJLMBHFLEG);
		if (IKJLMBHFLEG != num)
		{
			if (texCutin != null && cutinIndex >= 0f && cutinIndex < (float)texCutin.Length)
			{
				LCGNJMLILGL.SetTexture("_CutinTex", texCutin[num]);
			}
			IKJLMBHFLEG = num;
		}
	}

	private int MPFADGJAKLH(float GOBDEIFGKME, int OLFKFLJDKDC)
	{
		if (!(GOBDEIFGKME >= (float)OLFKFLJDKDC))
		{
			return Mathf.CeilToInt(GOBDEIFGKME);
		}
		return Mathf.FloorToInt(GOBDEIFGKME);
	}

	private void BGEOHDGJPOC()
	{
		LCGNJMLILGL = null;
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
	}
}
