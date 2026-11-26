using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay;

public class PageOpenRecord : Dictionary<string, double>
{
	public string PageName { get; set; }

	public double TAllStart { get; set; } = -1.0;

	public double TNewPageStart { get; set; } = -1.0;

	public double TCheckStart { get; set; } = -1.0;

	public double TCheckEnd { get; set; } = -1.0;

	public double TNewPageEnd { get; set; } = -1.0;

	public double TPreOpenStart { get; set; } = -1.0;

	public double TPreOpenEnd { get; set; } = -1.0;

	public double TCloseAnimStart { get; set; } = -1.0;

	public double TCloseAnimEnd { get; set; } = -1.0;

	public double TOpenAnimStart { get; set; } = -1.0;

	public double TOpenAnimEnd { get; set; } = -1.0;

	public double TDoOpenStart { get; set; } = -1.0;

	public double TDoOpenEnd { get; set; } = -1.0;

	public double TAllEnd { get; set; } = -1.0;

	public PageOpenRecord(string pageName = null)
	{
		PageName = pageName;
	}

	public void Reset()
	{
		TAllStart = -1.0;
		TNewPageStart = -1.0;
		TCheckStart = -1.0;
		TCheckEnd = -1.0;
		TNewPageEnd = -1.0;
		TPreOpenStart = -1.0;
		TPreOpenEnd = -1.0;
		TCloseAnimStart = -1.0;
		TCloseAnimEnd = -1.0;
		TOpenAnimStart = -1.0;
		TOpenAnimEnd = -1.0;
		TDoOpenStart = -1.0;
		TDoOpenEnd = -1.0;
		TAllEnd = -1.0;
	}

	public void Mark(string markerName)
	{
		base.set_Item(markerName, (double)Time.realtimeSinceStartup);
	}
}
