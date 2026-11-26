using System;
using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class ModuleCustomRegionColorOptions
{
	public List<string> mapRegion2ColorStr = new List<string>();

	public List<string> mapRightEyeRegion2ColorStr = new List<string>();

	public List<string> mapRegion2TitleStr = new List<string>();

	public int curRegion = -1;

	public bool isEye;

	public bool isSync;

	public bool isRightEye;

	public Action<int, string> OnColorChanged;

	public Action SaveCallback;

	public Action CancelCallback;

	public Action<bool> OnSyncEyeToggle;

	public Action<bool> OnRightEyeToggle;

	public ModuleCustomRegionColorOptions(List<string> mapRegion2ColorStr, List<string> mapRegion2TitleStr, int curRegion, Action<int, string> OnColorChanged, Action SaveCallback, Action CancelCallback)
	{
		this.mapRegion2ColorStr = mapRegion2ColorStr;
		this.mapRegion2TitleStr = mapRegion2TitleStr;
		this.curRegion = curRegion;
		this.OnColorChanged = OnColorChanged;
		this.SaveCallback = SaveCallback;
		this.CancelCallback = CancelCallback;
	}

	public void SetEyeConfig(bool isEye, bool isSync, bool isRightEye, List<string> mapRightEyeRegion2ColorStr, Action<bool> OnSyncEyeToggle = null, Action<bool> OnRightEyeToggle = null)
	{
		this.isEye = isEye;
		this.isSync = isSync;
		this.isRightEye = isRightEye;
		this.mapRightEyeRegion2ColorStr = mapRightEyeRegion2ColorStr;
		this.OnSyncEyeToggle = OnSyncEyeToggle;
		this.OnRightEyeToggle = OnRightEyeToggle;
	}
}
