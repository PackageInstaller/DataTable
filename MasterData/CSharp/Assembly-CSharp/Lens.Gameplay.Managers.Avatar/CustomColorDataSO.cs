using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class CustomColorDataSO : ScriptableObject
{
	public CustomColorData colorData = new CustomColorData();

	public CustomColorData GetColorData()
	{
		colorData.Copy();
		colorData.colorName = name;
		return colorData;
	}
}
