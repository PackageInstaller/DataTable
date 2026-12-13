using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarCrystalInfo
{
	public Dictionary<int, int> StarCrystalSlot = new Dictionary<int, int>();

	public Dictionary<int, int> StarCrystalSlotRandomResult = new Dictionary<int, int>();

	public Dictionary<int, int> StarCrystalSparkleStep = new Dictionary<int, int>();

	public Dictionary<int, CharacterStarCrystalCondenseLog> StarCrystalCondenseLogs = new Dictionary<int, CharacterStarCrystalCondenseLog>();

	public CharacterStarCrystalInfo()
	{
	}

	public CharacterStarCrystalInfo(int _1)
	{
		foreach (int item in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(_1))
		{
			StarCrystalSlot.set_Item(item, 0);
			StarCrystalSlotRandomResult.set_Item(item, 0);
			StarCrystalCondenseLogs.set_Item(item, new CharacterStarCrystalCondenseLog());
		}
		foreach (StarCrystalSlotType item2 in ConfigDataLoader.Instance.GetStarCrystalSlotTypeListByCharId(_1))
		{
			StarCrystalSparkleStep.set_Item((int)item2, 0);
		}
	}

	public CharacterStarCrystalInfo _0024aGb()
	{
		CharacterStarCrystalInfo characterStarCrystalInfo = new CharacterStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in StarCrystalSlot)
		{
			characterStarCrystalInfo.StarCrystalSlot.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, int> item2 in StarCrystalSlotRandomResult)
		{
			characterStarCrystalInfo.StarCrystalSlotRandomResult.set_Item(item2.Key, item2.Value);
		}
		foreach (KeyValuePair<int, int> item3 in StarCrystalSparkleStep)
		{
			characterStarCrystalInfo.StarCrystalSparkleStep.set_Item(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<int, CharacterStarCrystalCondenseLog> starCrystalCondenseLog in StarCrystalCondenseLogs)
		{
			characterStarCrystalInfo.StarCrystalCondenseLogs.set_Item(starCrystalCondenseLog.Key, starCrystalCondenseLog.Value._0024bGb());
		}
		return characterStarCrystalInfo;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StarCrystalSlot:");
		foreach (KeyValuePair<int, int> item in StarCrystalSlot)
		{
			stringBuilder.Append(item.Key);
			stringBuilder.Append(":");
			stringBuilder.Append(item.Value);
			stringBuilder.Append(",");
		}
		stringBuilder.AppendLine();
		stringBuilder.Append("StarCrystalSlotRandomResult:");
		foreach (KeyValuePair<int, int> item2 in StarCrystalSlotRandomResult)
		{
			stringBuilder.Append(item2.Key);
			stringBuilder.Append(":");
			stringBuilder.Append(item2.Value);
			stringBuilder.Append(",");
		}
		stringBuilder.AppendLine();
		stringBuilder.Append("StarCrystalSparkleStep:");
		foreach (KeyValuePair<int, int> item3 in StarCrystalSparkleStep)
		{
			stringBuilder.Append(item3.Key);
			stringBuilder.Append(":");
			stringBuilder.Append(item3.Value);
			stringBuilder.Append(",");
		}
		stringBuilder.AppendLine();
		return stringBuilder.ToString();
	}

	public static CharacterStarCrystalInfo _0024AGb(CharInstanceStarCrystalInfo _1)
	{
		CharacterStarCrystalInfo characterStarCrystalInfo = new CharacterStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in _1.StarCrystalSlot)
		{
			characterStarCrystalInfo.StarCrystalSlot.set_Item(item.Key, item.Value);
		}
		return characterStarCrystalInfo;
	}
}
