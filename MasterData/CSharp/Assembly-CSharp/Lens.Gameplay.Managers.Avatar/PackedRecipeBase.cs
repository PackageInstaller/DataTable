using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class PackedRecipeBase : RecipeBase
{
	[Serializable]
	public class packedSlotData
	{
		public string slotID;

		public int overlayScale = 1;

		public int copyOverlayIndex = -1;

		public packedOverlayData[] OverlayDataList;
	}

	[Serializable]
	public class packedOverlayData
	{
		public string overlayID;

		public int[] colorList;

		public int[][] channelMaskList;

		public int[][] channelAdditiveMaskList;

		public int[] rectList;
	}

	[Serializable]
	public class PackedSlotDataV2
	{
		public string id;

		public int scale = 1;

		public int copyIdx = -1;

		public PackedOverlayDataV2[] overlays;
	}

	[Serializable]
	public class PackedOverlayDataV2
	{
		public string id;

		public int colorIdx;

		public int[] rect;
	}

	[Serializable]
	public class PackedOverlayColorDataV2
	{
		public string name;

		public byte[] color;

		public byte[][] masks;

		public byte[][] addMasks;

		public PackedOverlayColorDataV2()
		{
			name = "";
			color = new byte[4];
		}

		public PackedOverlayColorDataV2(OverlayColorData colorData)
		{
			name = colorData.name;
			this.color = new byte[4];
			this.color[0] = (byte)Mathf.FloorToInt(colorData.color.r * 255f);
			this.color[1] = (byte)Mathf.FloorToInt(colorData.color.g * 255f);
			this.color[2] = (byte)Mathf.FloorToInt(colorData.color.b * 255f);
			this.color[3] = (byte)Mathf.FloorToInt(colorData.color.a * 255f);
			if (PackRecipe.ArrayHasData(colorData.channelMask))
			{
				int num = colorData.channelMask.Length;
				masks = new byte[num][];
				addMasks = new byte[num][];
				for (int i = 0; i < num; i++)
				{
					masks[i] = new byte[4];
					addMasks[i] = new byte[4];
					Color32 color = colorData.channelMask[i];
					masks[i][0] = color.r;
					masks[i][1] = color.g;
					masks[i][2] = color.b;
					masks[i][3] = color.a;
					Color32 color2 = colorData.channelAdditiveMask[i];
					addMasks[i][0] = color2.r;
					addMasks[i][1] = color2.g;
					addMasks[i][2] = color2.b;
					addMasks[i][3] = color2.a;
				}
			}
		}

		public void SetOverlayColorData(OverlayColorData overlayColorData)
		{
			overlayColorData.name = name;
			if (PackRecipe.ArrayHasData(masks))
			{
				int num = masks.Length;
				overlayColorData.channelMask = new Color[num];
				overlayColorData.channelAdditiveMask = new Color[num];
				for (int i = 0; i < num; i++)
				{
					overlayColorData.channelMask[i].r = (float)(int)masks[i][0] / 255f;
					overlayColorData.channelMask[i].g = (float)(int)masks[i][1] / 255f;
					overlayColorData.channelMask[i].b = (float)(int)masks[i][2] / 255f;
					overlayColorData.channelMask[i].a = (float)(int)masks[i][3] / 255f;
					overlayColorData.channelAdditiveMask[i].r = (int)addMasks[i][0];
					overlayColorData.channelAdditiveMask[i].g = (int)addMasks[i][1];
					overlayColorData.channelAdditiveMask[i].b = (int)addMasks[i][2];
					overlayColorData.channelAdditiveMask[i].a = (int)addMasks[i][3];
				}
			}
			else
			{
				overlayColorData.channelMask = new Color[1];
				overlayColorData.channelAdditiveMask = new Color[1];
				overlayColorData.channelMask[0] = new Color((float)(int)color[0] / 255f, (float)(int)color[1] / 255f, (float)(int)color[2] / 255f, (float)(int)color[3] / 255f);
			}
		}
	}

	[Serializable]
	public class PackedSlotDataV3
	{
		public string id;

		public int scale = 1;

		public int copyIdx = -1;

		public PackedOverlayDataV3[] overlays;

		public string[] Tags;

		public string[] Races;
	}

	[Serializable]
	public class PackedOverlayDataV3
	{
		public string id;

		public int colorIdx;

		public float[] rect;

		public bool isTransformed;

		public Vector3 scale;

		public float rotation;
	}

	[Serializable]
	public class PackedOverlayColorDataV3
	{
		public string name;

		public short[] colors;

		public string[] ShaderParms;

		public bool alwaysUpdate;

		public PackedOverlayColorDataV3()
		{
			name = "";
			colors = new short[0];
			ShaderParms = new string[0];
		}

		public PackedOverlayColorDataV3(OverlayColorData colorData)
		{
			name = colorData.name;
			if (PackRecipe.ArrayHasData(colorData.channelMask))
			{
				int num = colorData.channelMask.Length;
				colors = new short[num * 8];
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					Color color = colorData.channelMask[i];
					colors[num2++] = (short)Mathf.FloorToInt(color.r * 255f);
					colors[num2++] = (short)Mathf.FloorToInt(color.g * 255f);
					colors[num2++] = (short)Mathf.FloorToInt(color.b * 255f);
					colors[num2++] = (short)Mathf.FloorToInt(color.a * 255f);
					Color color2 = colorData.channelAdditiveMask[i];
					colors[num2++] = (short)Mathf.FloorToInt(color2.r * 255f);
					colors[num2++] = (short)Mathf.FloorToInt(color2.g * 255f);
					colors[num2++] = (short)Mathf.FloorToInt(color2.b * 255f);
					colors[num2++] = (short)Mathf.FloorToInt(color2.a * 255f);
				}
			}
			if (colorData.HasPropertyBlock)
			{
				alwaysUpdate = colorData.PropertyBlock.alwaysUpdate;
			}
			if (!colorData.HasProperties)
			{
				return;
			}
			ShaderParms = new string[colorData.PropertyBlock.shaderProperties.Count];
			for (int j = 0; j < colorData.PropertyBlock.shaderProperties.Count; j++)
			{
				AvatarProperty avatarProperty = colorData.PropertyBlock.shaderProperties.get_Item(j);
				if (avatarProperty != null)
				{
					ShaderParms[j] = avatarProperty.ToString();
				}
			}
		}

		public void SetOverlayColorData(OverlayColorData overlayColorData)
		{
			overlayColorData.name = name;
			if (!PackRecipe.ArrayHasData(colors))
			{
				return;
			}
			int num = colors.Length / 8;
			overlayColorData.channelMask = new Color[num];
			overlayColorData.channelAdditiveMask = new Color[num];
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				overlayColorData.channelMask[i].r = (float)colors[num2++] / 255f;
				overlayColorData.channelMask[i].g = (float)colors[num2++] / 255f;
				overlayColorData.channelMask[i].b = (float)colors[num2++] / 255f;
				overlayColorData.channelMask[i].a = (float)colors[num2++] / 255f;
				overlayColorData.channelAdditiveMask[i].r = (float)colors[num2++] / 255f;
				overlayColorData.channelAdditiveMask[i].g = (float)colors[num2++] / 255f;
				overlayColorData.channelAdditiveMask[i].b = (float)colors[num2++] / 255f;
				overlayColorData.channelAdditiveMask[i].a = (float)colors[num2++] / 255f;
			}
			overlayColorData.PropertyBlock = null;
			if (ShaderParms.Length != 0)
			{
				overlayColorData.PropertyBlock = new AvatarMaterialPropertyBlock();
				overlayColorData.PropertyBlock.alwaysUpdate = alwaysUpdate;
				for (int j = 0; j < ShaderParms.Length; j++)
				{
					overlayColorData.PropertyBlock.shaderProperties.Add(AvatarProperty.FromString(ShaderParms[j]));
				}
			}
		}
	}

	[Serializable]
	public class PackedCustomColorData
	{
		public string colorName;

		public string colorType;

		public short[] colors;

		public string[] colorKeys;

		public string[] colorMatTypes;

		public float[] floats;

		public string[] floatKeys;

		public string[] floatMatTypes;

		public bool[] keywords;

		public string[] keywordKeys;

		public string[] keywordMatTypes;

		public PackedCustomColorData()
		{
			colorName = "";
			colorType = "";
			colors = new short[0];
			floats = new float[0];
			keywords = new bool[0];
			colorKeys = new string[0];
			floatKeys = new string[0];
			keywordKeys = new string[0];
			colorMatTypes = new string[0];
			floatMatTypes = new string[0];
			keywordMatTypes = new string[0];
		}

		public PackedCustomColorData(CustomColorData colorData)
		{
			colorName = colorData.colorName;
			colorType = colorData.colorType;
			if (PackRecipe.ArrayHasData(colorData.customColors))
			{
				int num = colorData.customColors.Length;
				colors = new short[num * 4];
				colorKeys = new string[num];
				colorMatTypes = new string[num];
				for (int i = 0; i < num; i++)
				{
					colors[i * 4] = (short)Mathf.FloorToInt(colorData.customColors[i].value.r * 255f);
					colors[i * 4 + 1] = (short)Mathf.FloorToInt(colorData.customColors[i].value.g * 255f);
					colors[i * 4 + 2] = (short)Mathf.FloorToInt(colorData.customColors[i].value.b * 255f);
					colors[i * 4 + 3] = (short)Mathf.FloorToInt(colorData.customColors[i].value.a * 255f);
					colorKeys[i] = colorData.customColors[i].key;
					colorMatTypes[i] = colorData.customColors[i].matType;
				}
			}
			if (PackRecipe.ArrayHasData(colorData.customFloats))
			{
				int num2 = colorData.customFloats.Length;
				floats = new float[num2];
				floatKeys = new string[num2];
				floatMatTypes = new string[num2];
				for (int j = 0; j < num2; j++)
				{
					floats[j] = colorData.customFloats[j].value;
					floatKeys[j] = colorData.customFloats[j].key;
					floatMatTypes[j] = colorData.customFloats[j].matType;
				}
			}
			if (PackRecipe.ArrayHasData(colorData.customKeywords))
			{
				int num3 = colorData.customKeywords.Length;
				keywords = new bool[num3];
				keywordKeys = new string[num3];
				keywordMatTypes = new string[num3];
				for (int k = 0; k < num3; k++)
				{
					keywords[k] = colorData.customKeywords[k].value;
					keywordKeys[k] = colorData.customKeywords[k].key;
					keywordMatTypes[k] = colorData.customKeywords[k].matType;
				}
			}
		}

		public void SetCustomColorData(CustomColorData colorData)
		{
			colorData.colorName = colorName;
			colorData.colorType = colorType;
			if (PackRecipe.ArrayHasData(colors))
			{
				int num = colors.Length / 4;
				colorData.customColors = new CustomColor[num];
				for (int i = 0; i < num; i++)
				{
					if (colorData.customColors[i] == null)
					{
						colorData.customColors[i] = new CustomColor();
					}
					colorData.customColors[i].value.r = (float)colors[i * 4] / 255f;
					colorData.customColors[i].value.g = (float)colors[i * 4 + 1] / 255f;
					colorData.customColors[i].value.b = (float)colors[i * 4 + 2] / 255f;
					colorData.customColors[i].value.a = (float)colors[i * 4 + 3] / 255f;
					colorData.customColors[i].key = colorKeys[i];
					colorData.customColors[i].matType = colorMatTypes[i];
				}
			}
			if (PackRecipe.ArrayHasData(floats))
			{
				int num2 = floats.Length;
				colorData.customFloats = new CustomFloat[num2];
				for (int j = 0; j < num2; j++)
				{
					if (colorData.customFloats[j] == null)
					{
						colorData.customFloats[j] = new CustomFloat();
					}
					colorData.customFloats[j].value = floats[j];
					colorData.customFloats[j].key = floatKeys[j];
					colorData.customFloats[j].matType = floatMatTypes[j];
				}
			}
			if (!PackRecipe.ArrayHasData(floats))
			{
				return;
			}
			int num3 = keywords.Length;
			colorData.customKeywords = new CustomKeyWord[num3];
			for (int k = 0; k < num3; k++)
			{
				if (colorData.customKeywords[k] == null)
				{
					colorData.customKeywords[k] = new CustomKeyWord();
				}
				colorData.customKeywords[k].value = keywords[k];
				colorData.customKeywords[k].key = keywordKeys[k];
				colorData.customKeywords[k].matType = keywordMatTypes[k];
			}
		}
	}

	[Serializable]
	public class PackedDna
	{
		public string dnaType;

		public int dnaTypeHash;

		public string packedDna;
	}

	[Serializable]
	public class PackRecipe
	{
		public int version = 1;

		public packedSlotData[] packedSlotDataList;

		public PackedSlotDataV2[] slotsV2;

		public PackedSlotDataV3[] slotsV3;

		public PackedOverlayColorDataV2[] colors;

		public PackedOverlayColorDataV3[] fColors;

		public PackedCustomColorData[] customColors;

		public string[] modelNames;

		public int sharedColorCount;

		public string race;

		public Dictionary<Type, Dna> umaDna = new Dictionary<Type, Dna>();

		public List<PackedDna> packedDna = new List<PackedDna>();

		public static bool ArrayHasData(Array array)
		{
			if (array != null)
			{
				return array.Length > 0;
			}
			return false;
		}

		public static bool SlotIsValid(SlotData slotData)
		{
			if (slotData != null && slotData.asset != null)
			{
				return !string.IsNullOrEmpty(slotData.asset.slotName);
			}
			return false;
		}

		public static bool SlotIsValid(packedSlotData packedSlotData)
		{
			if (packedSlotData != null)
			{
				return !string.IsNullOrEmpty(packedSlotData.slotID);
			}
			return false;
		}

		public static bool SlotIsValid(PackedSlotDataV2 packedSlot)
		{
			if (packedSlot != null)
			{
				return !string.IsNullOrEmpty(packedSlot.id);
			}
			return false;
		}

		public static bool SlotIsValid(PackedSlotDataV3 packedSlot)
		{
			if (packedSlot != null)
			{
				return !string.IsNullOrEmpty(packedSlot.id);
			}
			return false;
		}

		public static bool MaterialIsValid(AvatarMaterial material)
		{
			if (material != null)
			{
				return !string.IsNullOrEmpty(material.name);
			}
			return false;
		}

		public static bool RaceIsValid(RaceData raceData)
		{
			if (raceData != null)
			{
				return !string.IsNullOrEmpty(raceData.raceName);
			}
			return false;
		}
	}

	public override void Load(AvatarData.Recipe recipe, ContextBase context)
	{
		PackRecipe packRecipe = PackedLoad(context);
		UnpackRecipe(recipe, packRecipe, context);
	}

	public static AvatarData.Recipe UnpackRecipe(PackRecipe packRecipe, ContextBase context)
	{
		AvatarData.Recipe recipe = new AvatarData.Recipe();
		UnpackRecipe(recipe, packRecipe, context);
		return recipe;
	}

	public static void UnpackRecipe(AvatarData.Recipe recipe, PackRecipe packRecipe, ContextBase context)
	{
		switch (packRecipe.version)
		{
		case 3:
			UnpackRecipeVersion3(recipe, packRecipe, context);
			return;
		case 2:
			UnpackRecipeVersion2(recipe, packRecipe, context);
			return;
		}
		if (UnpackRecipeVersion1(recipe, packRecipe, context))
		{
			recipe.MergeMatchingOverlays();
		}
	}

	public override void Save(AvatarData.Recipe recipe, ContextBase context)
	{
		recipe.MergeMatchingOverlays();
		PackRecipe packedRecipe = PackRecipeV3(recipe);
		PackedSave(packedRecipe, context);
	}

	public abstract PackRecipe PackedLoad(ContextBase context);

	public abstract void PackedSave(PackRecipe packedRecipe, ContextBase context);

	public static List<PackedDna> GetPackedDNA(AvatarData.Recipe recipe)
	{
		List<PackedDna> list = new List<PackedDna>();
		DnaBase[] allDna = recipe.GetAllDna();
		foreach (DnaBase dnaBase in allDna)
		{
			PackedDna packedDna = new PackedDna();
			packedDna.dnaTypeHash = dnaBase.DNATypeHash;
			packedDna.dnaType = dnaBase.GetType().Name;
			packedDna.packedDna = Dna.SaveInstance(dnaBase);
			list.Add(packedDna);
		}
		return list;
	}

	public static PackRecipe PackRecipeV3(AvatarData.Recipe recipe)
	{
		PackRecipe packRecipe = new PackRecipe();
		packRecipe.version = 3;
		int num = recipe.slotDataList.Length;
		packRecipe.slotsV3 = new PackedSlotDataV3[num];
		if (PackRecipe.RaceIsValid(recipe.raceData))
		{
			packRecipe.race = recipe.raceData.raceName;
		}
		packRecipe.packedDna = GetPackedDNA(recipe);
		packRecipe.sharedColorCount = 0;
		if (PackRecipe.ArrayHasData(recipe.sharedColors))
		{
			packRecipe.sharedColorCount = recipe.sharedColors.Length;
		}
		List<OverlayColorData> list = new List<OverlayColorData>(packRecipe.sharedColorCount);
		List<PackedOverlayColorDataV3> list2 = new List<PackedOverlayColorDataV3>(packRecipe.sharedColorCount);
		for (int i = 0; i < packRecipe.sharedColorCount; i++)
		{
			list.Add(recipe.sharedColors[i]);
			list2.Add(new PackedOverlayColorDataV3(recipe.sharedColors[i]));
		}
		for (int j = 0; j < num; j++)
		{
			if (!PackRecipe.SlotIsValid(recipe.slotDataList[j]) || recipe.slotDataList[j].dontSerialize)
			{
				continue;
			}
			PackedSlotDataV3 packedSlotDataV = new PackedSlotDataV3();
			packRecipe.slotsV3[j] = packedSlotDataV;
			packedSlotDataV.id = recipe.slotDataList[j].asset.slotName;
			packedSlotDataV.scale = Mathf.FloorToInt(recipe.slotDataList[j].overlayScale * 100f);
			packedSlotDataV.Tags = recipe.slotDataList[j].tags;
			packedSlotDataV.Races = recipe.slotDataList[j].Races;
			bool flag = false;
			for (int k = 0; k < j; k++)
			{
				if (PackRecipe.SlotIsValid(recipe.slotDataList[k]) && PackRecipe.SlotIsValid(packRecipe.slotsV3[k]) && recipe.slotDataList[j].GetOverlayList() == recipe.slotDataList[k].GetOverlayList())
				{
					packedSlotDataV.copyIdx = k;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			packedSlotDataV.overlays = new PackedOverlayDataV3[recipe.slotDataList[j].OverlayCount];
			for (int l = 0; l < packedSlotDataV.overlays.Length; l++)
			{
				PackedOverlayDataV3 packedOverlayDataV = new PackedOverlayDataV3();
				OverlayData overlay = recipe.slotDataList[j].GetOverlay(l);
				packedOverlayDataV.id = overlay.overlayName;
				packedOverlayDataV.rect = new float[4];
				packedOverlayDataV.rect[0] = overlay.rect.x;
				packedOverlayDataV.rect[1] = overlay.rect.y;
				packedOverlayDataV.rect[2] = overlay.rect.width;
				packedOverlayDataV.rect[3] = overlay.rect.height;
				packedOverlayDataV.isTransformed = overlay.instanceTransformed;
				packedOverlayDataV.scale = overlay.Scale;
				packedOverlayDataV.rotation = overlay.Rotation;
				OverlayColorData colorData = overlay.colorData;
				int num2 = -1;
				int num3 = 0;
				foreach (OverlayColorData item2 in list)
				{
					if (item2.name != null && item2.name.Equals(colorData.name) && item2.Equals(colorData))
					{
						num2 = num3;
						break;
					}
					num3++;
				}
				if (num2 < 0)
				{
					PackedOverlayColorDataV3 item = new PackedOverlayColorDataV3(colorData);
					list2.Add(item);
					num2 = list.Count;
					list.Add(colorData);
				}
				packedOverlayDataV.colorIdx = num2;
				packedSlotDataV.overlays[l] = packedOverlayDataV;
			}
		}
		if (PackRecipe.ArrayHasData(recipe.modelNames))
		{
			packRecipe.modelNames = new string[recipe.modelNames.Length];
			Array.Copy(recipe.modelNames, packRecipe.modelNames, recipe.modelNames.Length);
		}
		else
		{
			packRecipe.modelNames = new string[0];
		}
		packRecipe.fColors = list2.ToArray();
		return packRecipe;
	}

	public static bool UnpackRecipeVersion1(AvatarData.Recipe recipe, PackRecipe packRecipe, ContextBase context)
	{
		if (!PackRecipe.ArrayHasData(packRecipe.packedSlotDataList))
		{
			return false;
		}
		recipe.slotDataList = new SlotData[packRecipe.packedSlotDataList.Length];
		recipe.SetRace(context.GetRace(packRecipe.race));
		recipe.ClearDna();
		for (int i = 0; i < packRecipe.packedDna.Count; i++)
		{
			Type type = Dna.GetType(packRecipe.packedDna.get_Item(i).dnaType);
			recipe.AddDna(Dna.LoadInstance(type, packRecipe.packedDna.get_Item(i).packedDna));
		}
		for (int j = 0; j < packRecipe.packedSlotDataList.Length; j++)
		{
			if (!PackRecipe.SlotIsValid(packRecipe.packedSlotDataList[j]))
			{
				continue;
			}
			SlotData slotData = context.InstantiateSlot(packRecipe.packedSlotDataList[j].slotID);
			slotData.overlayScale = (float)packRecipe.packedSlotDataList[j].overlayScale * 0.01f;
			recipe.slotDataList[j] = slotData;
			if (packRecipe.packedSlotDataList[j].copyOverlayIndex == -1)
			{
				for (int k = 0; k < packRecipe.packedSlotDataList[j].OverlayDataList.Length; k++)
				{
					Color color = ((!PackRecipe.ArrayHasData(packRecipe.packedSlotDataList[j].OverlayDataList[k].colorList)) ? new Color(1f, 1f, 1f, 1f) : new Color((float)packRecipe.packedSlotDataList[j].OverlayDataList[k].colorList[0] / 255f, (float)packRecipe.packedSlotDataList[j].OverlayDataList[k].colorList[1] / 255f, (float)packRecipe.packedSlotDataList[j].OverlayDataList[k].colorList[2] / 255f, (float)packRecipe.packedSlotDataList[j].OverlayDataList[k].colorList[3] / 255f));
					Rect rect2;
					if (PackRecipe.ArrayHasData(packRecipe.packedSlotDataList[j].OverlayDataList[k].rectList))
					{
						Rect rect = context.InstantiateOverlay(packRecipe.packedSlotDataList[j].OverlayDataList[k].overlayID).rect;
						rect2 = new Rect(packRecipe.packedSlotDataList[j].OverlayDataList[k].rectList[0], packRecipe.packedSlotDataList[j].OverlayDataList[k].rectList[1], packRecipe.packedSlotDataList[j].OverlayDataList[k].rectList[2], packRecipe.packedSlotDataList[j].OverlayDataList[k].rectList[3]);
						Vector2 vector = new Vector2(rect2.width / rect.width, rect2.height / rect.height);
						rect2 = new Rect(rect2.x / vector.x, rect2.y / vector.y, rect2.width / vector.x, rect2.height / vector.y);
					}
					else
					{
						rect2 = new Rect(0f, 0f, 0f, 0f);
					}
					slotData.AddOverlay(context.InstantiateOverlay(packRecipe.packedSlotDataList[j].OverlayDataList[k].overlayID));
					slotData.GetOverlay(slotData.OverlayCount - 1).colorData.color = color;
					slotData.GetOverlay(slotData.OverlayCount - 1).rect = rect2;
					if (PackRecipe.ArrayHasData(packRecipe.packedSlotDataList[j].OverlayDataList[k].channelMaskList))
					{
						for (int l = 0; l < packRecipe.packedSlotDataList[j].OverlayDataList[k].channelMaskList.Length; l++)
						{
							packedOverlayData packedOverlayData2 = packRecipe.packedSlotDataList[j].OverlayDataList[k];
							slotData.GetOverlay(slotData.OverlayCount - 1).SetColor(l, new Color32((byte)packedOverlayData2.channelMaskList[l][0], (byte)packedOverlayData2.channelMaskList[l][1], (byte)packedOverlayData2.channelMaskList[l][2], (byte)packedOverlayData2.channelMaskList[l][3]));
						}
					}
					if (PackRecipe.ArrayHasData(packRecipe.packedSlotDataList[j].OverlayDataList[k].channelAdditiveMaskList))
					{
						for (int m = 0; m < packRecipe.packedSlotDataList[j].OverlayDataList[k].channelAdditiveMaskList.Length; m++)
						{
							packedOverlayData packedOverlayData3 = packRecipe.packedSlotDataList[j].OverlayDataList[k];
							slotData.GetOverlay(slotData.OverlayCount - 1).SetAdditive(m, new Color32((byte)packedOverlayData3.channelAdditiveMaskList[m][0], (byte)packedOverlayData3.channelAdditiveMaskList[m][1], (byte)packedOverlayData3.channelAdditiveMaskList[m][2], (byte)packedOverlayData3.channelAdditiveMaskList[m][3]));
						}
					}
				}
			}
			else
			{
				slotData.SetOverlayList(recipe.slotDataList[packRecipe.packedSlotDataList[j].copyOverlayIndex].GetOverlayList());
			}
		}
		return true;
	}

	public static List<DnaBase> UnPackDNA(List<PackedDna> DNA)
	{
		List<DnaBase> list = new List<DnaBase>();
		foreach (PackedDna item in DNA)
		{
			Type type = Dna.GetType(item.dnaType);
			list.Add(Dna.LoadInstance(type, item.packedDna));
		}
		return list;
	}

	public static AvatarData.Recipe UnpackRecipeVersion2(PackRecipe packRecipe, ContextBase context)
	{
		AvatarData.Recipe recipe = new AvatarData.Recipe();
		UnpackRecipeVersion2(recipe, packRecipe, context);
		return recipe;
	}

	public static void UnpackRecipeVersion2(AvatarData.Recipe recipe, PackRecipe packRecipe, ContextBase context)
	{
		recipe.slotDataList = new SlotData[packRecipe.slotsV2.Length];
		recipe.SetRace(context.GetRace(packRecipe.race));
		recipe.ClearDna();
		foreach (DnaBase item in UnPackDNA(packRecipe.packedDna))
		{
			recipe.AddDna(item);
		}
		if (PackRecipe.ArrayHasData(packRecipe.modelNames))
		{
			recipe.modelNames = new string[packRecipe.modelNames.Length];
			Array.Copy(packRecipe.modelNames, recipe.modelNames, packRecipe.modelNames.Length);
		}
		else
		{
			recipe.modelNames = new string[0];
		}
		OverlayColorData[] array;
		if (PackRecipe.ArrayHasData(packRecipe.fColors))
		{
			array = new OverlayColorData[packRecipe.fColors.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new OverlayColorData();
				packRecipe.fColors[i].SetOverlayColorData(array[i]);
			}
		}
		else if (PackRecipe.ArrayHasData(packRecipe.colors))
		{
			array = new OverlayColorData[packRecipe.colors.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new OverlayColorData();
				packRecipe.colors[j].SetOverlayColorData(array[j]);
			}
		}
		else
		{
			array = new OverlayColorData[0];
		}
		recipe.sharedColors = new OverlayColorData[packRecipe.sharedColorCount];
		for (int k = 0; k < recipe.sharedColors.Length; k++)
		{
			recipe.sharedColors[k] = array[k];
		}
		if (PackRecipe.ArrayHasData(packRecipe.customColors))
		{
			CustomColorData[] array2 = new CustomColorData[packRecipe.customColors.Length];
			for (int l = 0; l < array2.Length; l++)
			{
				array2[l] = new CustomColorData();
				packRecipe.customColors[l].SetCustomColorData(array2[l]);
			}
		}
		else
		{
			CustomColorData[] array2 = new CustomColorData[0];
		}
		for (int m = 0; m < packRecipe.slotsV2.Length; m++)
		{
			PackedSlotDataV2 packedSlotDataV = packRecipe.slotsV2[m];
			if (!PackRecipe.SlotIsValid(packedSlotDataV))
			{
				continue;
			}
			SlotData slotData = context.InstantiateSlot(packedSlotDataV.id);
			slotData.overlayScale = (float)packedSlotDataV.scale * 0.01f;
			recipe.slotDataList[m] = slotData;
			if (packedSlotDataV.copyIdx == -1)
			{
				for (int n = 0; n < packedSlotDataV.overlays.Length; n++)
				{
					PackedOverlayDataV2 packedOverlayDataV = packedSlotDataV.overlays[n];
					OverlayData overlayData = context.InstantiateOverlay(packedOverlayDataV.id);
					overlayData.rect = new Rect(packedOverlayDataV.rect[0], packedOverlayDataV.rect[1], packedOverlayDataV.rect[2], packedOverlayDataV.rect[3]);
					if (packedOverlayDataV.colorIdx < packRecipe.sharedColorCount)
					{
						overlayData.colorData = recipe.sharedColors[packedOverlayDataV.colorIdx];
					}
					else
					{
						overlayData.colorData = array[packedOverlayDataV.colorIdx].Duplicate();
						overlayData.colorData.name = "-";
					}
					if (PackRecipe.MaterialIsValid(overlayData.asset.material))
					{
						overlayData.EnsureChannels(overlayData.asset.material.channels.Length);
					}
					slotData.AddOverlay(overlayData);
				}
			}
			else
			{
				slotData.SetOverlayList(recipe.slotDataList[packedSlotDataV.copyIdx].GetOverlayList());
			}
		}
	}

	public static AvatarData.Recipe UnpackRecipeVersion3(PackRecipe packRecipe, ContextBase context)
	{
		AvatarData.Recipe recipe = new AvatarData.Recipe();
		UnpackRecipeVersion3(recipe, packRecipe, context);
		return recipe;
	}

	public static void UnpackRecipeVersion3(AvatarData.Recipe recipe, PackRecipe packRecipe, ContextBase context)
	{
		recipe.slotDataList = new SlotData[packRecipe.slotsV3.Length];
		recipe.SetRace(context.GetRace(packRecipe.race));
		recipe.ClearDna();
		foreach (DnaBase item in UnPackDNA(packRecipe.packedDna))
		{
			recipe.AddDna(item);
		}
		if (PackRecipe.ArrayHasData(packRecipe.modelNames))
		{
			recipe.modelNames = new string[packRecipe.modelNames.Length];
			Array.Copy(packRecipe.modelNames, recipe.modelNames, packRecipe.modelNames.Length);
		}
		else
		{
			recipe.modelNames = new string[0];
		}
		OverlayColorData[] array = UnpackColors(packRecipe);
		recipe.sharedColors = new OverlayColorData[packRecipe.sharedColorCount];
		for (int i = 0; i < recipe.sharedColors.Length; i++)
		{
			recipe.sharedColors[i] = array[i];
		}
		if (PackRecipe.ArrayHasData(packRecipe.customColors))
		{
			CustomColorData[] array2 = new CustomColorData[packRecipe.customColors.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = new CustomColorData();
				packRecipe.customColors[j].SetCustomColorData(array2[j]);
			}
		}
		else
		{
			CustomColorData[] array2 = new CustomColorData[0];
		}
		for (int k = 0; k < packRecipe.slotsV3.Length; k++)
		{
			PackedSlotDataV3 packedSlotDataV = packRecipe.slotsV3[k];
			if (!PackRecipe.SlotIsValid(packedSlotDataV))
			{
				continue;
			}
			SlotData slotData = context.InstantiateSlot(packedSlotDataV.id);
			if (packedSlotDataV.Tags != null)
			{
				slotData.tags = packedSlotDataV.Tags;
			}
			if (packedSlotDataV.Races != null)
			{
				slotData.Races = packedSlotDataV.Races;
			}
			slotData.overlayScale = (float)packedSlotDataV.scale * 0.01f;
			recipe.slotDataList[k] = slotData;
			if (packedSlotDataV.copyIdx == -1)
			{
				for (int l = 0; l < packedSlotDataV.overlays.Length; l++)
				{
					PackedOverlayDataV3 packedOverlayDataV = packedSlotDataV.overlays[l];
					OverlayData overlayData = context.InstantiateOverlay(packedOverlayDataV.id);
					overlayData.rect = new Rect(packedOverlayDataV.rect[0], packedOverlayDataV.rect[1], packedOverlayDataV.rect[2], packedOverlayDataV.rect[3]);
					overlayData.instanceTransformed = packedOverlayDataV.isTransformed;
					overlayData.Scale = packedOverlayDataV.scale;
					overlayData.Rotation = packedOverlayDataV.rotation;
					if (packedOverlayDataV.colorIdx < packRecipe.sharedColorCount)
					{
						overlayData.colorData = recipe.sharedColors[packedOverlayDataV.colorIdx];
					}
					else
					{
						overlayData.colorData = array[packedOverlayDataV.colorIdx].Duplicate();
						overlayData.colorData.name = "-";
					}
					if (PackRecipe.MaterialIsValid(overlayData.asset.material))
					{
						overlayData.EnsureChannels(overlayData.asset.material.channels.Length);
					}
					slotData.AddOverlay(overlayData);
				}
			}
			else
			{
				slotData.SetOverlayList(recipe.slotDataList[packedSlotDataV.copyIdx].GetOverlayList());
			}
		}
	}

	public static OverlayColorData[] UnpackColors(PackRecipe packRecipe)
	{
		OverlayColorData[] array;
		if (PackRecipe.ArrayHasData(packRecipe.fColors))
		{
			array = new OverlayColorData[packRecipe.fColors.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new OverlayColorData();
				packRecipe.fColors[i].SetOverlayColorData(array[i]);
			}
		}
		else if (PackRecipe.ArrayHasData(packRecipe.colors))
		{
			array = new OverlayColorData[packRecipe.colors.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new OverlayColorData();
				packRecipe.colors[j].SetOverlayColorData(array[j]);
			}
		}
		else
		{
			array = new OverlayColorData[0];
		}
		return array;
	}
}
