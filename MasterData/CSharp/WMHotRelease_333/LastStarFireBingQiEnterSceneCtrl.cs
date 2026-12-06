using UnityEngine;
using UnityEngine.UI;

public class LastStarFireBingQiEnterSceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public Text Story1Text;

	public Text Story2Text;

	public GameObject Story1Mask;

	public GameObject Story2Mask;

	public GameObject Lock;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "RhineTigerActivityScene/ui_zhdxh_bq_logo.png");
		Story1Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("8_17").get_Item("story_line_desc");
		Story2Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("9_19").get_Item("story_line_desc");
		if (FeatureUnlockManager.FeatureLocked(FeatureType.ArmoredTroops))
		{
			Lock.SetActive(value: true);
		}
	}

	public void OnClickStory1()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 8 + "_" + 17);
	}

	public void OnClickStory2()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.ArmoredTroops, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 9 + "_" + 19);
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
