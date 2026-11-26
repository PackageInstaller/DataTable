using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("显示飘字", 0)]
[Description("显示飘字")]
public class ShowFlyMsgAction : UIOneBaseAction
{
	[Name("提示类型", 0)]
	public BBParameter<EShowFlyMsgType> flyMsgType;

	[Name("提示文本", 0)]
	public BBParameter<string> msgStr;

	protected override string info => $"显示飘字<b><color=#FF6C6C>[{msgStr}]</color></b>";

	protected override bool OnPlay()
	{
		string value = msgStr.value;
		bool isWordsKey = flyMsgType.value != EShowFlyMsgType.Default;
		string param = null;
		if (flyMsgType.value == EShowFlyMsgType.ParamUseFilterMarkName && entity.entity is WorldEntity worldEntity)
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldEntity.worldData.worldMapId, worldEntity.worldData.worldId);
			if (data != null)
			{
				TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(data.filterMark);
				if (data2 != null)
				{
					param = data2.name.value;
				}
			}
		}
		WorldAdapter.ShowFlyMsg(value, isWordsKey, param);
		return true;
	}
}
