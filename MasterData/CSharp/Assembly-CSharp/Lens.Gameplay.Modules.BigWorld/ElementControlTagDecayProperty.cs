using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementControlTagDecayProperty : BaseProperty
{
	public struct ElementControlTagRecorder
	{
		public int tag;

		public int elementId;

		public float startTime;

		public float endTime;
	}

	public Dictionary<int, List<ElementControlTagRecorder>> tagRecoders = new Dictionary<int, List<ElementControlTagRecorder>>();

	private static float configDecayTime = -1f;

	private static List<float> configDecayPercentList = null;

	public override void Initialize(AliveData data)
	{
		base.Initialize(data);
		if (configDecayTime == -1f)
		{
			configDecayTime = TDGameTable.QueryInt(ConstType.Diminishing_Returns_Time);
		}
		if (configDecayPercentList != null)
		{
			return;
		}
		configDecayPercentList = new List<float>();
		string[] array = TDGameTable.QueryString(ConstType.Diminishing_Returns, "10000|5000|0").Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				configDecayPercentList.Add((float)result * 0.0001f);
			}
		}
	}

	public void TagRecorder(int tag, float startTime, int elementId)
	{
		ReCheckClearDecayList(tag, startTime);
		ElementControlTagRecorder item = new ElementControlTagRecorder
		{
			elementId = elementId,
			tag = tag,
			startTime = startTime,
			endTime = startTime + (float)GetConfigDecayTime()
		};
		if (tagRecoders.TryGetValue(tag, out var value))
		{
			value.Add(item);
			return;
		}
		tagRecoders.Add(tag, new List<ElementControlTagRecorder>());
		tagRecoders.get_Item(tag).Add(item);
	}

	public int GetConfigDecayTime()
	{
		return (int)configDecayTime;
	}

	public List<float> GetConfigDecayPercent()
	{
		if (configDecayPercentList != null)
		{
			return configDecayPercentList;
		}
		return null;
	}

	public float GetDecayPercent(int index)
	{
		List<float> configDecayPercent = GetConfigDecayPercent();
		if (index >= configDecayPercent.Count)
		{
			index = configDecayPercent.Count - 1;
		}
		return configDecayPercent.get_Item(index);
	}

	public int GetDecayCount(int tag)
	{
		if (tagRecoders.TryGetValue(tag, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public void ReCheckClearDecayList(int tag, float nowTime)
	{
		if (!tagRecoders.TryGetValue(tag, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).endTime < nowTime)
			{
				tagRecoders.Clear();
				break;
			}
		}
	}

	public override void OnReset()
	{
		if (tagRecoders != null)
		{
			foreach (List<ElementControlTagRecorder> value in tagRecoders.Values)
			{
				value.Clear();
			}
			tagRecoders.Clear();
		}
		base.OnReset();
	}
}
