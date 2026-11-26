using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI.Util;

public static class GachaUtil
{
	private const string PAGE_PHOTO_PREVIEW = "pagePhotoPreview";

	private const string SFX_PHOTOGRAPH_TAKE = "Play_SFX_System_UI_Photograph_Take";

	public static void CaptureAndOpenPhotoPreviewForGacha(int gacha_id, int width, int height, List<GameObject> hideObjs, Action onCaptureFinished = null)
	{
		bool isBottomGamepadCutsShown = UIManager.IsPageShowed("pageBottomGamepadCuts");
		if (isBottomGamepadCutsShown)
		{
			UIManager.ShowOrHide("pageBottomGamepadCuts", showOrHide: false);
		}
		if (hideObjs != null && hideObjs.Count > 0)
		{
			foreach (GameObject hideObj in hideObjs)
			{
				if (hideObj != null)
				{
					hideObj.SetActive(value: false);
				}
			}
		}
		SetTouchEffectEnabled(value: false);
		RenderTexture rt = RTManager.GetBySize(width, height, "GachaUtil.CaptureAndOpenPhotoPreviewForGacha", temp: true, 0);
		UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, rt, _capture3D: false, _linear: true, () =>
		{
			SetTouchEffectEnabled(value: true);
			if (InputManager.IsEnableGamePad & isBottomGamepadCutsShown)
			{
				UIManager.ShowOrHide("pageBottomGamepadCuts", showOrHide: true);
			}
			AudioManager.Play("Play_SFX_System_UI_Photograph_Take");
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("rt", rt);
			luaOptions.Set("ShareType", 2);
			luaOptions.Set("ShareGachaId", gacha_id);
			bool isRestored = false;
			Action restoreHideObjs = () =>
			{
				if (!isRestored)
				{
					isRestored = true;
					if (hideObjs != null && hideObjs.Count > 0)
					{
						foreach (GameObject hideObj2 in hideObjs)
						{
							if (hideObj2 != null)
							{
								hideObj2.SetActive(value: true);
							}
						}
					}
					onCaptureFinished?.Invoke();
					if (InputManager.IsEnableGamePad & isBottomGamepadCutsShown)
					{
						UIManager.ShowOrHide("pageBottomGamepadCuts", showOrHide: true);
					}
				}
			};
			UIManager.Open("pagePhotoPreview", luaOptions, (bool success) =>
			{
				if (!success)
				{
					restoreHideObjs();
				}
				else
				{
					IEventDispatcher<EUIStatus>.Listener onPageClosed = null;
					onPageClosed = (EUIStatus _, VarList args) =>
					{
						if (!(args.GetString(0) != "pagePhotoPreview"))
						{
							UIManager.UnregisterEvent(EUIStatus.Closed, onPageClosed);
							restoreHideObjs();
						}
					};
					UIManager.RegisterEvent(EUIStatus.Closed, onPageClosed);
				}
			}, ignoreQueue: true);
		});
	}

	private static void SetTouchEffectEnabled(bool value)
	{
		FlymsgRoot flymsgRoot = UIManager.GetPage("flymsgRoot") as FlymsgRoot;
		if (flymsgRoot?.flymsgTouch != null)
		{
			flymsgRoot.flymsgTouch.touchEffectEnabled = value;
		}
	}
}
