using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ShareScreenShotDialogCtrl : WMBaseDialog
{
	public RawImage Mask;

	public RawImage ScreenShotTex;

	public RectTransform LeftLine;

	public RectTransform RightLine;

	public RectTransform TopLine;

	public RectTransform BottomLine;

	public GameObject FacebookBtn;

	public GameObject DiscordBtn;

	private string _screenShotPath;

	public static ShareScreenShotDialogCtrl Show(string screenShotPath)
	{
		ShareScreenShotDialogCtrl shareScreenShotDialogCtrl = LogicUtils.AddChild<ShareScreenShotDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ShareScreenShot/ShareScreenShotDialog", -1, string.Empty);
		shareScreenShotDialogCtrl.Init(screenShotPath);
		return shareScreenShotDialogCtrl;
	}

	private void Init(string screenShotPath)
	{
		_screenShotPath = screenShotPath;
		FacebookBtn.SetActive(value: false);
		DiscordBtn.SetActive(value: false);
		EffectUtils.ShowBlurEffect(gameObject, Mask, () =>
		{
			StartCoroutine(LoadTexToRawImg(screenShotPath));
		});
	}

	private IEnumerator LoadTexToRawImg(string path)
	{
		UnityWebRequest request = UnityWebRequestTexture.GetTexture(path);
		yield return request.SendWebRequest();
		if (request.isHttpError || request.isNetworkError)
		{
			Debug.LogError("ShareScreenShotDialogCtrl.LoadTexToRawImg error: 读取截屏失败!");
			yield break;
		}
		Texture2D texture2D = DownloadHandlerTexture.GetContent(request);
		ScreenShotTex.texture = texture2D;
		ScreenShotTex.SetNativeSize();
		ScreenShotTex.enabled = true;
		float addHeight = TopLine.sizeDelta.y * 2f;
		float addWidth = LeftLine.sizeDelta.x * 2f;
		LeftLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)texture2D.height + addHeight);
		RightLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)texture2D.height + addHeight);
		TopLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)texture2D.height + addWidth);
		BottomLine.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)texture2D.height + addWidth);
	}

	private void OnClickFacebook()
	{
	}

	private void OnClickDiscord()
	{
	}

	private void OnClickSave()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1782"));
	}

	private void TryGetWeeklyShareRewards()
	{
		if (!LocalPlayer.inst.model.have_get_weekly_share_rewards)
		{
			RpcClient.inst.RpcWait("main.logic_player.on_get_weekly_share_rewards", null, (object rst) =>
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary.get_Item("resList") as List<object>)
				};
				CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
				LocalPlayer.inst.model.have_get_weekly_share_rewards = true;
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}
	}
}
