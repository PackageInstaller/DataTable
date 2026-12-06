namespace GameLogic.Helper;

public class GotoSepcial : FuncGoto
{
	private int _type;

	private int _param1;

	public bool CheckOpen()
	{
		return true;
	}

	public GotoSepcial(string path)
	{
		string[] array = path.Split(";");
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _type);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _param1);
		}
	}

	public void GotoPage()
	{
		if (_type == 1)
		{
			HelperGotoUI.Go(10 + ";" + _param1);
		}
		else if (_type != 2 && _type == 3)
		{
			CommonUI.ShowCatalogCharacterView(_param1);
		}
	}

	public void Dispose()
	{
		_type = 0;
	}
}
