using System;
using System.Collections.Generic;
using UnityEngine;

public class GmMacroTypePanel : MonoBehaviour
{
	[SerializeField]
	private Transform _scrollContent;

	[SerializeField]
	private GmMacroType _gmMacroTypeTemplate;

	private List<GmMacroType> MNEKMDGKLKO = new List<GmMacroType>();

	[SerializeField]
	private Transform _nearscrollContent;

	private List<GmMacroType> AGHMNLOJNCF = new List<GmMacroType>();

	public static GmMacroTypePanel Intance;

	private void OnDestroy()
	{
	}

	public void JGIKMJDFEHG()
	{
		List<string> list = ECNFMICNNBG.GDGKBEENFLM();
		if (list.Count == 0)
		{
			return;
		}
		if (AGHMNLOJNCF.Count < list.Count)
		{
			for (int i = AGHMNLOJNCF.Count; i < list.Count; i++)
			{
				GmMacroType gmMacroType = UnityEngine.Object.Instantiate(_gmMacroTypeTemplate, _nearscrollContent);
				gmMacroType.JHPAPPNHABH(list.get_Item(i));
				AGHMNLOJNCF.Add(gmMacroType);
			}
		}
		for (int j = 0; j < AGHMNLOJNCF.Count; j++)
		{
			AGHMNLOJNCF.get_Item(j).JHPAPPNHABH(list.get_Item(j));
		}
	}

	private void Awake()
	{
		Intance = this;
	}

	public void LPGHBBNLIFA(List<string> OFGNDDOMMLK, Action<string> KFDBPJMINEK)
	{
		foreach (GmMacroType item in MNEKMDGKLKO)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		MNEKMDGKLKO.Clear();
		if (OFGNDDOMMLK == null)
		{
			return;
		}
		foreach (string item2 in OFGNDDOMMLK)
		{
			GmMacroType gmMacroType = UnityEngine.Object.Instantiate(_gmMacroTypeTemplate, _scrollContent);
			gmMacroType.LPGHBBNLIFA(item2);
			gmMacroType.KFEHMMKEJLO(KFDBPJMINEK);
			MNEKMDGKLKO.Add(gmMacroType);
		}
		List<string> list = ECNFMICNNBG.GDGKBEENFLM();
		if (list.Count == 0)
		{
			return;
		}
		foreach (string item3 in list)
		{
			GmMacroType gmMacroType2 = UnityEngine.Object.Instantiate(_gmMacroTypeTemplate, _nearscrollContent);
			gmMacroType2.JHPAPPNHABH(item3);
			AGHMNLOJNCF.Add(gmMacroType2);
		}
	}
}
