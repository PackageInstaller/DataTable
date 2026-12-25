using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorTest : MonoBehaviour
{
	public void OpenEquipSeparatorMainUITask(EquipSeparatorType p1)
	{
		new EquipSeparatorEnterReqNetTask(p1).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result == 0)
			{
				EquipSeparatorMainUITask.StartUITask(p1, null, null);
			}
		});
	}
}
