using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GF2.GM;

public sealed class GmMacroPanel : MonoBehaviour
{
	[SerializeField]
	private Button _btnBack;

	[SerializeField]
	private Transform _scrollContent;

	[SerializeField]
	private GmMacroSlot _gmMacroExecutorTemplate;

	private List<GmMacroSlot> GDJLGBPAAOB = new List<GmMacroSlot>();

	public void LPGHBBNLIFA(List<ENACMPEEMNO> KDOHGBLPEMA)
	{
		if (KDOHGBLPEMA == null)
		{
			return;
		}
		foreach (ENACMPEEMNO item in KDOHGBLPEMA)
		{
			GmMacroSlot gmMacroSlot = Object.Instantiate(_gmMacroExecutorTemplate, _scrollContent);
			gmMacroSlot.LPGHBBNLIFA(item.BJHIGAPDGBP, item.MOLMKCBPIAH, item.AEGLJOBFFJN);
			GDJLGBPAAOB.Add(gmMacroSlot);
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		gameObject.SetActive(KGLHBNLBMMA);
	}

	private void Awake()
	{
		_btnBack.onClick.AddListener(GAMHBELBNHH);
	}

	private void GAMHBELBNHH()
	{
		foreach (GmMacroSlot item in GDJLGBPAAOB)
		{
			Object.Destroy(item.gameObject);
		}
		GDJLGBPAAOB.Clear();
		FCHGPGONDMM(KGLHBNLBMMA: false);
	}
}
