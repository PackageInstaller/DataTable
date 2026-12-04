using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EquipSkin : UIBaseData
{
	public ItemEquipmentData equipItem { get; private set; }

	public int equipSkinCid { get; private set; }

	public CfgEquipSkin cfgEquipSkin { get; private set; }

	public UD_EquipSkin Sync(ItemEquipmentData equipItem, int equipSkinCid)
	{
		this.equipItem = equipItem;
		this.equipSkinCid = equipSkinCid;
		cfgEquipSkin = TableCenter.equipSkin.Get(this.equipSkinCid);
		return this;
	}

	public void Clear()
	{
		equipItem = null;
		equipSkinCid = 0;
		cfgEquipSkin = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_EquipSkin NewFromPool()
	{
		return ClassPool<UD_EquipSkin>.Get();
	}
}
