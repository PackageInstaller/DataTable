using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;

namespace IQIGame.Onigao.GamePlay;

public class UIN_UIGmHistoryCell : UIBaseNode
{
	protected class UIB_UIN_UIGmHistoryCell
	{
		public ExText txtCommandArgs { get; protected set; }

		public ExText txtName { get; protected set; }

		public ExText txtTime { get; protected set; }

		public ExButton btnExecute { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("txtCommandArgs", out var value);
			txtCommandArgs = value;
			__binding.TryGetVariableValue<ExText>("txtName", out var value2);
			txtName = value2;
			__binding.TryGetVariableValue<ExText>("txtTime", out var value3);
			txtTime = value3;
			__binding.TryGetVariableValue<ExButton>("btnExecute", out var value4);
			btnExecute = value4;
		}
	}

	private string cmd;

	private string args = "";

	protected UIB_UIN_UIGmHistoryCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_UIGmHistoryCell();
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

	protected override void AddUGUIListener()
	{
		ui.btnExecute.AddClickEvent(OnClickExecute);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickExecute()
	{
		(belongWindow as UIGMList).SendCmd(cmd, args);
	}

	internal void Show(string log)
	{
		string[] array = log.Split("|");
		cmd = array[0];
		if (cmd == "exec")
		{
			args = array[2];
			ui.txtTime.text = array[1];
			TableCenter.gmBatchCmd.DataMap.TryGetValue(int.Parse(args), out var value);
			ui.txtName.text = value.Remark;
		}
		else
		{
			if (array.Length == 4)
			{
				args = array[3];
			}
			string[] array2 = args.Split(" ");
			ui.txtName.text = array[2];
			if (array2.Length == 2)
			{
				ExText txtName = ui.txtName;
				txtName.text = txtName.text + "X" + array2[1];
			}
		}
		ui.txtCommandArgs.text = cmd + " " + args;
		ui.txtTime.text = array[1];
	}
}
