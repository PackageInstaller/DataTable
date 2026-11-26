using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleRaisingTipMood : UIModule
{
	protected const string CELL_MOOD_1 = "cellMood_1";

	protected const string CELL_MOOD_2 = "cellMood_2";

	protected const string CELL_MOOD_3 = "cellMood_3";

	protected UIBindingBinderWrap<CellRaisingTipMood> m_cellMood1;

	protected UIBindingBinderWrap<CellRaisingTipMood> m_cellMood2;

	protected UIBindingBinderWrap<CellRaisingTipMood> m_cellMood3;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellMood1 = new UIBindingBinderWrap<CellRaisingTipMood>("cellMood_1", bind, this);
		m_cellMood2 = new UIBindingBinderWrap<CellRaisingTipMood>("cellMood_2", bind, this);
		m_cellMood3 = new UIBindingBinderWrap<CellRaisingTipMood>("cellMood_3", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellMood1.Dispose();
		m_cellMood2.Dispose();
		m_cellMood3.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, TDGameEventsCulMood> item in TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetInstance())
		{
			if (item.Value.systemId == AzurWorld.scenarioManager.RuntimeData.ActivityID)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count >= 3)
		{
			m_cellMood1.Value.SetMoodID(list.get_Item(0));
			m_cellMood2.Value.SetMoodID(list.get_Item(1));
			m_cellMood3.Value.SetMoodID(list.get_Item(2));
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}
}
