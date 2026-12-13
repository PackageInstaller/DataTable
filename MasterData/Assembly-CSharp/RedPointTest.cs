using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

public class RedPointTest : MonoBehaviour
{
	private void Awake()
	{
		Singleton<RedPointSystem>.CreateInstance();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			Debug.Log("hit:" + hitInfo.collider.gameObject.name);
			RedPointComponetTest component = hitInfo.collider.gameObject.GetComponent<RedPointComponetTest>();
			if (component != null)
			{
				int num = Singleton<RedPointSystem>.Instance._0024Ppb(component.msTreeNodeName);
				Singleton<RedPointSystem>.Instance._0024ppb(component.msTreeNodeName, (num == 0) ? 1 : 0);
			}
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(200f, 300f, 100f, 50f), "t1"))
		{
			List<BagItem> list = new List<BagItem>();
			BagItem item = new BagItem(ItemType.ItemType_CharacterSkin, 590110201, 1);
			list.Add(item);
			ShowRewardUITask.StartUITask(list);
		}
	}
}
