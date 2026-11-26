namespace Lens.Gameplay.UI;

public class MapLvTabData
{
	public int index;

	public int difficultLv;

	public string romanNumeral;

	public string title;

	public bool isCurrent;

	public int enemyLevelMin;

	public int enemyLevelMax;

	public string potentialLimitInfo;

	public string desc;

	public bool isUnlocked;

	public MapLvTabData(int index, string romanNumeral, string title, bool isCurrent, int enemyLevelMin, int enemyLevelMax, string potentialLimitInfo = null, int difficultLv = 0, string desc = null, bool isUnlocked = true)
	{
		this.index = index;
		this.difficultLv = ((difficultLv > 0) ? difficultLv : (index + 1));
		this.romanNumeral = romanNumeral ?? "";
		this.title = title ?? "";
		this.isCurrent = isCurrent;
		this.enemyLevelMin = enemyLevelMin;
		this.enemyLevelMax = enemyLevelMax;
		this.potentialLimitInfo = potentialLimitInfo;
		this.desc = desc ?? "";
		this.isUnlocked = isUnlocked;
	}
}
