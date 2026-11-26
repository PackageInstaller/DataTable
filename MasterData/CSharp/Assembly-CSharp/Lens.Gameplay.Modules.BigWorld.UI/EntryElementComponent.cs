using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class EntryElementComponent : BuffComponent
{
	public LImage img_buff;

	public LImage img_mask;

	public GameObject go_buff;

	public override void Refresh()
	{
		base.Refresh();
		if (element != null && !element.free && !(element.config == null))
		{
			TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementConfigId);
			if (!(data == null) && data.unitId.Length != 0)
			{
				go_buff.SetActive(value: true);
				img_mask.enabled = false;
				img_buff.LoadSprite(data.unitId[0]);
			}
		}
	}
}
