using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;

namespace Lens.Gameplay.UI;

public class MapOculusNode : MapNode
{
	public MapOculusNode()
	{
	}

	public MapOculusNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		return base.CheckShow(mapData);
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		base.RefreshState(mapData);
		int num = ((worldMapId > 0) ? worldMapId : id);
		bool flag = AzurWorld.MapMgr.CheckMapObjectComplete(num);
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
		bool flag2 = CheckShow(mapData);
		if (data.playableFinishPerform == 1)
		{
			SetShow(flag2);
			isDoneGo.transform.ActiveTrans(flag2 & flag);
			return;
		}
		isDoneGo.transform.ActiveTrans(isActive: false);
		if (data.playableFinishPerform == 2)
		{
			SetShow(flag2 && !flag);
		}
	}

	public override void LoadIconBg()
	{
		if (isBigMap)
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
		else
		{
			base.LoadIconBg();
		}
	}
}
