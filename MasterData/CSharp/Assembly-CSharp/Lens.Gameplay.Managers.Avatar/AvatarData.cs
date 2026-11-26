using System;
using System.Collections.Generic;
using Gameplay.Manager.AvatarManager.Runtime.Core;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

public class AvatarData : MonoBehaviour
{
	[Serializable]
	public class GeneratedMaterials
	{
		public List<GeneratedMaterial> materials = new List<GeneratedMaterial>();

		public List<RendererAsset> rendererAssets = new List<RendererAsset>();

		public List<Texture> GetTextures(AvatarMaterial avatarMaterial, int textureChannel)
		{
			if (avatarMaterial == null)
			{
				return null;
			}
			if (textureChannel < 0 || textureChannel > avatarMaterial.channels.Length)
			{
				return null;
			}
			List<Texture> list = new List<Texture>();
			foreach (GeneratedMaterial material in materials)
			{
				if (material.avatarMaterial.Equals(avatarMaterial) && textureChannel < material.resultingAtlasList.Length)
				{
					list.Add(material.resultingAtlasList[textureChannel]);
				}
			}
			return list;
		}

		public Texture GetTexture(RendererAsset rendererAsset, Material material, int textureChannel)
		{
			foreach (GeneratedMaterial material2 in materials)
			{
				if (rendererAsset == null && material2.rendererAsset == null && material2.material.Equals(material) && textureChannel < material2.resultingAtlasList.Length)
				{
					return material2.resultingAtlasList[textureChannel];
				}
				if (rendererAsset != null && rendererAsset == material2.rendererAsset && material2.material.Equals(material) && textureChannel < material2.resultingAtlasList.Length)
				{
					return material2.resultingAtlasList[textureChannel];
				}
			}
			return null;
		}
	}

	[Serializable]
	public class GeneratedMaterial
	{
		public AvatarMaterial avatarMaterial;

		public Material material;

		public List<MaterialFragment> materialFragments = new List<MaterialFragment>();

		public Texture[] resultingAtlasList;

		public Vector2 cropResolution;

		public Vector2 resolutionScale;

		public string[] textureNameList;

		public RendererAsset rendererAsset;

		public SkinnedMeshRenderer skinnedMeshRenderer;

		public int materialIndex;
	}

	[Serializable]
	public class MaterialFragment
	{
		public int size;

		public Color baseColor;

		public AvatarMaterial avatarMaterial;

		public Rect[] rects;

		public textureData[] overlays;

		public Color32[] overlayColors;

		public Color[][] channelMask;

		public Color[][] channelAdditiveMask;

		public SlotData slotData;

		public OverlayData[] overlayData;

		public Rect atlasRegion;

		public Rect[] atlasRegionDetails;

		public bool isRectShared;

		public bool isNoTextures;

		public List<OverlayData> overlayList;

		public MaterialFragment rectFragment;

		public textureData baseOverlay;

		public Color GetMultiplier(int overlay, int textureType)
		{
			Color result = Color.white;
			if (overlay >= overlayData.Length)
			{
				return result;
			}
			if (channelMask[overlay] != null && channelMask[overlay].Length != 0)
			{
				if (textureType < channelMask[overlay].Length)
				{
					result = channelMask[overlay][textureType];
					result.r = Mathf.Clamp(result.r + overlayData[overlay].GetComponentAdjustmentsForChannel(result.r, textureType, 0), 0f, 1f);
					result.g = Mathf.Clamp(result.g + overlayData[overlay].GetComponentAdjustmentsForChannel(result.g, textureType, 1), 0f, 1f);
					result.b = Mathf.Clamp(result.b + overlayData[overlay].GetComponentAdjustmentsForChannel(result.b, textureType, 2), 0f, 1f);
					result.a = Mathf.Clamp(result.a + overlayData[overlay].GetComponentAdjustmentsForChannel(result.a, textureType, 3), 0f, 1f);
				}
				return result;
			}
			if (textureType > 0)
			{
				result.r = Mathf.Clamp(result.r + overlayData[overlay].GetComponentAdjustmentsForChannel(result.r, textureType, 0), 0f, 1f);
				result.g = Mathf.Clamp(result.g + overlayData[overlay].GetComponentAdjustmentsForChannel(result.g, textureType, 1), 0f, 1f);
				result.b = Mathf.Clamp(result.b + overlayData[overlay].GetComponentAdjustmentsForChannel(result.b, textureType, 2), 0f, 1f);
				result.a = Mathf.Clamp(result.a + overlayData[overlay].GetComponentAdjustmentsForChannel(result.a, textureType, 3), 0f, 1f);
				return result;
			}
			if (overlay == 0)
			{
				result = baseColor;
				result.r = Mathf.Clamp(result.r + overlayData[overlay].GetComponentAdjustmentsForChannel(result.r, textureType, 0), 0f, 1f);
				result.g = Mathf.Clamp(result.g + overlayData[overlay].GetComponentAdjustmentsForChannel(result.g, textureType, 1), 0f, 1f);
				result.b = Mathf.Clamp(result.b + overlayData[overlay].GetComponentAdjustmentsForChannel(result.b, textureType, 2), 0f, 1f);
				result.a = Mathf.Clamp(result.a + overlayData[overlay].GetComponentAdjustmentsForChannel(result.a, textureType, 3), 0f, 1f);
				return result;
			}
			result = overlayColors[overlay - 1];
			result.r = Mathf.Clamp(result.r + overlayData[overlay].GetComponentAdjustmentsForChannel(result.r, textureType, 0), 0f, 1f);
			result.g = Mathf.Clamp(result.g + overlayData[overlay].GetComponentAdjustmentsForChannel(result.g, textureType, 1), 0f, 1f);
			result.b = Mathf.Clamp(result.b + overlayData[overlay].GetComponentAdjustmentsForChannel(result.b, textureType, 2), 0f, 1f);
			result.a = Mathf.Clamp(result.a + overlayData[overlay].GetComponentAdjustmentsForChannel(result.a, textureType, 3), 0f, 1f);
			return result;
		}

		public Color32 GetAdditive(int overlay, int textureType)
		{
			if (channelAdditiveMask[overlay] != null && channelAdditiveMask[overlay].Length != 0 && channelAdditiveMask.Length >= overlay && textureType < channelAdditiveMask[overlay].Length)
			{
				Color color = channelAdditiveMask[overlay][textureType];
				color.r = Mathf.Clamp(color.r + overlayData[overlay].GetComponentAdjustmentsForChannel(color.r, textureType, 0, additive: true), 0f, 1f);
				color.g = Mathf.Clamp(color.g + overlayData[overlay].GetComponentAdjustmentsForChannel(color.g, textureType, 1, additive: true), 0f, 1f);
				color.b = Mathf.Clamp(color.b + overlayData[overlay].GetComponentAdjustmentsForChannel(color.b, textureType, 2, additive: true), 0f, 1f);
				color.a = Mathf.Clamp(color.a + overlayData[overlay].GetComponentAdjustmentsForChannel(color.a, textureType, 3, additive: true), 0f, 1f);
				return color;
			}
			return new Color32(0, 0, 0, 0);
		}
	}

	[Serializable]
	public class textureData
	{
		public Texture[] textureList;

		public Texture alphaTexture;

		public bool[] toAtlas;

		public OverlayDataAsset.OverlayType overlayType;
	}

	[Serializable]
	public class resultAtlasTexture
	{
		public Texture[] textureList;
	}

	[Serializable]
	public class Recipe
	{
		public RaceData raceData;

		private Dictionary<int, DnaBase> _umaDna;

		protected Dictionary<int, List<DNAConvertDelegate>> umaDNAConverters = new Dictionary<int, List<DNAConvertDelegate>>();

		protected Dictionary<int, List<DNAConvertDelegate>> umaDNAPreApplyConverters = new Dictionary<int, List<DNAConvertDelegate>>();

		protected Dictionary<string, int> mergedSharedColors = new Dictionary<string, int>();

		protected Dictionary<string, int> mergedmodelNames = new Dictionary<string, int>();

		[SerializeField]
		public List<DnaBase> dnaValues = new List<DnaBase>();

		public SlotData[] slotDataList;

		public OverlayColorData[] sharedColors;

		public string[] selectColorNames;

		public string[] modelNames;

		[NonReorderable]
		public AdditionalSkeletonData[] additionalSkeletonDatas;

		protected Dictionary<int, DnaBase> umaDna
		{
			get
			{
				if (_umaDna == null)
				{
					_umaDna = new Dictionary<int, DnaBase>();
					for (int i = 0; i < dnaValues.Count; i++)
					{
						_umaDna.Add(dnaValues.get_Item(i).DNATypeHash, dnaValues.get_Item(i));
					}
				}
				return _umaDna;
			}
			set
			{
				_umaDna = value;
			}
		}

		public Dictionary<string, List<MeshHideAsset>> MeshHideDictionary { get; set; } = new Dictionary<string, List<MeshHideAsset>>();

		public void UpdateMeshHideMasks()
		{
			SlotData[] array = slotDataList;
			foreach (SlotData slotData in array)
			{
				if ((bool)slotData && MeshHideDictionary.ContainsKey(slotData.slotName))
				{
					slotData.meshHideMask = MeshHideAsset.GenerateMask(MeshHideDictionary.get_Item(slotData.slotName));
					if (slotData.meshHideMask.Length != slotData.asset.meshData.submeshes[slotData.asset.subMeshIndex].triangles.Length)
					{
						MeshHideDictionary.get_Item(slotData.slotName);
					}
				}
			}
		}

		public bool Validate()
		{
			bool flag = true;
			if (raceData == null)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError("UMA recipe missing required race!");
				}
				flag = false;
			}
			else
			{
				flag = flag && raceData.Validate();
			}
			if (slotDataList == null || slotDataList.Length == 0)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError("UMA recipe slot list is empty!");
				}
				flag = false;
			}
			int num = 0;
			for (int i = 0; i < slotDataList.Length; i++)
			{
				SlotData slotData = slotDataList[i];
				if (slotData != null)
				{
					num++;
					flag = flag && slotData.Validate();
				}
			}
			if (num < 1)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError("UMA recipe slot list contains only null objects!");
				}
				flag = false;
			}
			return flag;
		}

		public bool HasSharedColor(OverlayColorData col)
		{
			OverlayColorData[] array = sharedColors;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Equals(col))
				{
					return true;
				}
			}
			return false;
		}

		public DnaBase[] GetAllDna()
		{
			if (raceData == null || slotDataList == null)
			{
				return new DnaBase[0];
			}
			return dnaValues.ToArray();
		}

		public DnaBase[] GetDefinedDna()
		{
			if (dnaValues == null || dnaValues.Count == 0)
			{
				return new DnaBase[0];
			}
			return dnaValues.ToArray();
		}

		public void AddDna(DnaBase dna)
		{
			umaDna.Add(dna.DNATypeHash, dna);
			dnaValues.Add(dna);
		}

		public T GetDna<T>() where T : DnaBase
		{
			if (umaDna.TryGetValue(AvatarUtils.StringToHash(typeof(T).Name), out var value))
			{
				return value as T;
			}
			return null;
		}

		public void ClearDna()
		{
			umaDna.Clear();
			dnaValues.Clear();
		}

		public void RemoveDna(int dnaTypeNameHash)
		{
			dnaValues.Remove(umaDna.get_Item(dnaTypeNameHash));
			umaDna.Remove(dnaTypeNameHash);
		}

		public void RemoveDna(Type type)
		{
			int key = AvatarUtils.StringToHash(type.Name);
			dnaValues.Remove(umaDna.get_Item(key));
			umaDna.Remove(key);
		}

		public DnaBase GetDna(Type type)
		{
			if (umaDna.TryGetValue(AvatarUtils.StringToHash(type.Name), out var value))
			{
				return value;
			}
			return null;
		}

		public DnaBase GetDna(int dnaTypeNameHash)
		{
			if (umaDna.TryGetValue(dnaTypeNameHash, out var value))
			{
				return value;
			}
			return null;
		}

		public T GetOrCreateDna<T>() where T : DnaBase
		{
			T val = GetDna<T>();
			if (val == null)
			{
				val = typeof(T).GetConstructor(Type.EmptyTypes).Invoke(null) as T;
				umaDna.Add(val.DNATypeHash, val);
				dnaValues.Add(val);
			}
			return val;
		}

		public DnaBase GetOrCreateDna(Type type)
		{
			int key = AvatarUtils.StringToHash(type.Name);
			if (umaDna.TryGetValue(key, out var value))
			{
				return value;
			}
			value = type.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase;
			umaDna.Add(key, value);
			dnaValues.Add(value);
			return value;
		}

		public DnaBase GetOrCreateDna(Type type, int dnaTypeHash)
		{
			if (umaDna.TryGetValue(dnaTypeHash, out var value))
			{
				return value;
			}
			value = type.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase;
			value.DNATypeHash = dnaTypeHash;
			umaDna.Add(dnaTypeHash, value);
			dnaValues.Add(value);
			return value;
		}

		public void SetRace(RaceData raceData)
		{
			this.raceData = raceData;
			ClearDNAConverters();
		}

		public RaceData GetRace()
		{
			return raceData;
		}

		public void SetSlot(int index, SlotData slot)
		{
			if (slotDataList == null)
			{
				slotDataList = new SlotData[1];
			}
			if (index >= slotDataList.Length)
			{
				Array.Resize(ref slotDataList, index + 1);
			}
			slotDataList[index] = slot;
		}

		public void SetSlots(SlotData[] slots)
		{
			slotDataList = slots;
		}

		public SlotData MergeSlot(SlotData slot, bool dontSerialize, bool mergeMatchingOverlays = true)
		{
			if (slot == null || slot.asset == null)
			{
				return null;
			}
			int num = 0;
			for (int i = 0; i < slotDataList.Length; i++)
			{
				if (slotDataList[i] == null || !(slot.asset == slotDataList[i].asset))
				{
					continue;
				}
				SlotData slotData = slotDataList[i];
				num = slot.OverlayCount;
				for (int j = 0; j < num; j++)
				{
					OverlayData overlay = slot.GetOverlay(j);
					OverlayData equivalentUsedOverlay = slotData.GetEquivalentUsedOverlay(overlay);
					if (equivalentUsedOverlay != null)
					{
						equivalentUsedOverlay.CopyColors(overlay);
						if (overlay.colorData.HasName() && mergedSharedColors.TryGetValue(overlay.colorData.name, out var value))
						{
							equivalentUsedOverlay.colorData = sharedColors[value];
						}
						continue;
					}
					OverlayData overlayData = overlay.Duplicate();
					if (overlayData.colorData.HasName() && mergedSharedColors.TryGetValue(overlayData.colorData.name, out var value2))
					{
						overlayData.colorData = sharedColors[value2];
					}
					slotData.AddOverlay(overlayData);
				}
				slotData.dontSerialize = dontSerialize;
				return slotData;
			}
			int num2 = slotDataList.Length;
			Array.Resize(ref slotDataList, slotDataList.Length + 1);
			SlotData slotData2 = slot.Copy();
			slotData2.dontSerialize = dontSerialize;
			num = slotData2.OverlayCount;
			for (int k = 0; k < num; k++)
			{
				OverlayData overlay2 = slotData2.GetOverlay(k);
				if (overlay2.colorData.HasName() && mergedSharedColors.TryGetValue(overlay2.colorData.name, out var value3))
				{
					overlay2.colorData = sharedColors[value3];
				}
			}
			slotDataList[num2] = slotData2;
			if (mergeMatchingOverlays)
			{
				MergeMatchingOverlays();
			}
			return slotData2;
		}

		public SlotData GetSlot(int index)
		{
			if (index < slotDataList.Length)
			{
				return slotDataList[index];
			}
			return null;
		}

		public SlotData[] GetAllSlots()
		{
			return slotDataList;
		}

		public int GetSlotArraySize()
		{
			return slotDataList.Length;
		}

		public static bool OverlayListsMatch(List<OverlayData> list1, List<OverlayData> list2)
		{
			if (list1 == null || list2 == null)
			{
				return false;
			}
			if (list1.Count == 0 || list1.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list1.Count; i++)
			{
				OverlayData overlayData = list1.get_Item(i);
				if (!overlayData)
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < list2.Count; j++)
				{
					OverlayData overlayData2 = list2.get_Item(i);
					if ((bool)overlayData2 && OverlayData.Equivalent(overlayData, overlayData2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		public void ClearOverlayColorAdjusters()
		{
			for (int i = 0; i < slotDataList.Length; i++)
			{
				if (!(slotDataList[i] == null))
				{
					List<OverlayData> overlayList = slotDataList[i].GetOverlayList();
					for (int j = 0; j < overlayList.Count; j++)
					{
						overlayList.get_Item(j).colorComponentAdjusters.Clear();
					}
				}
			}
		}

		public void MergeMatchingOverlays()
		{
			for (int i = 0; i < slotDataList.Length; i++)
			{
				if (slotDataList[i] == null)
				{
					continue;
				}
				List<OverlayData> overlayList = slotDataList[i].GetOverlayList();
				for (int j = i + 1; j < slotDataList.Length; j++)
				{
					if (!(slotDataList[j] == null))
					{
						List<OverlayData> overlayList2 = slotDataList[j].GetOverlayList();
						if (OverlayListsMatch(overlayList, overlayList2))
						{
							slotDataList[j].SetOverlayList(overlayList);
						}
					}
				}
			}
		}

		public void PreApplyDNA(AvatarData avatarData, bool fixUpUMADnaToDynamicUMADna = false)
		{
			EnsureAllDNAPresent();
			avatarData.umaRecipe.ClearOverlayColorAdjusters();
			foreach (KeyValuePair<int, DnaBase> item in umaDna)
			{
				umaDNAPreApplyConverters.TryGetValue(item.Key, out var value);
				if (value == null || value.Count == 0)
				{
					DynamicDNAConverterBehaviourBase.FixUpDnaToDynamicDna(this);
					umaDNAPreApplyConverters.TryGetValue(item.Key, out value);
				}
				if (value != null && value.Count > 0)
				{
					for (int i = 0; i < value.Count; i++)
					{
						value.get_Item(i)(avatarData, avatarData.GetSkeleton());
					}
				}
			}
		}

		public void ApplyDNA(AvatarData avatarData)
		{
			foreach (KeyValuePair<int, DnaBase> item in umaDna)
			{
				umaDNAConverters.TryGetValue(item.Key, out var value);
				if (value.Count > 0)
				{
					for (int i = 0; i < value.Count; i++)
					{
						value.get_Item(i)(avatarData, avatarData.GetSkeleton());
					}
				}
				else
				{
					_ = Debug.isDebugBuild;
				}
			}
		}

		public void EnsureAllDNAPresent()
		{
			List<int> list = new List<int>();
			if (raceData != null)
			{
				IDNAConverter[] dnaConverterList = raceData.dnaConverterList;
				foreach (IDNAConverter iDNAConverter in dnaConverterList)
				{
					int dNATypeHash = iDNAConverter.DNATypeHash;
					if (dNATypeHash == 0)
					{
						continue;
					}
					if (!list.Contains(dNATypeHash))
					{
						list.Add(dNATypeHash);
					}
					if (!umaDna.ContainsKey(dNATypeHash))
					{
						DnaBase dnaBase = iDNAConverter.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase;
						dnaBase.DNATypeHash = dNATypeHash;
						if (iDNAConverter is IDynamicDNAConverter)
						{
							((DynamicDnaBase)dnaBase).dnaAsset = ((IDynamicDNAConverter)iDNAConverter).dnaAsset;
						}
						umaDna.Add(dNATypeHash, dnaBase);
						dnaValues.Add(dnaBase);
					}
					else if (iDNAConverter is IDynamicDNAConverter)
					{
						((DynamicDnaBase)umaDna.get_Item(dNATypeHash)).dnaAsset = ((IDynamicDNAConverter)iDNAConverter).dnaAsset;
					}
				}
			}
			SlotData[] array = slotDataList;
			foreach (SlotData slotData in array)
			{
				if (!(slotData != null) || slotData.asset.slotDNA == null)
				{
					continue;
				}
				int dNATypeHash2 = slotData.asset.slotDNA.DNATypeHash;
				if (dNATypeHash2 == 0)
				{
					continue;
				}
				if (!list.Contains(dNATypeHash2))
				{
					list.Add(dNATypeHash2);
				}
				if (!umaDna.ContainsKey(dNATypeHash2))
				{
					DnaBase dnaBase2 = slotData.asset.slotDNA.DNAType.GetConstructor(Type.EmptyTypes).Invoke(null) as DnaBase;
					dnaBase2.DNATypeHash = dNATypeHash2;
					if (slotData.asset.slotDNA is IDynamicDNAConverter)
					{
						((DynamicDnaBase)dnaBase2).dnaAsset = ((IDynamicDNAConverter)slotData.asset.slotDNA).dnaAsset;
					}
					umaDna.Add(dNATypeHash2, dnaBase2);
					dnaValues.Add(dnaBase2);
				}
				else if (slotData.asset.slotDNA is IDynamicDNAConverter)
				{
					((DynamicDnaBase)umaDna.get_Item(dNATypeHash2)).dnaAsset = ((IDynamicDNAConverter)slotData.asset.slotDNA).dnaAsset;
				}
				slotData.asset.slotDNA.Prepare();
			}
			foreach (int key in umaDNAConverters.Keys)
			{
				if (!list.Contains(key))
				{
					list.Add(key);
				}
			}
			List<int> list2 = new List<int>();
			foreach (KeyValuePair<int, DnaBase> item in umaDna)
			{
				if (!list.Contains(item.Key))
				{
					list2.Add(item.Key);
				}
			}
			for (int j = 0; j < list2.Count; j++)
			{
				RemoveDna(list2.get_Item(j));
			}
		}

		public void ClearDNAConverters()
		{
			umaDNAConverters.Clear();
			umaDNAPreApplyConverters.Clear();
			if (!(raceData != null))
			{
				return;
			}
			IDNAConverter[] dnaConverterList = raceData.dnaConverterList;
			foreach (IDNAConverter iDNAConverter in dnaConverterList)
			{
				if (iDNAConverter == null)
				{
					if (!Debug.isDebugBuild)
					{
					}
				}
				else if (iDNAConverter.DNATypeHash != 0)
				{
					AddDNAUpdater(iDNAConverter);
				}
			}
		}

		public void AddDNAUpdater(IDNAConverter dnaConverter)
		{
			if (dnaConverter == null)
			{
				return;
			}
			if (dnaConverter.PreApplyDnaAction != null)
			{
				if (!umaDNAPreApplyConverters.ContainsKey(dnaConverter.DNATypeHash))
				{
					umaDNAPreApplyConverters.Add(dnaConverter.DNATypeHash, new List<DNAConvertDelegate>());
				}
				if (!umaDNAPreApplyConverters.get_Item(dnaConverter.DNATypeHash).Contains(dnaConverter.PreApplyDnaAction))
				{
					umaDNAPreApplyConverters.get_Item(dnaConverter.DNATypeHash).Add(dnaConverter.PreApplyDnaAction);
				}
			}
			if (!umaDNAConverters.ContainsKey(dnaConverter.DNATypeHash))
			{
				umaDNAConverters.Add(dnaConverter.DNATypeHash, new List<DNAConvertDelegate>());
			}
			if (!umaDNAConverters.get_Item(dnaConverter.DNATypeHash).Contains(dnaConverter.ApplyDnaAction))
			{
				umaDNAConverters.get_Item(dnaConverter.DNATypeHash).Add(dnaConverter.ApplyDnaAction);
			}
		}

		public Recipe Mirror()
		{
			return new Recipe
			{
				raceData = raceData,
				umaDna = umaDna,
				dnaValues = dnaValues,
				slotDataList = slotDataList
			};
		}

		public void Merge(Recipe recipe, bool dontSerialize, bool mergeMatchingOverlays = true, bool mergeDNA = true, string raceName = null)
		{
			if (recipe == null)
			{
				return;
			}
			if (mergeDNA)
			{
				foreach (KeyValuePair<int, DnaBase> item in recipe.umaDna)
				{
					GetOrCreateDna(item.Value.GetType(), item.Key).Values = item.Value.Values;
				}
			}
			mergedSharedColors.Clear();
			if (sharedColors == null)
			{
				sharedColors = new OverlayColorData[0];
			}
			if (recipe.sharedColors != null)
			{
				for (int i = 0; i < sharedColors.Length; i++)
				{
					if (sharedColors[i] != null && sharedColors[i].HasName())
					{
						while (mergedSharedColors.ContainsKey(sharedColors[i].name))
						{
							sharedColors[i].name = sharedColors[i].name + ".";
						}
						mergedSharedColors.Add(sharedColors[i].name, i);
					}
				}
				for (int j = 0; j < recipe.sharedColors.Length; j++)
				{
					OverlayColorData overlayColorData = recipe.sharedColors[j];
					if (overlayColorData != null && overlayColorData.HasName() && !mergedSharedColors.TryGetValue(overlayColorData.name, out var _))
					{
						int num = sharedColors.Length;
						mergedSharedColors.Add(overlayColorData.name, num);
						Array.Resize(ref sharedColors, num + 1);
						sharedColors[num] = overlayColorData.Duplicate();
					}
				}
			}
			mergedmodelNames.Clear();
			if (modelNames == null)
			{
				modelNames = new string[0];
			}
			if (recipe.modelNames != null)
			{
				for (int k = 0; k < modelNames.Length; k++)
				{
					if (modelNames[k] != null)
					{
						if (mergedmodelNames.ContainsKey(modelNames[k]))
						{
							mergedmodelNames.set_Item(modelNames[k], k);
						}
						else
						{
							mergedmodelNames.Add(modelNames[k], k);
						}
					}
				}
				for (int l = 0; l < recipe.modelNames.Length; l++)
				{
					string text = recipe.modelNames[l];
					if (modelNames != null)
					{
						if (mergedmodelNames.TryGetValue(text, out var value2))
						{
							modelNames[value2] = text;
							continue;
						}
						int num2 = modelNames.Length;
						mergedmodelNames.Add(text, num2);
						Array.Resize(ref modelNames, num2 + 1);
						modelNames[num2] = text;
					}
				}
			}
			if (slotDataList == null)
			{
				slotDataList = new SlotData[0];
			}
			if (raceName != null)
			{
				if (recipe.slotDataList == null)
				{
					return;
				}
				for (int m = 0; m < recipe.slotDataList.Length; m++)
				{
					SlotData slotData = recipe.slotDataList[m];
					if (!(slotData == null) && slotData.HasRace(raceName))
					{
						MergeSlot(slotData, dontSerialize, mergeMatchingOverlays);
					}
				}
			}
			else if (recipe.slotDataList != null)
			{
				for (int n = 0; n < recipe.slotDataList.Length; n++)
				{
					MergeSlot(recipe.slotDataList[n], dontSerialize, mergeMatchingOverlays);
				}
			}
		}
	}

	[Serializable]
	public class BoneData
	{
		public Transform boneTransform;

		public Vector3 originalBoneScale;

		public Vector3 originalBonePosition;

		public Quaternion originalBoneRotation;
	}

	[SerializeField]
	private SkinnedMeshRenderer[] renderers;

	private RendererAsset[] rendererAssets = new RendererAsset[0];

	[SerializeField]
	private ColliderComponent[] m_MagicaColliders = new ColliderComponent[0];

	[SerializeField]
	private int[] m_MagicaColliderNameHashs = new int[0];

	[SerializeField]
	private BaseCloth[] m_MagicaCloths = new BaseCloth[0];

	[SerializeField]
	private int[] m_MagicaClothNameHashs = new int[0];

	private List<UMASavedItem> savedItems = new List<UMASavedItem>();

	[NonSerialized]
	public bool staticCharacter;

	[NonSerialized]
	public bool firstBake;

	[NonSerialized]
	public bool RebuildSkeleton;

	public GeneratorBase generator;

	[NonSerialized]
	public GeneratedMaterials generatedMaterials = new GeneratedMaterials();

	private LinkedListNode<AvatarData> listNode;

	public float atlasResolutionScale = 1f;

	public bool isMeshDirty;

	public bool isShapeDirty;

	public bool isTextureDirty;

	public bool isAtlasDirty;

	public bool isAdditionalSkeletonDirty;

	public BlendShapeSettings blendShapeSettings = new BlendShapeSettings();

	public RuntimeAnimatorController animationController;

	private Dictionary<int, int> animatedBonesTable;

	[NonSerialized]
	public bool dirty;

	private bool isOfficiallyCreated;

	public DataEvent CharacterCreated;

	public DataEvent CharacterDestroyed;

	public DataEvent CharacterUpdated;

	public DataEvent CharacterBeforeUpdated;

	public DataEvent CharacterBeforeDnaUpdated;

	public DataEvent CharacterDnaUpdated;

	public DataEvent CharacterBegun;

	public DataEvent AnimatorStateSaved;

	public DataEvent AnimatorStateRestored;

	public DataEvent preUpdateBody;

	public GameObject umaRoot;

	[FormerlySerializedAs("umaRecipe")]
	public Recipe recipe;

	[NonSerialized]
	public Recipe OverrideRecipe;

	public Animator animator;

	public Skeleton skeleton;

	public bool KeepAvatar;

	public float characterHeight = 2f;

	public float characterRadius = 0.25f;

	public float characterMass = 50f;

	public RendererAsset defaultRendererAsset { get; set; }

	public int rendererCount
	{
		get
		{
			if (renderers != null)
			{
				return renderers.Length;
			}
			return 0;
		}
	}

	public bool cancelled { get; private set; }

	public Recipe umaRecipe
	{
		get
		{
			if (OverrideRecipe == null)
			{
				return recipe;
			}
			return OverrideRecipe;
		}
		set
		{
			recipe = value;
		}
	}

	public event Action<AvatarData> OnCharacterBegun
	{
		add
		{
			if (CharacterBegun == null)
			{
				CharacterBegun = new DataEvent();
			}
			CharacterBegun.AddAction(value);
		}
		remove
		{
			CharacterBegun.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnCharacterUpdated
	{
		add
		{
			if (CharacterUpdated == null)
			{
				CharacterUpdated = new DataEvent();
			}
			CharacterUpdated.AddAction(value);
		}
		remove
		{
			CharacterUpdated.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnCharacterCreated
	{
		add
		{
			if (CharacterCreated == null)
			{
				CharacterCreated = new DataEvent();
			}
			CharacterCreated.AddAction(value);
		}
		remove
		{
			CharacterCreated.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnCharacterDestroyed
	{
		add
		{
			if (CharacterDestroyed == null)
			{
				CharacterDestroyed = new DataEvent();
			}
			CharacterDestroyed.AddAction(value);
		}
		remove
		{
			CharacterDestroyed.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnCharacterDnaUpdated
	{
		add
		{
			if (CharacterDnaUpdated == null)
			{
				CharacterDnaUpdated = new DataEvent();
			}
			CharacterDnaUpdated.AddAction(value);
		}
		remove
		{
			CharacterDnaUpdated.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnCharacterBeforeUpdated
	{
		add
		{
			if (CharacterBeforeUpdated == null)
			{
				CharacterBeforeUpdated = new DataEvent();
			}
			CharacterBeforeUpdated.AddAction(value);
		}
		remove
		{
			CharacterBeforeUpdated.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnCharacterBeforeDnaUpdated
	{
		add
		{
			if (CharacterBeforeDnaUpdated == null)
			{
				CharacterBeforeDnaUpdated = new DataEvent();
			}
			CharacterBeforeDnaUpdated.AddAction(value);
		}
		remove
		{
			CharacterBeforeDnaUpdated.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnAnimatorStateSaved
	{
		add
		{
			if (AnimatorStateSaved == null)
			{
				AnimatorStateSaved = new DataEvent();
			}
			AnimatorStateSaved.AddAction(value);
		}
		remove
		{
			AnimatorStateSaved.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnAnimatorStateRestored
	{
		add
		{
			if (AnimatorStateRestored == null)
			{
				AnimatorStateRestored = new DataEvent();
			}
			AnimatorStateRestored.AddAction(value);
		}
		remove
		{
			AnimatorStateRestored.RemoveAction(value);
		}
	}

	public event Action<AvatarData> OnPreUpdateUMABody
	{
		add
		{
			if (preUpdateBody == null)
			{
				preUpdateBody = new DataEvent();
			}
			preUpdateBody.AddAction(value);
		}
		remove
		{
			preUpdateBody.RemoveAction(value);
		}
	}

	public void AddSavedItem(Transform transform)
	{
		savedItems.Add(new UMASavedItem(AvatarUtils.StringToHash(transform.parent.name), transform));
	}

	public void RestoreSavedItems()
	{
		foreach (UMASavedItem savedItem in savedItems)
		{
			Transform boneTransform = skeleton.GetBoneTransform(savedItem.ParentBoneNameHash);
			if (boneTransform != null)
			{
				savedItem.Object.SetParent(boneTransform, worldPositionStays: false);
			}
		}
		savedItems.Clear();
	}

	public SkinnedMeshRenderer GetRenderer(int idx)
	{
		if (renderers != null && idx < renderers.Length)
		{
			return renderers[idx];
		}
		return null;
	}

	public int GetRendererIndex(SkinnedMeshRenderer renderer)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			if (renderer == renderers[i])
			{
				return i;
			}
		}
		return -1;
	}

	public RendererAsset GetRendererAsset(int idx)
	{
		return rendererAssets[idx];
	}

	public SkinnedMeshRenderer[] GetRenderers()
	{
		return renderers;
	}

	public RendererAsset[] GetRendererAssets()
	{
		return rendererAssets;
	}

	public void SetRenderers(SkinnedMeshRenderer[] renderers)
	{
		this.renderers = renderers;
	}

	public void SetRendererAssets(RendererAsset[] assets)
	{
		rendererAssets = assets;
	}

	public bool AreRenderersEqual(List<RendererAsset> rendererList)
	{
		if (renderers != null && renderers.Length != rendererList.Count)
		{
			return false;
		}
		if (rendererAssets == null)
		{
			return false;
		}
		for (int i = 0; i < rendererAssets.Length; i++)
		{
			if (rendererAssets[i] != rendererList.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	public void ClearMagica()
	{
		for (int i = 0; i < m_MagicaCloths.Length; i++)
		{
			if (m_MagicaCloths[i] != null)
			{
				AvatarUtils.DestroySceneObject(m_MagicaCloths[i].gameObject);
			}
		}
		for (int j = 0; j < m_MagicaColliders.Length; j++)
		{
			if (m_MagicaColliders[j] != null)
			{
				AvatarUtils.DestroySceneObject(m_MagicaColliders[j].gameObject);
			}
		}
		m_MagicaClothNameHashs = new int[0];
		m_MagicaCloths = new BaseCloth[0];
		m_MagicaColliderNameHashs = new int[0];
		m_MagicaColliders = new ColliderComponent[0];
	}

	public void SetMagicaCloths(BaseCloth[] baseCloth)
	{
		int num = baseCloth.Length;
		m_MagicaCloths = new BaseCloth[num];
		m_MagicaClothNameHashs = new int[num];
		for (int i = 0; i < num; i++)
		{
			m_MagicaCloths[i] = baseCloth[i];
			m_MagicaClothNameHashs[i] = AvatarUtils.StringToHash(baseCloth[i].name);
		}
	}

	public void SetMagicaColliders(ColliderComponent[] colliders)
	{
		int num = colliders.Length;
		m_MagicaColliders = new ColliderComponent[num];
		m_MagicaColliderNameHashs = new int[num];
		for (int i = 0; i < num; i++)
		{
			m_MagicaColliders[i] = colliders[i];
			m_MagicaColliderNameHashs[i] = AvatarUtils.StringToHash(colliders[i].name);
		}
	}

	public BaseCloth GetMagicaCloth(int nameHash)
	{
		for (int i = 0; i < m_MagicaClothNameHashs.Length; i++)
		{
			if (m_MagicaClothNameHashs[i] == nameHash && m_MagicaCloths[i] != null)
			{
				return m_MagicaCloths[i];
			}
		}
		return null;
	}

	public ColliderComponent GetMagicaCollider(int nameHash)
	{
		for (int i = 0; i < m_MagicaColliderNameHashs.Length; i++)
		{
			if (m_MagicaColliderNameHashs[i] == nameHash && m_MagicaColliders[i] != null)
			{
				return m_MagicaColliders[i];
			}
		}
		return null;
	}

	public BaseCloth[] GetAllMagicaCloths()
	{
		return m_MagicaCloths;
	}

	public ColliderComponent[] GetAllColliders()
	{
		return m_MagicaColliders;
	}

	public void ResetRendererSettings(int idx)
	{
		if (idx >= 0 && idx < renderers.Length)
		{
			RendererAsset.ResetRenderer(renderers[idx]);
		}
	}

	public void MoveToList(LinkedList<AvatarData> list)
	{
		if (listNode.List != null)
		{
			listNode.List.Remove(listNode);
		}
		list.AddLast(listNode);
	}

	public void SetupSkeleton()
	{
		Transform transform = base.gameObject.transform.Find("Global");
		if ((bool)transform)
		{
			umaRoot = transform.gameObject;
		}
		else
		{
			GameObject gameObject = new GameObject("Global");
			gameObject.hideFlags = HideFlags.DontSaveInEditor;
			gameObject.layer = base.gameObject.layer;
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localPosition = Vector3.zero;
			if (umaRecipe.raceData.FixupRotations)
			{
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			}
			else
			{
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			}
			gameObject.transform.localScale = Vector3.one;
			umaRoot = gameObject;
		}
		skeleton = new Skeleton(umaRoot.transform);
	}

	public void ResetAnimatedBones()
	{
		if (animatedBonesTable == null)
		{
			animatedBonesTable = new Dictionary<int, int>();
		}
		else
		{
			animatedBonesTable.Clear();
		}
	}

	public void RegisterAnimatedBone(int hash)
	{
		if (!animatedBonesTable.ContainsKey(hash))
		{
			animatedBonesTable.Add(hash, animatedBonesTable.Count);
		}
	}

	public Transform GetGlobalTransform()
	{
		if (renderers == null || renderers.Length == 0)
		{
			return umaRoot.transform.Find("Global");
		}
		return renderers[0].rootBone;
	}

	public void RegisterAnimatedBoneHierarchy(int hash)
	{
		if (!animatedBonesTable.ContainsKey(hash))
		{
			animatedBonesTable.Add(hash, animatedBonesTable.Count);
		}
	}

	public AvatarData()
	{
		listNode = new LinkedListNode<AvatarData>(this);
	}

	private void Awake()
	{
		if (!generator && ContextBase.Instance != null)
		{
			generator = ContextBase.Instance.gameObject.GetComponent<GeneratorBase>();
		}
		if (!generator)
		{
			GameObject gameObject = GameObject.Find("Generator");
			if (gameObject == null)
			{
				return;
			}
			generator = gameObject.GetComponent<GeneratorBase>();
		}
		Initialize(generator);
	}

	public void Initialize(GeneratorBase generator)
	{
		firstBake = true;
		if (this.generator == null)
		{
			this.generator = generator;
		}
		if (recipe == null)
		{
			recipe = new Recipe();
		}
		else
		{
			SetupOnAwake();
		}
	}

	public void SetupOnAwake()
	{
		animator = gameObject.GetComponent<Animator>();
	}

	public void Assign(AvatarData other)
	{
		animator = other.animator;
		renderers = other.renderers;
		umaRoot = other.umaRoot;
		if (animationController == null)
		{
			animationController = other.animationController;
		}
	}

	public bool Validate()
	{
		bool flag = true;
		if (generator == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("UMA data missing required generator!");
			}
			flag = false;
		}
		if (recipe == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("UMA data missing required recipe!");
			}
			flag = false;
		}
		else
		{
			flag = flag && umaRecipe.Validate();
		}
		if (animationController == null)
		{
			_ = Application.isPlaying;
		}
		return flag;
	}

	public void Show()
	{
		for (int i = 0; i < rendererCount; i++)
		{
			GetRenderer(i).enabled = true;
		}
	}

	public void Hide()
	{
		for (int i = 0; i < rendererCount; i++)
		{
			GetRenderer(i).enabled = false;
		}
	}

	public void FirePreUpdateUMABody()
	{
		if (preUpdateBody != null)
		{
			preUpdateBody.Invoke(this);
		}
	}

	public void FireAnimatorStateSavedEvent()
	{
		if (AnimatorStateSaved != null)
		{
			AnimatorStateSaved.Invoke(this);
		}
	}

	public void FireAnimatorStateRestoredEvent()
	{
		if (AnimatorStateRestored != null)
		{
			AnimatorStateRestored.Invoke(this);
		}
	}

	public void FireUpdatedEvent(bool cancelled)
	{
		this.cancelled = cancelled;
		if (CharacterBeforeUpdated != null)
		{
			CharacterBeforeUpdated.Invoke(this);
		}
		if (!this.cancelled && !isOfficiallyCreated)
		{
			isOfficiallyCreated = true;
			if (CharacterCreated != null)
			{
				CharacterCreated.Invoke(this);
			}
		}
		if (CharacterUpdated != null)
		{
			CharacterUpdated.Invoke(this);
		}
		dirty = false;
	}

	public void PreApplyDNA()
	{
		umaRecipe.PreApplyDNA(this);
	}

	public void ApplyDNA()
	{
		umaRecipe.ApplyDNA(this);
	}

	public virtual void Dirty()
	{
		if (!dirty)
		{
			dirty = true;
			if (!generator)
			{
				generator = UnityEngine.Object.FindObjectOfType<GeneratorBase>();
			}
			if ((bool)generator)
			{
				generator.addDirty(this);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		TPose tPose = umaRecipe.raceData.TPose;
		if (tPose == null)
		{
			return;
		}
		Color color = Gizmos.color;
		Gizmos.color = Color.red;
		new List<Transform>();
		SkeletonBone[] boneInfo = tPose.boneInfo;
		if (boneInfo.Length > 1)
		{
			for (int i = 1; i < boneInfo.Length; i++)
			{
				Gizmos.DrawLine(transform.position + boneInfo[i - 1].position, transform.position + boneInfo[i].position);
			}
		}
		Gizmos.color = color;
	}

	private void OnDestroy()
	{
		if (staticCharacter)
		{
			return;
		}
		if (isOfficiallyCreated)
		{
			if (CharacterDestroyed != null)
			{
				CharacterDestroyed.Invoke(this);
			}
			isOfficiallyCreated = false;
		}
		CleanTextures();
		CleanMesh(destroyRenderer: true);
		CleanAvatar();
		if (umaRoot != null && Application.isPlaying)
		{
			AvatarUtils.DestroySceneObject(umaRoot);
		}
	}

	public void CleanAvatar()
	{
		animationController = null;
		if (animator != null && !KeepAvatar && (bool)animator.avatar)
		{
			AvatarUtils.DestroyAvatar(animator.avatar);
			animator.avatar = null;
		}
	}

	public void CleanTextures()
	{
		for (int i = 0; i < generatedMaterials.materials.Count; i++)
		{
			if (generatedMaterials.materials.get_Item(i) == null || generatedMaterials.materials.get_Item(i).resultingAtlasList == null)
			{
				continue;
			}
			for (int j = 0; j < generatedMaterials.materials.get_Item(i).resultingAtlasList.Length; j++)
			{
				if (generatedMaterials.materials.get_Item(i).resultingAtlasList[j] != null)
				{
					Texture texture = generatedMaterials.materials.get_Item(i).resultingAtlasList[j];
					if (texture is RenderTexture)
					{
						RenderTexture obj = texture as RenderTexture;
						obj.Release();
						AvatarUtils.DestroySceneObject(obj);
					}
					generatedMaterials.materials.get_Item(i).resultingAtlasList[j] = null;
				}
			}
		}
	}

	public void CleanMesh(bool destroyRenderer)
	{
		for (int i = 0; i < rendererCount; i++)
		{
			SkinnedMeshRenderer renderer = GetRenderer(i);
			if (renderer == null)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if ((bool)sharedMaterials[j])
				{
					AvatarUtils.DestroySceneObject(sharedMaterials[j]);
				}
			}
			if (destroyRenderer)
			{
				AvatarUtils.DestroySceneObject(renderer.sharedMesh);
			}
		}
	}

	public Texture[] backUpTextures()
	{
		List<Texture> list = new List<Texture>();
		for (int i = 0; i < generatedMaterials.materials.Count; i++)
		{
			if (generatedMaterials.materials.get_Item(i) == null || generatedMaterials.materials.get_Item(i).resultingAtlasList == null)
			{
				continue;
			}
			for (int j = 0; j < generatedMaterials.materials.get_Item(i).resultingAtlasList.Length; j++)
			{
				if (generatedMaterials.materials.get_Item(i).resultingAtlasList[j] != null)
				{
					Texture item = generatedMaterials.materials.get_Item(i).resultingAtlasList[j];
					list.Add(item);
					generatedMaterials.materials.get_Item(i).resultingAtlasList[j] = null;
				}
			}
		}
		return list.ToArray();
	}

	public RenderTexture GetFirstRenderTexture()
	{
		for (int i = 0; i < generatedMaterials.materials.Count; i++)
		{
			if (generatedMaterials.materials.get_Item(i) == null || generatedMaterials.materials.get_Item(i).resultingAtlasList == null)
			{
				continue;
			}
			for (int j = 0; j < generatedMaterials.materials.get_Item(i).resultingAtlasList.Length; j++)
			{
				if (generatedMaterials.materials.get_Item(i).resultingAtlasList[j] != null)
				{
					RenderTexture renderTexture = generatedMaterials.materials.get_Item(i).resultingAtlasList[j] as RenderTexture;
					if (renderTexture != null)
					{
						return renderTexture;
					}
				}
			}
		}
		return null;
	}

	public GameObject GetBoneGameObject(string boneName)
	{
		return GetBoneGameObject(AvatarUtils.StringToHash(boneName));
	}

	public GameObject GetBoneGameObject(int boneHash)
	{
		return skeleton.GetBoneGameObject(boneHash);
	}

	public DnaBase[] GetAllDna()
	{
		return umaRecipe.GetAllDna();
	}

	public DnaBase GetDna(int dnaTypeNameHash)
	{
		return umaRecipe.GetDna(dnaTypeNameHash);
	}

	public DnaBase GetDna(Type type)
	{
		return umaRecipe.GetDna(type);
	}

	public T GetDna<T>() where T : DnaBase
	{
		return umaRecipe.GetDna<T>();
	}

	public void Dirty(bool dnaDirty, bool textureDirty, bool meshDirty, bool additionalSkeletonDirty)
	{
		isShapeDirty |= dnaDirty;
		isTextureDirty |= textureDirty;
		isMeshDirty |= meshDirty;
		isAdditionalSkeletonDirty |= additionalSkeletonDirty;
		Dirty();
	}

	public void SetSlot(int index, SlotData slot)
	{
		umaRecipe.SetSlot(index, slot);
	}

	public void SetSlots(SlotData[] slots)
	{
		umaRecipe.SetSlots(slots);
	}

	public SlotData GetSlot(int index)
	{
		return umaRecipe.GetSlot(index);
	}

	public int GetSlotArraySize()
	{
		return umaRecipe.GetSlotArraySize();
	}

	public Skeleton GetSkeleton()
	{
		return skeleton;
	}

	public void GotoTPose()
	{
		if (!(umaRecipe.raceData != null) || !(umaRecipe.raceData.TPose != null))
		{
			return;
		}
		TPose tPose = umaRecipe.raceData.TPose;
		tPose.DeSerialize();
		for (int i = 0; i < tPose.boneInfo.Length; i++)
		{
			SkeletonBone skeletonBone = tPose.boneInfo[i];
			int nameHash = AvatarUtils.StringToHash(skeletonBone.name);
			if (skeleton.HasBone(nameHash))
			{
				skeleton.Set(nameHash, skeletonBone.position, skeletonBone.scale, skeletonBone.rotation);
			}
		}
	}

	public int[] GetAnimatedBones()
	{
		int[] array = new int[animatedBonesTable.Count];
		foreach (KeyValuePair<int, int> item in animatedBonesTable)
		{
			array[item.Value] = item.Key;
		}
		return array;
	}

	public void FireCharacterBegunEvents()
	{
		if (CharacterBegun != null)
		{
			CharacterBegun.Invoke(this);
		}
		SlotData[] slotDataList = umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (slotData != null && slotData.asset.CharacterBegun != null)
			{
				slotData.asset.CharacterBegun.Invoke(this);
			}
		}
	}

	public void FireDNAAppliedEvents()
	{
		if (CharacterBeforeDnaUpdated != null)
		{
			CharacterBeforeDnaUpdated.Invoke(this);
		}
		if (CharacterDnaUpdated != null)
		{
			CharacterDnaUpdated.Invoke(this);
		}
		SlotData[] slotDataList = umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (slotData != null && slotData.asset.DNAApplied != null)
			{
				slotData.asset.DNAApplied.Invoke(this);
			}
		}
	}

	public void FireCharacterCompletedEvents()
	{
		SlotData[] slotDataList = umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (slotData != null && slotData.asset.CharacterCompleted != null)
			{
				slotData.asset.CharacterCompleted.Invoke(this);
			}
		}
	}

	public void AddAdditionalRecipes(RecipeBase[] umaAdditionalRecipes, ContextBase context, bool mergeMatchingOverlays = true)
	{
		if (umaAdditionalRecipes == null)
		{
			return;
		}
		foreach (RecipeBase recipeBase in umaAdditionalRecipes)
		{
			if (recipeBase != null)
			{
				Recipe cachedRecipe = recipeBase.GetCachedRecipe(context);
				umaRecipe.Merge(cachedRecipe, dontSerialize: true, mergeMatchingOverlays);
			}
		}
	}

	[Obsolete("AddBakedBlendShape has been replaced with SetBlendShapeData", true)]
	public void AddBakedBlendShape(float dnaValue, string blendShapeZero, string blendShapeOne, bool rebuild = false)
	{
	}

	[Obsolete("RemoveBakedBlendShape has been replaced with RemoveBlendShapeData", true)]
	public void RemoveBakedBlendShape(string name, bool rebuild = false)
	{
	}

	public void SetBlendShapeData(string name, bool bake, bool rebuild = false)
	{
		if (blendShapeSettings.blendShapes.TryGetValue(name, out var value))
		{
			value.isBaked = bake;
		}
		else
		{
			value = new BlendShapeData
			{
				isBaked = bake
			};
			blendShapeSettings.blendShapes.Add(name, value);
		}
		if (rebuild)
		{
			Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
		}
	}

	public void RemoveBlendShapeData(string name, bool rebuild = false)
	{
		if (blendShapeSettings.blendShapes.ContainsKey(name))
		{
			blendShapeSettings.blendShapes.Remove(name);
		}
		if (rebuild)
		{
			Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
		}
	}

	public void SetBlendShape(string name, float weight, bool allowRebuild = false)
	{
		if (blendShapeSettings.blendShapes.TryGetValue(name, out var value))
		{
			value.value = weight;
		}
		else
		{
			value = new BlendShapeData
			{
				value = weight,
				isBaked = false
			};
			blendShapeSettings.blendShapes.Add(name, value);
		}
		if (value.isBaked)
		{
			if (allowRebuild)
			{
				Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
			}
			return;
		}
		weight *= 100f;
		SkinnedMeshRenderer[] array = renderers;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			int blendShapeIndex = skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex(name);
			if (blendShapeIndex >= 0)
			{
				skinnedMeshRenderer.SetBlendShapeWeight(blendShapeIndex, weight);
			}
		}
	}

	public string GetBlendShapeName(int shapeIndex, int rendererIndex = 0)
	{
		if (shapeIndex < 0)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("GetBlendShapeName: Index is less than zero!");
			}
			return "";
		}
		if (rendererIndex >= rendererCount)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("GetBlendShapeName: This renderer doesn't exist!");
			}
			return "";
		}
		if (shapeIndex < renderers[rendererIndex].sharedMesh.blendShapeCount)
		{
			return renderers[rendererIndex].sharedMesh.GetBlendShapeName(shapeIndex);
		}
		if (Debug.isDebugBuild)
		{
			Debug.LogError("GetBlendShapeName: no blendshape at index " + shapeIndex + "!");
		}
		return "";
	}
}
