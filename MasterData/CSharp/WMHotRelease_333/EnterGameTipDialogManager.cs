using System.Collections.Generic;

public class EnterGameTipDialogManager
{
	private CallBackBool _onFinish;

	private Queue<CallbackVoid> _showList = new Queue<CallbackVoid>();

	public void Init(CallBackBool onFinish)
	{
		_onFinish = onFinish;
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.DrawCard))
		{
			if (GuideScriptManager.Inst == null)
			{
				GuideScriptManager.Init();
			}
			GuideScript001 guideScript = new GuideScript001();
			guideScript.Start(() =>
			{
				WMSceneManager.inst.ReturnScene();
			});
		}
		else
		{
			DailyNomalAction();
		}
	}

	private void DailyNomalAction()
	{
		_showList.Enqueue(ShowSignIn);
		ShowNext();
	}

	private void ShowSignIn()
	{
		if (LocalPlayer.inst.model.need_sign_in)
		{
			LocalPlayer.inst.model.need_sign_in = false;
			RpcClient.inst.Rpc("main.logic_daily_sign_in.on_sign_in", null, (object rst) =>
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				if (dictionary.get_Item("rst").ToString() == "1")
				{
					int awardId = int.Parse(dictionary.get_Item("awardId").ToString());
					SignInDialogCtrl.GetDialog().ShowGetAward(awardId, () =>
					{
						long num2 = long.Parse(Cookie.GetPrivate("MainAdsTipTime", "0"));
						long nextDayTime2 = LogicUtils.GetNextDayTime(5);
						if (nextDayTime2 - num2 > 86400)
						{
							MainAdsPanelCtrl.Show().Init(() =>
							{
								if (LocalPlayer.inst.model.need_guide_sign_in)
								{
									WMSceneManager.inst.Forward(Scenes.ActivityScene, "3");
								}
								else
								{
									ShowNext();
								}
							});
						}
						else if (LocalPlayer.inst.model.need_guide_sign_in)
						{
							WMSceneManager.inst.Forward(Scenes.ActivityScene, "3");
						}
						else
						{
							ShowNext();
						}
					});
				}
				else
				{
					ShowNext();
				}
			}, (string err) =>
			{
				ShowNext();
			});
			return;
		}
		long num = long.Parse(Cookie.GetPrivate("MainAdsTipTime", "0"));
		long nextDayTime = LogicUtils.GetNextDayTime(5);
		bool flag = bool.Parse(Cookie.GetPrivate("NeedShowMainAds", "true"));
		if (nextDayTime - num > 86400 && flag)
		{
			MainAdsPanelCtrl.Show().Init(() =>
			{
				ShowNext();
			});
		}
		else
		{
			ShowNext();
		}
	}

	private void ShowNext()
	{
		if (_showList.Count > 0)
		{
			_showList.Dequeue()();
		}
		else
		{
			Finish();
		}
	}

	private void Finish(bool playVoice = true)
	{
		if (_onFinish != null)
		{
			_onFinish(playVoice);
		}
	}
}
