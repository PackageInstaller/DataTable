using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI.Util;

public static class UIUtil
{
	public enum PhotoShareType
	{
		Default,
		ActivityShare
	}

	private struct CaptureActiveState
	{
		public GameObject gameObject;

		public bool activeSelf;
	}

	private const string UI_CAPTURE_CANVAS_PATH = "Program/UIScene/pre_UICaptureCanvas.prefab";

	private const string UI_CAPTURE_CAMERA_NAME = "UICaptureCamera";

	private const string PAGE_PHOTO_PREVIEW = "pagePhotoPreview";

	private const string PAGE_PHOTO_PREVIEW_FULL = "pagePhotoPreviewFull";

	private const string SFX_PHOTOGRAPH_TAKE = "Play_SFX_System_UI_Photograph_Take";

	private const string ACTIVITY_CAPTURE_COVER_NAME = "ActivityCaptureCover";

	private const float ACTIVITY_CAPTURE_COVER_TIMEOUT_SECONDS = 1f;

	public static void RefreshSelectionGroupMaskOffset(LAdaptiveSelectionGroup selectionGroup, LAdaptiveSelectionItem selectionItem, float maskWidth)
	{
		if (!(selectionGroup == null) && !(selectionItem == null) && !(maskWidth <= 0f))
		{
			float num = maskWidth * 0.5f;
			float num2 = selectionItem.CurrentWidth * 0.5f;
			float x = selectionItem.GetAnchoredPosition().x;
			float num3 = x - num2;
			float num4 = x + num2;
			if (num3 < 0f - num)
			{
				selectionGroup.SetExternalLayoutOffsetX(selectionGroup.ExternalLayoutOffsetX + (0f - num - num3));
			}
			else if (num4 > num)
			{
				selectionGroup.SetExternalLayoutOffsetX(selectionGroup.ExternalLayoutOffsetX + (num - num4));
			}
			else
			{
				selectionGroup.ResetExternalLayoutOffsetX();
			}
		}
	}

	public static Canvas FindRootCanvas(Transform transform)
	{
		Canvas canvas = null;
		Canvas[] componentsInParent = transform.GetComponentsInParent<Canvas>();
		if (componentsInParent.Length != 0)
		{
			for (int num = componentsInParent.Length - 1; num >= 0; num--)
			{
				if (componentsInParent[num].isRootCanvas)
				{
					canvas = componentsInParent[num];
					break;
				}
			}
			if (canvas == null && componentsInParent.Length != 0)
			{
				canvas = componentsInParent[0];
			}
		}
		_ = canvas == null;
		return canvas;
	}

	public static Vector2 GetCanvasViewSize(Canvas canvas, bool useScreenSize = false)
	{
		Vector2 result = new Vector2(Screen.width, Screen.height);
		if ((canvas == null) | useScreenSize)
		{
			return result;
		}
		if (canvas.renderMode == RenderMode.ScreenSpaceOverlay || canvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Vector2 renderingDisplaySize = canvas.renderingDisplaySize;
			float scaleFactor = canvas.scaleFactor;
			result = new Vector2(renderingDisplaySize.x / scaleFactor, renderingDisplaySize.y / scaleFactor);
		}
		else
		{
			RectTransform component = canvas.GetComponent<RectTransform>();
			if (component != null)
			{
				return component.rect.size;
			}
		}
		return result;
	}

	public static void CaptureAndOpenPhotoPreviewForActivity(int actId, int width, int height, List<GameObject> needHideGroups, Action beforeFormalCapture, Action onCaptureFinished)
	{
		RenderTextureFormat coverFormat = (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float) ? RenderTextureFormat.RGB111110Float : RenderTextureFormat.RGB565);
		RenderTexture coverRt = RTManager.GetBySize(width, height, "UIUtil.CaptureAndOpenPhotoPreviewForActivity_1", temp: true, 0, coverFormat);
		UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, coverRt, _capture3D: false, _linear: true, () =>
		{
			GameObject cover = CreateActivityCaptureCover(coverRt);
			bool coverRemoved = false;
			Action removeCover = () =>
			{
				if (!coverRemoved)
				{
					coverRemoved = true;
					if (cover != null)
					{
						cover.SetActive(value: false);
						UnityEngine.Object.Destroy(cover);
					}
					RTManager.Release(ref coverRt);
				}
			};
			RemoveActivityCaptureCoverAfterTimeout(removeCover).Forget();
			beforeFormalCapture?.Invoke();
			List<CaptureActiveState> activeStates = HideCaptureGroups(needHideGroups);
			SetTouchEffectEnabled(value: false);
			RenderTexture rt = RTManager.GetBySize(width, height, "UIUtil.CaptureAndOpenPhotoPreviewForActivity_2", temp: true, 0, coverFormat = RenderTextureFormat.Default);
			UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, rt, _capture3D: false, _linear: true, () =>
			{
				SetTouchEffectEnabled(value: true);
				RestoreCaptureGroups(activeStates);
				onCaptureFinished?.Invoke();
				RemoveActivityCaptureCoverAfterNextFrame(removeCover).Forget();
				AudioManager.Play("Play_SFX_System_UI_Photograph_Take");
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.Set("rt", rt);
				luaOptions.Set("ShareType", 1);
				luaOptions.Set("ShareActId", actId);
				UIManager.Open("pagePhotoPreviewFull", luaOptions);
			});
		});
	}

	private static List<CaptureActiveState> HideCaptureGroups(List<GameObject> groups)
	{
		List<CaptureActiveState> list = new List<CaptureActiveState>();
		if (groups == null)
		{
			return list;
		}
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		for (int i = 0; i < groups.Count; i++)
		{
			GameObject gameObject = groups.get_Item(i);
			if (!(gameObject == null) && hashSet.Add(gameObject))
			{
				list.Add(new CaptureActiveState
				{
					gameObject = gameObject,
					activeSelf = gameObject.activeSelf
				});
				gameObject.SetActive(value: false);
			}
		}
		return list;
	}

	private static void RestoreCaptureGroups(List<CaptureActiveState> states)
	{
		for (int num = states.Count - 1; num >= 0; num--)
		{
			CaptureActiveState captureActiveState = states.get_Item(num);
			if (captureActiveState.gameObject != null)
			{
				captureActiveState.gameObject.SetActive(captureActiveState.activeSelf);
			}
		}
	}

	private static GameObject CreateActivityCaptureCover(RenderTexture texture)
	{
		GameObject gameObject = new GameObject("ActivityCaptureCover", typeof(RectTransform), typeof(Canvas));
		Canvas component = gameObject.GetComponent<Canvas>();
		component.renderMode = RenderMode.ScreenSpaceOverlay;
		component.sortingOrder = 32767;
		GameObject gameObject2 = new GameObject("Image", typeof(RectTransform), typeof(RawImage));
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		RectTransform component2 = gameObject2.GetComponent<RectTransform>();
		component2.anchorMin = Vector2.zero;
		component2.anchorMax = Vector2.one;
		component2.offsetMin = Vector2.zero;
		component2.offsetMax = Vector2.zero;
		RawImage component3 = gameObject2.GetComponent<RawImage>();
		component3.texture = texture;
		component3.raycastTarget = false;
		return gameObject;
	}

	private static async UniTaskVoid RemoveActivityCaptureCoverAfterNextFrame(Action removeCover)
	{
		await UniTask.DelayFrame(1);
		removeCover?.Invoke();
	}

	private static async UniTaskVoid RemoveActivityCaptureCoverAfterTimeout(Action removeCover)
	{
		await UniTask.Delay(TimeSpan.FromSeconds(1.0), ignoreTimeScale: true);
		removeCover?.Invoke();
	}

	private static Transform FindCorrespondingNode(Transform sourceRoot, Transform target, Transform cloneRoot)
	{
		if (target == sourceRoot)
		{
			return cloneRoot;
		}
		List<int> list = new List<int>();
		Transform transform = target;
		while (transform != null && transform != sourceRoot)
		{
			list.Add(transform.GetSiblingIndex());
			transform = transform.parent;
		}
		if (transform != sourceRoot)
		{
			return null;
		}
		Transform transform2 = cloneRoot;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list.get_Item(num) >= transform2.childCount)
			{
				return null;
			}
			transform2 = transform2.GetChild(list.get_Item(num));
		}
		return transform2;
	}

	private static void SetTouchEffectEnabled(bool value)
	{
		FlymsgRoot flymsgRoot = UIManager.GetPage("flymsgRoot") as FlymsgRoot;
		if (flymsgRoot?.flymsgTouch != null)
		{
			flymsgRoot.flymsgTouch.touchEffectEnabled = value;
		}
	}

	public static void JumpToWebViewWithJumpKey(int jumpKey)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpKey);
		if (data.type == 3)
		{
			List<string> param = data.param;
			if (param.Count > 0)
			{
				OpenCommonWebView(param.get_Item(0));
			}
		}
	}

	public static void OpenCommonWebView(string url, bool isFreedom = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("title", TDWordsTable.GetValue("ui_common_openweb_title"));
		luaTable.Set("url", url);
		luaTable.Set("showLoading", value: true);
		if (isFreedom)
		{
			UIManager.Open("pageCommonWebFreedom", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		}
		else
		{
			UIManager.Open("pageCommonWeb", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		}
	}

	public static void CloseCurNameIntroducePage()
	{
		if (UIManager.GetPage("pageNameIntroduce") is PageNameIntroduce pageNameIntroduce)
		{
			pageNameIntroduce.ClosePageWithAllCellsOutAnim();
		}
	}

	public static bool OpenPageMountEditRoulette(EMountType mountType)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(101))
		{
			return false;
		}
		if (LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle"))
		{
			WorldAdapter.ShowFlyMsg(LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", 1018));
			return false;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("mountType", (int)mountType);
		UIManager.Open("pageMountEditRoulette", luaOptions);
		return true;
	}
}
