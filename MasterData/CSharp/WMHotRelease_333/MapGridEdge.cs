using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapGridEdge
{
	private Transform _anchor;

	private readonly Vector3 ROTATEFOR_T = new Vector3(0f, 90f, 0f);

	private readonly Vector3 ROTATEFOR_B = new Vector3(0f, -90f, 0f);

	private readonly Vector3 ROTATEFOR_L = Vector3.zero;

	private readonly Vector3 ROTATEFOR_R = new Vector3(0f, 180f, 0f);

	private const string EFFECT_ONE = "Effect/BattleFieldEffect/common_Intervene_case_2.prefab";

	private const string EFFECT_TWO = "Effect/BattleFieldEffect/common_Intervene_case_3.prefab";

	private const string EFFECT_FOOT = "Effect/BattleFieldEffect/common_Intervene.prefab";

	private bool _prepare;

	private float _height = float.MaxValue;

	private Dictionary<int, GridVector> _posDic = new Dictionary<int, GridVector>();

	private int _edgeIndex;

	private List<Transform> _edgeEffs = new List<Transform>();

	private int _footEffIndex;

	private List<Transform> _footEffects = new List<Transform>();

	private bool _hasRecycle;

	public static MapGridEdge inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.mapGridEdge;
		}
	}

	public MapGridEdge()
	{
		_anchor = MapCtrl.inst.transform.Find("GridEdge");
		if (_anchor == null)
		{
			_anchor = new GameObject("GridEdge").transform;
			Common.SetParent(_anchor.transform, MapCtrl.inst.transform);
		}
		BattleEventSystem.Inst.AddEventListener(66, OnBattleEnd, this);
	}

	public void PrepareShow(List<GridVector> pos, GridVector center)
	{
		ShowFootEff(center);
		pos.OffsetPositive(center);
		for (int i = 0; i < pos.Count; i++)
		{
			_posDic.set_Item(pos.get_Item(i).ToInt(), pos.get_Item(i));
		}
		_height = Mathf.Min(MapGridLayout.inst.GetHeightByPos(center), _height);
		if (!_prepare)
		{
			_prepare = true;
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				ShowEdge();
				_prepare = false;
			});
		}
		_hasRecycle = false;
	}

	private void ShowEdge()
	{
		List<Vector2> list = new List<Vector2>();
		List<Direction> list2 = new List<Direction>();
		foreach (KeyValuePair<int, GridVector> item in _posDic)
		{
			CheckOneBoundary(item.Value, Direction.Top, list, list2);
			CheckOneBoundary(item.Value, Direction.Bottom, list, list2);
			CheckOneBoundary(item.Value, Direction.Left, list, list2);
			CheckOneBoundary(item.Value, Direction.Right, list, list2);
		}
		for (int i = 0; i < list.Count; i++)
		{
			Transform edgeEff = GetEdgeEff();
			Vector2 vector = list.get_Item(i);
			edgeEff.position = new Vector3(vector.x, _height, vector.y);
			if (list2.get_Item(i) == Direction.Top)
			{
				edgeEff.localEulerAngles = ROTATEFOR_T;
			}
			else if (list2.get_Item(i) == Direction.Bottom)
			{
				edgeEff.localEulerAngles = ROTATEFOR_B;
			}
			else if (list2.get_Item(i) == Direction.Left)
			{
				edgeEff.localEulerAngles = ROTATEFOR_L;
			}
			else
			{
				edgeEff.localEulerAngles = ROTATEFOR_R;
			}
		}
	}

	private Transform GetEdgeEff()
	{
		Transform transform;
		if (_edgeEffs.Count > _edgeIndex)
		{
			transform = _edgeEffs.get_Item(_edgeIndex);
		}
		else
		{
			string path = ((Random.Range(0, 2) != 0) ? "Effect/BattleFieldEffect/common_Intervene_case_3.prefab" : "Effect/BattleFieldEffect/common_Intervene_case_2.prefab");
			transform = Common.CreateObj<GameObject>(path).transform;
			transform.SetParent(_anchor);
			_edgeEffs.Add(transform);
		}
		_edgeIndex++;
		return transform;
	}

	private void ShowFootEff(GridVector center)
	{
		Transform transform;
		if (_footEffects.Count > _footEffIndex)
		{
			transform = _footEffects.get_Item(_footEffIndex);
		}
		else
		{
			transform = Common.CreateObj<GameObject>("Effect/BattleFieldEffect/common_Intervene.prefab").transform;
			Common.SetParent(transform, _anchor);
			_footEffects.Add(transform);
		}
		_footEffIndex++;
		transform.position = MapGridLayout.inst.ToWorldPosWithHeight(center, offsetForZFight: true);
	}

	private void Recycle()
	{
		_footEffIndex = 0;
		for (int i = 0; i < _footEffects.Count; i++)
		{
			_footEffects.get_Item(i).position = Define.HIDE_POS;
		}
		_edgeIndex = 0;
		for (int j = 0; j < _edgeEffs.Count; j++)
		{
			_edgeEffs.get_Item(j).position = Define.HIDE_POS;
		}
		_height = float.MaxValue;
		_posDic.Clear();
	}

	public void Hide()
	{
		if (!_hasRecycle)
		{
			Recycle();
			_hasRecycle = true;
		}
	}

	private void CheckOneBoundary(GridVector grid, Direction dir, List<Vector2> boundarys, List<Direction> dirs)
	{
		Vector2 oneBoundary = GetOneBoundary(dir, grid);
		int num = boundarys.IndexOf(oneBoundary);
		if (num != -1)
		{
			boundarys.RemoveAt(num);
			dirs.RemoveAt(num);
		}
		else
		{
			boundarys.Add(oneBoundary);
			dirs.Add(dir);
		}
	}

	private Vector2 GetOneBoundary(Direction dir, GridVector grid)
	{
		Vector3 vector = MapGridLayout.inst.ToWorldPos(grid);
		return dir switch
		{
			Direction.Top => new Vector2(vector.x, vector.z + 0.5f), 
			Direction.Bottom => new Vector2(vector.x, vector.z - 0.5f), 
			Direction.Left => new Vector2(vector.x - 0.5f, vector.z), 
			_ => new Vector2(vector.x + 0.5f, vector.z), 
		};
	}

	private void OnBattleEnd(int id, IParam param)
	{
		Clear();
		BattleEventSystem.Inst.RemoveEventListener(66, OnBattleEnd, this);
	}

	public void Clear()
	{
		Hide();
	}
}
