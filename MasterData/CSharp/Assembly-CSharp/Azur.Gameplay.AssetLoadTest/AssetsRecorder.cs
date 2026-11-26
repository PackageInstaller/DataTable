using System.Collections.Generic;
using System.Text;

namespace Azur.Gameplay.AssetLoadTest;

public class AssetsRecorder
{
	private AssetsWrapper m_AssetsWrapper;

	private List<LoadTestConst.SingleData> m_LoadCostRecord = new List<LoadTestConst.SingleData>();

	public LoadTestConst.SingleData LastData
	{
		get
		{
			if (m_LoadCostRecord.Count != 0)
			{
				return m_LoadCostRecord.get_Item(m_LoadCostRecord.Count - 1);
			}
			return default;
		}
	}

	public void Init(AssetsWrapper assetsWrapper)
	{
		m_AssetsWrapper = assetsWrapper;
		m_LoadCostRecord.Clear();
	}

	public void RecordOne(LoadTestConst.SingleData data)
	{
		m_LoadCostRecord.Add(data);
	}

	public void Clear()
	{
		m_LoadCostRecord.Clear();
	}

	public static string GetHeader()
	{
		return "资源路径,资源种类,文件大小 (bytes),平均时长 (ms),最小时长,最大时长,实例化平均时长,实例化最小时长,实例化最大时长,加载成功率";
	}

	public string ToCsv()
	{
		if (m_AssetsWrapper == null || m_LoadCostRecord.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(CsvExporter.EscapeCsvField(m_AssetsWrapper.AssetPath));
		stringBuilder.Append(",");
		stringBuilder.Append(m_AssetsWrapper.ResourceType);
		stringBuilder.Append(",");
		stringBuilder.Append(LoadTestUtil.GetFileSize(m_AssetsWrapper.AssetPath).ToString());
		stringBuilder.Append(",");
		float max = 0f;
		float min = 0f;
		float avg = 0f;
		GetCost(ref max, ref min, ref avg);
		stringBuilder.Append((avg * 1000f).ToString("F1"));
		stringBuilder.Append(",");
		stringBuilder.Append((min * 1000f).ToString("F1"));
		stringBuilder.Append(",");
		stringBuilder.Append((max * 1000f).ToString("F1"));
		stringBuilder.Append(",");
		float max2 = 0f;
		float min2 = 0f;
		float avg2 = 0f;
		GetCostInstantiate(ref max2, ref min2, ref avg2);
		stringBuilder.Append((avg2 * 1000f).ToString("F1"));
		stringBuilder.Append(",");
		stringBuilder.Append((min2 * 1000f).ToString("F1"));
		stringBuilder.Append(",");
		stringBuilder.Append((max2 * 1000f).ToString("F1"));
		stringBuilder.Append(",");
		stringBuilder.Append(GetSuccessRate());
		stringBuilder.Append(",");
		return stringBuilder.ToString();
	}

	private void GetCost(ref float max, ref float min, ref float avg)
	{
		int num = 0;
		float num2 = -1f;
		float num3 = float.MaxValue;
		float num4 = 0f;
		foreach (LoadTestConst.SingleData item in m_LoadCostRecord)
		{
			if (item.scucess)
			{
				if (item.cost > num2)
				{
					num2 = item.cost;
				}
				if (item.cost < num3)
				{
					num3 = item.cost;
				}
				num4 += item.cost;
				num++;
			}
		}
		if (num > 0)
		{
			max = num2;
			min = num3;
			avg = num4 / (float)num;
		}
	}

	private void GetCostInstantiate(ref float max, ref float min, ref float avg)
	{
		int num = 0;
		float num2 = -1f;
		float num3 = float.MaxValue;
		float num4 = 0f;
		foreach (LoadTestConst.SingleData item in m_LoadCostRecord)
		{
			if (item.scucess)
			{
				if (item.instantialCost > num2)
				{
					num2 = item.instantialCost;
				}
				if (item.instantialCost < num3)
				{
					num3 = item.instantialCost;
				}
				num4 += item.instantialCost;
				num++;
			}
		}
		if (num > 0)
		{
			max = num2;
			min = num3;
			avg = num4 / (float)num;
		}
	}

	private float GetSuccessRate()
	{
		if (m_LoadCostRecord.Count == 0)
		{
			return 0f;
		}
		int num = 0;
		foreach (LoadTestConst.SingleData item in m_LoadCostRecord)
		{
			if (item.scucess)
			{
				num++;
			}
		}
		return (float)num / (float)m_LoadCostRecord.Count * 100f;
	}
}
