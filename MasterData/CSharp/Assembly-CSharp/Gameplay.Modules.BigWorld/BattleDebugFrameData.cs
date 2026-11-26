using System.Collections.Generic;

namespace Gameplay.Modules.BigWorld;

public class BattleDebugFrameData
{
	public List<BattleDebugEntityData> EntityDatas = new List<BattleDebugEntityData>();

	public Dictionary<int, BattleDebugEntityData> EntityDataDic = new Dictionary<int, BattleDebugEntityData>();

	public BattleDebugCameraData CameraData = new BattleDebugCameraData();
}
