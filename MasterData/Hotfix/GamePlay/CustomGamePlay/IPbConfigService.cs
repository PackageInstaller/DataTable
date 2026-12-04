using System.Collections.Generic;
using CSnap.Core;
using cfg;

namespace CustomGamePlay;

public interface IPbConfigService : IService
{
	Tables GetTables();

	void LoadBulletBehaviorJson(Dictionary<int, BulletLogicBehaviorGroup> bulletBehaviorGroupDic);

	Dictionary<string, EditorLogicTimelineDataBase> GetAllAbilityLogicTimeLine();
}
