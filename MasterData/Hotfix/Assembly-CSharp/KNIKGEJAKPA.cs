using System;
using UnityEngine;
using UnityEngine.UI;

public class KNIKGEJAKPA
{
	protected int GBFDGLCHEBG;

	protected Action<int> JKEHPFJFLLO;

	protected GameObject MPKNKOHEBDC;

	protected Button OOCJHDHMJIJ;

	public void OnSelect(bool JGOFOKFGDKI)
	{
		if (OOCJHDHMJIJ != null)
		{
			OOCJHDHMJIJ.interactable = JGOFOKFGDKI;
		}
	}

	public void GCOIBHGFMOC()
	{
		if (OOCJHDHMJIJ != null)
		{
			OOCJHDHMJIJ.onClick.RemoveListener(LFOBCGNGCPB);
		}
	}

	public void MPJLIKCKPBC(Action<int> CFDNLPJPICF)
	{
		JKEHPFJFLLO = CFDNLPJPICF;
	}

	private void LFOBCGNGCPB()
	{
		JKEHPFJFLLO?.Invoke(GBFDGLCHEBG);
	}

	public KNIKGEJAKPA(GameObject BPNAMLNEDMJ)
	{
		MPKNKOHEBDC = BPNAMLNEDMJ;
		if (MPKNKOHEBDC != null)
		{
			OOCJHDHMJIJ = MPKNKOHEBDC.GetComponent<Button>();
			if (OOCJHDHMJIJ == null)
			{
				OOCJHDHMJIJ = MPKNKOHEBDC.GetComponentInChildren<Button>();
			}
			if (OOCJHDHMJIJ != null)
			{
				OOCJHDHMJIJ.onClick.AddListener(LFOBCGNGCPB);
			}
		}
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
	}
}
