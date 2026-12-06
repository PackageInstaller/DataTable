using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ShowWainingField
{
	private Dictionary<IndicatorDir, Matrix4x4> _dirMatrix = new Dictionary<IndicatorDir, Matrix4x4>();

	private int _warningDis;

	private int _fieldWidth;

	private int _fieldHeight;

	private List<Vector3> _posOffset = new List<Vector3>();

	private Queue<Vector3> _hidePosOffset = new Queue<Vector3>();

	private List<GameObject> _warnPosUI = new List<GameObject>();

	private Queue<GameObject> _hidePosUI = new Queue<GameObject>();

	private Dictionary<GameObject, WMTimer> _delayShowMap = new Dictionary<GameObject, WMTimer>();

	public ShowWainingField()
	{
		Matrix4x4 zero = Matrix4x4.zero;
		zero.m00 = 0f;
		zero.m01 = -1f;
		zero.m10 = 1f;
		zero.m11 = 0f;
		zero.m22 = 1f;
		zero.m33 = 1f;
		Matrix4x4 zero2 = Matrix4x4.zero;
		zero2.m00 = -1f;
		zero2.m01 = 0f;
		zero2.m10 = 0f;
		zero2.m11 = -1f;
		zero2.m22 = 1f;
		zero2.m33 = 1f;
		Matrix4x4 zero3 = Matrix4x4.zero;
		zero3.m00 = 0f;
		zero3.m01 = 1f;
		zero3.m10 = -1f;
		zero3.m11 = 0f;
		zero3.m22 = 1f;
		zero3.m33 = 1f;
		_dirMatrix.set_Item(IndicatorDir.Right, Matrix4x4.identity);
		_dirMatrix.set_Item(IndicatorDir.Top, zero);
		_dirMatrix.set_Item(IndicatorDir.Left, zero2);
		_dirMatrix.set_Item(IndicatorDir.Bottom, zero3);
	}

	public void Init(SkillStatusInfo statusInfo)
	{
		_warningDis = int.Parse(statusInfo.ParamArr[4]);
		_fieldWidth = int.Parse(statusInfo.ParamArr[5]);
		_fieldHeight = int.Parse(statusInfo.ParamArr[6]);
		InitOffset();
	}

	public void Reload(int warningDis, int fieldWidth, int fieldHeight)
	{
		_posOffset.Clear();
		_warningDis = warningDis;
		_fieldWidth = fieldWidth;
		_fieldHeight = fieldHeight;
		InitOffset();
	}

	private void InitOffset()
	{
		int num = (_fieldHeight - 1) / 2;
		int warningDis = _warningDis;
		int num2 = warningDis + _fieldWidth - 1;
		int num3 = num;
		int num4 = -num;
		for (int i = num4; i <= num3; i++)
		{
			for (int j = warningDis; j <= num2; j++)
			{
				Vector3 gridVector = GetGridVector();
				gridVector.x = j;
				gridVector.y = i;
				gridVector.z = 1f;
				_posOffset.Add(gridVector);
			}
		}
	}

	public void ShowFieldGrid(BaseUnitCtrl unit, IndicatorDir dir)
	{
		for (int i = 0; i < _warnPosUI.Count; i++)
		{
			HideGridUI(_warnPosUI.get_Item(i));
		}
		_warnPosUI.Clear();
		Matrix4x4 matrix4x = _dirMatrix.get_Item(dir);
		GridVector viewPos = unit.view.GetViewPos();
		GridVector zero = GridVector.zero;
		for (int j = 0; j < _posOffset.Count; j++)
		{
			Vector4 vector = matrix4x * _posOffset.get_Item(j);
			zero.x = (int)((float)viewPos.x + vector.x);
			zero.y = (int)((float)viewPos.y + vector.y);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(zero);
			if (byPos != null && byPos.data.isAttackRange)
			{
				ShowGridUI(byPos, viewPos);
			}
		}
	}

	public void ShowFieldGrid(List<GridVector> grids, GridVector startPos)
	{
		for (int i = 0; i < _warnPosUI.Count; i++)
		{
			HideGridUI(_warnPosUI.get_Item(i));
		}
		for (int j = 0; j < grids.Count; j++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(grids.get_Item(j));
			if (byPos != null)
			{
				ShowGridUI(byPos, startPos);
			}
		}
	}

	public void HideFieldGrid()
	{
		for (int i = 0; i < _warnPosUI.Count; i++)
		{
			HideGridUI(_warnPosUI.get_Item(i));
		}
		_warnPosUI.Clear();
	}

	public void OnDestroy()
	{
		for (int i = 0; i < _posOffset.Count; i++)
		{
			HideGridVector(_posOffset.get_Item(i));
		}
		int count = _hidePosUI.Count;
		for (int j = 0; j < count; j++)
		{
			Object.Destroy(_hidePosUI.Dequeue());
		}
	}

	private Vector3 GetGridVector()
	{
		if (_hidePosOffset.Count == 0)
		{
			_hidePosOffset.Enqueue(Vector3.zero);
		}
		return _hidePosOffset.Dequeue();
	}

	private void HideGridVector(Vector3 pos)
	{
		pos.x = 0f;
		pos.y = 0f;
		pos.z = 0f;
		_hidePosOffset.Enqueue(pos);
	}

	private GameObject GetGridUI()
	{
		if (_hidePosUI.Count == 0)
		{
			GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>("UIPrefabsInMap/SelectGrid/SelectGrid_warning_field_grid.prefab"));
			gameObject.transform.position = Define.HIDE_POS;
			_hidePosUI.Enqueue(gameObject);
		}
		return _hidePosUI.Dequeue();
	}

	private void HideGridUI(GameObject ui)
	{
		if (_delayShowMap.TryGetValue(ui, out var value))
		{
			WMTimer.Cancel(value);
			_delayShowMap.Remove(ui);
		}
		ui.transform.position = Define.HIDE_POS;
		_hidePosUI.Enqueue(ui);
	}

	private void ShowGridUI(MapGridItemCtrl grid, GridVector startPos)
	{
		GameObject item = GetGridUI();
		float delay = CalcYieldShowTime(grid.gridPos, startPos);
		WMTimer value = WMTimer.Delay(delay, () =>
		{
			Vector3 position = MapGridLayout.inst.ToWorldPosWithHeight(grid.gridPos, offsetForZFight: true);
			Transform transform = item.transform;
			transform.position = position;
			transform.localScale = 0.3f * Vector3.one;
			transform.DOScale(Vector3.one, 0.3f);
			BaseSelectGrid.GridProcessWithSlope(grid.data, transform, needAnim: true);
		});
		_delayShowMap.set_Item(item, value);
		_warnPosUI.Add(item);
	}

	private float CalcYieldShowTime(GridVector pos, GridVector center)
	{
		return (float)Mathf.RoundToInt(pos.DistanceTo(center)) * 0.1f;
	}

	public List<GridVector> GetGridVectors(BaseUnitCtrl unit, IndicatorDir dir)
	{
		List<GridVector> list = new List<GridVector>();
		Matrix4x4 matrix4x = _dirMatrix.get_Item(dir);
		GridVector viewPos = unit.view.GetViewPos();
		for (int i = 0; i < _posOffset.Count; i++)
		{
			GridVector zero = GridVector.zero;
			Vector4 vector = matrix4x * _posOffset.get_Item(i);
			zero.x = (int)((float)viewPos.x + vector.x);
			zero.y = (int)((float)viewPos.y + vector.y);
			list.Add(zero);
		}
		return list;
	}
}
