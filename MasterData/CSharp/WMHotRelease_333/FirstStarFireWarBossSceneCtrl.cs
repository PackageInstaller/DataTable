using UnityEngine;
using UnityEngine.UI;

public class FirstStarFireWarBossSceneCtrl : WMBaseScene
{
	public RawImage TitleImg;

	public CanvasGroup BossChapter1;

	public CanvasGroup BossChapter2;

	public CanvasGroup BossChapter3;

	public GameObject Lock1;

	public GameObject Lock2;

	public GameObject Lock3;

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/FirstStarFire/ui-zh-zzzw-bt.png");
		BossChapter1.transform.GetChild(0).GetComponent<Text>().text = HotBehaviour.LANG("2273");
		BossChapter2.transform.GetChild(0).GetComponent<Text>().text = HotBehaviour.LANG("2274");
		BossChapter3.transform.GetChild(0).GetComponent<Text>().text = HotBehaviour.LANG("2272");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Init();
	}

	private void Init()
	{
		if (FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.DiGuo, showMini: false, string.Empty))
		{
			Lock1.SetActive(value: true);
			BossChapter1.alpha = 0.7f;
		}
		if (FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.AnYing, showMini: false, string.Empty))
		{
			Lock2.SetActive(value: true);
			BossChapter2.alpha = 0.7f;
		}
		if (FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.QiHei, showMini: false, string.Empty))
		{
			Lock3.SetActive(value: true);
			BossChapter3.alpha = 0.7f;
		}
	}

	public void OnClickFirstBoss()
	{
		if (!FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.DiGuo, showMini: true, "2282"))
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 58 + "_" + 0);
		}
	}

	public void OnClickSecondBoss()
	{
		if (!FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.AnYing, showMini: true, "2280"))
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 56 + "_" + 0);
		}
	}

	public void OnClickThirdBoss()
	{
		if (!FirstStarFireActivitySceneCtrl.FeatureLocked(FirstStarFireUnLockType.QiHei, showMini: true, "2281"))
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 57 + "_" + 0);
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
