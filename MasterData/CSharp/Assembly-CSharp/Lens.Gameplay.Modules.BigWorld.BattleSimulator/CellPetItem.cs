using System;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellPetItem : CellBaseItem
{
	private int m_petId;

	private Action<int> m_callBack;

	public void SetId(int id, Action<int> callBack)
	{
		m_petId = id;
		m_callBack = callBack;
		Refresh();
	}

	private void Refresh()
	{
		if (m_petId == 0)
		{
			txt_name.text = TDWordsTable.GetValue("residual_code_cellpetitem_01");
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petId);
		if (data != null)
		{
			txt_name.text = $"{m_petId}-{data.name.value}";
		}
	}

	private void OnEnable()
	{
		onClick?.onClick.AddListener(OnClickDown);
	}

	private void OnClickDown()
	{
		m_callBack?.Invoke(m_petId);
	}

	private void OnDisable()
	{
		onClick?.onClick.RemoveListener(OnClickDown);
	}
}
