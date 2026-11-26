using System;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellHeroItem : CellBaseItem
{
	private int m_heroId;

	private Action<int> m_callBack;

	public void SetId(int id, Action<int> callBack)
	{
		m_heroId = id;
		m_callBack = callBack;
		Refresh();
	}

	private void Refresh()
	{
		if (m_heroId == 0)
		{
			txt_name.text = TDWordsTable.GetValue("residual_code_cellheroitem_01");
			return;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_heroId);
		if (data != null)
		{
			txt_name.text = data.name.value;
		}
	}

	private void OnEnable()
	{
		onClick?.onClick.AddListener(OnClickDown);
	}

	private void OnClickDown()
	{
		m_callBack?.Invoke(m_heroId);
	}

	private void OnDisable()
	{
		onClick?.onClick.RemoveListener(OnClickDown);
	}

	private void OnDestroy()
	{
		m_callBack = null;
	}
}
