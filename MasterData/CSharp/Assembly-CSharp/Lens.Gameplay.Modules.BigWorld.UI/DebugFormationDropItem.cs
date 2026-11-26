using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugFormationDropItem : MonoBehaviour
{
	public LText text;

	public LText number;

	public LDropZone dropZone;

	public GameObject buttonNode;

	public int troopId;

	public int count;

	public string lastTroopName;

	public bool hasHero;

	public void Init()
	{
		dropZone.onDrop.RemoveAllListeners();
		dropZone.onDrop.AddListener((int i) =>
		{
			if (hasHero)
			{
				text.text = DebugFormationPanel.currentSelectTroopName;
				lastTroopName = DebugFormationPanel.currentSelectTroopName;
				troopId = DebugFormationPanel.currentSelectTroop;
				buttonNode.SetActive(value: true);
				if (count <= 0)
				{
					count = 1;
				}
				number.text = count.ToString();
			}
		});
		troopId = 0;
		count = 0;
		NoHero();
	}

	public void NoHero()
	{
		hasHero = false;
		buttonNode.SetActive(value: false);
		text.text = "没有选中的英雄";
	}

	public void OnChangeHero()
	{
		hasHero = true;
		if (troopId <= 0)
		{
			NoTroop();
			return;
		}
		text.text = lastTroopName;
		buttonNode.SetActive(value: true);
	}

	public void NoTroop()
	{
		buttonNode.SetActive(value: false);
		text.text = "没有选中的士兵";
	}

	public void OnDel()
	{
		troopId = 0;
		count = 0;
		text.text = "没有选中的士兵";
		buttonNode.SetActive(value: false);
	}

	public void OnAdd()
	{
		count++;
		number.text = count.ToString();
	}

	public void OnMinus()
	{
		count--;
		if (count <= 0)
		{
			OnDel();
		}
		else
		{
			number.text = count.ToString();
		}
	}
}
