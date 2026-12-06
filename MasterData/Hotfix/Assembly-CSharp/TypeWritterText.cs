using UnityEngine;
using UnityEngine.UI;

public class TypeWritterText : MonoBehaviour
{
	[Range(0f, 10f)]
	public float RaterDelay;

	[Range(0.001f, 10f)]
	public float RaterLetter = 0.02f;

	public Text TextCtrl;

	public bool DisableOnFinish;

	private string NLKLHGOOPHG = string.Empty;

	private int MENOGPLADKE;

	private float LHOHBODNCDL;

	private bool CDEMMKLNEFF;

	private bool IIKOIJPMAFM;

	private bool ALDCFOGJFEH;

	public void OPNAHNGODOD()
	{
		if (TextCtrl.text.Length != 0)
		{
			CDEMMKLNEFF = true;
			NLKLHGOOPHG = TextCtrl.text;
			TextCtrl.text = string.Empty;
			LHOHBODNCDL = 0f;
			MENOGPLADKE = 0;
			IIKOIJPMAFM = RaterDelay > 0f;
		}
	}

	private void FLBBLEPMMKA()
	{
		LHOHBODNCDL += Time.deltaTime;
		if (IIKOIJPMAFM)
		{
			if (!(LHOHBODNCDL < RaterDelay))
			{
				IIKOIJPMAFM = false;
				LHOHBODNCDL = 0f;
			}
		}
		else if (LHOHBODNCDL >= RaterLetter)
		{
			LHOHBODNCDL = 0f;
			MENOGPLADKE++;
			TextCtrl.text = NLKLHGOOPHG.Substring(0, MENOGPLADKE);
			if (MENOGPLADKE >= NLKLHGOOPHG.Length)
			{
				GMCLLBHDDGA();
			}
		}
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

	private void Start()
	{
		if (TextCtrl == null)
		{
			TextCtrl = GetComponent<Text>();
		}
		if (TextCtrl != null)
		{
			TextCtrl.RegisterDirtyVerticesCallback(DPGMCOJFGAD);
			OPNAHNGODOD();
		}
	}

	private void DPGMCOJFGAD()
	{
		ALDCFOGJFEH = true;
	}

	private void GMCLLBHDDGA()
	{
		IIKOIJPMAFM = false;
		CDEMMKLNEFF = false;
		LHOHBODNCDL = 0f;
		MENOGPLADKE = NLKLHGOOPHG.Length;
		TextCtrl.text = NLKLHGOOPHG;
		if (DisableOnFinish)
		{
			enabled = false;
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
			if (MENOGPLADKE != TextCtrl.text.Length || !NLKLHGOOPHG.StartsWith(TextCtrl.text))
			{
				OPNAHNGODOD();
				return;
			}
		}
		if (CDEMMKLNEFF)
		{
			FLBBLEPMMKA();
		}
	}
}
