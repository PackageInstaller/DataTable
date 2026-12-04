using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_StoryOptionItem : UIBaseNode
{
	protected class UIB_UINStoryOptionItem
	{
		public ExButton btn_option { get; protected set; }

		public ExText btn_text { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			Variable variableByName = __binding.GetVariableByName("btn_option");
			btn_option = variableByName.GetValue<ExButton>();
			Variable variableByName2 = __binding.GetVariableByName("btn_text");
			btn_text = variableByName2.GetValue<ExText>();
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private int index;

	private Action<int> clickEvent;

	protected UIB_UINStoryOptionItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UINStoryOptionItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.btn_option.AddClickEvent(OnBtnOptionClicked);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void InitOptionItem(int index, string content, Action<int> clickEvent)
	{
		this.index = index;
		this.clickEvent = clickEvent;
		ui.btn_text.text = content;
	}

	private void OnBtnOptionClicked()
	{
		clickEvent?.Invoke(index);
	}

	protected override void OnDispose()
	{
	}
}
