using Azur.Gameplay;
using RenderHeads.Media.AVProMovieCapture;

namespace Lens.Gameplay.Tools.VisualizeDebugTool.Utility;

public static class CaptureUtility
{
	public static readonly string KeyName = "manjuu_camera_capture_UI_setData_0";

	public static CaptureUISetData captureUISetData;

	public static void AudioSourceControl(AudioCaptureSource sourceType, int index, bool close)
	{
		if (sourceType != AudioCaptureSource.Wwise)
		{
			return;
		}
		switch (index)
		{
		case 0:
			if (close)
			{
				GameAudioManager.SetCategoryVolumeBgm(0L);
			}
			else
			{
				GameAudioManager.SetCategoryVolumeBgm(100L);
			}
			break;
		case 1:
			if (close)
			{
				GameAudioManager.SetCategoryVolume("RTPC_System_Volume_SFX", 0L);
			}
			else
			{
				GameAudioManager.SetCategoryVolume("RTPC_System_Volume_SFX", 100L);
			}
			break;
		case 2:
			if (close)
			{
				GameAudioManager.SetCategoryVolumeVoice(0L);
			}
			else
			{
				GameAudioManager.SetCategoryVolumeVoice(100L);
			}
			break;
		}
	}
}
