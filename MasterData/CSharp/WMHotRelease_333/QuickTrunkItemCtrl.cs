using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuickTrunkItemCtrl : ActivityNoticeItemCtrl
{
	public Text TrunkProgressTitle;

	public Text TrunkProgress;

	private const int NowMaxChapter = 3;

	public override void Show(int activityId)
	{
		_activityId = activityId;
		string text = NeedGotoMapId();
		if (!LogicCache.DicMapInfos.ContainsKey(text))
		{
			Debug.LogError("当前主线进度不在t_maps表中" + text);
			return;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMapInfos.get_Item(text);
		int num = int.Parse(readOnlyDictionary.get_Item("chapterId"));
		if (num > 3)
		{
			Debug.LogError("当前章节快捷跳转图片未配置，默认显示最大章节图片");
			num = 3;
		}
		WMResourcesHelper.LoadTextureToRawImage(Img, "Textures/MainScene/trunk_chapter_" + num + ".png", (Texture tex) =>
		{
			Img.SetNativeSize();
		});
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicChapterConfigByTypeChapter.get_Item(readOnlyDictionary.get_Item("type") + "_" + num);
		TrunkProgressTitle.text = string.Format("「{0}」", readOnlyDictionary2.get_Item("chapterName"));
		string text2 = LogicCache.DicMapInfos.get_Item(text).get_Item("mapNumber");
		string text3 = LogicCache.DicMapInfos.get_Item(text).get_Item("mapName");
		TrunkProgress.text = text2 + " " + text3;
	}

	public static string NeedGotoMapId()
	{
		string text = LocalPlayer.inst.model.mainline_progress;
		if (text == "030602")
		{
			text = "040100";
		}
		return text;
	}
}
