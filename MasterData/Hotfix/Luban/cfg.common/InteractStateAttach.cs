using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InteractStateAttach : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int RelativeState;

	public readonly List<int> EventStatisticsParam;

	public readonly int TeamScore;

	public readonly List<int> TeamCoin;

	public readonly int BossProgress;

	public readonly List<int> DropIdList;

	public readonly Dictionary<int, float> PropPack;

	public readonly int PassiveSkillGroupId;

	public readonly List<int> EnterPassiveSkillList;

	public readonly List<int> ExitPassiveSkillList;

	public readonly List<int> EnterPassiveSkillListTeam;

	public readonly List<int> ExitPassiveSkillListTeam;

	public readonly List<int> EnterPassiveSkillListEnemy;

	public readonly List<int> ExitPassiveSkillListEnemy;

	public readonly List<int> MaskBuffTagList;

	public readonly int AoeID;

	public readonly List<int> OccupyParams;

	public readonly bool Silence;

	public readonly int NavMeshAction;

	public readonly string ChangeServerRes;

	public readonly string ChangeClientRes;

	public readonly List<int> TimeChangeState;

	public readonly int ShowsSceneIcon;

	public readonly int MapIcon;

	public readonly EInteractCommonAttachActionType CommonEvent;

	public readonly List<int> CommonEventIntParam;

	public readonly int InGameScore;

	public readonly int ARAMBuffTips;

	public readonly string TriggerSoundEffect;

	public const int __ID__ = -838945411;

	public InteractStateAttach(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		RelativeState = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EventStatisticsParam = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			EventStatisticsParam.Add(item);
		}
		TeamScore = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TeamCoin = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			TeamCoin.Add(item2);
		}
		BossProgress = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		DropIdList = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			DropIdList.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		PropPack = new Dictionary<int, float>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key = _buf.ReadInt();
			float value = _buf.ReadFloat();
			PropPack.Add(key, value);
		}
		PassiveSkillGroupId = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnterPassiveSkillList = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item4 = _buf.ReadInt();
			EnterPassiveSkillList.Add(item4);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExitPassiveSkillList = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item5 = _buf.ReadInt();
			ExitPassiveSkillList.Add(item5);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnterPassiveSkillListTeam = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item6 = _buf.ReadInt();
			EnterPassiveSkillListTeam.Add(item6);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExitPassiveSkillListTeam = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item7 = _buf.ReadInt();
			ExitPassiveSkillListTeam.Add(item7);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnterPassiveSkillListEnemy = new List<int>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			int item8 = _buf.ReadInt();
			EnterPassiveSkillListEnemy.Add(item8);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExitPassiveSkillListEnemy = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item9 = _buf.ReadInt();
			ExitPassiveSkillListEnemy.Add(item9);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		MaskBuffTagList = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item10 = _buf.ReadInt();
			MaskBuffTagList.Add(item10);
		}
		AoeID = _buf.ReadInt();
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		OccupyParams = new List<int>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			int item11 = _buf.ReadInt();
			OccupyParams.Add(item11);
		}
		Silence = _buf.ReadBool();
		NavMeshAction = _buf.ReadInt();
		ChangeServerRes = _buf.ReadString();
		ChangeClientRes = _buf.ReadString();
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		TimeChangeState = new List<int>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			int item12 = _buf.ReadInt();
			TimeChangeState.Add(item12);
		}
		ShowsSceneIcon = _buf.ReadInt();
		MapIcon = _buf.ReadInt();
		CommonEvent = (EInteractCommonAttachActionType)_buf.ReadInt();
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		CommonEventIntParam = new List<int>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			int item13 = _buf.ReadInt();
			CommonEventIntParam.Add(item13);
		}
		InGameScore = _buf.ReadInt();
		ARAMBuffTips = _buf.ReadInt();
		TriggerSoundEffect = _buf.ReadString();
	}

	public static InteractStateAttach DeserializeInteractStateAttach(ByteBuf _buf)
	{
		return new InteractStateAttach(_buf);
	}

	public override int GetTypeId()
	{
		return -838945411;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",relativeState:" + RelativeState + ",eventStatisticsParam:" + StringUtil.CollectionToString(EventStatisticsParam) + ",teamScore:" + TeamScore + ",teamCoin:" + StringUtil.CollectionToString(TeamCoin) + ",bossProgress:" + BossProgress + ",dropIdList:" + StringUtil.CollectionToString(DropIdList) + ",propPack:" + StringUtil.CollectionToString(PropPack) + ",PassiveSkillGroupId:" + PassiveSkillGroupId + ",enterPassiveSkillList:" + StringUtil.CollectionToString(EnterPassiveSkillList) + ",exitPassiveSkillList:" + StringUtil.CollectionToString(ExitPassiveSkillList) + ",enterPassiveSkillListTeam:" + StringUtil.CollectionToString(EnterPassiveSkillListTeam) + ",exitPassiveSkillListTeam:" + StringUtil.CollectionToString(ExitPassiveSkillListTeam) + ",enterPassiveSkillListEnemy:" + StringUtil.CollectionToString(EnterPassiveSkillListEnemy) + ",exitPassiveSkillListEnemy:" + StringUtil.CollectionToString(ExitPassiveSkillListEnemy) + ",MaskBuffTagList:" + StringUtil.CollectionToString(MaskBuffTagList) + ",aoeID:" + AoeID + ",occupyParams:" + StringUtil.CollectionToString(OccupyParams) + ",silence:" + Silence + ",navMeshAction:" + NavMeshAction + ",changeServerRes:" + ChangeServerRes + ",changeClientRes:" + ChangeClientRes + ",timeChangeState:" + StringUtil.CollectionToString(TimeChangeState) + ",showsSceneIcon:" + ShowsSceneIcon + ",MapIcon:" + MapIcon + ",commonEvent:" + CommonEvent.ToString() + ",commonEventIntParam:" + StringUtil.CollectionToString(CommonEventIntParam) + ",InGameScore:" + InGameScore + ",ARAMBuffTips:" + ARAMBuffTips + ",TriggerSoundEffect:" + TriggerSoundEffect + ",}";
	}
}
