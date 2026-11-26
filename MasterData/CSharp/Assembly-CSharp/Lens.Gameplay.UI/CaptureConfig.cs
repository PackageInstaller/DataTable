using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CaptureConfig
{
	public bool isPreset;

	public bool captureAll;

	public bool uploadCDN;

	public bool uploadPreset;

	public bool uploadPlayerData;

	public bool needClosePage;

	public Action<Texture2D, string> onCaptureSucceded;

	public Action<Texture2D, string> onFail;

	public int presetId;

	public Action<int, string> onUploaded;

	public CaptureConfig(bool isPreset, bool captureAll, bool uploadCDN, bool uploadPreset, bool uploadPlayerData, bool needClosePage, Action<Texture2D, string> onSuccess, Action<Texture2D, string> onFail, int presetId = 0, Action<int, string> onUploaded = null)
	{
		this.isPreset = isPreset;
		this.captureAll = captureAll;
		this.uploadCDN = uploadCDN;
		this.uploadPreset = uploadPreset;
		this.uploadPlayerData = uploadPlayerData;
		this.needClosePage = needClosePage;
		onCaptureSucceded = onSuccess;
		this.onFail = onFail;
		this.presetId = presetId;
		this.onUploaded = onUploaded;
	}
}
