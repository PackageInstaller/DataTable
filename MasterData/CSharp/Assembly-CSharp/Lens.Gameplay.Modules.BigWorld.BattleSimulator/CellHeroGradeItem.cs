using System;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellHeroGradeItem : CellBaseItem
{
	private int _gradeId;

	private Action<int> m_callBack;

	private Func<int, string> m_nameAction;

	public void SetId(int id, Action<int> callBack, Func<int, string> nameAction)
	{
		_gradeId = id;
		m_callBack = callBack;
		m_nameAction = nameAction;
		Refresh();
	}

	private void Refresh()
	{
		txt_name.text = m_nameAction(_gradeId);
	}

	private void OnEnable()
	{
		onClick?.onClick.AddListener(OnClickDown);
	}

	private void OnClickDown()
	{
		m_callBack?.Invoke(_gradeId);
	}

	private void OnDisable()
	{
		onClick?.onClick.RemoveListener(OnClickDown);
	}

	private void OnDestroy()
	{
		m_callBack = null;
	}
}
