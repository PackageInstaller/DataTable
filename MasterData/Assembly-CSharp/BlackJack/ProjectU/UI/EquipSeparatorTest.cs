using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorTest : MonoBehaviour
{
	public void OpenEquipSeparatorMainUITask(EquipSeparatorType _1)
	{
		new EquipSeparatorEnterReqNetTask(_1).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result == 0)
			{
				EquipSeparatorMainUITask.StartUITask(_1, null, null);
			}
		});
	}
}
