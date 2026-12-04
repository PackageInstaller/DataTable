using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using cfg.AI;

namespace cfg.common;

public sealed class MonsterInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int MonsterName;

	public readonly int MonsterTypeId;

	public readonly int MonsterPropertyId;

	public readonly int HatredConfigId;

	public readonly string MainTree;

	public readonly string InitializeSubTree;

	public readonly string DecisionSubTree;

	public readonly string PatrolSubTree;

	public readonly string ReadySubTree;

	public readonly string CombatGuardSubTree;

	public readonly string CombatSubTree;

	public readonly string LeftArmCombatSubTree;

	public readonly string RightArmCombatSubTree;

	public readonly string NoneArmCombatSubTree;

	public readonly string LegCombatSubTree;

	public readonly string ExtraCombatSubTree;

	public readonly string FSMPath;

	public readonly string BehaviorTreePath;

	public readonly bool ForgetTargetWhenNoStimulusForTarget;

	public readonly bool EQSLimitDis;

	public readonly List<int> PassiveSkillGroupIds;

	public readonly Dictionary<int, int> SkillGroupItem;

	public readonly int Exp;

	public readonly int PveTeamScore;

	public readonly int BossProgress;

	public readonly LevelType LevelType;

	public readonly AvatarType MonsterType;

	public readonly ProcessType ProcessType;

	public readonly List<int> MoveArg;

	public readonly int MonsterSoundEffectindex;

	public readonly List<Dictionary<int, int>> MonsterIcon;

	public readonly int DetailTitleA;

	public readonly int DetailContentA;

	public readonly int DetailContentB;

	public readonly int InGameScore;

	public readonly int MiniMapIcon;

	public readonly short MiniMapShowLv;

	public readonly int CullingMode;

	public readonly int MinionIcon;

	public readonly int ShowCampOutline;

	public const int __ID__ = 87707756;

	public MonsterInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		MonsterName = _buf.ReadInt();
		MonsterTypeId = _buf.ReadInt();
		MonsterPropertyId = _buf.ReadInt();
		HatredConfigId = _buf.ReadInt();
		MainTree = _buf.ReadString();
		InitializeSubTree = _buf.ReadString();
		DecisionSubTree = _buf.ReadString();
		PatrolSubTree = _buf.ReadString();
		ReadySubTree = _buf.ReadString();
		CombatGuardSubTree = _buf.ReadString();
		CombatSubTree = _buf.ReadString();
		LeftArmCombatSubTree = _buf.ReadString();
		RightArmCombatSubTree = _buf.ReadString();
		NoneArmCombatSubTree = _buf.ReadString();
		LegCombatSubTree = _buf.ReadString();
		ExtraCombatSubTree = _buf.ReadString();
		FSMPath = _buf.ReadString();
		BehaviorTreePath = _buf.ReadString();
		ForgetTargetWhenNoStimulusForTarget = _buf.ReadBool();
		EQSLimitDis = _buf.ReadBool();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PassiveSkillGroupIds = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			PassiveSkillGroupIds.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		SkillGroupItem = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			SkillGroupItem.Add(key, value);
		}
		Exp = _buf.ReadInt();
		PveTeamScore = _buf.ReadInt();
		BossProgress = _buf.ReadInt();
		LevelType = (LevelType)_buf.ReadInt();
		MonsterType = (AvatarType)_buf.ReadInt();
		ProcessType = (ProcessType)_buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		MoveArg = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item2 = _buf.ReadInt();
			MoveArg.Add(item2);
		}
		MonsterSoundEffectindex = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterIcon = new List<Dictionary<int, int>>(num4);
		for (int l = 0; l < num4; l++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			Dictionary<int, int> dictionary = new Dictionary<int, int>(num5 * 3 / 2);
			for (int m = 0; m < num5; m++)
			{
				int key2 = _buf.ReadInt();
				int value2 = _buf.ReadInt();
				dictionary.Add(key2, value2);
			}
			MonsterIcon.Add(dictionary);
		}
		DetailTitleA = _buf.ReadInt();
		DetailContentA = _buf.ReadInt();
		DetailContentB = _buf.ReadInt();
		InGameScore = _buf.ReadInt();
		MiniMapIcon = _buf.ReadInt();
		MiniMapShowLv = _buf.ReadShort();
		CullingMode = _buf.ReadInt();
		MinionIcon = _buf.ReadInt();
		ShowCampOutline = _buf.ReadInt();
	}

	public static MonsterInstance DeserializeMonsterInstance(ByteBuf _buf)
	{
		return new MonsterInstance(_buf);
	}

	public override int GetTypeId()
	{
		return 87707756;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",monsterName:" + MonsterName + ",monsterTypeId:" + MonsterTypeId + ",monsterPropertyId:" + MonsterPropertyId + ",hatredConfigId:" + HatredConfigId + ",mainTree:" + MainTree + ",initializeSubTree:" + InitializeSubTree + ",decisionSubTree:" + DecisionSubTree + ",patrolSubTree:" + PatrolSubTree + ",readySubTree:" + ReadySubTree + ",combatGuardSubTree:" + CombatGuardSubTree + ",combatSubTree:" + CombatSubTree + ",leftArmCombatSubTree:" + LeftArmCombatSubTree + ",rightArmCombatSubTree:" + RightArmCombatSubTree + ",noneArmCombatSubTree:" + NoneArmCombatSubTree + ",LegCombatSubTree:" + LegCombatSubTree + ",ExtraCombatSubTree:" + ExtraCombatSubTree + ",FSMPath:" + FSMPath + ",behaviorTreePath:" + BehaviorTreePath + ",ForgetTargetWhenNoStimulusForTarget:" + ForgetTargetWhenNoStimulusForTarget + ",EQSLimitDis:" + EQSLimitDis + ",passiveSkillGroupIds:" + StringUtil.CollectionToString(PassiveSkillGroupIds) + ",skillGroupItem:" + StringUtil.CollectionToString(SkillGroupItem) + ",exp:" + Exp + ",pveTeamScore:" + PveTeamScore + ",bossProgress:" + BossProgress + ",levelType:" + LevelType.ToString() + ",MonsterType:" + MonsterType.ToString() + ",ProcessType:" + ProcessType.ToString() + ",moveArg:" + StringUtil.CollectionToString(MoveArg) + ",MonsterSoundEffectindex:" + MonsterSoundEffectindex + ",MonsterIcon:" + StringUtil.CollectionToString(MonsterIcon) + ",DetailTitleA:" + DetailTitleA + ",DetailContentA:" + DetailContentA + ",DetailContentB:" + DetailContentB + ",InGameScore:" + InGameScore + ",MiniMapIcon:" + MiniMapIcon + ",MiniMapShowLv:" + MiniMapShowLv + ",CullingMode:" + CullingMode + ",MinionIcon:" + MinionIcon + ",ShowCampOutline:" + ShowCampOutline + ",}";
	}
}
