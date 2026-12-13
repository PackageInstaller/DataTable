using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

public class CommandLineModuleMakeMoneyGame : CommandLineModule
{
	protected void Start()
	{
		commands.Add("makemoneygamecomplete", MakeMoneyGameComplete);
	}

	private void MakeMoneyGameComplete(string[] _1)
	{
		if (_1.Length != 7)
		{
			CommandLineCore.PrintWarning("该指令需要五个参数。1.获得的铜币数 2.获得的银币数 3.获得的金币数 4.点中的炸弹数 5.分数偏差值");
			return;
		}
		for (int i = 2; i < _1.Length; i++)
		{
			if (!int.TryParse(_1[i], out var _))
			{
				CommandLineCore.PrintWarning("指令的参数包括非数字字符");
				return;
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int j = 2; j < _1.Length - 1; j++)
		{
			dictionary.set_Item(j - 1, int.Parse(_1[j]));
		}
		int num = int.Parse(_1[_1.Length - 1]);
		TianLuNaCaiGameCompleteNetTask tianLuNaCaiGameCompleteNetTask = new TianLuNaCaiGameCompleteNetTask(dictionary, num, DateTime.Now.ToFileTime());
		tianLuNaCaiGameCompleteNetTask.EventOnStop += (Task task) =>
		{
			TianLuNaCaiGameCompleteNetTask tianLuNaCaiGameCompleteNetTask2 = task as TianLuNaCaiGameCompleteNetTask;
			if (tianLuNaCaiGameCompleteNetTask2.IsNetworkError)
			{
				CommandLineCore.PrintError("MakeMoneyGame : NetWorkError");
			}
			else if (tianLuNaCaiGameCompleteNetTask2.Result == 0)
			{
				CommandLineCore.PrintSuccess("指令成功. 进入天禄纳财游戏入口查看");
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tianLuNaCaiGameCompleteNetTask2.Result);
			}
		};
		tianLuNaCaiGameCompleteNetTask.Start();
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MakeMoneyGameComplete: 完成一场天禄纳财小游戏。参数: 获得的铜币数，获得的银币数，获得的金币数，点中的炸弹数, 分数偏差值");
		CommandLineCore.Print(stringBuilder.ToString());
	}
}
