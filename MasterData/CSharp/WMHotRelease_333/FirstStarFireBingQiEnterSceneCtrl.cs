using UnityEngine;
using UnityEngine.UI;

public class FirstStarFireBingQiEnterSceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public Text Story1Text;

	public Text Story2Text;

	public GameObject Lock1;

	public GameObject Lock2;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "FirstStarFire/ui-zh-bqty-bt.png");
		Story1Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("11_23").get_Item("story_line_desc");
		Story2Text.text = LogicCache.DicExtendChapterStoryLineConfig.get_Item("11_24").get_Item("story_line_desc");
		Lock1.SetActive(FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.FuChou, showMini: false, string.Empty));
		Lock2.SetActive(FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.XingHuoQiBing, showMini: false, string.Empty));
	}

	public void OnClickStory1()
	{
		if (!FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.FuChou, showMini: true, "2278"))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 11 + "_" + 23);
		}
	}

	public void OnClickStory2()
	{
		if (!FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.XingHuoQiBing, showMini: true, "2283"))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 11 + "_" + 24);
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
