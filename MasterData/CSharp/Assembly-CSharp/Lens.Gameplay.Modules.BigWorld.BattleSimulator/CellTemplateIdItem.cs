using System;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class CellTemplateIdItem : CellBaseItem
{
	private int m_templateId;

	private Action<int> m_callBack;

	private Func<int, string> m_nameAction;

	public void SetId(int id, Action<int> callBack, Func<int, string> nameAction)
	{
		m_templateId = id;
		m_callBack = callBack;
		m_nameAction = nameAction;
		Refresh();
	}

	private void Refresh()
	{
		if (m_templateId == 0)
		{
			txt_name.text = TDWordsTable.GetValue("residual_code_celltemplateiditem_01");
		}
		else
		{
			txt_name.text = m_nameAction(m_templateId);
		}
	}

	private void OnEnable()
	{
		onClick?.onClick.AddListener(OnClickDown);
	}

	private void OnClickDown()
	{
		m_callBack?.Invoke(m_templateId);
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
