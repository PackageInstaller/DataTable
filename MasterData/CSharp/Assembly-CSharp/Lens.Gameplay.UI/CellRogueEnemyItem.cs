using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueEnemyItem : UIModule
{
	private LTextMeshProUGUI txtLevel;

	private LList listWeak;

	private LImage imgHead;

	private LButton btnInfo;

	private int enemyID;

	private TableComponent<CellRogueCommonTxtImg> tableElements;

	public Action<CellRogueEnemyItem> OnClickCallback;

	public override void Created()
	{
		txtLevel = bind.GetComponent<LTextMeshProUGUI>("txtLevel");
		listWeak = bind.GetComponent<LList>("listWeak");
		imgHead = bind.GetComponent<LImage>("imgHead");
		btnInfo = bind.GetComponent<LButton>("btnInfo");
		tableElements = AddComponent<TableComponent<CellRogueCommonTxtImg>>();
		LList lList = listWeak;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddElement));
		btnInfo.onClick.AddListener(OnClick_Info);
	}

	public override void Destroy()
	{
		LList lList = listWeak;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddElement));
		btnInfo.onClick.RemoveAllListeners();
		base.Destroy();
	}

	private void OnAddElement(GameObject obj, int index, bool isAnim)
	{
		CellRogueCommonTxtImg cellRogueCommonTxtImg = tableElements.Spawn(obj, index);
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(enemyID).GetElement().get_Item(index));
		if (!(data == null))
		{
			cellRogueCommonTxtImg.SetImage(data.petElem[0]);
		}
	}

	private void OnClick_Info()
	{
		OnClickCallback?.Invoke(this);
	}

	public void SetEnemy(int id, int level)
	{
		enemyID = id;
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(id);
		imgHead.LoadSprite(data.avatarTexture[0]);
		txtLevel.text = level.ToString();
		listWeak.totalCount = data.GetElement().Count;
		listWeak.ReloadData();
	}
}
