using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class GridBattleFadeController : MonoBehaviour
{
	public bool fadeIn = true;

	private bool JPFDJHODAEC = true;

	private List<Material> BENLCAGKOJI;

	private float OPECJMCDENM;

	private static readonly int GOAAAPAJNML = Shader.PropertyToID("_AdditionalAlpha");

	private float JHAPPEPODDK;

	public bool isBlink;

	public int times;

	private float BDCJABPHONE()
	{
		return OPECJMCDENM;
	}

	private void Update()
	{
		if (JPFDJHODAEC != fadeIn)
		{
			JPFDJHODAEC = fadeIn;
			float lMPKNNDBFFF = 0.3f;
			float fEJNILNCPEL;
			float bHPNAHLMIHE;
			if (JPFDJHODAEC)
			{
				fEJNILNCPEL = 0f;
				bHPNAHLMIHE = 1f;
			}
			else
			{
				fEJNILNCPEL = 1f;
				bHPNAHLMIHE = 0f;
			}
			IAKHIFGELJH(fEJNILNCPEL, bHPNAHLMIHE, lMPKNNDBFFF);
		}
		if (!isBlink)
		{
			return;
		}
		JHAPPEPODDK -= Time.deltaTime;
		if (JHAPPEPODDK <= 0f)
		{
			if (times >= 0)
			{
				fadeIn = !fadeIn;
				JHAPPEPODDK = 1f;
				times--;
			}
			else
			{
				isBlink = false;
				fadeIn = true;
			}
		}
	}

	private void FKICBJBEBDK(float IMBDBDFDNLH)
	{
		foreach (Material item in BENLCAGKOJI)
		{
			item.SetFloat(GOAAAPAJNML, IMBDBDFDNLH);
		}
	}

	private void OnEnable()
	{
		BENLCAGKOJI = new List<Material>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			BENLCAGKOJI.AddRange(renderer.materials);
		}
	}

	public void FJGAAMBNJGF()
	{
		isBlink = true;
		JHAPPEPODDK = 1f;
		times = 3;
		gameObject.SetActive(value: false);
		gameObject.SetActive(value: true);
		fadeIn = !fadeIn;
	}

	public void MOJIPCBHAIF(float ACCGGGPIHAM)
	{
		JPFDJHODAEC = false;
		foreach (Material item in BENLCAGKOJI)
		{
			item.SetFloat(GOAAAPAJNML, ACCGGGPIHAM);
		}
	}

	private void HEFNMPNECFI(float IMBDBDFDNLH)
	{
		OPECJMCDENM = IMBDBDFDNLH;
		FKICBJBEBDK(IMBDBDFDNLH);
	}

	public void IAKHIFGELJH(float FEJNILNCPEL, float BHPNAHLMIHE, float LMPKNNDBFFF)
	{
		OPECJMCDENM = FEJNILNCPEL;
		DOTween.To(BDCJABPHONE, HEFNMPNECFI, BHPNAHLMIHE, LMPKNNDBFFF).SetEase(Ease.InOutCubic);
	}
}
