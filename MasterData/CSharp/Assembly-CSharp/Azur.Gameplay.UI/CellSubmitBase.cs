using Azur.Gameplay.Modules;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellSubmitBase : UILuaModule, ILListItem<CellSubmitOptionsBase>
{
	private CellSubmitItem m_SubmitItem;

	private CellPixelPet m_PetItem;

	public new CellSubmitOptionsBase options { get; private set; }

	public int itemId => options.itemId;

	public ulong guid => options.guid;

	public int quality => options.quality;

	public int maxCount { get; private set; }

	public int selectCount { get; private set; }

	public bool canSubmit => !options.activeMask;

	public override void Initialize(GameObject go)
	{
		if (go.name.StartsWith("cellSubmitPet"))
		{
			uiName = "cellPixelPet";
		}
		else
		{
			uiName = "cellSubmitItem";
		}
		base.Initialize(go);
		m_SubmitItem = new CellSubmitItem();
		m_PetItem = new CellPixelPet();
		m_SubmitItem.Init(scriptObject);
		m_PetItem.Init(scriptObject);
	}

	public override void Destroy()
	{
		base.Destroy();
		m_SubmitItem = null;
		m_PetItem = null;
	}

	public void UnregisterListener()
	{
		if (m_PetItem != null)
		{
			m_PetItem.UnregisterListener();
		}
	}

	public void ResetData(CellSubmitOptionsBase options)
	{
		this.options = options;
		if (this.options.itemType == EItemType.Pet)
		{
			m_PetItem.ResetData(options);
		}
		else
		{
			m_SubmitItem.ResetData(options);
		}
		maxCount = options.itemNum;
		selectCount = options.curCount;
	}

	public void Refresh(bool forceClear = false)
	{
		if (options.itemType == EItemType.Pet)
		{
			m_PetItem.Refresh(forceClear);
		}
		else
		{
			m_SubmitItem.Refresh();
		}
	}

	public int GetCount()
	{
		if (options.itemType == EItemType.Pet)
		{
			return m_PetItem.GetCount();
		}
		return m_SubmitItem.GetCount();
	}

	public void SetCount(int count, int needCount = 0)
	{
		selectCount = count;
		if (options.itemType == EItemType.Pet)
		{
			m_PetItem.SetCount(count);
		}
		else
		{
			m_SubmitItem.SetCount(count, needCount);
		}
	}

	public void OnAddToLList(CellSubmitOptionsBase options)
	{
		ResetData(options);
		Refresh();
	}

	public void OnRemoveFromLList()
	{
	}
}
