using System.Text;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

public class CommandLineModuleCookingGame : CommandLineModule
{
	protected void Start()
	{
		commands.Add("cookinggamecomplete", CompleteCookinGame);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CookingGameComplete : 这个命令需要两个参数：1.菜品id 2.获得的熟练度");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void CompleteCookinGame(string[] _1)
	{
		if (_1.Length != 4)
		{
			CommandLineCore.PrintWarning("这个命令需要两个参数：1.菜品id 2.获得的熟练度");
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
		int.TryParse(_1[2], out var result2);
		int.TryParse(_1[3], out var result3);
		CompleteCookingGameNetTask completeCookingGameNetTask = new CompleteCookingGameNetTask(result2, result3);
		completeCookingGameNetTask.EventOnStop += (Task task) =>
		{
			CompleteCookingGameNetTask completeCookingGameNetTask2 = task as CompleteCookingGameNetTask;
			if (completeCookingGameNetTask2.IsNetworkError)
			{
				CommandLineCore.PrintError("CookingGameComplete : 网络错误");
			}
			if (completeCookingGameNetTask2.Result == 0)
			{
				CommandLineCore.PrintSuccess("指令成功. 进入烹饪小游戏菜单选择界面查看");
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(completeCookingGameNetTask2.Result);
			}
		};
		completeCookingGameNetTask.Start();
	}
}
