using System.Collections;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.Avatar;

public class CustomColorProcessCoroutine : WorkerCoroutine
{
	private AvatarData m_avatarData;

	private Dictionary<string, List<CustomBase>> matColorList = new Dictionary<string, List<CustomBase>>();

	protected override void Start()
	{
	}

	public void Prepare(AvatarData avatarData)
	{
		m_avatarData = avatarData;
	}

	private void UpdateColorDict(CustomColorData[] colorDataes)
	{
		foreach (CustomColorData customColorData in colorDataes)
		{
			if (customColorData.customColors != null)
			{
				CustomColor[] customColors = customColorData.customColors;
				foreach (CustomColor customColor in customColors)
				{
					if (matColorList.ContainsKey(customColor.matType))
					{
						matColorList.get_Item(customColor.matType).Add(customColor);
						continue;
					}
					matColorList.Add(customColor.matType, new List<CustomBase> { customColor });
				}
			}
			if (customColorData.customFloats != null)
			{
				CustomFloat[] customFloats = customColorData.customFloats;
				foreach (CustomFloat customFloat in customFloats)
				{
					if (matColorList.ContainsKey(customFloat.matType))
					{
						matColorList.get_Item(customFloat.matType).Add(customFloat);
						continue;
					}
					matColorList.Add(customFloat.matType, new List<CustomBase> { customFloat });
				}
			}
			if (customColorData.customKeywords == null)
			{
				continue;
			}
			CustomKeyWord[] customKeywords = customColorData.customKeywords;
			foreach (CustomKeyWord customKeyWord in customKeywords)
			{
				if (matColorList.ContainsKey(customKeyWord.matType))
				{
					matColorList.get_Item(customKeyWord.matType).Add(customKeyWord);
					continue;
				}
				matColorList.Add(customKeyWord.matType, new List<CustomBase> { customKeyWord });
			}
		}
	}

	protected override IEnumerator workerMethod()
	{
		matColorList.Clear();
		if (m_avatarData.umaRecipe != null && m_avatarData.umaRecipe.selectColorNames != null)
		{
			CustomColorData[] array = new CustomColorData[m_avatarData.recipe.selectColorNames.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = CustomColorIndexer.Instance.GetColorData(m_avatarData.recipe.selectColorNames[i]);
			}
			UpdateColorDict(array);
		}
		foreach (KeyValuePair<string, List<CustomBase>> matColor in matColorList)
		{
			for (int num = m_avatarData.generatedMaterials.materials.Count - 1; num >= 0; num--)
			{
				AvatarData.GeneratedMaterial generatedMaterial = m_avatarData.generatedMaterials.materials.get_Item(num);
				if (generatedMaterial.material.name.Contains("_" + matColor.Key + "_"))
				{
					for (int j = 0; j < matColor.Value.Count; j++)
					{
						matColor.Value.get_Item(j).UpdateValue(generatedMaterial.material);
					}
				}
			}
		}
		yield return null;
	}

	protected override void Stop()
	{
	}
}
