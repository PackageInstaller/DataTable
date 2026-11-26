namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class AnimatorAvatarModel : AvatarModelBase
{
	private bool m_blendShapeDirty;

	public override string modelName => "PlayableAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Base;

	public override void OnInitialize()
	{
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.BoneUpdated:
			OnBoneUpdated();
			break;
		case EAvatarEvent.PartPreUpdated:
		{
			PartUpdatedMessage partUpdatedMessage2 = message as PartUpdatedMessage;
			OnPrePartUpdated(partUpdatedMessage2.part);
			break;
		}
		case EAvatarEvent.PartUpdated:
		{
			PartUpdatedMessage partUpdatedMessage = message as PartUpdatedMessage;
			OnPartUpdated(partUpdatedMessage.part);
			break;
		}
		case EAvatarEvent.LodUpdated:
		case EAvatarEvent.LodShadowUpdated:
			break;
		}
	}

	private void OnBoneUpdated()
	{
		if ((bool)sData.animator)
		{
			avatar.partModel.ResetRendererBlendShape();
			sData.animator.Rebind();
		}
	}

	private void OnPrePartUpdated(AvatarPart part)
	{
		int currentBlendShapeCount = part.currentBlendShapeCount;
		m_blendShapeDirty = currentBlendShapeCount != part.RefreshBlendShapeCount();
		if (m_blendShapeDirty)
		{
			DestroyAnimationClipPlayable();
		}
	}

	private void OnPartUpdated(AvatarPart part)
	{
		if (m_blendShapeDirty)
		{
			ResetAnimationClipPlayable();
		}
	}

	public void DestroyAnimationClipPlayable()
	{
		if ((bool)sData.animator)
		{
			sData.animator.DestroyAllAnimationClipPlayable();
		}
	}

	public void ResetAnimationClipPlayable()
	{
		if ((bool)sData.animator)
		{
			sData.animator.RebuildAllAnimationClipPlayable();
			SendMessage(EAvatarEvent.AnimClipReset);
		}
	}
}
