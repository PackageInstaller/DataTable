using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetLearningtalentTable : TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>
{
	public struct EPetLearningTalentValueKey
	{
		public int id;

		public int enumId;
	}

	private List<List<EPetLearningTalentValueKey>> _petLearningTalentData;

	protected override string tableName => "pet_learningtalent";

	protected override string fingerprint => "c17c7436548748c4c2550d45c46ad663";

	protected override void ClearExtend()
	{
	}

	private void InitPetLearningTalentData()
	{
		if (_petLearningTalentData != null)
		{
			return;
		}
		EnsureDataParsed();
		_petLearningTalentData = new List<List<EPetLearningTalentValueKey>>();
		foreach (KeyValuePair<int, TDPetLearningtalent> item in TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance())
		{
			TDPetLearningtalent value = item.Value;
			int id = value.id;
			int enumId = value.enumId;
			bool flag = false;
			foreach (List<EPetLearningTalentValueKey> petLearningTalentDatum in _petLearningTalentData)
			{
				if (petLearningTalentDatum != null && petLearningTalentDatum.Count > 0 && petLearningTalentDatum.get_Item(0).enumId == enumId)
				{
					flag = true;
					petLearningTalentDatum.Add(new EPetLearningTalentValueKey
					{
						id = id,
						enumId = enumId
					});
					break;
				}
			}
			if (!flag)
			{
				_petLearningTalentData.Add(new List<EPetLearningTalentValueKey>());
				_petLearningTalentData.get_Item(_petLearningTalentData.Count - 1).Add(new EPetLearningTalentValueKey
				{
					id = id,
					enumId = enumId
				});
			}
		}
	}

	public List<EPetLearningTalentValueKey> GetIdsByEnumId(int enumId)
	{
		InitPetLearningTalentData();
		foreach (List<EPetLearningTalentValueKey> petLearningTalentDatum in _petLearningTalentData)
		{
			if (petLearningTalentDatum != null && petLearningTalentDatum.Count > 0 && petLearningTalentDatum.get_Item(0).enumId == enumId)
			{
				petLearningTalentDatum.Sort((EPetLearningTalentValueKey a, EPetLearningTalentValueKey b) => a.id.CompareTo(b.id));
				return petLearningTalentDatum;
			}
		}
		return null;
	}

	protected override TDPetLearningtalent OnGenData(TDPetLearningtalent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "icon", 2 },
			{ "type", 3 },
			{ "enumId", 4 },
			{ "range", 5 }
		};
	}
}
