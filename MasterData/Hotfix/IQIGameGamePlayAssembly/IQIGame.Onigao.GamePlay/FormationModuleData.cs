using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class FormationModuleData
{
	private List<FormationData> listFormations;

	public int defaultFormId { get; private set; }

	public FormationData defaultFormationData => GetFormation(defaultFormId);

	public FormationModuleData(int defFormId)
	{
		defaultFormId = defFormId;
		int maxCount = FormationConst.MaxCount;
		listFormations = new List<FormationData>(maxCount);
		for (int i = 0; i < maxCount; i++)
		{
			listFormations.Add(FormationData.NewFromPool().SetFormId(i + 1));
		}
	}

	public void Clear()
	{
		foreach (FormationData listFormation in listFormations)
		{
			listFormation.Put2Pool();
		}
		listFormations.Clear();
	}

	public FormationData GetFormation(int formId)
	{
		return GetFormationByIndex(formId - 1);
	}

	public FormationData GetFormationByIndex(int index)
	{
		if (index < 0 || index >= listFormations.Count)
		{
			return null;
		}
		return listFormations.get_Item(index);
	}

	public void UpdateDefaultFomrId(int defFormId)
	{
		defaultFormId = defFormId;
	}

	public void GetNotEmptyFormations(List<FormationData> formations)
	{
		formations.Clear();
		foreach (FormationData listFormation in listFormations)
		{
			if (listFormation.heroCountInForm > 0)
			{
				formations.Add(listFormation);
			}
		}
	}
}
