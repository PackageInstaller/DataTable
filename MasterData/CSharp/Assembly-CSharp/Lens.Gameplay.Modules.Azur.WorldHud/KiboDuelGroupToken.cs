namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class KiboDuelGroupToken : WorldHudDefine.IUserTokenData
{
	public int groupId { get; set; }

	public string iconPath { get; set; }

	public string backgroundPath { get; set; }

	public string iconPathStar { get; set; }

	public string backgroundPathStar { get; set; }
}
