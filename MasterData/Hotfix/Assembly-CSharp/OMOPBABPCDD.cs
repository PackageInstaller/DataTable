using System;
using UnityEngine;
using UnityEngine.UI;

public class OMOPBABPCDD
{
	private Button FHAMHJLOFPI;

	private Text OPJALGPNDCJ;

	private GameObject PCGDHPPNALF;

	private GameObject NPPNBDCOPEH;

	private GameObject JFINBAOMNFM;

	private Action<string> ACOMHBOCJJH;

	private EOMAKNMEBOP ALFNPPAPLOL;

	public string AMJCPLDLNEK => ALFNPPAPLOL.AMJCPLDLNEK;

	public void OCJHPGDFPFE(bool CGGMILIBDJN)
	{
		FHAMHJLOFPI.interactable = !CGGMILIBDJN;
	}

	public OMOPBABPCDD(GameObject LLJMDMEOLKJ)
	{
		LLJMDMEOLKJ.SetActive(value: true);
		FHAMHJLOFPI = LLJMDMEOLKJ.transform.GetComponent<Button>();
		FHAMHJLOFPI.onClick.RemoveAllListeners();
		FHAMHJLOFPI.onClick.AddListener(IPNAJKMKHFM);
		PCGDHPPNALF = LLJMDMEOLKJ.transform.Find("Root/Icon_ServerNow").gameObject;
		OPJALGPNDCJ = LLJMDMEOLKJ.transform.Find("Root/Text_Name").GetComponent<Text>();
		LLJMDMEOLKJ.transform.Find("Root/GrpStateSwitch")?.gameObject?.SetActive(value: false);
	}

	public void GOBHEPIFNBN(Action<string> JJKNCOLEFOO)
	{
		ACOMHBOCJJH = JJKNCOLEFOO;
	}

	private void IPNAJKMKHFM()
	{
		ACOMHBOCJJH?.Invoke(ALFNPPAPLOL.AMJCPLDLNEK);
	}

	public void PKBKGFGNFBL(EOMAKNMEBOP BLBAOLKJKLI, bool HNGDLFMBFDH)
	{
		ALFNPPAPLOL = BLBAOLKJKLI;
		OPJALGPNDCJ.text = BLBAOLKJKLI.LCIPOEFOFLB;
		PCGDHPPNALF.gameObject.SetActive(HNGDLFMBFDH);
		OCJHPGDFPFE(CGGMILIBDJN: false);
	}
}
