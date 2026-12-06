using UnityEngine.UI;

public class ChapterChangeTipsCtrl : WMBaseDialog
{
	public float waitTime = 1.2f;

	public Text Tittle;

	public static ChapterChangeTipsCtrl Show()
	{
		ChapterChangeTipsCtrl chapterChangeTipsCtrl = LogicUtils.AddChild<ChapterChangeTipsCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterStoryLine/ChapterChangeTips", -1, string.Empty);
		chapterChangeTipsCtrl.gameObject.SetActive(value: false);
		return chapterChangeTipsCtrl;
	}

	public void ShowTip(string tittle)
	{
		if (gameObject.activeSelf)
		{
			return;
		}
		Tittle.text = tittle;
		gameObject.SetActive(value: true);
		WMTimer.Delay(waitTime, () =>
		{
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
			}
		});
	}
}
