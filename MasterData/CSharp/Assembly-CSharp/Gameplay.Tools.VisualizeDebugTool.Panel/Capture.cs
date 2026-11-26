using System.IO;
using RenderHeads.Media.AVProMovieCapture;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class Capture : MonoBehaviour
{
	public enum OutputPath
	{
		RelativeToProject,
		RelativeToAssets,
		RelativeToStreamingAssets,
		RelativeToPeristentData,
		Absolute,
		RelativeToDesktop
	}

	[SerializeField]
	private CaptureGUI cameraCaptureUI;

	[SerializeField]
	private CaptureGUI screenCaptureUI;

	public Dropdown.OptionData optionData;

	public CaptureGUI captureUI { get; private set; }

	public CameraSelector cameraSelector { get; private set; }

	private string c_videoOutFolder => GetFolder(OutputPath.RelativeToProject, "Captures");

	private void Start()
	{
		cameraCaptureUI.MovieCapture.OutputFolderPath = c_videoOutFolder;
		screenCaptureUI.MovieCapture.OutputFolderPath = c_videoOutFolder;
	}

	public void SetCaptureUI(int index, float offset)
	{
		if ((bool)captureUI)
		{
			captureUI.ShowUI = false;
		}
		cameraSelector = null;
		switch (index)
		{
		case 0:
			captureUI = screenCaptureUI;
			cameraCaptureUI.transform.parent.gameObject.SetActive(value: false);
			screenCaptureUI.transform.parent.gameObject.SetActive(value: true);
			break;
		case 1:
			captureUI = cameraCaptureUI;
			cameraSelector = (captureUI.MovieCapture as CaptureFromCamera)?.CameraSelector;
			if ((bool)cameraSelector)
			{
				cameraSelector.SelectBy = CameraSelector.SelectByMode.Tag;
				cameraSelector.SelectTag = "MainCamera";
			}
			cameraCaptureUI.transform.parent.gameObject.SetActive(value: true);
			screenCaptureUI.transform.parent.gameObject.SetActive(value: false);
			break;
		}
		captureUI.ShowUI = false;
	}

	public void ShowCapture(bool show)
	{
		cameraCaptureUI.gameObject.SetActive(show);
		screenCaptureUI.gameObject.SetActive(show);
	}

	private string GetFolder(OutputPath outputPathType, string path)
	{
		string path2 = string.Empty;
		switch (outputPathType)
		{
		case OutputPath.RelativeToProject:
			path2 = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
			break;
		case OutputPath.RelativeToAssets:
			path2 = Path.GetFullPath(Application.dataPath);
			break;
		case OutputPath.RelativeToStreamingAssets:
			path2 = Path.GetFullPath(Application.streamingAssetsPath);
			break;
		case OutputPath.RelativeToPeristentData:
			path2 = Path.GetFullPath(Application.persistentDataPath);
			break;
		}
		return Path.Combine(path2, path);
	}
}
