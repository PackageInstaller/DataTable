using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UINServerNode : UIBaseNode
{
	protected class UIB_UINServerNode
	{
		public ExButton btn_serverNode { get; protected set; }

		public ExText tex_ServerId { get; protected set; }

		public ExText tex_ServerName { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			Variable variableByName = __binding.GetVariableByName("btn_serverNode");
			btn_serverNode = variableByName.GetValue<ExButton>();
			Variable variableByName2 = __binding.GetVariableByName("tex_ServerId");
			tex_ServerId = variableByName2.GetValue<ExText>();
			Variable variableByName3 = __binding.GetVariableByName("tex_ServerName");
			tex_ServerName = variableByName3.GetValue<ExText>();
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

	public LoginResponseServerInfo serverInfo;

	private Action<UINServerNode> clickEvent;

	protected UIB_UINServerNode ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UINServerNode();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.btn_serverNode.AddClickEvent(OnBtnSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void InitServerInfo(LoginResponseServerInfo serverInfo, Action<UINServerNode> clickEvent)
	{
		this.serverInfo = serverInfo;
		this.clickEvent = clickEvent;
		ui.tex_ServerId.text = serverInfo.serverId;
		ui.tex_ServerName.text = serverInfo.serverName;
	}

	private void OnBtnSelected()
	{
		clickEvent?.Invoke(this);
	}

	protected override void OnDispose()
	{
	}
}
