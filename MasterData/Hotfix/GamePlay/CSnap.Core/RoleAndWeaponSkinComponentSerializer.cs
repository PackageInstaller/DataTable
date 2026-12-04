#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleAndWeaponSkinComponentSerializer : ComponentSerializer<RoleAndWeaponSkinComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 34;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		int version7 = 0;
		int version8 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<DecorationInfo>(ref version7);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<DecorationInfo>(ref version8);
		flag = flag && version7 == version8;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, version7, version8);
			return flag;
		}
		int version9 = 0;
		int version10 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version9);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version10);
		flag = flag && version9 == version10;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, version9, version10);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		byte b = lhs.ReadByte();
		byte b2 = rhs.ReadByte();
		flag = flag && b.Equals(b2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, b, b2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = ComponentSerializer<RoleAndWeaponSkinComponent>.Cast(lhs);
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent2 = ComponentSerializer<RoleAndWeaponSkinComponent>.Cast(rhs);
		if (roleAndWeaponSkinComponent == null || roleAndWeaponSkinComponent2 == null)
		{
			return false;
		}
		bool flag = true && roleAndWeaponSkinComponent.RoleSkinId.Equals(roleAndWeaponSkinComponent2.RoleSkinId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.WeaponSkinId.Equals(roleAndWeaponSkinComponent2.WeaponSkinId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.MeleeWeaponSkinId.Equals(roleAndWeaponSkinComponent2.MeleeWeaponSkinId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.RoleSkinVariantId.Equals(roleAndWeaponSkinComponent2.RoleSkinVariantId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.WeaponSkinVariantId.Equals(roleAndWeaponSkinComponent2.WeaponSkinVariantId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.MeleeWeaponSkinVariantId.Equals(roleAndWeaponSkinComponent2.MeleeWeaponSkinVariantId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.RoleSkinVariantMatList == roleAndWeaponSkinComponent2.RoleSkinVariantMatList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.WeaponSkinVariantMatList == roleAndWeaponSkinComponent2.WeaponSkinVariantMatList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList == roleAndWeaponSkinComponent2.MeleeWeaponSkinVariantMatList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.DecorationList == roleAndWeaponSkinComponent2.DecorationList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.EmotesAnimList == roleAndWeaponSkinComponent2.EmotesAnimList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleAndWeaponSkinComponent.TrailingEffectId.Equals(roleAndWeaponSkinComponent2.TrailingEffectId);
		if (!flag)
		{
			return flag;
		}
		return flag && roleAndWeaponSkinComponent.ModelState.Equals(roleAndWeaponSkinComponent2.ModelState);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = ComponentSerializer<RoleAndWeaponSkinComponent>.Cast(from);
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent2 = ComponentSerializer<RoleAndWeaponSkinComponent>.Cast(to);
		if (roleAndWeaponSkinComponent == null || roleAndWeaponSkinComponent2 == null)
		{
			return;
		}
		roleAndWeaponSkinComponent2.RoleSkinId = roleAndWeaponSkinComponent.RoleSkinId;
		roleAndWeaponSkinComponent2.WeaponSkinId = roleAndWeaponSkinComponent.WeaponSkinId;
		roleAndWeaponSkinComponent2.MeleeWeaponSkinId = roleAndWeaponSkinComponent.MeleeWeaponSkinId;
		roleAndWeaponSkinComponent2.RoleSkinVariantId = roleAndWeaponSkinComponent.RoleSkinVariantId;
		roleAndWeaponSkinComponent2.WeaponSkinVariantId = roleAndWeaponSkinComponent.WeaponSkinVariantId;
		roleAndWeaponSkinComponent2.MeleeWeaponSkinVariantId = roleAndWeaponSkinComponent.MeleeWeaponSkinVariantId;
		roleAndWeaponSkinComponent2.RoleSkinVariantMatList.Clear();
		foreach (int roleSkinVariantMat in roleAndWeaponSkinComponent.RoleSkinVariantMatList)
		{
			roleAndWeaponSkinComponent2.RoleSkinVariantMatList.Add(roleSkinVariantMat);
		}
		roleAndWeaponSkinComponent2.RoleSkinVariantMatList.Version = roleAndWeaponSkinComponent.RoleSkinVariantMatList.Version;
		roleAndWeaponSkinComponent2.WeaponSkinVariantMatList.Clear();
		foreach (int weaponSkinVariantMat in roleAndWeaponSkinComponent.WeaponSkinVariantMatList)
		{
			roleAndWeaponSkinComponent2.WeaponSkinVariantMatList.Add(weaponSkinVariantMat);
		}
		roleAndWeaponSkinComponent2.WeaponSkinVariantMatList.Version = roleAndWeaponSkinComponent.WeaponSkinVariantMatList.Version;
		roleAndWeaponSkinComponent2.MeleeWeaponSkinVariantMatList.Clear();
		foreach (int meleeWeaponSkinVariantMat in roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList)
		{
			roleAndWeaponSkinComponent2.MeleeWeaponSkinVariantMatList.Add(meleeWeaponSkinVariantMat);
		}
		roleAndWeaponSkinComponent2.MeleeWeaponSkinVariantMatList.Version = roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList.Version;
		roleAndWeaponSkinComponent2.DecorationList.Clear();
		foreach (DecorationInfo decoration in roleAndWeaponSkinComponent.DecorationList)
		{
			roleAndWeaponSkinComponent2.DecorationList.Add(decoration);
		}
		roleAndWeaponSkinComponent2.DecorationList.Version = roleAndWeaponSkinComponent.DecorationList.Version;
		roleAndWeaponSkinComponent2.EmotesAnimList.Clear();
		foreach (int emotesAnim in roleAndWeaponSkinComponent.EmotesAnimList)
		{
			roleAndWeaponSkinComponent2.EmotesAnimList.Add(emotesAnim);
		}
		roleAndWeaponSkinComponent2.EmotesAnimList.Version = roleAndWeaponSkinComponent.EmotesAnimList.Version;
		roleAndWeaponSkinComponent2.TrailingEffectId = roleAndWeaponSkinComponent.TrailingEffectId;
		roleAndWeaponSkinComponent2.ModelState = roleAndWeaponSkinComponent.ModelState;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = ComponentSerializer<RoleAndWeaponSkinComponent>.Cast(component);
		if (roleAndWeaponSkinComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(roleAndWeaponSkinComponent.RoleSkinId);
			stream.AddInt(roleAndWeaponSkinComponent.WeaponSkinId);
			stream.AddInt(roleAndWeaponSkinComponent.MeleeWeaponSkinId);
			stream.AddInt(roleAndWeaponSkinComponent.RoleSkinVariantId);
			stream.AddInt(roleAndWeaponSkinComponent.WeaponSkinVariantId);
			stream.AddInt(roleAndWeaponSkinComponent.MeleeWeaponSkinVariantId);
			stream.AddValueVersionList(roleAndWeaponSkinComponent.RoleSkinVariantMatList);
			stream.AddValueVersionList(roleAndWeaponSkinComponent.WeaponSkinVariantMatList);
			stream.AddValueVersionList(roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList);
			stream.AddValueVersionList(roleAndWeaponSkinComponent.DecorationList);
			stream.AddValueVersionList(roleAndWeaponSkinComponent.EmotesAnimList);
			stream.AddInt(roleAndWeaponSkinComponent.TrailingEffectId);
			stream.AddByte(roleAndWeaponSkinComponent.ModelState);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		RoleAndWeaponSkinComponent roleAndWeaponSkinComponent = ComponentSerializer<RoleAndWeaponSkinComponent>.Cast(component);
		if (roleAndWeaponSkinComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != roleAndWeaponSkinComponent.RoleSkinId)
		{
			roleAndWeaponSkinComponent.RoleSkinId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != roleAndWeaponSkinComponent.WeaponSkinId)
		{
			roleAndWeaponSkinComponent.WeaponSkinId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != roleAndWeaponSkinComponent.MeleeWeaponSkinId)
		{
			roleAndWeaponSkinComponent.MeleeWeaponSkinId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != roleAndWeaponSkinComponent.RoleSkinVariantId)
		{
			roleAndWeaponSkinComponent.RoleSkinVariantId = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != roleAndWeaponSkinComponent.WeaponSkinVariantId)
		{
			roleAndWeaponSkinComponent.WeaponSkinVariantId = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != roleAndWeaponSkinComponent.MeleeWeaponSkinVariantId)
		{
			roleAndWeaponSkinComponent.MeleeWeaponSkinVariantId = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.RoleSkinVariantMatList);
		}
		else
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.RoleSkinVariantMatList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.WeaponSkinVariantMatList);
		}
		else
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.WeaponSkinVariantMatList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList);
		}
		else
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.MeleeWeaponSkinVariantMatList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.DecorationList);
		}
		else
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.DecorationList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.EmotesAnimList);
		}
		else
		{
			stream.ReadValueVersionList(roleAndWeaponSkinComponent.EmotesAnimList);
		}
		int num7 = stream.ReadInt();
		if (num7 != roleAndWeaponSkinComponent.TrailingEffectId)
		{
			roleAndWeaponSkinComponent.TrailingEffectId = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		byte b = stream.ReadByte();
		if (b != roleAndWeaponSkinComponent.ModelState)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || roleAndWeaponSkinComponent.Has_OnRep_ModelState))
			{
				roleAndWeaponSkinComponent.OnRep_ModelState.SaveOldValueParam(roleAndWeaponSkinComponent.ModelState);
				roleAndWeaponSkinComponent.OnRep_ModelState.SaveNewValueParam(b);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(roleAndWeaponSkinComponent.OnRep_ModelState);
			}
			roleAndWeaponSkinComponent.ModelState = b;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
