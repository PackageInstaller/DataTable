using UnityEngine;
using UnityEngine.UI;

public class SkyBingQiEnterSceneCtrl : WMBaseScene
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
		WMClientLanguage.SetLanguageTexture(TitleImg, "SkyKnight/ui_tkqs_bqty_logo.png");
		WMClientLanguage.SetLanguageTexture(Story1Img, "SkyKnight/ui_tkqs_bqty_ck.png");
		WMClientLanguage.SetLanguageTexture(Story2Img, "SkyKnight/ui_tkqs_bqty_fb.png");
		Story1Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("4_8").get_Item("story_line_desc");
		Story2Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("4_9").get_Item("story_line_desc");
		Story1Mask.SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.SkyBingQiStroy1));
		Story2Mask.SetActive(FeatureUnlockManager.FeatureLocked(FeatureType.SkyBingQiStroy2));
	}

	public void OnClickStory1()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.SkyBingQiStroy1, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 4 + "_" + 8);
		}
	}

	public void OnClickStory2()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.SkyBingQiStroy2, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 4 + "_" + 9);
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
