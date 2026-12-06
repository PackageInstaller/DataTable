using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SuperScrollView;

public class ListItem14 : MonoBehaviour
{
	public List<OHAFDKKEBNK> mElemItemList = new List<OHAFDKKEBNK>();

	public void LPGHBBNLIFA()
	{
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			OHAFDKKEBNK oHAFDKKEBNK = new OHAFDKKEBNK();
			oHAFDKKEBNK.ACJNKCJIGAD = child.gameObject;
			oHAFDKKEBNK.HOFCDIINLMJ = child.Find("ItemIcon").GetComponent<Image>();
			oHAFDKKEBNK.IELMFHBLJPM = child.Find("ItemIcon/name").GetComponent<Text>();
			mElemItemList.Add(oHAFDKKEBNK);
		}
	}
}
