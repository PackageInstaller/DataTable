using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldPlayable.TaskTrace;

[Serializable]
public class NpcAlertConfig
{
	[Name("绝对区域半径", 0)]
	public BBParameter<float> strongAlertRadius;

	[Name("视线距离", 0)]
	public BBParameter<float> weakAlertRadius;

	[Name("视线角度", 0)]
	public BBParameter<float> weakAlertAngle;

	[Name("警戒范围高度", 0)]
	public BBParameter<float> alertHeight;

	[Name("警戒保留时间", 0)]
	public BBParameter<float> alertValueKeepTime;

	[Name("警戒范围内警戒值增幅", 0)]
	public BBParameter<float> weakAlertValueAdd;

	[Name("绝对区域内警戒值增幅", 0)]
	public BBParameter<float> strongAlertValueAdd;

	[Name("一般情况下警戒值降幅", 0)]
	public BBParameter<float> commonAlertValueDel;

	[Name("强警戒临界值", 0)]
	public BBParameter<float> strongAlertValueEdge;

	[Name("警戒Hud模式", 0)]
	public BBParameter<EAlertHudShowMode> hudShowMode;

	public NpcAlertData GetData()
	{
		return new NpcAlertData
		{
			strongAlertRadius = strongAlertRadius.value,
			weakAlertRadius = weakAlertRadius.value,
			weakAlertAngle = weakAlertAngle.value,
			alertHeight = alertHeight.value,
			alertValueKeepTime = alertValueKeepTime.value,
			weakAlertValueAdd = weakAlertValueAdd.value,
			strongAlertValueAdd = strongAlertValueAdd.value,
			commonAlertValueDel = commonAlertValueDel.value,
			strongAlertValueEdge = strongAlertValueEdge.value,
			hudShowMode = hudShowMode.value
		};
	}
}
