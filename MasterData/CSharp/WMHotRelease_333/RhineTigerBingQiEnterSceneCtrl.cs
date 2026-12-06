using UnityEngine;
using UnityEngine.UI;

public class RhineTigerBingQiEnterSceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public RawImage Story1Img;

	public RawImage Story2Img;

	public Text Story1Text;

	public Text Story2Text;

	public GameObject Story1Mask;

	public GameObject Story2Mask;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "RhineTigerActivityScene/ui-lyzh-bqty-logo.png");
		Story1Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("7_13").get_Item("story_line_desc");
		Story2Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("7_14").get_Item("story_line_desc");
		Story1Mask.SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.SecretChapter1));
		Story2Mask.SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.SecretChapter2));
	}

	public void OnClickStory1()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.SecretChapter1, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 7 + "_" + 13);
		}
	}

	public void OnClickStory2()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.SecretChapter2, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 7 + "_" + 14);
		}
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene(sceneData.objParam);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
