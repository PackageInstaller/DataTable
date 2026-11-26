using System;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellHeroSkinItem : CellBaseItem
{
	private int m_heroSkinId;

	private Action<int> m_callBack;

	private Func<int, string> m_nameAction;

	public void SetId(int id, Action<int> callBack, Func<int, string> nameAction)
	{
		m_heroSkinId = id;
		m_callBack = callBack;
		m_nameAction = nameAction;
		Refresh();
	}

	private void Refresh()
	{
		txt_name.text = m_nameAction(m_heroSkinId);
	}

	private void OnEnable()
	{
		onClick?.onClick.AddListener(OnClickDown);
	}

	private void OnClickDown()
	{
		m_callBack?.Invoke(m_heroSkinId);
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
