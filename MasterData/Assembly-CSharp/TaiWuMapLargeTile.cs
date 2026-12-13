using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class TaiWuMapLargeTile : MonoBehaviour
{
	[SerializeField]
	private int anchorRow;

	[SerializeField]
	private int anchorColumn;

	[SerializeField]
	private int footprintRows = 2;

	[SerializeField]
	private int footprintColumns = 2;

	[SerializeField]
	private int siblingOffset;

	[SerializeField]
	private Vector2 positionOffset;

	[SerializeField]
	private bool reserveCoveredCells = true;

	public int AnchorRow
	{
		get
		{
			return anchorRow;
		}
		set
		{
			anchorRow = Mathf.Max(0, value);
		}
	}

	public int AnchorColumn
	{
		get
		{
			return anchorColumn;
		}
		set
		{
			anchorColumn = Mathf.Max(0, value);
		}
	}

	public int FootprintRows
	{
		get
		{
			return footprintRows;
		}
		set
		{
			footprintRows = Mathf.Max(1, value);
		}
	}

	public int FootprintColumns
	{
		get
		{
			return footprintColumns;
		}
		set
		{
			footprintColumns = Mathf.Max(1, value);
		}
	}

	public int SiblingOffset
	{
		get
		{
			return siblingOffset;
		}
		set
		{
			siblingOffset = value;
		}
	}

	public Vector2 PositionOffset
	{
		get
		{
			return positionOffset;
		}
		set
		{
			positionOffset = value;
		}
	}

	public bool ReserveCoveredCells
	{
		get
		{
			return reserveCoveredCells;
		}
		set
		{
			reserveCoveredCells = value;
		}
	}

	public Image TileImage => GetComponent<Image>();

	public RectTransform RectTransform => transform as RectTransform;

	public void Configure(int _1, int _1, int _1, int _1, int _1, bool _1)
	{
		anchorRow = Mathf.Max(0, _1);
		anchorColumn = Mathf.Max(0, _1);
		footprintRows = Mathf.Max(1, _1);
		footprintColumns = Mathf.Max(1, _1);
		siblingOffset = _1;
		reserveCoveredCells = _1;
	}
}
