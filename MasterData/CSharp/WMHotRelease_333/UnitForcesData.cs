using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class UnitForcesData
{
	public UnitForces forces;

	public int turnIndex;

	public int corpsIndex;

	public UnitCtrlType unitCtrlType;

	public bool needFallback;

	public bool allDeadWin;

	public bool allDeadFail;

	private UnitCtrlType _lastCtrlType;

	public bool CanOperate
	{
		[CompilerGenerated]
		get
		{
			return unitCtrlType == UnitCtrlType.Player;
		}
	}

	public static UnitForcesData GetNoneData()
	{
		UnitForcesData unitForcesData = new UnitForcesData();
		unitForcesData.corpsIndex = -1;
		unitForcesData.turnIndex = -1;
		unitForcesData.unitCtrlType = UnitCtrlType.None;
		unitForcesData.forces = UnitForces.None;
		unitForcesData.allDeadWin = false;
		unitForcesData.allDeadFail = false;
		return unitForcesData;
	}

	public void UpdateCtrlType(UnitCtrlType unitCtrlType)
	{
		_lastCtrlType = this.unitCtrlType;
		this.unitCtrlType = unitCtrlType;
	}

	public void RevertCtrlType()
	{
		unitCtrlType = _lastCtrlType;
	}

	public bool IsEnemy(UnitForces forces)
	{
		return forces != this.forces;
	}

	public object Serialize()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("forces", (object)(int)forces);
		dictionary.set_Item("turnIndex", (object)turnIndex);
		dictionary.set_Item("corpsIndex", (object)corpsIndex);
		dictionary.set_Item("unitCtrlType", (object)(int)unitCtrlType);
		dictionary.set_Item("fallback", (object)(needFallback ? 1 : 0));
		dictionary.set_Item("allDeadWin", (object)(allDeadWin ? 1 : 0));
		dictionary.set_Item("allDeadFail", (object)(allDeadFail ? 1 : 0));
		return dictionary;
	}

	public void Deserialize(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		forces = (UnitForces)int.Parse(dictionary.get_Item("forces").ToString());
		turnIndex = int.Parse(dictionary.get_Item("turnIndex").ToString());
		corpsIndex = int.Parse(dictionary.get_Item("corpsIndex").ToString());
		unitCtrlType = (UnitCtrlType)int.Parse(dictionary.get_Item("unitCtrlType").ToString());
		needFallback = dictionary.ContainsKey("fallback") && dictionary.get_Item("fallback").ToString() == "1";
		allDeadWin = dictionary.ContainsKey("allDeadWin") && dictionary.get_Item("allDeadWin").ToString() == "1";
		allDeadFail = dictionary.ContainsKey("allDeadFail") && dictionary.get_Item("allDeadFail").ToString() == "1";
	}

	public override string ToString()
	{
		return string.Concat(forces, "  turn:", turnIndex, " corps:", corpsIndex, " ctrl:", unitCtrlType);
	}
}
