using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryReplaceRecord : IClass
{
	public StoryReplaceType replaceType;

	public GameObject gameObject;

	public EntityHandle aliveEntityHandle;

	public string aliveEntityName = "";

	public string bindBiologyName = "";

	public int replaceItemIndex;

	public List<Component> newComponents = new List<Component>();

	public Vector3 localPosition = Vector3.zero;

	public Quaternion localRotation = Quaternion.identity;

	public Vector3 localScale = Vector3.one;

	public bool hasRecordParentTRS;

	public Vector3 parentLocalPosition = Vector3.zero;

	public Quaternion parentLocalRotation = Quaternion.identity;

	public Vector3 parentLocalScale = Vector3.one;

	public bool hasRecordEntityParentTRS;

	public Transform entityParent;

	public int entitySiblingIndex;

	public Vector3 entityLocalPosition = Vector3.zero;

	public Quaternion entityLocalRotation = Quaternion.identity;

	public Vector3 entityLocalScale = Vector3.one;

	public bool active = true;

	public bool biologyDataChanged;

	public bool biologyDataLockLod;

	public bool biologyDataIsSync;

	public PartAsset.LodLv biologyDataTheoryLodLv = PartAsset.LodLv.None;

	public int biologyDataTheoryShadowLodLv;

	public bool biologySetupDone;

	public bool animatorEnabled = true;

	public bool animatorApplyRootMotion = true;

	public AnimatorCullingMode animatorCullingMode;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		replaceType = StoryReplaceType.AliveEntity;
		gameObject = null;
		aliveEntityHandle = null;
		aliveEntityName = "";
		bindBiologyName = "";
		replaceItemIndex = 0;
		newComponents.Clear();
		localPosition = Vector3.zero;
		localRotation = Quaternion.identity;
		localScale = Vector3.one;
		hasRecordParentTRS = false;
		parentLocalPosition = Vector3.zero;
		parentLocalRotation = Quaternion.identity;
		parentLocalScale = Vector3.one;
		hasRecordEntityParentTRS = false;
		entityParent = null;
		entitySiblingIndex = 0;
		entityLocalPosition = Vector3.zero;
		entityLocalRotation = Quaternion.identity;
		entityLocalScale = Vector3.one;
		active = true;
		biologyDataChanged = false;
		biologyDataLockLod = false;
		biologyDataIsSync = false;
		biologyDataTheoryLodLv = PartAsset.LodLv.None;
		biologyDataTheoryShadowLodLv = 0;
		biologySetupDone = false;
		animatorEnabled = true;
		animatorApplyRootMotion = true;
		animatorCullingMode = AnimatorCullingMode.AlwaysAnimate;
	}
}
