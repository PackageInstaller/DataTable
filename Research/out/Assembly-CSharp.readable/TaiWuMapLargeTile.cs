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

	public void Configure(int p1, int p2, int p3, int p4, int p5, bool p6)
	{
		anchorRow = Mathf.Max(0, p1);
		anchorColumn = Mathf.Max(0, p2);
		footprintRows = Mathf.Max(1, p3);
		footprintColumns = Mathf.Max(1, p4);
		siblingOffset = p5;
		reserveCoveredCells = p6;
	}
}
