using System.Collections.Generic;

public class TriggerParam : IBattleDataClear
{
	public int IntValue;

	public string StringValue;

	public bool BoolValue;

	public float FloatValue;

	public List<int> IntList = new List<int>();

	private GridVector _gridVector = GridVector.zero;

	private List<GridVector> _gridVectorList = new List<GridVector>();

	public GridVector GridVector
	{
		get
		{
			return _gridVector;
		}
		set
		{
			SetGridVector(value);
		}
	}

	public IReadOnlyList<GridVector> GridVectorList => _gridVectorList.AsReadOnly();

	public void Clear()
	{
		IntValue = 0;
		StringValue = string.Empty;
		BoolValue = false;
		_gridVector = GridVector.zero;
		_gridVectorList.Clear();
		IntList.Clear();
	}

	private void SetGridVector(GridVector value)
	{
		_gridVector.x = value.x;
		_gridVector.y = value.y;
	}

	public void SetGridVectorToList(GridVector value)
	{
		GridVector zero = GridVector.zero;
		zero.x = value.x;
		zero.y = value.y;
		_gridVectorList.Add(zero);
	}
}
