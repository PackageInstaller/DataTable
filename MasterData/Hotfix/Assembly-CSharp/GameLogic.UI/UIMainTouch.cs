using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.UI;

public class UIMainTouch : UserTouchSensor
{
	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Touch_SwipeEnd>(CallBack_SwipeEnd);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Touch_SwipeEnd>(CallBack_SwipeEnd);
	}

	private void Start()
	{
		RegisterIdleAction(2f, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ActiveTouch>()?.Invoke(enabled: false);
		}, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ActiveTouch>()?.Invoke(enabled: true);
		});
		RegisterClickAction(() =>
		{
			FocusOnPerformer();
		});
	}

	private void GlanceScene(Vector2 delta)
	{
		if (MonoSingleton<SceneImageMgr>.Valid())
		{
			MonoSingleton<SceneImageMgr>.Get().SetCurrentRotation(Vector3.up, 0f - delta.x);
		}
	}

	private void FocusOnPerformer()
	{
		if (!MonoSingleton<SceneImageMgr>.Valid() || !MonoSingleton<CityMainMgr>.Valid())
		{
			return;
		}
		UI_Main uiMain = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
		if (uiMain != null && uiMain.Page == UI_Main.PageLabel.Gacha)
		{
			return;
		}
		uiMain.EnableShowGirl(enabled: true, 0.3f);
		GameTimer.CreateOnce("UIMain_ShowGirl", 5f, null, () =>
		{
			uiMain?.EnableShowGirl(enabled: false, 0.3f);
		});
		MonoSingleton<SceneImageMgr>.Get().FocusOnSchema(() =>
		{
			UISoundEffect uISoundEffect = transform.GetChild(0)?.GetComponent<UISoundEffect>();
			if (uISoundEffect != null)
			{
				uISoundEffect.PlaySE();
			}
		});
	}

	private void SwipeScreen(float swipeX)
	{
		ESwipeDir eSwipeDir = ESwipeDir.None;
		if (swipeX > 0f)
		{
			eSwipeDir = ESwipeDir.Left;
		}
		else if (swipeX < 0f)
		{
			eSwipeDir = ESwipeDir.Right;
		}
		if (eSwipeDir != ESwipeDir.None)
		{
			Singleton<SignalManager>.Get().Find<Signal_World__SwitchSchema>()?.Invoke(eSwipeDir);
		}
	}

	private void AutoMediate(bool enable)
	{
		if (MonoSingleton<SceneImageMgr>.Valid())
		{
			if (enable)
			{
				MonoSingleton<SceneImageMgr>.Get().StartAutoMediate();
			}
			else
			{
				MonoSingleton<SceneImageMgr>.Get().StopAutoMediate();
			}
		}
	}

	private void CallBack_SwipeEnd()
	{
		swipping = false;
		DoSwipe(0f, 0f);
	}
}
