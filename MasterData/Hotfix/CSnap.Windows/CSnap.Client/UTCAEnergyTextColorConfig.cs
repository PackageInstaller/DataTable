using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCAEnergyTextColorConfig : UTCABaseConfig
{
	[Header("需要在准星瞄准敌人时修改颜色的部分")]
	public UITextMeshPro Text;

	[Header("需要在准星瞄准敌人时修改颜色的部分")]
	public Image[] imgs;

	public Color normal;

	public Color energy;

	private bool cacheValue;

	public void SafeSetColor(bool isEnergy)
	{
		if (isEnergy)
		{
			Text.color = energy;
		}
		else
		{
			Text.color = normal;
		}
		if (imgs != null)
		{
			Image[] array = imgs;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].color = (isEnergy ? energy : normal);
			}
		}
		cacheValue = isEnergy;
	}
}
