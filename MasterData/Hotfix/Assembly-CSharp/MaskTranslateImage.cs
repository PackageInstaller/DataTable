using UnityEngine;
using UnityEngine.UI;

public class MaskTranslateImage : MonoBehaviour
{
	public Vector2 curPos;

	public Vector2 startPos = new Vector2(0f, 0f);

	public Vector2 endPos = new Vector2(2f, 0f);

	public Vector2 clipPos = new Vector2(0.5f, 0f);

	public AnimationCurve curveFade;

	private RawImage IDDEGFINOOH;

	private Material LCGNJMLILGL;

	private const string BPFKIBDHKME = "_Params";

	private Vector2 PHKENMAAPMM;

	private void Update()
	{
		if (PHKENMAAPMM != curPos)
		{
			FBDPGDOINDK(curPos);
		}
	}

	private void IAKHIFGELJH()
	{
		curPos = startPos;
		CJINIBIHACP(curPos);
	}

	private Vector2 HJFMEKNFHOF()
	{
		return curPos;
	}

	private void CJINIBIHACP(Vector2 HIBJHKBGELE)
	{
		LCGNJMLILGL.SetVector("_Params", new Vector4(HIBJHKBGELE.x, HIBJHKBGELE.y, clipPos.x, clipPos.y));
	}

	private void POEIHCLJJDC()
	{
		LCGNJMLILGL = null;
		Object.Destroy(gameObject);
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
		if (curveFade == null)
		{
			curveFade = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		}
		FBDPGDOINDK(curPos);
	}

	private void FBDPGDOINDK(Vector2 HIBJHKBGELE)
	{
		curPos = HIBJHKBGELE;
		PHKENMAAPMM = HIBJHKBGELE;
		CJINIBIHACP(curPos);
	}
}
