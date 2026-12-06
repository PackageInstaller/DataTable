using UnityEngine;
using UnityEngine.UI;

public class UITypeWriteComponent : MonoBehaviour
{
	public float RaterLetter = 0.02f;

	public Text TextCtrl;

	private string NLKLHGOOPHG = string.Empty;

	private int MENOGPLADKE;

	private float LHOHBODNCDL;

	private bool CDEMMKLNEFF;

	private string PINNJGNHNND = string.Empty;

	public void GMCLLBHDDGA()
	{
		CDEMMKLNEFF = false;
		LHOHBODNCDL = 0f;
		MENOGPLADKE = NLKLHGOOPHG.Length + PINNJGNHNND.Length;
		TextCtrl.text = NLKLHGOOPHG;
	}

	private void FLBBLEPMMKA()
	{
		if (!CDEMMKLNEFF)
		{
			return;
		}
		LHOHBODNCDL += Time.deltaTime;
		if (LHOHBODNCDL >= RaterLetter)
		{
			LHOHBODNCDL = 0f;
			MENOGPLADKE++;
			if (MENOGPLADKE > NLKLHGOOPHG.Length)
			{
				CDEMMKLNEFF = true;
				TextCtrl.text = PINNJGNHNND;
				LHOHBODNCDL = 0f;
				MENOGPLADKE = 0;
			}
			else
			{
				TextCtrl.text += NLKLHGOOPHG.Substring(MENOGPLADKE - 1, 1);
			}
		}
	}

	private void OnDestroy()
	{
		if (TextCtrl != null)
		{
			GMCLLBHDDGA();
			TextCtrl = null;
		}
	}

	public void OPNAHNGODOD(string FCMKJABEDAA = null, string LMGNBJONEHA = null)
	{
		if (!CDEMMKLNEFF)
		{
			if (TextCtrl == null)
			{
				TextCtrl = GetComponent<Text>();
			}
			if (TextCtrl.text.Length != 0)
			{
				CDEMMKLNEFF = true;
				NLKLHGOOPHG = FCMKJABEDAA;
				PINNJGNHNND = LMGNBJONEHA;
				TextCtrl.text = PINNJGNHNND;
				LHOHBODNCDL = 0f;
				MENOGPLADKE = 0;
			}
		}
	}

	private void Update()
	{
		if (!(TextCtrl == null) && CDEMMKLNEFF)
		{
			FLBBLEPMMKA();
		}
	}
}
