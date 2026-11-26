using System;
using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class PageReportParams : CommonTipParams
{
	public EComplainType ReportType { get; set; }

	public Action CancelCallback { get; set; }

	public Action CloseCallback { get; set; }

	public string ReportText { get; set; }

	public string ReportReason { get; set; }

	public string SpecialData { get; set; }

	public uint ReportEntryId { get; set; }

	public List<uint> PlayerIds { get; private set; } = new List<uint>();

	public List<string> ReportObjects { get; private set; } = new List<string>();

	public List<ulong> KiboGuids { get; private set; } = new List<ulong>();

	public override void OnReset()
	{
		base.OnReset();
		ReportType = (EComplainType)0;
		CancelCallback = null;
		CloseCallback = null;
		ReportText = string.Empty;
		ReportReason = string.Empty;
		SpecialData = string.Empty;
		ReportEntryId = 0u;
		PlayerIds.Clear();
		ReportObjects.Clear();
		KiboGuids.Clear();
	}
}
