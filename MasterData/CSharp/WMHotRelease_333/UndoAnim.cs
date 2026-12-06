using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UndoAnim : HotBehaviour
{
	public float duration = 1f;

	public RawImage target;

	public GameObject content;

	private bool _showContent;

	private WMTimer _safeTimer;

	private CallbackVoid _finishCallback;

	public static UndoAnim Inst
	{
		[CompilerGenerated]
		get
		{
			return BattleUI.inst.undoAnim;
		}
	}

	public static UndoAnim Show()
	{
		UndoAnim undoAnim = LogicUtils.AddChild<UndoAnim>(UIRootCtrl.inst.canvas_top.transform, "ScenePrefabs/Battle/Others/UndoAnim.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(undoAnim.transform);
		undoAnim.Init();
		return undoAnim;
	}

	private void Init()
	{
		_showContent = true;
		HideContent();
	}

	public void OnUndo(CallbackVoid finishCallback)
	{
		GameAudioManger.Inst.PlayAudioByName("skill_backtracking_n_Play");
		_finishCallback = finishCallback;
		WMTimer.Cancel(_safeTimer);
		_safeTimer = WMTimer.Delay(duration * 2f, () =>
		{
			DoDrabFinishCallBack();
			HideContent();
		});
		GrabEndOfFrame(FinishGrab);
	}

	private void HideContent()
	{
		if (_showContent)
		{
			_showContent = false;
			content.SetActive(value: false);
		}
	}

	private void ShowContent()
	{
		if (!_showContent)
		{
			_showContent = true;
			content.SetActive(value: true);
		}
	}

	private void GrabEndOfFrame(Action<RenderTexture> callback)
	{
		StartCoroutine(DoGrabEndOfFrame(callback));
	}

	private void FinishGrab(RenderTexture rt)
	{
		target.texture = rt;
		WMRenderTextureDepositor.Deposit(target, rt);
		ShowContent();
		DoDrabFinishCallBack();
		WMTimer.Delay(duration, () =>
		{
			HideContent();
		});
	}

	private IEnumerator DoGrabEndOfFrame(Action<RenderTexture> callback)
	{
		UIRootCtrl.inst.clickPointer.RecycleAll();
		yield return new WaitForEndOfFrame();
		callback(TakeScreenshotAndBlur());
	}

	private RenderTexture TakeScreenshotAndBlur()
	{
		int width = Screen.width;
		int height = Screen.height;
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
		texture2D.Apply();
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0);
		temporary.filterMode = FilterMode.Bilinear;
		Graphics.Blit(texture2D, temporary);
		UnityEngine.Object.Destroy(texture2D);
		return temporary;
	}

	private void DoDrabFinishCallBack()
	{
		if (_finishCallback != null)
		{
			_finishCallback();
		}
		_finishCallback = null;
	}
}
