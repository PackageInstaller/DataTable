using System;

namespace Azur.Gameplay.Task;

public class CellTaskDetailData
{
	public int index = -1;

	public bool active_go = true;

	public bool activeDetails = true;

	public bool hideDetailsParent;

	public string taskDetails = string.Empty;

	public string taskTrace = string.Empty;

	public int jumpId = -1;

	public string traceLimit = string.Empty;

	public bool taskBtnObj;

	public bool isNoTaskPlaceholder;

	public bool activeTraceLimit;

	public bool isSecondary;

	public bool activeWaitBar;

	public Action refreshParentSizeCb;
}
