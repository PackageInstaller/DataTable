using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SourceFrom : UIBaseNode
{
	protected class UIB_UIN_SourceFrom
	{
		public ExButton buttonFrom { get; protected set; }

		public ExText textSource { get; protected set; }

		public GameObject lockNode { get; protected set; }

		public GameObject unlcokNode { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonFrom", out var value);
			buttonFrom = value;
			__binding.TryGetVariableValue<ExText>("textSource", out var value2);
			textSource = value2;
			__binding.TryGetVariableValue<GameObject>("lockNode", out var value3);
			lockNode = value3;
			__binding.TryGetVariableValue<GameObject>("unlcokNode", out var value4);
			unlcokNode = value4;
		}
	}

	private int _jumpCid;

	protected UIB_UIN_SourceFrom ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SourceFrom();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.buttonFrom.onClick.AddListener(OnBtnFrom);
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int jumpCid)
	{
		Show();
		_jumpCid = jumpCid;
		CfgJump cfgJump = TableCenter.jump.Get(_jumpCid);
		ui.textSource.text = cfgJump.Des;
		bool flag = Singleton<FunctionModule>.Instance.CheckIsOpen(cfgJump.FunctionOpen);
		ui.lockNode.SetActive(!flag);
		ui.unlcokNode.SetActive(flag);
	}

	private void OnBtnFrom()
	{
		CfgJump cfgJump = TableCenter.jump.Get(_jumpCid);
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(cfgJump.FunctionOpen))
		{
			Singleton<JumpModule>.Instance.JumpTo(_jumpCid).Forget();
		}
	}
}
