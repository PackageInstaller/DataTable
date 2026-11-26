using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellRogueCommonTxtImg : UIModule
{
	public override void Created()
	{
	}

	public void SetContent(string content)
	{
		LTextMeshProUGUI component = bind.GetComponent<LTextMeshProUGUI>("txt");
		if (component != null)
		{
			component.text = content;
		}
	}

	public void SetImage(string image)
	{
		LImage component = bind.GetComponent<LImage>("img");
		if (component != null)
		{
			component.LoadSprite(image);
		}
	}

	public void SetContent(string content, string image, string label = null)
	{
		SetContent(content);
		SetImage(image);
		if (label != null)
		{
			LTextMeshProUGUI component = bind.GetComponent<LTextMeshProUGUI>("lab");
			if (component != null)
			{
				component.text = label;
			}
		}
	}

	public void SetDragonId(int id)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(id);
		int index = 0;
		if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(id))
		{
			index = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(id).m_NowLevel - 1;
		}
		string icon = data.GetIcon(index);
		bind.GetComponent<LImage>("img").LoadSprite(icon);
	}
}
