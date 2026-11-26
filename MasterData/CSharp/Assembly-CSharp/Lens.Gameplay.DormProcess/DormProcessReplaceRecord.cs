using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public class DormProcessReplaceRecord : IClass
{
	public EDormProcessReplaceType replaceType;

	public GameObject gameObject;

	public EntityHandle aliveEntityHandle;

	public string aliveEntityName = "";

	public int replaceItemIndex;

	public List<Component> newComponents = new List<Component>();

	public Vector3 localPosition = Vector3.zero;

	public Quaternion localRotation = Quaternion.identity;

	public Vector3 localScale = Vector3.one;

	public bool hasRecordParentTRS;

	public Vector3 parentLocalPosition = Vector3.zero;

	public Quaternion parentLocalRotation = Quaternion.identity;

	public Vector3 parentLocalScale = Vector3.one;

	public bool active = true;

	public bool biologyDataChanged;

	public bool biologyDataLockLod;

	public bool biologyDataIsSync;

	public PartAsset.LodLv biologyDataTheoryLodLv = PartAsset.LodLv.None;

	public int biologyDataTheoryShadowLodLv;

	public bool animatorEnabled = true;

	public bool animatorApplyRootMotion = true;

	public AnimatorCullingMode animatorCullingMode;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		replaceType = EDormProcessReplaceType.AliveEntity;
		gameObject = null;
		aliveEntityHandle = null;
		aliveEntityName = "";
		replaceItemIndex = 0;
		newComponents.Clear();
		localPosition = Vector3.zero;
		localRotation = Quaternion.identity;
		localScale = Vector3.one;
		hasRecordParentTRS = false;
		parentLocalPosition = Vector3.zero;
		parentLocalRotation = Quaternion.identity;
		parentLocalScale = Vector3.one;
		active = true;
		biologyDataChanged = false;
		biologyDataLockLod = false;
		biologyDataIsSync = false;
		biologyDataTheoryLodLv = PartAsset.LodLv.None;
		biologyDataTheoryShadowLodLv = 0;
		animatorEnabled = true;
		animatorApplyRootMotion = true;
		animatorCullingMode = AnimatorCullingMode.AlwaysAnimate;
	}
}
