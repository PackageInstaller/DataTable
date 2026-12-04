#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerInputComponentSerializer : ComponentSerializer<PlayerInputComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.InputRequest;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 26;

	protected override bool CanMergeCommand => true;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		float2 float5 = default;
		float5.x = lhs.ReadHalf();
		float5.y = lhs.ReadHalf();
		float2 float6 = default;
		float6.x = rhs.ReadHalf();
		float6.y = rhs.ReadHalf();
		flag = flag && float5.ValueEquals(float6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, float5, float6);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		int version7 = 0;
		int version8 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version7);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version8);
		flag = flag && version7 == version8;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, version7, version8);
			return flag;
		}
		int version9 = 0;
		int version10 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version9);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version10);
		flag = flag && version9 == version10;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, version9, version10);
			return flag;
		}
		int version11 = 0;
		int version12 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version11);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version12);
		flag = flag && version11 == version12;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, version11, version12);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		EAbilityInputAction eAbilityInputAction = (EAbilityInputAction)lhs.ReadByte();
		EAbilityInputAction eAbilityInputAction2 = (EAbilityInputAction)rhs.ReadByte();
		flag = flag && eAbilityInputAction.ValueEquals(eAbilityInputAction2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, eAbilityInputAction, eAbilityInputAction2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerInputComponent playerInputComponent = ComponentSerializer<PlayerInputComponent>.Cast(lhs);
		PlayerInputComponent playerInputComponent2 = ComponentSerializer<PlayerInputComponent>.Cast(rhs);
		if (playerInputComponent == null || playerInputComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerInputComponent.InputAxisMove.ValueEquals(playerInputComponent2.InputAxisMove);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.InputButtonMaskValue.Equals(playerInputComponent2.InputButtonMaskValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.SkillFPredictionKeys == playerInputComponent2.SkillFPredictionKeys;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.IsCloseAimList == playerInputComponent2.IsCloseAimList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.IsOpenAimList == playerInputComponent2.IsOpenAimList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.IsStartFireList == playerInputComponent2.IsStartFireList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.IsFiringList == playerInputComponent2.IsFiringList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.IsStopFireList == playerInputComponent2.IsStopFireList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerInputComponent.ReqSwitchToWeaponEntity.Equals(playerInputComponent2.ReqSwitchToWeaponEntity);
		if (!flag)
		{
			return flag;
		}
		return flag && playerInputComponent.BigSkillAbilityInputAction.ValueEquals(playerInputComponent2.BigSkillAbilityInputAction);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerInputComponent playerInputComponent = ComponentSerializer<PlayerInputComponent>.Cast(from);
		PlayerInputComponent playerInputComponent2 = ComponentSerializer<PlayerInputComponent>.Cast(to);
		if (playerInputComponent == null || playerInputComponent2 == null)
		{
			return;
		}
		playerInputComponent2.InputAxisMove = playerInputComponent.InputAxisMove;
		playerInputComponent2.InputButtonMaskValue = playerInputComponent.InputButtonMaskValue;
		playerInputComponent2.SkillFPredictionKeys.Clear();
		foreach (uint skillFPredictionKey in playerInputComponent.SkillFPredictionKeys)
		{
			playerInputComponent2.SkillFPredictionKeys.Add(skillFPredictionKey);
		}
		playerInputComponent2.SkillFPredictionKeys.Version = playerInputComponent.SkillFPredictionKeys.Version;
		playerInputComponent2.IsCloseAimList.Clear();
		foreach (bool isCloseAim in playerInputComponent.IsCloseAimList)
		{
			playerInputComponent2.IsCloseAimList.Add(isCloseAim);
		}
		playerInputComponent2.IsCloseAimList.Version = playerInputComponent.IsCloseAimList.Version;
		playerInputComponent2.IsOpenAimList.Clear();
		foreach (bool isOpenAim in playerInputComponent.IsOpenAimList)
		{
			playerInputComponent2.IsOpenAimList.Add(isOpenAim);
		}
		playerInputComponent2.IsOpenAimList.Version = playerInputComponent.IsOpenAimList.Version;
		playerInputComponent2.IsStartFireList.Clear();
		foreach (bool isStartFire in playerInputComponent.IsStartFireList)
		{
			playerInputComponent2.IsStartFireList.Add(isStartFire);
		}
		playerInputComponent2.IsStartFireList.Version = playerInputComponent.IsStartFireList.Version;
		playerInputComponent2.IsFiringList.Clear();
		foreach (bool isFiring in playerInputComponent.IsFiringList)
		{
			playerInputComponent2.IsFiringList.Add(isFiring);
		}
		playerInputComponent2.IsFiringList.Version = playerInputComponent.IsFiringList.Version;
		playerInputComponent2.IsStopFireList.Clear();
		foreach (bool isStopFire in playerInputComponent.IsStopFireList)
		{
			playerInputComponent2.IsStopFireList.Add(isStopFire);
		}
		playerInputComponent2.IsStopFireList.Version = playerInputComponent.IsStopFireList.Version;
		playerInputComponent2.ReqSwitchToWeaponEntity = playerInputComponent.ReqSwitchToWeaponEntity;
		playerInputComponent2.BigSkillAbilityInputAction = playerInputComponent.BigSkillAbilityInputAction;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerInputComponent playerInputComponent = ComponentSerializer<PlayerInputComponent>.Cast(component);
		if (playerInputComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddHalf(playerInputComponent.InputAxisMove.x);
			stream.AddHalf(playerInputComponent.InputAxisMove.y);
			stream.AddInt(playerInputComponent.InputButtonMaskValue);
			stream.AddValueVersionList(playerInputComponent.SkillFPredictionKeys);
			stream.AddValueVersionList(playerInputComponent.IsCloseAimList);
			stream.AddValueVersionList(playerInputComponent.IsOpenAimList);
			stream.AddValueVersionList(playerInputComponent.IsStartFireList);
			stream.AddValueVersionList(playerInputComponent.IsFiringList);
			stream.AddValueVersionList(playerInputComponent.IsStopFireList);
			stream.AddUInt(playerInputComponent.ReqSwitchToWeaponEntity);
			stream.AddByte((byte)playerInputComponent.BigSkillAbilityInputAction);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerInputComponent playerInputComponent = ComponentSerializer<PlayerInputComponent>.Cast(component);
		if (playerInputComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		float2 float5 = default;
		float5.x = stream.ReadHalf();
		float5.y = stream.ReadHalf();
		if (!float5.ValueEquals(playerInputComponent.InputAxisMove))
		{
			playerInputComponent.InputAxisMove = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != playerInputComponent.InputButtonMaskValue)
		{
			playerInputComponent.InputButtonMaskValue = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerInputComponent.SkillFPredictionKeys);
		}
		else
		{
			stream.ReadValueVersionList(playerInputComponent.SkillFPredictionKeys);
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerInputComponent.IsCloseAimList);
		}
		else
		{
			stream.ReadValueVersionList(playerInputComponent.IsCloseAimList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerInputComponent.IsOpenAimList);
		}
		else
		{
			stream.ReadValueVersionList(playerInputComponent.IsOpenAimList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerInputComponent.IsStartFireList);
		}
		else
		{
			stream.ReadValueVersionList(playerInputComponent.IsStartFireList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerInputComponent.IsFiringList);
		}
		else
		{
			stream.ReadValueVersionList(playerInputComponent.IsFiringList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerInputComponent.IsStopFireList);
		}
		else
		{
			stream.ReadValueVersionList(playerInputComponent.IsStopFireList);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != playerInputComponent.ReqSwitchToWeaponEntity)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || playerInputComponent.Has_OnRep_ReqSwitchToWeaponEntity))
			{
				playerInputComponent.OnRep_ReqSwitchToWeaponEntity.SaveOldValueParam(playerInputComponent.ReqSwitchToWeaponEntity);
				playerInputComponent.OnRep_ReqSwitchToWeaponEntity.SaveNewValueParam(num2);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(playerInputComponent.OnRep_ReqSwitchToWeaponEntity);
			}
			playerInputComponent.ReqSwitchToWeaponEntity = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		EAbilityInputAction eAbilityInputAction = (EAbilityInputAction)stream.ReadByte();
		if (eAbilityInputAction != playerInputComponent.BigSkillAbilityInputAction)
		{
			playerInputComponent.BigSkillAbilityInputAction = eAbilityInputAction;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
