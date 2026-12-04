using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EquipTip : UIBaseData
{
	public ItemEquipmentData equip { get; private set; }

	public HeroData heroData { get; private set; }

	private void Init(ItemEquipmentData equip, HeroData heroData)
	{
		this.equip = equip;
		this.heroData = heroData;
	}

	public static UD_EquipTip Create(ItemEquipmentData equip, HeroData heroData)
	{
		UD_EquipTip uD_EquipTip = ClassPool<UD_EquipTip>.Get();
		uD_EquipTip.Init(equip, heroData);
		return uD_EquipTip;
	}

	public override void OnPoolReset()
	{
		equip = null;
		heroData = null;
	}
}
