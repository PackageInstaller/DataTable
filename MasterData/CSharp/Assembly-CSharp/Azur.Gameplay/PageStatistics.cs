using System.Collections.Generic;

namespace Azur.Gameplay;

public class PageStatistics : Dictionary<string, double>
{
	public string PageName { get; set; }

	public int OpenCount { get; set; }

	public List<PageOpenRecord> OpenRecords { get; set; }

	public double DAll { get; set; }

	public double DAllPure { get; set; }

	public double DNewPage { get; set; }

	public double DNewPagePure { get; set; }

	public double DCheck { get; set; }

	public double DPreOpen { get; set; }

	public double DCloseAnim { get; set; }

	public double DOpenAnim { get; set; }

	public double DDoOpen { get; set; }

	public double AvgAllPure { get; set; }

	public double AvgNewPagePure { get; set; }

	public double AvgPreOpen { get; set; }

	public double AvgDoOpen { get; set; }

	public double MaxAllPure { get; set; }

	public PageStatistics(string pageName)
	{
		PageName = pageName;
		OpenCount = 0;
		OpenRecords = new List<PageOpenRecord>();
		DAll = 0.0;
		DAllPure = 0.0;
		DNewPage = 0.0;
		DNewPagePure = 0.0;
		DCheck = 0.0;
		DPreOpen = 0.0;
		DCloseAnim = 0.0;
		DOpenAnim = 0.0;
		DDoOpen = 0.0;
		AvgAllPure = 0.0;
		AvgNewPagePure = 0.0;
		AvgPreOpen = 0.0;
		AvgDoOpen = 0.0;
		MaxAllPure = 0.0;
	}

	public void AddRecord(PageOpenRecord record)
	{
		OpenRecords.Add(record);
		OpenCount++;
		Refresh(record);
	}

	private void Refresh(PageOpenRecord record)
	{
		double num = record.TAllEnd - record.TAllStart;
		double num2 = record.TNewPageEnd - record.TNewPageStart;
		double num3 = record.TCheckEnd - record.TCheckStart;
		double num4 = record.TPreOpenEnd - record.TPreOpenStart;
		double num5 = record.TCloseAnimEnd - record.TCloseAnimStart;
		double num6 = record.TOpenAnimEnd - record.TOpenAnimStart;
		double num7 = record.TDoOpenEnd - record.TDoOpenStart;
		double num8 = num - num3 - num5 - num6;
		DAll += num;
		DAllPure += num8;
		DNewPage += num2;
		DNewPagePure += num2 - num3;
		DCheck += num3;
		DPreOpen += num4;
		DCloseAnim += num5;
		DOpenAnim += num6;
		DDoOpen += num7;
		if (num8 * 1000.0 > MaxAllPure)
		{
			MaxAllPure = num8 * 1000.0;
		}
	}
}
