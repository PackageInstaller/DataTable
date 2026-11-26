using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellRogueSettleItems : UIModule
{
	private const string IMG_ICON = "img_Icon";

	private LImage m_ImgIcon;

	public override void Created()
	{
		m_ImgIcon = bind.GetComponent<LImage>("img_Icon");
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void Refresh(ERogueItemType itemType, int id)
	{
		switch (itemType)
		{
		case ERogueItemType.CarpItem:
		{
			string path = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(id).littleicon[0];
			m_ImgIcon.LoadSprite(path);
			break;
		}
		case ERogueItemType.DragonItem:
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(id);
			int index = 0;
			if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(id))
			{
				index = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(id).m_NowLevel - 1;
			}
			string icon = data.GetIcon(index);
			m_ImgIcon.LoadSprite(icon);
			break;
		}
		}
	}
}
