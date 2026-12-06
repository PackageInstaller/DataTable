using System.Collections.Generic;

public class DX54PerformData : BattlePerformData
{
	private MapGridItemCtrl _gridTarget;

	private string _resString = string.Empty;

	private int _id;

	public DX54PerformData()
	{
		HadDuration = true;
	}

	public void Init(MapGridItemCtrl gridTarget, string resString, int id)
	{
		_gridTarget = gridTarget;
		_resString = resString;
		_id = id;
	}

	public override void OnPerform()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		SelectGridManager.inst.RecycleAll();
		PathIndicator.inst.Hide();
		MapGridLayout.inst.CreateEffectOnGrid(_gridTarget, "Effect/BattleFieldEffect/dige_zhiding.prefab");
		BattleResGetUICtrl.Show(_resString, () =>
		{
			HadDuration = false;
			BattleUI.inst.GetOneWZD();
		});
		MapData mapData = MapCtrl.inst.mapData;
		if (mapData.currentGetWZD == null)
		{
			mapData.currentGetWZD = new List<int>();
		}
		mapData.currentGetWZD.Add(_id);
	}

	public override void Clear()
	{
		base.Clear();
		_gridTarget = null;
		HadDuration = true;
	}
}
