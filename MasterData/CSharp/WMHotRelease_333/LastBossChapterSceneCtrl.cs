using UnityEngine;
using UnityEngine.UI;

public class LastBossChapterSceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public CanvasGroup BossChapterTwo;

	public GameObject Lock;

	public Text Desc1;

	public Text Desc2;

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/ActivityScene/ui_zhdxh_sq_logo.png");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Init();
	}

	private void Init()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.FangsLegion))
		{
			Lock.SetActive(value: true);
			BossChapterTwo.alpha = 0.7f;
		}
		Desc1.text = LogicCache.DicBossChapterInfos.get_Item(53).get_Item("desc");
		Desc2.text = LogicCache.DicBossChapterInfos.get_Item(54).get_Item("desc");
	}

	public void OnClickBossChapterItem()
	{
	}

	public void OnClickFirstBoss()
	{
		WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 53 + "_" + 0);
	}

	public void OnClickSecondBoss()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.FangsLegion, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 54 + "_" + 0);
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
