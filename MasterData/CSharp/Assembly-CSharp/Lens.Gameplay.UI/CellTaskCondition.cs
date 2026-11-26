using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellTaskCondition : UIModule
{
	private LTextMeshProUGUI m_ConditionText;

	private LToggle m_ConditionToggle;

	public void RefreshView(string condition, bool isOn)
	{
		SetConditionText(condition);
		SetConditionToggle(isOn);
	}

	public void RefreshColor(Color color)
	{
		SetConditionColor(color);
	}

	public override void Created()
	{
		InitStaticUI();
	}

	public override void Destroy()
	{
		base.Destroy();
		ClearStaticUI();
	}

	private void InitStaticUI()
	{
		m_ConditionToggle = bind.GetComponent<LToggle>("toggle_condition");
		m_ConditionText = bind.GetComponent<LTextMeshProUGUI>("txt_condition");
		if (m_ConditionToggle == null)
		{
			MJLog.LogError("CellTaskCondition Get toggle_condition failed, gameobject name: {0}", gameObject.name);
		}
		if (m_ConditionText == null)
		{
			MJLog.LogError("CellTaskCondition Get txt_condition failed, gameobject name: {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_ConditionToggle = null;
		m_ConditionText = null;
	}

	private void SetConditionText(string text)
	{
		if (!(m_ConditionText == null))
		{
			m_ConditionText.text = text;
		}
	}

	private void SetConditionColor(Color color)
	{
		if (!(m_ConditionText == null))
		{
			m_ConditionText.color = color;
		}
	}

	private void SetConditionToggle(bool isOn)
	{
		if (!(m_ConditionToggle == null))
		{
			m_ConditionToggle.isOn = isOn;
		}
	}
}
