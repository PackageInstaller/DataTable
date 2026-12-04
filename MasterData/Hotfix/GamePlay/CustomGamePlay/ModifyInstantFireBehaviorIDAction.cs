#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ModifyInstantFireBehaviorID)]
public class ModifyInstantFireBehaviorIDAction : SkillActionBase
{
	private bool _canRevertModify;

	private uint _targetEntityId;

	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (Config.ActionParamB.Count < 1 || Config.ActionParamA.Count < 1 || Config.ActionParamC.Count < 2)
		{
			Log.Error("配置错误，请检查技能行为:" + Config.Id + " SkillAction的Param配置");
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		EBehaviorGroupModifyType byIndex2 = (EBehaviorGroupModifyType)Config.ActionParamC.GetByIndex(0);
		_canRevertModify = Config.ActionParamC.GetByIndex(1) != 0;
		float applyRate = (float)Config.ActionParamC.GetByIndex(2, 1000) * 0.001f;
		int byIndex3 = Config.ActionParamC.GetByIndex(3, -1);
		bool flag = Config.ActionParamC.GetByIndex(4) == 1;
		Entity entity = OwnerWorld.GetEntity(num);
		if (entity == null)
		{
			Log.Warning("无法获取目标实体:" + num);
			return;
		}
		_targetEntityId = num;
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			Log.Warning("[SkillAction][InstantFireBullet] 目标" + _targetEntityId + " 不存在属性组件PropertyComponent,请检查");
			return;
		}
		bool flag2 = false;
		if (flag)
		{
			for (int i = 0; i < component.InstantFireBehaviorModifyInfoList.Count; i++)
			{
				FInstantFireBehaviorModifyInfo value = component.InstantFireBehaviorModifyInfoList[i];
				if (value.SkillID == Config.Id && value.BehaviorGroupID == byIndex)
				{
					value.ApplyTimes += byIndex3;
					component.InstantFireBehaviorModifyInfoList[i] = value;
					flag2 = true;
				}
			}
		}
		if (!flag || !flag2)
		{
			FInstantFireBehaviorModifyInfo item = new FInstantFireBehaviorModifyInfo
			{
				BehaviorGroupID = byIndex,
				ModifyType = byIndex2,
				ApplyRate = applyRate,
				ApplyTimes = byIndex3,
				SkillID = Config.Id
			};
			component.InstantFireBehaviorModifyInfoList.Add(item);
		}
	}
}
