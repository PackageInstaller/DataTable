using System;

namespace Lens.Gameplay.UI.Avatar;

public class AvatarCaptureConfig
{
	public bool isPreset;

	public bool captureAll;

	public bool uploadCDN;

	public Action onCaptureComplete;

	public Action<CaptureResult> onUploadComplete;

	public Action<string> onCaptureFail;
}
