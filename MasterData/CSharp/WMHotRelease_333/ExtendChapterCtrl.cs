using System.Collections.Generic;
using UnityEngine;

public class ExtendChapterCtrl : HotBehaviour
{
	public GameObject[] TwoParent;

	public GameObject OneParent;

	public static ExtendChapterCtrl GetPanel(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ChapterScene/ExtendChapterTipPanel", -1, string.Empty).GetHotComponent<ExtendChapterCtrl>();
	}

	public void Init(List<int> chapterIds, CallBackInt callBack)
	{
		if (chapterIds.Count > 1)
		{
			for (int i = 0; i < chapterIds.Count; i++)
			{
				ExtendChapterItemCtrl.GetPanel(TwoParent[i].transform, chapterIds.get_Item(i), callBack);
				TwoParent[i].SetActive(value: false);
			}
		}
		else
		{
			ExtendChapterItemCtrl.GetPanel(OneParent.transform, chapterIds.get_Item(0), callBack);
		}
		Show();
	}

	public void Show()
	{
		OneParent.SetActive(value: true);
		TwoParent[0].SetActive(value: true);
		WMTimer.Delay(0.15f, () =>
		{
			TwoParent[1].SetActive(value: true);
		});
	}

	public void Hide()
	{
		OneParent.SetActive(value: false);
		for (int i = 0; i < TwoParent.Length; i++)
		{
			TwoParent[i].SetActive(value: false);
		}
	}
}
