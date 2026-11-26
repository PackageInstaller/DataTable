using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class ElementList : MonoBehaviour
{
	[Serializable]
	public struct ElementInfo
	{
		public LImage elementIcon;

		public GameObject root;
	}

	public List<ElementInfo> elementList;

	public Vector3 initPos;

	public Vector3 offset;

	public void RefreshElementList(AliveData aliveData)
	{
		if (elementList == null)
		{
			return;
		}
		RectTransform rectTransform = transform as RectTransform;
		List<int> list = null;
		if (aliveData.entityType == EEntityType.Monster && aliveData is MonsterData { config: var config } monsterData)
		{
			list = config.GetElement();
			TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(monsterData.configId);
			if (data.enemyType == 1 || data.enemyType == 2)
			{
				rectTransform.anchoredPosition3D = initPos;
			}
			else
			{
				rectTransform.anchoredPosition3D = initPos + offset;
			}
		}
		else if (aliveData.entityType == EEntityType.Pet && aliveData is PetData petData)
		{
			rectTransform.anchoredPosition3D = initPos + offset;
			list = petData.config.element;
		}
		else if (aliveData.entityType == EEntityType.KiBo && aliveData is KiBoData kiBoData)
		{
			rectTransform.anchoredPosition3D = initPos + offset;
			list = kiBoData.config.element;
		}
		else if (aliveData.entityType == EEntityType.KiBoMonster && aliveData is KiBoMonsterData kiBoMonsterData)
		{
			rectTransform.anchoredPosition3D = initPos + offset;
			list = kiBoMonsterData.config.element;
		}
		if (list == null)
		{
			for (int i = 0; i < elementList.Count; i++)
			{
				elementList.get_Item(i).root.SetActive(value: false);
			}
			return;
		}
		for (int j = 0; j < elementList.Count; j++)
		{
			if (j >= list.Count)
			{
				elementList.get_Item(j).root.SetActive(value: false);
				continue;
			}
			ElementInfo elementInfo = elementList.get_Item(j);
			elementInfo.root.SetActive(value: true);
			TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(list.get_Item(j));
			if (data2 == null)
			{
				break;
			}
			elementInfo.elementIcon.LoadSprite(data2.petElem[0]);
		}
	}
}
