using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

public class TutorialJoystickMgr : MonoBehaviour
{
	public void SetJoystickBtn(string in_btnStr, int in_btnStatus)
	{
		if (string.IsNullOrEmpty(in_btnStr))
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		string[] array = in_btnStr.Split('|');
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					continue;
				}
				string text = array[i];
				string text2 = "Node" + text;
				for (int j = 0; j < transform.childCount; j++)
				{
					Transform child = transform.GetChild(j);
					if (child != null && child.gameObject.name == text2 && !list.Contains(child.gameObject))
					{
						list.Add(child.gameObject);
						break;
					}
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			GameObject gameObject = list.get_Item(k);
			switch (in_btnStatus)
			{
			case 0:
				if (!gameObject.activeSelf)
				{
					gameObject.SetActive(value: true);
				}
				GLMisc.SetButtonEnable(gameObject, in_enable: true);
				break;
			case 1:
				if (!gameObject.activeSelf)
				{
					gameObject.SetActive(value: true);
				}
				GLMisc.SetButtonEnable(gameObject, in_enable: false);
				break;
			default:
				if (gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
				break;
			}
		}
	}
}
