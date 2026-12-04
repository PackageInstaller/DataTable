using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class EquipSkinItem : IReusableClass
{
	public int skinID;

	public bool isUnlocked;

	public bool isWear;

	public uint MaxStore => 5u;

	public void OnReset()
	{
		skinID = 0;
		isUnlocked = false;
		isWear = false;
	}
}
