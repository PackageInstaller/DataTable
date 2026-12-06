using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuideScript001
{
	private GuideScriptManager _guideManager;

	private long _beginTime;

	private MainScene _mainScene;

	private CallbackVoid _guideFinshBack;

	public void Start(CallbackVoid callbackVoid = null)
	{
		_guideFinshBack = callbackVoid;
		GuideScriptManager.Init();
		_guideManager = GuideScriptManager.Inst;
		_guideManager.ShowScreenClickMask();
		_guideManager.BanClick();
		Step0Continue();
	}

	private void Step0Continue()
	{
		_guideManager.ScreenMask.SetActive(value: false);
		_beginTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("2_1", "调动前剧情引导", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		StoryManager.Inst.ShowStoryDialog("1", "10022", 1, 3, string.Empty, string.Empty, () =>
		{
			_guideManager.ScreenMask.SetActive(value: true);
			NeteaseLog.SendTutorialMessage("2_1", "调动前剧情引导", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard, needSkipAndAuto: true, StoryDialogCtrl.GetLastIsSkip(), StoryDialogCtrl.GetLastAutoPlay());
			Object.Destroy(StoryManager.Inst._dialog.gameObject);
			StoryManager.Inst._dialog = null;
			SendResFinish();
		});
	}

	private void SendResFinish()
	{
		_mainScene = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		switch (_mainScene.GetNowLayer())
		{
		case 1:
			ShowStory2();
			break;
		case 2:
			_mainScene.OnClickFirst();
			_guideManager.StartCoroutine(WaitStep1ContinueEnterFirstPage());
			break;
		default:
			_mainScene.OnClickFirst();
			_guideManager.StartCoroutine(WaitStep1ContinueEnterFirstPage());
			break;
		}
	}

	private void ShowStory2()
	{
		_mainScene.firstLayerPanelCtrl.ArmyLayerNotice.StopLoop(2);
		_guideManager.ScreenMask.SetActive(value: false);
		_beginTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("2_3", "调动对话剧情", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		StoryManager.Inst.ShowStoryDialog("1", "10023", 1, 3, WMClientLanguage.GetString("Key803"), string.Empty, () =>
		{
			_guideManager.ScreenMask.SetActive(value: true);
			NeteaseLog.SendTutorialMessage("2_3", "调动对话剧情", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard, needSkipAndAuto: true, StoryDialogCtrl.GetLastIsSkip(), StoryDialogCtrl.GetLastAutoPlay());
			ForceClickDrawCardBtn();
		});
	}

	private void ForceClickDrawCardBtn()
	{
		Image component = WMSceneManager.inst.CurScene.gameObject.FindChild("UIPanel/UIRight/FirstLayerPanel/UpCard/bg").GetComponent<Image>();
		_beginTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("2_4", "点击调动按钮", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		_guideManager.AddClickMask(component.GetComponent<RectTransform>(), OnClickEnterDrawCard, new Vector2(-10f, -10f), new Vector2(10f, 10f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1323"), new Vector2(470f, 60f), new Vector2(-27f, 0f), 3, _guideManager.ClickBtnResponseArea);
	}

	private void OnClickEnterDrawCard()
	{
		NeteaseLog.SendTutorialMessage("2_4", "点击调动按钮", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard);
		WMSceneManager.inst.Forward(Scenes.DrawCardScene, 2);
		_guideManager.StartCoroutine(ForceClickDrawCardOneBtn());
	}

	private IEnumerator ForceClickDrawCardOneBtn()
	{
		_guideManager.HideClickMask();
		while (!(WMSceneManager.inst.CurScene.gameObject.FindChild("content/PoolList/PoolParent/DrawFreeCardScene") != null))
		{
			yield return new WaitForSeconds(0.2f);
		}
		Animator animator = WMSceneManager.inst.CurScene.gameObject.FindChild("content/PoolList/PoolParent/DrawFreeCardScene").GetComponent<Animator>();
		int normalizedCheckCount = 0;
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (normalizedCheckCount > 4 && info.normalizedTime >= 1f && info.IsName("DrawFreeCardScene"))
			{
				break;
			}
			normalizedCheckCount++;
			yield return new WaitForSeconds(0.2f);
		}
		RectTransform btn = WMSceneManager.inst.CurScene.gameObject.FindChild("content/PoolList/PoolParent/DrawFreeCardScene/Botton/One").GetComponent<RectTransform>();
		Vector2 size = btn.sizeDelta;
		_beginTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("2_5", "点击免费调动", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		_guideManager.AddClickMask(btn, OnClickDraw1Card, new Vector2(-15f, -8f), new Vector2(0f, 12f));
		_guideManager.GuideImgCtrl.SetText(WMClientLanguage.GetString("Key1324"), new Vector2(1000f, 60f), new Vector2(0f, 16f), 1, _guideManager.ClickBtnResponseArea);
	}

	private void OnClickDraw1Card()
	{
		NeteaseLog.SendTutorialMessage("2_5", "点击免费调动", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard);
		_guideManager.HideClickMask();
		DrawFreeCard();
	}

	private void DrawFreeCard()
	{
		_guideManager.CanClick();
		_beginTime = RpcClient.inst.ServerTime;
		NeteaseLog.SendTutorialMessage("2_6_1", "拿到抽卡网络请求数据之后", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		NeteaseLog.SendTutorialMessage("2_6_2", "播放抽卡动画", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("poolId", (object)2);
		RpcClient.inst.RpcWait("main.logic_draw_card.on_lmb_getOneCard", dictionary, (object rst) =>
		{
			if (rst == null)
			{
				nextStep();
				Debug.LogError("GuideScript001.DrawFreeCard: 2没有抽到卡");
			}
			else
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				if (dictionary2.Count == 0)
				{
					nextStep();
					Debug.LogError("GuideScript001.DrawFreeCard: 3没有抽到卡");
				}
				else
				{
					if (dictionary2.ContainsKey("commonCardTotalTime"))
					{
						LocalPlayer.inst.model.common_card_totalTime = int.Parse(dictionary2.get_Item("commonCardTotalTime").ToString());
					}
					Dictionary<string, object> cardDic = dictionary2.get_Item("cardId") as Dictionary<string, object>;
					if (dictionary2.ContainsKey("common_cardTimes"))
					{
						LocalPlayer.inst.model.common_cardTimes = int.Parse(dictionary2.get_Item("common_cardTimes").ToString());
					}
					NeteaseLog.SendTutorialMessage("2_6_1", "拿到抽卡网络请求数据之后", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard);
					DrawCardHelper.GetDrawCardDataFromNetInfo(cardDic, (bool bol) =>
					{
						nextStep();
					});
				}
			}
		}, (string err) =>
		{
			nextStep();
			AlertManager.ShowMini(err);
		});
	}

	private void nextStep()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("featrue", (object)4);
		RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
		LocalPlayer.inst.model.FinishGuide(FeatureType.DrawCard);
		_guideManager.CanClick();
		DrawCardFinish();
	}

	private void DrawCardFinish()
	{
		NeteaseLog.SendTutorialMessage("2_6_2", "播放抽卡动画", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard);
		ShowStory3();
	}

	private void ShowStory3()
	{
		_guideManager.ScreenMask.SetActive(value: false);
		_beginTime = RpcClient.inst.ServerTime;
		MainScene hotComponent = WMSceneManager.inst.CurScene.gameObject.GetHotComponent<MainScene>();
		NeteaseLog.SendTutorialMessage("2_7", "调动完毕剧情", _beginTime, 0L, TutorialStepType.Beginning, TutorialType.DrawCard);
		StoryManager.Inst.ShowStoryDialog("1", "10064", 1, 3, WMClientLanguage.GetString("Key803"), string.Empty, () =>
		{
			_guideManager.ScreenMask.SetActive(value: true);
			NeteaseLog.SendTutorialMessage("2_7", "调动完毕剧情", _beginTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.DrawCard, needSkipAndAuto: true, StoryDialogCtrl.GetLastIsSkip(), StoryDialogCtrl.GetLastAutoPlay());
			GuideFinish();
		});
	}

	private void GuideFinish()
	{
		_guideManager.CanClick();
		Common.ClearChilds(_guideManager.ScreenMask.transform);
		_guideManager.GuideFinish();
		if (_guideFinshBack != null)
		{
			_guideFinshBack();
		}
	}

	private IEnumerator WaitStep1ContinueEnterFirstPage()
	{
		while (_mainScene.GetNowLayer() != 1)
		{
			yield return new WaitForSeconds(0.5f);
		}
		ShowStory2();
	}
}
