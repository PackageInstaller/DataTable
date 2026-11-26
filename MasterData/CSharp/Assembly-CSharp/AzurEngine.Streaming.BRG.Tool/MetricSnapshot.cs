using System.Text;

namespace AzurEngine.Streaming.BRG.Tool;

public struct MetricSnapshot
{
	public long setPassCalls;

	public long totalBatches;

	public long drawCalls;

	public long triangles;

	public long vertices;

	public long usedBuffersCount;

	public long usedBuffersBytes;

	public long shadowCasters;

	public static string[] MetricNames = new string[8] { "SetPass", "Batches", "DrawCalls", "Triangles", "Vertices", "UsedBufCnt", "UsedBufBytes", "ShadowCasters" };

	public long GetByIndex(int i)
	{
		return i switch
		{
			0 => setPassCalls, 
			1 => totalBatches, 
			2 => drawCalls, 
			3 => triangles, 
			4 => vertices, 
			5 => usedBuffersCount, 
			6 => usedBuffersBytes, 
			7 => shadowCasters, 
			_ => 0L, 
		};
	}

	public string ToJson()
	{
		return $"{{\"setPassCalls\":{setPassCalls},\"totalBatches\":{totalBatches}," + $"\"drawCalls\":{drawCalls},\"triangles\":{triangles},\"vertices\":{vertices}," + $"\"usedBuffersCount\":{usedBuffersCount},\"usedBuffersBytes\":{usedBuffersBytes}," + $"\"shadowCasters\":{shadowCasters}}}";
	}

	public static string DeltaToJson(MetricSnapshot prev, MetricSnapshot cur)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append('{');
		for (int i = 0; i < MetricNames.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			long num = cur.GetByIndex(i) - prev.GetByIndex(i);
			stringBuilder.Append($"\"{MetricNames[i]}\":{num}");
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	public static string PctToJson(MetricSnapshot baseline, MetricSnapshot prev, MetricSnapshot cur)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append("{\"base\":{");
		for (int i = 0; i < MetricNames.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			long byIndex = baseline.GetByIndex(i);
			long num = cur.GetByIndex(i) - prev.GetByIndex(i);
			float num2 = ((byIndex != 0L) ? ((float)num / (float)byIndex * 100f) : 0f);
			stringBuilder.Append($"\"{MetricNames[i]}\":{num2:F2}");
		}
		stringBuilder.Append("},\"prev\":{");
		for (int j = 0; j < MetricNames.Length; j++)
		{
			if (j > 0)
			{
				stringBuilder.Append(',');
			}
			long byIndex2 = prev.GetByIndex(j);
			long num3 = cur.GetByIndex(j) - prev.GetByIndex(j);
			float num4 = ((byIndex2 != 0L) ? ((float)num3 / (float)byIndex2 * 100f) : 0f);
			stringBuilder.Append($"\"{MetricNames[j]}\":{num4:F2}");
		}
		stringBuilder.Append("}}");
		return stringBuilder.ToString();
	}
}
