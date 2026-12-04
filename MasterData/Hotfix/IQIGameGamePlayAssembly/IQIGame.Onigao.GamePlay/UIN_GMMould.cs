using System;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GMMould : UIBaseNode
{
	protected class UIB_CMDMould
	{
		public ExButton btnConfirm { get; protected set; }

		public ExInputField inputCmdValue { get; protected set; }

		public ExText iD { get; protected set; }

		public ExText title { get; protected set; }

		public ExText cmd { get; protected set; }

		public ExText placeholder { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value);
			btnConfirm = value;
			__binding.TryGetVariableValue<ExInputField>("inputCmdValue", out var value2);
			inputCmdValue = value2;
			__binding.TryGetVariableValue<ExText>("iD", out var value3);
			iD = value3;
			__binding.TryGetVariableValue<ExText>("title", out var value4);
			title = value4;
			__binding.TryGetVariableValue<ExText>("cmd", out var value5);
			cmd = value5;
			__binding.TryGetVariableValue<ExText>("placeholder", out var value6);
			placeholder = value6;
		}
	}

	private const int MaxHistoryEntries = 30;

	private UD_GMCmd uiData;

	protected UIB_CMDMould ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_CMDMould();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(UD_GMCmd data)
	{
		uiData = data;
		ui.btnConfirm.SetActive(uiData != null);
		if (uiData != null)
		{
			Show();
			ui.iD.text = uiData.cid.ToString();
			ui.title.text = uiData.name;
			ui.cmd.text = uiData.cmd;
			ui.inputCmdValue.text = uiData.cmdValue;
			ui.placeholder.text = uiData.cfgCmd.Remark2;
		}
	}

	private void OnClickConfirm()
	{
		string text = ui.inputCmdValue.text.Trim();
		string cmd = uiData.cmd;
		string cmdArgs = text;
		(belongWindow as UIGMList).SendCmd(cmd, cmdArgs);
		AddHistory(cmd, cmdArgs);
	}

	private void AddHistory(string cmd, string cmdArgs)
	{
		PlayerPreferenceString playerPreferenceString = new PlayerPreferenceString("Game_GMHistory", string.Empty);
		string text = playerPreferenceString.Value;
		string[] array = (from s in text.Split('\n')
			where !string.IsNullOrEmpty(s)
			select s).ToArray();
		if (array.Length == 30)
		{
			array[array.Length - 1] = "";
			text = string.Join("\n", array);
		}
		text = ((!(cmd == "exec")) ? (cmd + "|" + DateTime.Now.ToString() + "|" + uiData.name + "|" + cmdArgs + "\n" + text) : (cmd + "|" + DateTime.Now.ToString() + "|" + cmdArgs + "\n" + text));
		playerPreferenceString.Value = text;
	}
}
