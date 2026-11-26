using System.Collections.Generic;
using Lens.Framework.UI;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;
using UnityEngine.UI;

public class MovieCapturePanel : MonoBehaviour, IPanelProvider
{
	[SerializeField]
	private LDropDown dropDown;

	[SerializeField]
	private List<BaseCaptureUI> panels;

	private void Start()
	{
		dropDown.options.Clear();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		list.Add(new Dropdown.OptionData("录制设置"));
		list.Add(new Dropdown.OptionData("相机设置"));
		list.Add(new Dropdown.OptionData("其他"));
		dropDown.AddOptions(list);
		dropDown.onValueChanged.AddListener(OnDropdownValueChanged);
	}

	private void OnEnable()
	{
		dropDown.value = 0;
		OnDropdownValueChanged(0);
	}

	public void OnDropdownValueChanged(int value)
	{
		foreach (BaseCaptureUI panel in panels)
		{
			panel.Close();
		}
		panels.get_Item(value).Open();
	}

	public void OnPlaneOpen()
	{
	}

	public void OnPlaneClose()
	{
		foreach (BaseCaptureUI panel in panels)
		{
			panel?.Close();
		}
		CameraSetUtility.Reset();
	}

	public void OnUpdate()
	{
	}

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}
}
