using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class BoneAvatarModel : AvatarModelBase
{
	private enum DirtyFlag
	{
		isBoneChange = 1,
		isBindBs = 2,
		isFirstHandled = 4,
		IS_DIRTY = 3,
		ALL = -1
	}

	public static bool CLOSE_RESET;

	private int _dirtyMask;

	public override string modelName => "BoneAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Base;

	public BoneSerializeData boneSerializeData => sData.bone;

	private bool isNeedBindBs
	{
		get
		{
			if (!CLOSE_RESET)
			{
				if (AppConfigManager.IsMobilePlatform)
				{
					return sData.lod.lodSetter.layer != ELodLayer.Default;
				}
				return true;
			}
			return false;
		}
	}

	public override string ClassName => "BiologyAvatar.BoneAvatarModel";

	public override bool IsUpdateOnce => true;

	public override int UpdateInterval => 1;

	private void SetFlag(DirtyFlag flag)
	{
		_dirtyMask = ACF.SetFlag(_dirtyMask, (int)flag);
		if (ACF.IntersectionFlag(_dirtyMask, 3))
		{
			MarkDirty();
		}
	}

	private void ClearFlag(DirtyFlag flag)
	{
		_dirtyMask = ACF.ClearFlag(_dirtyMask, (int)flag);
		if (ACF.IntersectionFlag(_dirtyMask, 3))
		{
			MarkDirty();
		}
		else
		{
			ClearDirty();
		}
	}

	private void SetFlagByBool(DirtyFlag flag, bool setOrClear)
	{
		if (setOrClear)
		{
			SetFlag(flag);
		}
		else
		{
			ClearFlag(flag);
		}
	}

	public override void OnInitialize()
	{
		registry.RegisterOnUpdate(OnUpdate);
		InitBone();
	}

	public override void OnDestroy()
	{
		registry.UnregisterOnUpdate(OnUpdate);
	}

	public void OnUpdate()
	{
		if (!Macro._OPEN_MANUALUPDATE)
		{
			UpdateBone();
		}
	}

	public void InitBone()
	{
		GetAndCreateBaseBone(BoneInfo.GLOBAL);
		GetAndCreateBaseBone(BoneInfo.ROOT_RECORD);
		if (boneSerializeData.isUpdateBone)
		{
			UpdateRaceBones();
		}
		SendMessage(EAvatarEvent.BoneInitialized);
	}

	private void UpdateRaceBones()
	{
		BodyBoneAsset bodyBoneAsset = PartIndexerManager.Instance.GetBodyBoneAsset(sData.raceType);
		if ((bool)bodyBoneAsset)
		{
			for (int i = 0; i < bodyBoneAsset.bones.Length; i++)
			{
				AddBone(bodyBoneAsset.bones[i], isBaseBone: true);
			}
		}
		PartIndexerManager.Instance.ReleaseBodyBoneAsset(sData.raceType);
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.AnimClipReset:
			OnResetAnimClip();
			break;
		case EAvatarEvent.AllPartCleared:
			ClearAdditionBone();
			break;
		}
	}

	private void OnResetAnimClip()
	{
		SetFlagByBool(DirtyFlag.isBindBs, isNeedBindBs);
	}

	public BoneTransform GetAndCreateBaseBone(BoneInfo info)
	{
		if (!boneSerializeData.boneMap.TryGetValue(info.hash, out var value))
		{
			Transform trans = target.transform.Find(info.name) ?? BiologyUtility.CreateTransform(info.name);
			AddCustomBone(trans, info.hash, 0, isBase: true);
			trans.Reset(target.transform, isResetScale: true);
		}
		return value;
	}

	public void AddBone(BoneData boneData, bool isBaseBone = false, bool isUpdateBonePos = false)
	{
		BoneTransformHashList boneMap = boneSerializeData.boneMap;
		if (!boneMap.TryGetValue(boneData.boneHash, out var value))
		{
			if (!boneMap.ContainsKey(boneData.parentHash))
			{
				return;
			}
			GameObject gameObject = new GameObject(boneData.boneName);
			value = AddCustomBone(gameObject.transform, boneData.boneHash, boneData.parentHash, isBaseBone);
			isUpdateBonePos = true;
		}
		else if (BiologyUtility.IsConnected(target))
		{
			return;
		}
		if (isUpdateBonePos)
		{
			Transform transform = value.transform;
			transform.localPosition = boneData.localPosition;
			transform.localEulerAngles = boneData.localEulerAngles;
			transform.localScale = boneData.localScale;
		}
	}

	public BoneTransform AddCustomBone(Transform trans, int nameHash, int parentHash = 0, bool isBase = false)
	{
		trans.gameObject.layer = target.gameObject.layer;
		Transform bone = boneSerializeData.GetBone(parentHash);
		if ((bool)bone)
		{
			trans.SetParent(bone);
		}
		BoneTransform boneTransform = new BoneTransform();
		boneTransform.nameHash = nameHash;
		boneTransform.parentHash = parentHash;
		boneTransform.transform = trans;
		boneTransform.isBaseBone = isBase;
		boneSerializeData.boneMap.Add(boneTransform);
		SetFlagByBool(DirtyFlag.isBoneChange, setOrClear: true);
		return boneTransform;
	}

	public void ClearAdditionBone()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		BoneTransformHashList boneMap = boneSerializeData.boneMap;
		foreach (BoneTransform value in boneMap.Values)
		{
			if (!value.isBaseBone)
			{
				BiologyUtility.DestroyObject(value.transform);
				list.Add(value.nameHash);
			}
		}
		foreach (int item in list)
		{
			boneMap.Remove(item);
		}
		CollectionPool<List<int>, int>.Release(list);
		foreach (AvatarPart value2 in sData.part.avatarPartMap.Values)
		{
			value2.UpdateBone();
		}
		SetFlagByBool(DirtyFlag.isBoneChange, setOrClear: true);
	}

	public void UpdateBone()
	{
		if (!ACF.IntersectionFlag(_dirtyMask, 3))
		{
			return;
		}
		if (ACF.HasFlag(_dirtyMask, 2))
		{
			if (!ACF.HasFlag(_dirtyMask, 4))
			{
				SendMessage();
			}
			else
			{
				SendMessage();
			}
			SetFlagByBool(DirtyFlag.isFirstHandled, setOrClear: true);
		}
		else
		{
			SendMessage();
		}
		ClearFlag(DirtyFlag.ALL);
	}

	protected override bool CheckDirty()
	{
		return ACF.IntersectionFlag(_dirtyMask, 3);
	}

	private void SendMessage()
	{
		SendMessage(EAvatarEvent.BoneUpdated);
		boneSerializeData.boneUpdatedEvent.Invoke(avatar, isNeedBindBs);
	}

	public void RebuildBone()
	{
		BiologyUtility.DestroyObject(boneSerializeData.globalRoot);
		InitBone();
	}

	public override void ManualUpdate()
	{
		UpdateBone();
	}
}
