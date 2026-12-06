using UnityEngine;
using UnityEngine.UI;

public class AutoCountText : MonoBehaviour
{
	[Range(0f, 10f)]
	public float CountDelay;

	[Range(0.001f, 10f)]
	public float CountGaps = 0.02f;

	[Range(1f, 1000f)]
	public int CountStep = 10;

	[Range(0f, 100f)]
	public float CountStart;

	[Range(0f, 2f)]
	public int Fraction;

	public string PostFix = string.Empty;

	public Text TextCtrl;

	public bool DisableOnFinish;

	private float LBIJEBAICGF;

	private float OCHMOFIDGMG;

	private float FLLNBOFJNFE;

	private string OCCFBMNJGCK = string.Empty;

	private float LHOHBODNCDL;

	private bool JILPMDNDPNG;

	private bool IIKOIJPMAFM;

	private bool ALDCFOGJFEH;

	private void POIMDLCOJOB()
	{
		if (TextCtrl.text.Length != 0)
		{
			float result = 0f;
			if (float.TryParse(TextCtrl.text, out result))
			{
				JILPMDNDPNG = true;
				OCHMOFIDGMG = result;
				FLLNBOFJNFE = CountStart;
				LBIJEBAICGF = Mathf.Abs(OCHMOFIDGMG - FLLNBOFJNFE) / (float)CountStep;
				TextCtrl.text = string.Empty;
				OCCFBMNJGCK = "F" + Fraction;
				LHOHBODNCDL = 0f;
				IIKOIJPMAFM = CountDelay > 0f;
			}
		}
	}

	private void Update()
	{
		if (TextCtrl == null)
		{
			return;
		}
		if (ALDCFOGJFEH)
		{
			ALDCFOGJFEH = false;
			float result = 0f;
			if (!float.TryParse(TextCtrl.text, out result))
			{
				return;
			}
			if (Mathf.Abs(OCHMOFIDGMG - result) > LBIJEBAICGF)
			{
				POIMDLCOJOB();
				return;
			}
		}
		if (JILPMDNDPNG)
		{
			GBBNMGLJJOP();
		}
	}

	private void Start()
	{
		if (TextCtrl == null)
		{
			TextCtrl = GetComponent<Text>();
		}
		if (TextCtrl != null)
		{
			TextCtrl.RegisterDirtyVerticesCallback(DPGMCOJFGAD);
			POIMDLCOJOB();
		}
	}

	private void DPGMCOJFGAD()
	{
		ALDCFOGJFEH = true;
	}

	private void OnDestroy()
	{
		if (TextCtrl != null)
		{
			GMCLLBHDDGA();
			TextCtrl.UnregisterDirtyVerticesCallback(DPGMCOJFGAD);
			TextCtrl = null;
		}
	}

	private void GMCLLBHDDGA()
	{
		IIKOIJPMAFM = false;
		JILPMDNDPNG = false;
		LHOHBODNCDL = 0f;
		FLLNBOFJNFE = OCHMOFIDGMG;
		TextCtrl.text = OCHMOFIDGMG + PostFix;
		if (DisableOnFinish)
		{
			enabled = false;
		}
	}

	private void GBBNMGLJJOP()
	{
		LHOHBODNCDL += Time.deltaTime;
		if (IIKOIJPMAFM)
		{
			if (LHOHBODNCDL < CountDelay)
			{
				return;
			}
			IIKOIJPMAFM = false;
			LHOHBODNCDL = 0f;
		}
		if (!(LHOHBODNCDL >= CountGaps))
		{
			return;
		}
		LHOHBODNCDL = 0f;
		if (CountStart > OCHMOFIDGMG)
		{
			FLLNBOFJNFE -= LBIJEBAICGF;
			if (FLLNBOFJNFE <= OCHMOFIDGMG)
			{
				GMCLLBHDDGA();
			}
			else
			{
				TextCtrl.text = FLLNBOFJNFE.ToString(OCCFBMNJGCK) + PostFix;
			}
		}
		else
		{
			FLLNBOFJNFE += LBIJEBAICGF;
			if (FLLNBOFJNFE >= OCHMOFIDGMG)
			{
				GMCLLBHDDGA();
			}
			else
			{
				TextCtrl.text = FLLNBOFJNFE.ToString(OCCFBMNJGCK) + PostFix;
			}
		}
	}
}
