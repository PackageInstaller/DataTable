using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReShaAfterBattleSceneCtrl : WMBaseScene
{
	public RawImage Title;

	public RawImage BingQI;

	public RawImage HuangSha;

	public RawImage MeiShi;

	public GameObject FoodRedPoint;

	private const int _reshaBossMode = 15;

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(Title, "Textures/ExtraChapterScene/ui-zhhx-title.png");
		WMClientLanguage.SetLanguageTexture(BingQI, "Textures/ExtraChapterScene/ui-zhhx-nr1.png");
		WMClientLanguage.SetLanguageTexture(HuangSha, "Textures/ExtraChapterScene/ui-zhhx-nr2.png");
		WMClientLanguage.SetLanguageTexture(MeiShi, "Textures/ExtraChapterScene/ui-zhhx-nr3.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		RedPoint.Show(FoodRedPoint.transform);
		FoodRedPoint.SetActive(bool.Parse(Cookie.GetPrivate("ReShaFoodAwardRedPoint", "false")));
	}

	public void OnClickBingQITuiYan()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 3 + "_" + 4);
	}

	public void OnClickDeciousFoodScene()
	{
		WMSceneManager.inst.Forward(Scenes.ReShaDeciousFoodScene);
	}

	public void OnClickBossChapterItem()
	{
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicBossMapsModeConfig.get_Item(15.ToString());
		if (list.Count > 0)
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 50 + "_" + 0);
		}
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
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
