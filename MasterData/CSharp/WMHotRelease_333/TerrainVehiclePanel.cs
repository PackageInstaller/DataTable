using System.Collections.Generic;

public class TerrainVehiclePanel : WMBaseDialog
{
	private int _count;

	private int _hp;

	private int _maxFuel;

	private int _moveValue;

	private int _maxkits;

	private int _groupCount;

	private int _resAddPercent;

	private int _selectCoreKit = -1;

	private List<int> _kitLists = new List<int>();

	public static TerrainVehiclePanel GetDialog()
	{
		TerrainVehiclePanel terrainVehiclePanel = LogicUtils.AddChild<TerrainVehiclePanel>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Rogue/TerrainVehiclePanel", -1, string.Empty);
		Common.InitFullRect(terrainVehiclePanel.transform);
		return terrainVehiclePanel;
	}

	public void Show()
	{
	}
}
