using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class RhineTigerActivitySceneCtrl : WMBaseScene
{
	public RawImage Bg;

	public Image TitleImg;

	public Image TypeIcon;

	public Image TypeIcon2;

	public Image TypeIcon3;

	public GameObject FinshChapterTag;

	public Text MoneyText;

	public Text ActivityOpenTimeText;

	public Text EliteChapterOpenTimeText;

	public RawImage SpecialIcon;

	public GameObject[] LockShowObjArr;

	public GameObject[] NotFinishShowObjArr;

	public Animator LoadAnimator;

	public Transform LoadAnimatorGameObject;

	public GameObject AnimatorGameObject;

	public GameObject SkipMask;

	public string BGMActivityScene3;

	private bool _hunterFinish;

	private int _activityId = 12;

	private long _unlockEliteChapterTime;

	private string _unlockEliteChapteTipStr;

	private Transform _animator;

	private WMTimer _wMTimer2;

	private WMTimer _wMTimer3;

	private bool _isPlayFireVidio = true;

	private void Awake()
	{
		WMClientLanguage.SetLanguageSprite(TypeIcon, "RhineTigerActivityScene", "ui-lyzh-sy-qp");
		WMClientLanguage.SetLanguageSprite(TypeIcon2, "RhineTigerActivityScene", "ui-lyzh-sy-btbq");
		WMClientLanguage.SetLanguageSprite(TypeIcon3, "RhineTigerActivityScene", "ui-lyzh-sy-hp");
		WMClientLanguage.SetLanguageSprite(TitleImg, "RhineTigerActivityScene", "ui-lyzh-sy-btz");
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam == null)
		{
			SkipMask.SetActive(value: false);
			AnimatorGameObject.SetActive(value: false);
			LoadAnimator.enabled = true;
			_isPlayFireVidio = false;
		}
		else
		{
			LoadAnimtionCameraSetting(isUse: true);
			_animator = Common.AddChild(LoadAnimatorGameObject, "Effect/UIEffect/effect_ui_RhineTigerActivityScene");
			Transform transform = _animator.transform;
			transform.Find("Bg2").GetComponent<RawImage>().material.SetFloat("_DissolveStrength", 1f);
			transform.Find("Bg3").GetComponent<RawImage>().material.SetFloat("_DissolveStrength", 1f);
			float delay = 0f;
			Animator component = _animator.GetComponent<Animator>();
			component.Play("effect_ui_RhineTigerActivityScene");
			AnimationClip[] animationClips = component.runtimeAnimatorController.animationClips;
			AnimationClip[] array = animationClips;
			foreach (AnimationClip animationClip in array)
			{
				if (animationClip.name.Equals("effect_ui_RhineTigerActivityScene"))
				{
					delay = animationClip.length;
				}
			}
			_wMTimer2 = WMTimer.Delay(delay, () =>
			{
				LoadAnimtionCameraSetting(isUse: false);
				LoadAnimator.enabled = true;
				_animator.gameObject.SetActive(value: false);
				SkipMask.SetActive(value: false);
			});
			_wMTimer3 = WMTimer.Delay(1f, () =>
			{
				AnimatorGameObject.SetActive(value: false);
			});
			sceneData.objParam = null;
			_isPlayFireVidio = true;
		}
		InitTimeAndObj();
		GameAudioManger.Inst.PlayBGM(BGMActivityScene3);
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		MoneyText.text = "X" + LogicUtils.ConvertResNumToString(resourceContainer.GetResById(4010).r_num);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getExtendSceneInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_hunterFinish = bool.Parse(dictionary2.get_Item("finishAllTigerBattle").ToString());
			FinshChapterTag.SetActive(_hunterFinish);
			GameObject[] notFinishShowObjArr = NotFinishShowObjArr;
			foreach (GameObject gameObject in notFinishShowObjArr)
			{
				gameObject.SetActive(!_hunterFinish);
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private IEnumerator Tick()
	{
		while (!CheckAfterBattleTimeUnLock())
		{
			yield return new WaitForSeconds(1f);
		}
		StopCoroutine(Tick());
		UnLockObjSetActive(isUnLock: true);
	}

	private void InitTimeAndObj()
	{
		string[] array = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("open_time").Split('-', ' ', ':');
		string[] array2 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("close_time").Split('-', ' ', ':');
		ActivityOpenTimeText.text = string.Format(HotBehaviour.LANG("2012"), array[1], array[2]) + " ~ " + string.Format(HotBehaviour.LANG("2065"), array2[1], array2[2], array2[3]);
		string text = LogicCache.DicExtendChapterStoryLineConfig.get_Item(6 + "_" + 12).get_Item("unlock_time");
		_unlockEliteChapterTime = LogicUtils.DateTimeToUnixTimeStamp(text);
		string[] array3 = text.Split('-', ' ', ':');
		_unlockEliteChapteTipStr = HotBehaviour.LANG("2066") + string.Format(HotBehaviour.LANG("2065"), array3[1], array3[2], array3[3]);
		EliteChapterOpenTimeText.text = _unlockEliteChapteTipStr;
		if (CheckAfterBattleTimeUnLock())
		{
			BGMActivityScene3 = "activity3_battle_01";
			UnLockObjSetActive(isUnLock: true);
			if (_isPlayFireVidio)
			{
				GameAudioManger.Inst.PlayAudioByName("g_ui_RhineTigerActivityScene_Open_Play");
			}
			return;
		}
		BGMActivityScene3 = "story_bgm_015";
		UnLockObjSetActive(isUnLock: false);
		StartCoroutine(Tick());
		if (_isPlayFireVidio)
		{
			GameAudioManger.Inst.PlayAudioByName("g_ui_RhineTigerActivityScene_Open_Play");
		}
	}

	private void UnLockObjSetActive(bool isUnLock)
	{
		GameObject[] lockShowObjArr = LockShowObjArr;
		foreach (GameObject gameObject in lockShowObjArr)
		{
			if (FeatureUnlockManager.FeatureLocked(FeatureType.RhineTigerStory2))
			{
				gameObject.SetActive(value: true);
			}
			else
			{
				gameObject.SetActive(!isUnLock);
			}
		}
		bool flag = !FeatureUnlockManager.FeatureLocked(FeatureType.RhineTigerStory2) && isUnLock;
		string text = ((!flag) ? "icon-h" : "icon-p");
		WMResourcesHelper.LoadTextureToRawImage(SpecialIcon, "Textures/RhineTigerActivityScene/" + text + ".png", (Texture tex) =>
		{
			SpecialIcon.SetNativeSize();
		});
		string text2 = ((!flag) ? "ui-lyzh-sy-bj5" : "ui-lyzh-sy-bj4");
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/RhineTigerActivityScene/" + text2 + ".jpg", (Texture tex) =>
		{
			Bg.SetNativeSize();
		});
	}

	public void OnClickEnterSecretAnswer()
	{
		WMSceneManager.inst.Forward(Scenes.RhineTigerDeclassificationInfoScene, CheckAfterBattleTimeUnLock());
	}

	public void OnClickEnterShop()
	{
		WMSceneManager.inst.Forward(Scenes.RhineTigerShopScene, 4 + "_" + 12);
	}

	public void OnClickEnterMainBattle()
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 6 + "_" + 11);
	}

	public void OnClickEnterEliteBattle()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			AlertManager.ShowMini(_unlockEliteChapteTipStr);
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.RhineTigerStory2, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, 4 + "_" + 6 + "_" + 12);
		}
	}

	public void OnClickEnterUnion()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2073"));
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.RhineTigerStory2, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.MultiRaidScene, 12 + "_" + 2 + "_" + 4);
		}
	}

	public void OnClickEnterWhite()
	{
		if (!_hunterFinish)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2074"));
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.SelectReShaBossMapScene, 51 + "_" + 0);
		}
	}

	public void OnClickEnterFrontDefenseOne()
	{
		if (!CheckAfterBattleTimeUnLock())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2073"));
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.RhineTigerStory2, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.RhineTigerBingQiEnterScene);
		}
	}

	private bool CheckAfterBattleTimeUnLock()
	{
		int num = (int)(_unlockEliteChapterTime - RpcClient.inst.ServerTime);
		return num <= 0;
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

	private void LoadAnimtionCameraSetting(bool isUse)
	{
		Camera uiCamera = UIRootCtrl.inst.uiCamera;
		PostProcessLayer component = uiCamera.GetComponent<PostProcessLayer>();
		PostProcessVolume component2 = uiCamera.GetComponent<PostProcessVolume>();
		if (isUse)
		{
			component.enabled = true;
			PostProcessProfile postProcessProfile = WMResources.Load<PostProcessProfile>("Scenes/MapVillage/MapVillage_Profiles/UIPostProfile.asset");
			if ((bool)postProcessProfile)
			{
				component2.profile = postProcessProfile;
				Bloom setting = component2.profile.GetSetting<Bloom>();
				setting.enabled.value = true;
			}
		}
		else
		{
			component.enabled = false;
			component2.profile = null;
		}
	}

	public void Skip()
	{
		WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(_animator.gameObject, () =>
		{
			WMTimer.Cancel(_wMTimer2);
			WMTimer.Cancel(_wMTimer3);
			LoadAnimator.enabled = true;
			LoadAnimtionCameraSetting(isUse: false);
			SkipMask.SetActive(value: false);
			_animator.gameObject.SetActive(value: false);
			AnimatorGameObject.SetActive(value: false);
			GameAudioManger.Inst.PlayAudioByName("g_ui_RhineTigerActivityScene_Open_Stop");
		});
	}
}
