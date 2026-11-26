using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public class LGridAnim : MonoBehaviour
{
	public bool animTrigger;

	private bool initStatus;

	private bool statusDirty = true;

	private bool cellListDirty = true;

	private bool _show;

	public float cellDelay;

	public float globalDelay;

	public string showAnim;

	public string hideAnim;

	public string showAudio;

	public string hideAudio;

	public bool autoFreshAnim;

	public bool autoReset;

	private List<LGridAnimCell> _cells = new List<LGridAnimCell>();

	private List<LGridAnimCell> _activeCells = new List<LGridAnimCell>();

	private HashSet<int> _animatingItems = new HashSet<int>();

	private Dictionary<int, Coroutine> _coroutineDict = new Dictionary<int, Coroutine>();

	public bool Show
	{
		get
		{
			return _show;
		}
		set
		{
			if (_show != value)
			{
				_show = value;
				OnStatesChange();
			}
		}
	}

	public List<LGridAnimCell> CellList
	{
		get
		{
			if (cellListDirty)
			{
				GetActiveCells();
				cellListDirty = false;
			}
			return _activeCells;
		}
	}

	private void OnEnable()
	{
		Init();
	}

	private void OnDisable()
	{
		if (autoReset)
		{
			animTrigger = initStatus;
		}
		foreach (KeyValuePair<int, Coroutine> item in _coroutineDict)
		{
			StopCoroutine(item.Value);
		}
		_coroutineDict.Clear();
		_animatingItems.Clear();
	}

	private void OnStatesChange()
	{
		if (gameObject.activeInHierarchy)
		{
			if (Show)
			{
				PlayAnim();
			}
			else
			{
				HideAnim();
			}
		}
	}

	private void Init()
	{
		_activeCells = new List<LGridAnimCell>();
		CollectCells();
		if (statusDirty)
		{
			initStatus = animTrigger;
			statusDirty = false;
		}
		if (autoReset)
		{
			animTrigger = initStatus;
		}
		_show = animTrigger;
		Show = animTrigger;
		if (autoFreshAnim)
		{
			OnStatesChange();
		}
		else
		{
			SetStatus();
		}
	}

	private void CollectCells()
	{
		LGridAnimCell[] componentsInChildren = GetComponentsInChildren<LGridAnimCell>();
		_cells.Clear();
		LGridAnimCell[] array = componentsInChildren;
		foreach (LGridAnimCell item in array)
		{
			_cells.Add(item);
		}
		foreach (LGridAnimCell cell in _cells)
		{
			if (!string.IsNullOrEmpty(showAnim))
			{
				cell.ShowAnim = showAnim;
			}
			if (!string.IsNullOrEmpty(hideAnim))
			{
				cell.HideAnim = hideAnim;
			}
			if (!string.IsNullOrEmpty(showAudio))
			{
				cell.ShowAudio = showAudio;
			}
			if (!string.IsNullOrEmpty(hideAudio))
			{
				cell.HideAudio = hideAudio;
			}
			cell.onChange = OnCellChange;
		}
		cellListDirty = true;
	}

	private void GetActiveCells()
	{
		_activeCells = new List<LGridAnimCell>();
		if (_cells == null || _cells.Count == 0)
		{
			CollectCells();
		}
		foreach (LGridAnimCell cell in _cells)
		{
			if (cell.gameObject.activeInHierarchy && cell.enabled)
			{
				_activeCells.Add(cell);
			}
		}
	}

	private void OnCellChange()
	{
		cellListDirty = true;
	}

	private void OnValidate()
	{
		Show = animTrigger;
	}

	private void OnDidApplyAnimationProperties()
	{
		Show = animTrigger;
	}

	private void OnTransformChildrenChanged()
	{
		CollectCells();
		if (autoFreshAnim)
		{
			OnStatesChange();
		}
	}

	private void PlayAnim()
	{
		float num = globalDelay;
		foreach (LGridAnimCell cell in CellList)
		{
			cell.SetStatus(show: false);
			cell.PlayAnim(num, show: true);
			num += cellDelay;
		}
	}

	private void HideAnim()
	{
		float delay = 0f;
		foreach (LGridAnimCell cell in CellList)
		{
			cell.SetStatus(show: true);
			cell.PlayAnim(delay, show: false);
		}
	}

	private void SetStatus()
	{
		foreach (LGridAnimCell cell in CellList)
		{
			cell.SetStatus(Show);
		}
	}
}
