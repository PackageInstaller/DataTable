using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonTitleValue : UIBaseNode
{
	protected class UIB_UIN_CommonTitleValue
	{
		public ExText textTitle { get; protected set; }

		public ExText textValue { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTitle", out var value);
			textTitle = value;
			__binding.TryGetVariableValue<ExText>("textValue", out var value2);
			textValue = value2;
		}
	}

	protected UIB_UIN_CommonTitleValue ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonTitleValue();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void Show(string strValue, string strTitle = null)
	{
		Show();
		SetTitle(strTitle);
		SetValue(strValue);
	}

	private void SetTitle(string str, bool isActive = true)
	{
		if (!(ui.textTitle == null))
		{
			ui.textTitle.SetActive(isActive);
			if (isActive && str != null)
			{
				ui.textTitle.text = str;
			}
		}
	}

	private void SetValue(string str, bool isActive = true)
	{
		if (!(ui.textValue == null))
		{
			ui.textValue.SetActive(isActive);
			if (isActive && str != null)
			{
				ui.textValue.text = str;
			}
		}
	}

	public void SetState(int state)
	{
		SetTitleState(state);
		SetValueState(state);
	}

	private void SetTitleState(int state)
	{
		_ = ui.textTitle == null;
	}

	private void SetValueState(int state)
	{
		_ = ui.textTitle == null;
	}

	protected override void OnDispose()
	{
	}
}
