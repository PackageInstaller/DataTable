using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class RegisterModel : IDataModel
{
	private static readonly string DEFAUL_NAME = "UI_Register_DefaultName";

	public int Gender { get; set; }

	public string Name { get; set; }

	public void ResetName()
	{
		Name = Localization.Get(DEFAUL_NAME + Gender);
	}

	public void Reset()
	{
		Gender = 1;
		ResetName();
	}

	public void Dispose()
	{
	}
}
