using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleBondBar : UIModule
{
	protected const string GO_BOND_FOUR = "go_bond_four";

	protected const string GO_BOND_TWO = "go_bond_two";

	protected const string CELL_BOND_FOUR = "cell_bond_four";

	protected const string CELL_BOND_TWO = "cell_bond_two";

	protected const string GO_MAX = "go_max";

	protected GameObjectBinderWrapBool m_goBondFour;

	protected GameObjectBinderWrapBool m_goBondTwo;

	protected UIBindingBinderWrap<CellBondBar> m_cellBondFour;

	protected UIBindingBinderWrap<CellBondBar> m_cellBondTwo;

	protected GameObjectBinderWrapBool m_goMax;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goBondFour = new GameObjectBinderWrapBool("go_bond_four", bind);
		m_goBondTwo = new GameObjectBinderWrapBool("go_bond_two", bind);
		m_cellBondFour = new UIBindingBinderWrap<CellBondBar>("cell_bond_four", bind, this);
		m_cellBondTwo = new UIBindingBinderWrap<CellBondBar>("cell_bond_two", bind, this);
		m_goMax = new GameObjectBinderWrapBool("go_max", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellBondFour.Dispose();
		m_cellBondTwo.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public int GetBondMax()
	{
		if (m_goBondTwo.Value)
		{
			return 2;
		}
		if (m_goBondFour.Value)
		{
			return 4;
		}
		return 0;
	}

	public bool GetIsBondMax()
	{
		return false;
	}

	public void SetAssistID(int assistID, int addValue = 0)
	{
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			SetAssist(value, addValue);
		}
	}

	public void SetAssist(CulAssistCharData assistCharData, int addValue = 0)
	{
		RefreshBondBar(assistCharData.id, (CellBondBar cell) =>
		{
			cell.SetAssist(assistCharData.id, addValue);
		});
	}

	public void SetAssistEndBook(CulAssistCharData assistCharData)
	{
		RefreshBondBar(assistCharData.id, (CellBondBar cell) =>
		{
			cell.SetAssistEndBook(assistCharData);
		});
	}

	public void PrepareLevelUpAnimation(int assistID)
	{
		RefreshBondBar(assistID, (CellBondBar cell) =>
		{
			cell.PrepareLevelUpAnimation();
		}, useAnimation: true);
	}

	private void RefreshBondBar(int assistID, Action<CellBondBar> refreshAction, bool useAnimation = false)
	{
		bool flag = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, 4) != null;
		m_goBondFour.Value = flag;
		m_goBondTwo.Value = !flag;
		CellBondBar cellBondBar = (flag ? m_cellBondFour.Value : m_cellBondTwo.Value);
		if (cellBondBar != null)
		{
			cellBondBar.BondMax = (flag ? 4 : 2);
			refreshAction?.Invoke(cellBondBar);
			m_goMax.Value = !useAnimation && cellBondBar.IsMax;
		}
	}
}
