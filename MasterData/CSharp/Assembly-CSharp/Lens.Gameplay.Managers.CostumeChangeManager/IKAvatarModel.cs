using System.Collections.Generic;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class IKAvatarModel : AvatarModelBase
{
	private Dictionary<string, AvatarIK> ikMap = new Dictionary<string, AvatarIK>();

	public override string modelName => "IKAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Addition;

	public override void OnInitialize()
	{
		foreach (KeyValuePair<string, AvatarPart> item in sData.part.avatarPartMap)
		{
			OnPartUpdated(item.Value);
		}
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage eventData = null)
	{
		if (eve == EAvatarEvent.PartUpdated)
		{
			AvatarPart part = (eventData as PartUpdatedMessage).part;
			OnPartUpdated(part);
		}
	}

	public void OnPartUpdated(AvatarPart part)
	{
		if (!part.partAsset || part.partType == PartAsset.PartType.cloth)
		{
			RefreshIK(part.partName, isCreate: true);
		}
	}

	public void RefreshIK(string partName, bool isCreate = false)
	{
		if (!ikMap.TryGetValue(partName, out var value) & isCreate)
		{
			value = new AvatarIK();
			value.getBoneHandler = avatar.GetBone;
			ikMap.Add(partName, value);
		}
		value?.UpdateIKConfig(partName, target, sData.isSync, avatar.assetLoadPriority);
	}

	public override void OnDestroy()
	{
		bool isForceUnload = sData.isForceUnload;
		foreach (KeyValuePair<string, AvatarIK> item in ikMap)
		{
			item.Value.Dispose(isForceUnload);
		}
		ikMap.Clear();
	}
}
