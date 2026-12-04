#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ShowBuffInfoController)]
public class ShowBuffInfoControllerAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && GamePlayStaticUtils.CheckIsLocalRole(OwnerWorld, senderId))
		{
			if (Config.ActionParamB.Count < 5)
			{
				Log.Error($"[ShowBuffInfoControllerAction]SkillAction参数ActionParamB数量不足。Config:{Config.Id}");
				return;
			}
			int byIndex = Config.ActionParamA.GetByIndex(0);
			int byIndex2 = Config.ActionParamB.GetByIndex(0);
			int byIndex3 = Config.ActionParamB.GetByIndex(1);
			int byIndex4 = Config.ActionParamB.GetByIndex(2);
			float scale = (float)Config.ActionParamB.GetByIndex(3) * 0.001f;
			bool isMirror = Config.ActionParamB.GetByIndex(4) != 0;
			float2 offset = new float2(byIndex2, byIndex3);
			BuffShowControllerSingletonComponent singletonComponent = OwnerWorld.GetSingletonComponent<BuffShowControllerSingletonComponent>();
			singletonComponent.BuffID = byIndex;
			singletonComponent.scale = scale;
			singletonComponent.IsMirror = isMirror;
			singletonComponent.Offset = offset;
			singletonComponent.UIType = byIndex4;
		}
	}
}
