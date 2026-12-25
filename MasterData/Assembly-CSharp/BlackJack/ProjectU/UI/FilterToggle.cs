using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FilterToggle : UIToggleItemBase
{
	private bool m_isToggleLocked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle;

	public override string ToggleName
	{
		get
		{
			Transform transform = base.transform.Find("Text");
			if (transform == null)
			{
				return base.ToggleName;
			}
			Text component = transform.GetComponent<Text>();
			if (!(component == null))
			{
				return component.text;
			}
			return base.ToggleName;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_isToggleLocked = false;
	}

	private void Start()
	{
		m_toggle.onValueChanged.RemoveAllListeners();
		m_toggle.onValueChanged.AddListener(OnToggleChange);
	}

	public void OnToggleChange(bool p1)
	{
		if (!m_isToggleLocked)
		{
			OnToggleClick();
		}
	}

	public override void SetSelected(bool p1, bool p2 = true)
	{
		m_isToggleLocked = true;
		m_toggle.isOn = p1;
		m_toggle.SetIsOn(p1);
		m_isToggleLocked = false;
		base.SetSelected(p1, p2);
	}
}
