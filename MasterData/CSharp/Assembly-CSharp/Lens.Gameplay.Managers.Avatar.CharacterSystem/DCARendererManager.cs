using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(DynamicCharacterAvatar))]
public class DCARendererManager : MonoBehaviour
{
	[Serializable]
	public class RendererElement
	{
		public List<RendererAsset> rendererAssets = new List<RendererAsset>();

		public List<SlotDataAsset> slotAssets = new List<SlotDataAsset>();

		public List<string> wardrobeSlots = new List<string>();
	}

	public List<RendererElement> RendererElements = new List<RendererElement>();

	private bool lastState;

	public bool RenderersEnabled = true;

	private DynamicCharacterAvatar avatar;

	private AvatarData.Recipe _recipe = new AvatarData.Recipe();

	private List<SlotDataAsset> wardrobeSlotAssets = new List<SlotDataAsset>();

	private ContextBase context;

	private List<SlotData> slotsToAdd = new List<SlotData>();

	[SerializeField]
	private bool showHelp = true;

	private void Start()
	{
		if (TryGetComponent<DynamicCharacterAvatar>(out avatar))
		{
			avatar.CharacterBegun.AddListener(CharacterBegun);
		}
		context = ContextBase.Instance;
	}

	private void Update()
	{
		if (RenderersEnabled != lastState && !avatar.hide)
		{
			lastState = RenderersEnabled;
			avatar.BuildCharacter();
		}
	}

	private void CharacterBegun(AvatarData avatarData)
	{
		if (!RenderersEnabled || !avatarData.isMeshDirty)
		{
			return;
		}
		SlotData[] slotDataList = avatarData.umaRecipe.slotDataList;
		slotsToAdd.Clear();
		foreach (RendererElement rendererElement in RendererElements)
		{
			if (rendererElement.rendererAssets == null || rendererElement.rendererAssets.Count <= 0)
			{
				continue;
			}
			wardrobeSlotAssets.Clear();
			foreach (string wardrobeSlot in rendererElement.wardrobeSlots)
			{
				TextRecipe wardrobeItem = avatar.GetWardrobeItem(wardrobeSlot);
				if (!(wardrobeItem != null))
				{
					continue;
				}
				wardrobeItem.Load(_recipe, context);
				if (_recipe.slotDataList == null)
				{
					continue;
				}
				for (int i = 0; i < _recipe.slotDataList.Length; i++)
				{
					SlotData slotData = _recipe.slotDataList[i];
					if (slotData != null && slotData.asset != null)
					{
						wardrobeSlotAssets.Add(slotData.asset);
					}
				}
			}
			SlotData[] array = slotDataList;
			foreach (SlotData slotData2 in array)
			{
				if (HasSlot(rendererElement.slotAssets, slotData2.slotName) || HasSlot(wardrobeSlotAssets, slotData2.slotName))
				{
					slotData2.rendererAsset = rendererElement.rendererAssets.get_Item(0);
					for (int k = 1; k < rendererElement.rendererAssets.Count; k++)
					{
						SlotData slotData3 = slotData2.Copy();
						slotData3.rendererAsset = rendererElement.rendererAssets.get_Item(k);
						slotsToAdd.Add(slotData3);
					}
				}
			}
		}
		if (slotsToAdd.Count > 0)
		{
			slotsToAdd.AddRange(slotDataList);
			avatarData.umaRecipe.SetSlots(slotsToAdd.ToArray());
			slotsToAdd.Clear();
		}
		wardrobeSlotAssets.Clear();
	}

	private bool HasSlot(List<SlotDataAsset> slots, string slotName)
	{
		foreach (SlotDataAsset slot in slots)
		{
			if (slot.slotName == slotName)
			{
				return true;
			}
		}
		return false;
	}
}
