using Gameplay.Utility;
using Lens.Framework.Avatar;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class BoneAvatarModel_ModelControl : AvatarModelBase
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

	public AvatarBehaviour modelControl => avatar.modelControl;

	private bool isNeedBindBs
	{
		get
		{
			if (!CLOSE_RESET)
			{
				if (Application.isMobilePlatform)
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
		UpdateBone();
	}

	public void InitBone()
	{
		BoneBevAgent boneBev = modelControl.boneBev;
		if ((0u | (boneBev.GetAndCreateBaseBone(BoneInfo.GLOBAL, avatar.transform, out var boneTransform) ? 1u : 0u) | (boneBev.GetAndCreateBaseBone(BoneInfo.ROOT_RECORD, avatar.transform, out boneTransform) ? 1u : 0u)) != 0)
		{
			SetFlagByBool(DirtyFlag.isBoneChange, setOrClear: true);
		}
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

	public void AddBone(BoneData boneData, bool isBaseBone = false, bool isUpdateBonePos = false)
	{
		if (modelControl.boneBev.AddBone(boneData, isBaseBone, isUpdateBonePos))
		{
			SetFlagByBool(DirtyFlag.isBoneChange, setOrClear: true);
		}
	}

	public void ClearAdditionBone()
	{
		modelControl.boneBev.ClearAdditionBone();
		foreach (AvatarPart value in sData.part.avatarPartMap.Values)
		{
			value.UpdateBone();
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
		KiboExpression componentInChildren = avatar.GetComponentInChildren<KiboExpression>();
		if (componentInChildren != null)
		{
			componentInChildren.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.AnimTimeline);
			componentInChildren.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.AnimatorLineDefault);
		}
		SendMessage(EAvatarEvent.BoneUpdated);
		boneSerializeData.boneUpdatedEvent.Invoke(avatar, isNeedBindBs);
	}

	public void RebuildBone()
	{
		InitBone();
	}

	public override void ManualUpdate()
	{
		UpdateBone();
	}
}
