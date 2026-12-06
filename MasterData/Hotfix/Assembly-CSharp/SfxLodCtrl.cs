using System.Collections.Generic;
using UnityEngine;

public class SfxLodCtrl : MonoBehaviour
{
	private int LLIFDINFFFD;

	private const string MLNBHJCHLEK = "_H";

	private const string OCLHGAIFKGD = "_M";

	private List<Transform> COKPPBIIJCB = new List<Transform>();

	private List<Transform> FGAIMOAAEDE = new List<Transform>();

	private void Update()
	{
		int num = MCCFKIAKEDO();
		if (LLIFDINFFFD != num)
		{
			LLIFDINFFFD = num;
			LDNGLMLDMNN(gameObject.transform);
		}
	}

	private void LDNGLMLDMNN(Transform OFMMBJAKPIN)
	{
		if (LLIFDINFFFD <= 0)
		{
			foreach (Transform item in COKPPBIIJCB)
			{
				item.gameObject.SetActive(value: true);
			}
			{
				foreach (Transform item2 in FGAIMOAAEDE)
				{
					item2.gameObject.SetActive(value: true);
				}
				return;
			}
		}
		if (LLIFDINFFFD > 2)
		{
			gameObject.SetActive(value: false);
			return;
		}
		if (LLIFDINFFFD == 1)
		{
			foreach (Transform item3 in COKPPBIIJCB)
			{
				item3.gameObject.SetActive(value: false);
			}
			foreach (Transform item4 in FGAIMOAAEDE)
			{
				item4.gameObject.SetActive(value: true);
			}
		}
		if (LLIFDINFFFD != 2)
		{
			return;
		}
		foreach (Transform item5 in COKPPBIIJCB)
		{
			item5.gameObject.SetActive(value: false);
		}
		foreach (Transform item6 in FGAIMOAAEDE)
		{
			item6.gameObject.SetActive(value: false);
		}
	}

	private int MCCFKIAKEDO()
	{
		if (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode) || (IFONOONFFFM.DHJHGPKPPKI() && IFONOONFFFM.CEDDLMPJLJD()))
		{
			return 2;
		}
		return FAACJNEEKPB.MCCFKIAKEDO();
	}

	private void Start()
	{
		COKPPBIIJCB.Clear();
		FGAIMOAAEDE.Clear();
		Transform[] componentsInChildren = gameObject.transform.GetComponentsInChildren<Transform>();
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			Transform transform = componentsInChildren[i];
			if (transform.name.EndsWith("_H"))
			{
				COKPPBIIJCB.Add(transform);
			}
			if (transform.name.EndsWith("_M"))
			{
				FGAIMOAAEDE.Add(transform);
			}
		}
	}
}
