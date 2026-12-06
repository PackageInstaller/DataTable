using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;

namespace GameLogic.GameModules.MessageModule;

public struct ExploreDialogProcess
{
	public GameData_ExploreDialog Data;

	public List<VecStrInt> Selects;

	public ExploreDialogProcess(GameData_ExploreDialog data)
	{
		Data = data;
		Selects = new List<VecStrInt>();
		if (data == null)
		{
			return;
		}
		for (int i = 0; i < Data.select.Length; i++)
		{
			if (string.IsNullOrEmpty(Data.select[i]))
			{
				continue;
			}
			string[] array = Data.select[i].Split(';');
			if (array.Length >= 2)
			{
				string in_x = array[0];
				int.TryParse(array[1], out var result);
				if (result > 0)
				{
					Selects.Add(new VecStrInt(in_x, result));
				}
			}
		}
	}

	public void Excute()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ExploreDialog_RefreshDialog>()?.Invoke(Data);
		if (Selects != null && Selects.Count > 0)
		{
			List<VecStrInt> selects = Selects;
			GameTimer.Create(ExploreDialogManager.DIALOG_DURATION, null, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_ExploreDialog_RefreshSelects>()?.Invoke(selects);
			});
		}
	}

	public void Dispose()
	{
		Data = null;
		Selects.Clear();
		Selects = null;
	}
}
