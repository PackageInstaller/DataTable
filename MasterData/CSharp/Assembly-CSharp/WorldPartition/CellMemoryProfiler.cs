using System;
using System.Collections.Generic;

namespace WorldPartition;

public class CellMemoryProfiler
{
	private CellManager cellManager;

	private RuntimeDataProvider runtimeDataProvider;

	private List<ICellModuleRuntime> modules = new List<ICellModuleRuntime>();

	private List<CellModuleMemoryReport> reusableReportList = new List<CellModuleMemoryReport>();

	private CellMemorySnapshot[] reusableSnapshotArray;

	public void Initialize(CellManager cellManager, RuntimeDataProvider runtimeDataProvider)
	{
		this.cellManager = cellManager;
		this.runtimeDataProvider = runtimeDataProvider;
		reusableSnapshotArray = null;
	}

	public void RegisterModule(ICellModuleRuntime module)
	{
		if (!modules.Contains(module))
		{
			modules.Add(module);
		}
	}

	public CellMemorySnapshot GetCellMemorySnapshot(int cellIndex)
	{
		reusableReportList.Clear();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		for (int i = 0; i < modules.Count; i++)
		{
			CellModuleMemoryReport cellMemoryReport = modules.get_Item(i).GetCellMemoryReport(cellIndex);
			if (cellMemoryReport.ModuleName != null || cellMemoryReport.TotalBytes > 0)
			{
				reusableReportList.Add(cellMemoryReport);
				num += cellMemoryReport.BakeDataBytes;
				num2 += cellMemoryReport.UnityObjectBytes;
				num3 += cellMemoryReport.RuntimeOverheadBytes;
			}
		}
		CellModuleMemoryReport[] moduleReports = ((reusableReportList.Count > 0) ? reusableReportList.ToArray() : Array.Empty<CellModuleMemoryReport>());
		return new CellMemorySnapshot
		{
			CellIndex = cellIndex,
			ModuleReports = moduleReports,
			TotalBakeDataBytes = num,
			TotalUnityObjectBytes = num2,
			TotalRuntimeOverheadBytes = num3
		};
	}

	public CellMemorySnapshot[] GetAllCellMemorySnapshots()
	{
		if (cellManager == null || runtimeDataProvider == null)
		{
			return Array.Empty<CellMemorySnapshot>();
		}
		int count = runtimeDataProvider.Cell.Count;
		if (reusableSnapshotArray == null || reusableSnapshotArray.Length != count)
		{
			reusableSnapshotArray = new CellMemorySnapshot[count];
		}
		for (int i = 0; i < count; i++)
		{
			reusableSnapshotArray[i] = GetCellMemorySnapshot(i);
		}
		return reusableSnapshotArray;
	}

	public long GetTotalMemoryUsage()
	{
		if (runtimeDataProvider == null)
		{
			return 0L;
		}
		long num = 0L;
		int count = runtimeDataProvider.Cell.Count;
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < modules.Count; j++)
			{
				num += modules.get_Item(j).GetCellMemoryReport(i).TotalBytes;
			}
		}
		return num;
	}
}
