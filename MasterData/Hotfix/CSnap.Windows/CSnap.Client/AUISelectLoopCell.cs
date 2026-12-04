using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public abstract class AUISelectLoopCell : AUILoopCell
{
	private bool IsToggle;

	[Header("Button/Toggle任选其一")]
	[SerializeField]
	protected Button m_btn;

	[SerializeField]
	protected Toggle m_toggle;

	protected ISelectScrollHandler _selectHandler;

	protected bool IsSelect
	{
		get
		{
			if (_selectHandler != null)
			{
				return _selectHandler.CheckIsSelect(_index);
			}
			return false;
		}
	}

	public override void InitCell(ISelectScrollHandler handlder)
	{
		if (handlder != null)
		{
			_selectHandler = handlder;
		}
		if (m_btn == null)
		{
			TryGetComponent<Button>(out var component);
			if (component != null)
			{
				m_btn = component;
				IsToggle = false;
			}
		}
		else
		{
			IsToggle = false;
		}
		if (m_toggle == null)
		{
			TryGetComponent<Toggle>(out var component2);
			if (component2 != null)
			{
				m_toggle = component2;
				IsToggle = true;
			}
		}
		else
		{
			IsToggle = true;
		}
		if (IsToggle)
		{
			m_toggle.onValueChanged.AddListener(OnToggleClick);
		}
		else if (m_btn != null)
		{
			m_btn.onClick.AddListener(Click);
		}
		base.InitCell(_selectHandler);
	}

	public override void UpdateCell(IList dataList, int index, bool playUpdateAnim = true)
	{
		if (_index == -1)
		{
			PlayAudio();
		}
		_index = index;
		OnUpdateCell(dataList, index);
		if (playUpdateAnim)
		{
			PlayUpdateAnim();
		}
		else
		{
			PlayIdleAnim();
		}
	}

	public override void RecycleCell()
	{
		OnSelected(isSelect: false);
		base.RecycleCell();
	}

	public override void ReleaseCell()
	{
		base.ReleaseCell();
		if (IsToggle)
		{
			m_toggle.onValueChanged.RemoveListener(OnToggleClick);
		}
		else if (m_btn != null)
		{
			m_btn.onClick.RemoveListener(Click);
		}
	}

	private void OnToggleClick(bool isOn)
	{
		if (ClickCheck())
		{
			if (_selectHandler != null)
			{
				_selectHandler.SetSelect(_index);
			}
		}
		else
		{
			m_toggle.SetIsOnWithoutNotify(!isOn);
		}
		OnClick();
	}

	private void Click()
	{
		if (ClickCheck() && _selectHandler != null && _selectHandler.CheckSelect(_index) && _selectHandler != null)
		{
			_selectHandler.SetSelect(_index);
		}
		OnClick();
	}

	public virtual bool ClickCheck()
	{
		return true;
	}

	public virtual void OnClick()
	{
	}

	public virtual void OnSelected(bool isSelect)
	{
		if (IsToggle)
		{
			m_toggle.SetIsOnWithoutNotify(isSelect);
		}
	}
}
