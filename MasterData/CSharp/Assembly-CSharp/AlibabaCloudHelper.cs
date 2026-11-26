using System;
using System.Text;
using System.Threading.Tasks;
using AlibabaCloud.OpenApiClient.Models;
using AlibabaCloud.SDK.Csas20230120;
using AlibabaCloud.SDK.Csas20230120.Models;
using AlibabaCloud.TeaUtil.Models;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Networking;

public class AlibabaCloudHelper
{
	private static Client CreateClient()
	{
		return new Client(new Config
		{
			AccessKeyId = InfoManager.WaterMaskAccessKeyId,
			AccessKeySecret = InfoManager.WaterMaskAccessKeySecret,
			Endpoint = InfoManager.WaterMaskUrl
		});
	}

	public static void LoadWaterMask(string wmInfoUint, string wmInfoBytesB64, Action<bool, string> result, int opacity = 4, string wmType = "PureAppInvisible", int wmInfoSize = 32, int scale = 1, int width = 320, int height = 320, int count = 32)
	{
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			result?.Invoke(arg1: true, string.Empty);
			return;
		}
		if (string.IsNullOrEmpty(InfoManager.WaterMaskAccessKeyId) || string.IsNullOrEmpty(InfoManager.WaterMaskAccessKeySecret) || string.IsNullOrEmpty(InfoManager.WaterMaskUrl))
		{
			result?.Invoke(arg1: true, string.Empty);
			MJLog.LogError("WaterMaskUrl or WaterMaskAccessKeyId or WaterMaskAccessKeySecret is null");
			return;
		}
		if (!string.IsNullOrEmpty(wmInfoBytesB64))
		{
			wmInfoBytesB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(wmInfoBytesB64));
		}
		CreateWmBaseImage(wmInfoUint, wmInfoBytesB64, (int code, string textureUrl) =>
		{
			if (code == 200)
			{
				LoadTexture(textureUrl, (Texture2D texture2D) =>
				{
					SetTexture(texture2D, count);
					result?.Invoke(arg1: true, code.ToString());
				}, (string error) =>
				{
					MJLog.LogError("LoadTexture:{0} url:{1}", error, textureUrl);
					result?.Invoke(arg1: false, code.ToString());
				}).Forget();
			}
			else
			{
				MJLog.LogError("CreateWmBaseImage:{0}", code);
				if (Application.isEditor)
				{
					result?.Invoke(arg1: true, code.ToString());
				}
				else
				{
					result?.Invoke(arg1: false, code.ToString());
				}
			}
		}, opacity, wmType, wmInfoSize, scale, width, height).Forget();
	}

	private static async UniTaskVoid CreateWmBaseImage(string wmInfoUint, string wmInfoBytesB64, Action<int, string> callBack, int opacity, string wmType, int wmInfoSize, int scale, int width, int height)
	{
		Task<CreateWmBaseImageResponse> createWmBaseImageResponse;
		int arg;
		try
		{
			Client client = CreateClient();
			CreateWmBaseImageRequest request = new CreateWmBaseImageRequest
			{
				WmType = wmType,
				WmInfoSize = wmInfoSize,
				WmInfoUint = wmInfoUint,
				WmInfoBytesB64 = wmInfoBytesB64,
				Scale = scale,
				Width = width,
				Height = height,
				Opacity = opacity
			};
			RuntimeOptions runtime = new RuntimeOptions();
			createWmBaseImageResponse = client.CreateWmBaseImageWithOptionsAsync(request, runtime);
			await createWmBaseImageResponse;
			arg = createWmBaseImageResponse.Result.StatusCode ?? (-1);
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
			callBack?.Invoke(-1, null);
			return;
		}
		callBack?.Invoke(arg, createWmBaseImageResponse.Result.Body.Data.ImageUrl);
	}

	private static async UniTaskVoid LoadTexture(string url, Action<Texture2D> successAction, Action<string> failedAction)
	{
		Texture2D texture = null;
		try
		{
			UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
			request.downloadHandler = new DownloadHandlerTexture(readable: false);
			await request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				failedAction?.Invoke(request.error);
			}
			else
			{
				texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
				texture.name = "watermask";
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
			failedAction?.Invoke(ex.Message);
			return;
		}
		if (texture != null)
		{
			successAction?.Invoke(texture);
		}
		else
		{
			failedAction?.Invoke("Texture is null");
		}
	}

	public static void SetTexture(Texture2D texture2D, int count)
	{
		LRawImage waterMarkMask = UIManager.recorder.waterMarkMask;
		if (waterMarkMask != null)
		{
			waterMarkMask.texture = texture2D;
			waterMarkMask.uvRect = new Rect(1f, 1f, count, count);
			int width = texture2D.width;
			int height = texture2D.height;
			RectTransform rectTransform = waterMarkMask.rectTransform;
			rectTransform.anchorMin = Vector2.one / 2f;
			rectTransform.anchorMax = Vector2.one / 2f;
			rectTransform.sizeDelta = new Vector2(width * count, height * count);
		}
	}

	public static void ClearWaterMark()
	{
		LRawImage waterMarkMask = UIManager.recorder.waterMarkMask;
		if (waterMarkMask != null)
		{
			waterMarkMask.texture = null;
			Texture texture = waterMarkMask.texture;
			if (texture != null)
			{
				UnityEngine.Object.Destroy(texture);
			}
		}
	}
}
