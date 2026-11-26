using System;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class ModuleHomeBeltPlatformSetBeltParams : IClass
{
	public int SelectedIndex;

	public int BuildingId;

	public Action<int, int> OnClickCell;

	public Action<int, int> OnEnterCell;

	public Action<int, int> OnExitCell;

	public Action<int, int> OnPressCell;

	public Action OnChangeEmpty;

	public Action<int, int> OnTouchCell;

	public Action<int, int> OnDragCell;

	public Action<int, int> OnDragEndCell;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		OnClickCell = null;
		OnEnterCell = null;
		OnExitCell = null;
		OnPressCell = null;
		OnChangeEmpty = null;
		OnTouchCell = null;
		OnDragCell = null;
		OnDragEndCell = null;
	}
}
