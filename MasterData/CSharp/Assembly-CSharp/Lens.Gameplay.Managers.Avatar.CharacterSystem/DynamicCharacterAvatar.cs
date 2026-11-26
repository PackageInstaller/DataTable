using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Gameplay.Manager.AvatarManager.Runtime.Core;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[ExecuteInEditMode]
public class DynamicCharacterAvatar : AvatarBase
{
	[Flags]
	public enum ChangeRaceOptions
	{
		useDefaults = 0,
		none = 1,
		keepDNA = 2,
		keepWardrobe = 4,
		keepBodyColors = 8
	}

	[Flags]
	public enum LoadOptions
	{
		useDefaults = 0,
		loadRace = 1,
		loadDNA = 2,
		loadWardrobe = 4,
		loadBodyColors = 8,
		loadWardrobeColors = 0x10
	}

	[Flags]
	public enum SaveOptions
	{
		useDefaults = 0,
		saveDNA = 1,
		saveWardrobe = 2,
		saveColors = 4,
		saveAnimator = 8
	}

	public enum loadPathTypes
	{
		persistentDataPath,
		Resources,
		FileSystem,
		CharacterSystem,
		String
	}

	public enum savePathTypes
	{
		persistentDataPath,
		Resources,
		FileSystem
	}

	[Serializable]
	public class RaceSetter
	{
		public string name;

		private RaceData _data;

		public RaceData data
		{
			get
			{
				SetRaceData();
				return _data;
			}
			set
			{
				_data = value;
			}
		}

		public RaceData racedata => _data;

		public void SetRaceData()
		{
			ContextBase instance = ContextBase.Instance;
			if (instance == null)
			{
				_ = Debug.isDebugBuild;
			}
			else
			{
				_data = instance.GetRace(name);
			}
		}
	}

	[Serializable]
	public class WardrobeRecipeListItem
	{
		public string _recipeName;

		[NonSerialized]
		public TextRecipe _recipe;

		public List<string> _compatibleRaces;

		public WardrobeRecipeListItem()
		{
		}

		public WardrobeRecipeListItem(string recipeName)
		{
			_recipeName = recipeName;
		}

		public WardrobeRecipeListItem(TextRecipe recipe)
		{
			_recipeName = recipe.name;
			_recipe = recipe;
			_compatibleRaces = new List<string>(recipe.compatibleRaces);
		}
	}

	[Serializable]
	public class WardrobeRecipeList
	{
		[Tooltip("If this is checked and the Avatar is NOT creating itself from a previously saved recipe, recipes in here will be added to the Avatar when it loads")]
		public bool loadDefaultRecipes = true;

		public List<WardrobeRecipeListItem> recipes = new List<WardrobeRecipeListItem>();

		public List<WardrobeRecipeListItem> GetRecipesForRace(string raceName = "", RaceData race = null)
		{
			List<WardrobeRecipeListItem> list = new List<WardrobeRecipeListItem>();
			if (ContextBase.Instance == null)
			{
				return list;
			}
			foreach (WardrobeRecipeListItem recipe in recipes)
			{
				if (recipe._recipe == null && ContextBase.Instance.HasRecipe(recipe._recipeName))
				{
					recipe._recipe = ContextBase.Instance.GetRecipe(recipe._recipeName, dynamicallyAdd: false);
				}
				if (!(recipe._recipe == null))
				{
					recipe._compatibleRaces = new List<string>(recipe._recipe.compatibleRaces);
					if (raceName == "" || recipe._recipe.compatibleRaces.Contains(raceName) || (race != null && race.IsCrossCompatibleWith(recipe._recipe.compatibleRaces)))
					{
						list.Add(recipe);
					}
				}
			}
			return list;
		}
	}

	[Serializable]
	public class RaceAnimator
	{
		public string raceName;

		public string animatorControllerName;

		public RuntimeAnimatorController animatorController;
	}

	[Serializable]
	public class RaceAnimatorList
	{
		public RuntimeAnimatorController defaultAnimationController;

		public List<RaceAnimator> animators = new List<RaceAnimator>();

		public bool dynamicallyAddFromResources;

		public string resourcesFolderPath;

		public RuntimeAnimatorController GetAnimatorForRace(string racename)
		{
			RuntimeAnimatorController animatorController = defaultAnimationController;
			for (int i = 0; i < animators.Count; i++)
			{
				if (animators.get_Item(i).raceName == racename)
				{
					if (animators.get_Item(i).animatorController == null)
					{
						animators.get_Item(i).animatorController = AssetIndexer.Instance.GetAsset<RuntimeAnimatorController>(animators.get_Item(i).animatorControllerName);
					}
					if (animators.get_Item(i).animatorController != null)
					{
						animatorController = animators.get_Item(i).animatorController;
					}
					break;
				}
			}
			return animatorController;
		}
	}

	[Serializable]
	public class CustomColorValue
	{
		public string colorName;
	}

	[Serializable]
	public class CustomColorValueList
	{
		public List<CustomColorValue> list = new List<CustomColorValue>();

		public int GetLength()
		{
			return list.Count;
		}

		public bool HasColorByName(string colorName)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).colorName == colorName)
				{
					return true;
				}
			}
			return false;
		}

		public void AddColorName(string colorName)
		{
			list.Add(new CustomColorValue
			{
				colorName = colorName
			});
		}

		public void RemoveColorByName(string colorName)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list.get_Item(num).colorName == colorName)
				{
					list.RemoveAt(num);
				}
			}
		}

		public void ClearAll()
		{
			list.Clear();
		}

		public string[] GetSelectColorNames()
		{
			string[] array = new string[list.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = list.get_Item(i).colorName;
			}
			return array;
		}
	}

	[Serializable]
	public class AdditionalSkeletonValueList
	{
		public List<AdditionalSkeletonData> list = new List<AdditionalSkeletonData>();

		public int GetLength()
		{
			return list.Count;
		}

		public bool HasBoneByName(string boneName)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).boneName == boneName)
				{
					return true;
				}
			}
			return false;
		}

		public void AddBoneArray(AdditionalSkeletonData[] datas)
		{
			list.AddRange(datas);
		}

		public void AddBone(string parentBoneName, string boneName)
		{
			list.Add(new AdditionalSkeletonData
			{
				parentBoneName = parentBoneName,
				boneName = boneName
			});
		}

		public void RemoveBone(string boneName)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list.get_Item(num).boneName == boneName)
				{
					list.RemoveAt(num);
				}
			}
		}

		public void ClearAll()
		{
			list.Clear();
		}

		public AdditionalSkeletonData[] ToArray()
		{
			return list.ToArray();
		}
	}

	[Serializable]
	public class ColorValue : OverlayColorData
	{
		[FormerlySerializedAs("Name")]
		[SerializeField]
		private string _name;

		[FormerlySerializedAs("Color")]
		[SerializeField]
		private Color _color = Color.white;

		[FormerlySerializedAs("MetallicGloss")]
		[SerializeField]
		private Color _metallicGloss = new Color(0f, 0f, 0f, 0f);

		[SerializeField]
		private bool Raw;

		public bool valuesConverted;

		public string Name
		{
			get
			{
				if (_name != null)
				{
					ConvertOldFieldsToNew();
				}
				return name;
			}
			set
			{
				name = value;
			}
		}

		public Color Color
		{
			get
			{
				if (_name != null)
				{
					ConvertOldFieldsToNew();
				}
				return color;
			}
			set
			{
				color = value;
			}
		}

		public Color MetallicGloss
		{
			get
			{
				if (_name != null)
				{
					ConvertOldFieldsToNew();
				}
				EnsureChannels(3);
				return channelAdditiveMask[2];
			}
			set
			{
				if (channelAdditiveMask.Length < 3)
				{
					EnsureChannels(3);
				}
				channelAdditiveMask[2] = value;
			}
		}

		public ColorValue()
		{
			channelMask = new Color[3];
			channelAdditiveMask = new Color[3];
			for (int i = 0; i < 3; i++)
			{
				channelMask[i] = Color.white;
				channelAdditiveMask[i] = new Color(0f, 0f, 0f, 0f);
			}
		}

		public ColorValue(int channels)
			: base(channels)
		{
		}

		public ColorValue(string nameVal, Color colorVal)
		{
			channelMask = new Color[3];
			channelAdditiveMask = new Color[3];
			for (int i = 0; i < 3; i++)
			{
				channelMask[i] = Color.white;
				channelAdditiveMask[i] = new Color(0f, 0f, 0f, 0f);
			}
			name = nameVal;
			color = colorVal;
		}

		public ColorValue(string nameVal, OverlayColorData color)
		{
			AssignFrom(color);
			name = nameVal;
		}

		public ColorValue(ColorValue col)
		{
			AssignFrom(col);
		}

		public ColorValue(OverlayColorData col)
		{
			AssignFrom(col);
		}

		private void ConvertOldFieldsToNew()
		{
			if (!string.IsNullOrEmpty(_name))
			{
				EnsureChannels(3);
				name = _name;
				color = _color;
				channelAdditiveMask[2] = _metallicGloss;
				_name = null;
				valuesConverted = true;
			}
		}
	}

	[Serializable]
	[ExecuteInEditMode]
	public class ColorValueList
	{
		[FormerlySerializedAs("Colors")]
		public List<ColorValue> _colors = new List<ColorValue>();

		public List<ColorValue> Colors
		{
			get
			{
				return _colors;
			}
			set
			{
				_colors = value;
			}
		}

		public ColorValueList()
		{
		}

		public ColorValueList(OverlayColorData[] colors)
		{
			foreach (OverlayColorData overlayColorData in colors)
			{
				SetColor(overlayColorData.name, overlayColorData);
			}
		}

		public ColorValueList(List<ColorValue> colorValueList)
		{
			Colors = colorValueList;
		}

		private ColorValue GetColorValue(string name)
		{
			foreach (ColorValue color in Colors)
			{
				if (color.Name == name)
				{
					return color;
				}
			}
			return null;
		}

		public OverlayColorData[] ToOverlayColors()
		{
			return Colors.ToArray();
		}

		public OverlayColorData ToOverlayColorData(ColorValue cv)
		{
			return cv;
		}

		public bool GetColor(string Name, out Color c)
		{
			ColorValue colorValue = GetColorValue(Name);
			if (colorValue != null)
			{
				c = colorValue.Color;
				return true;
			}
			c = Color.white;
			return false;
		}

		public bool GetColor(string Name, out OverlayColorData c)
		{
			ColorValue colorValue = GetColorValue(Name);
			if (colorValue != null)
			{
				c = ToOverlayColorData(colorValue);
				return true;
			}
			c = new OverlayColorData(3);
			return false;
		}

		public void SetColor(string name, Color c)
		{
			ColorValue colorValue = GetColorValue(name);
			if (colorValue != null)
			{
				colorValue.Color = c;
			}
			else
			{
				Colors.Add(new ColorValue(name, c));
			}
		}

		public void SetColor(string name, OverlayColorData c)
		{
			ColorValue colorValue = GetColorValue(name);
			if (colorValue != null)
			{
				colorValue.Color = c.color;
				if (c.channelAdditiveMask.Length == 3)
				{
					colorValue.MetallicGloss = c.channelAdditiveMask[2];
				}
			}
			else
			{
				Colors.Add(new ColorValue(name, c));
			}
		}

		public void SetRawColor(string name, OverlayColorData c)
		{
			ColorValue colorValue = GetColorValue(name);
			if (colorValue != null)
			{
				colorValue.AssignFrom(c);
			}
			else
			{
				Colors.Add(new ColorValue(name, c));
			}
		}

		public void RemoveColor(string name)
		{
			List<ColorValue> list = new List<ColorValue>();
			foreach (ColorValue color in Colors)
			{
				if (color.Name != name)
				{
					list.Add(color);
				}
			}
			Colors = list;
		}
	}

	public AvatarEffectModel avatarEffect;

	public float DelayUnload = 2f;

	public bool BundleCheck = true;

	public bool KeepAnimatorController;

	public DataEvent RecipeUpdated;

	public DataWardrobeEvent WardrobeAdded;

	public DataWardrobeEvent WardrobeRemoved;

	[Tooltip("If checked will turn off the SkinnedMeshRenderer after the character has been created to hide it. If not checked will turn it on again.")]
	public bool hide;

	[NonSerialized]
	public bool lastHide;

	[Tooltip("If true, then the meshcombiner will merge blendshapes found on slots that are part of this umaData")]
	public bool loadBlendShapes;

	[Tooltip("If true, will reuse the mecanim avatar if it exists.")]
	public bool keepAvatar;

	[Tooltip("Selects the race to used. When initialized, the Avatar will use the base recipe from the RaceData selected.")]
	public RaceSetter activeRace = new RaceSetter();

	private RaceData previousRace;

	[EnumFlags]
	public ChangeRaceOptions defaultChangeRaceOptions = ChangeRaceOptions.keepBodyColors;

	[Tooltip("When changing the race of the Avatar, cache the current state?")]
	public bool cacheCurrentState = true;

	[Tooltip("If true the existing skeleton is cleared and then rebuilt when the race is changed. Turn this off if you experience animation issues.")]
	public bool rebuildSkeleton;

	[Tooltip("Always rebuild the skeleton. This will clear out additional animated bones from slots.")]
	public bool alwaysRebuildSkeleton;

	private Dictionary<string, TextRecipe> _wardrobeRecipes = new Dictionary<string, TextRecipe>();

	private Dictionary<string, WardrobeCollection> _wardrobeCollections = new Dictionary<string, WardrobeCollection>();

	[Tooltip("You can add wardrobe recipes for many races in here and only the ones that apply to the active race will be applied to the Avatar")]
	public WardrobeRecipeList preloadWardrobeRecipes = new WardrobeRecipeList();

	[Tooltip("Add animation controllers here for specific races. If no Controller is found for the active race, the Default Animation Controller is used")]
	public RaceAnimatorList raceAnimationControllers = new RaceAnimatorList();

	[Tooltip("Any colors here are set when the Avatar is first generated and updated as the values are changed using the color sliders")]
	public ColorValueList characterColors = new ColorValueList();

	public CustomColorValueList customColorValueList = new CustomColorValueList();

	public AdditionalSkeletonValueList additionalSkeletonList = new AdditionalSkeletonValueList();

	public PredefinedDNA predefinedDNA;

	private PredefinedDNA savedDNA = new PredefinedDNA();

	private PredefinedDNA overrideDNA = new PredefinedDNA();

	public loadPathTypes loadPathType;

	public string loadPath;

	public string loadFilename;

	public string loadString;

	public bool loadFileOnStart;

	[Tooltip("This will make the slot use the UMAMaterial of the first overlay")]
	public bool ForceSlotMaterials;

	[Tooltip("Change to lower this specific DCA's atlas resolution. Leave 1.0f for resolution to be automatic.")]
	[Range(0f, 1f)]
	public float AtlasResolutionScale = 1f;

	[EnumFlags]
	public LoadOptions defaultLoadOptions = LoadOptions.loadRace | LoadOptions.loadDNA | LoadOptions.loadWardrobe | LoadOptions.loadBodyColors | LoadOptions.loadWardrobeColors;

	public savePathTypes savePathType;

	public string savePath;

	public string saveFilename;

	[Tooltip("If true a GUID is generated and appended to the filename of the saved file")]
	public bool makeUniqueFilename;

	[Tooltip("If true ALL the colors in the 'characterColors' section of the component are added to the recipe on save. Otherwise only the colors used by the recipe are saved (UMA default)")]
	public bool ensureSharedColors;

	[EnumFlags]
	public SaveOptions defaultSaveOptions = SaveOptions.saveDNA | SaveOptions.saveWardrobe | SaveOptions.saveColors | SaveOptions.saveAnimator;

	public Vector3 BoundsOffset;

	[SerializeField]
	[Tooltip("Builds the character on recipe load or race changed. If you want to load multiple recipes into a character you can disable this and enable it when you are done. By default this should be true.")]
	public bool _buildCharacterEnabled = true;

	private Dictionary<string, string> cacheStates = new Dictionary<string, string>();

	private List<string> requiredAssetsToCheck = new List<string>();

	private bool _isFirstSettingsBuild = true;

	private bool wasCrossCompatibleBuild;

	private List<string> crossCompatibleRaces = new List<string>();

	public bool isComplete
	{
		get
		{
			if (avatarData != null)
			{
				return !avatarData.dirty;
			}
			return false;
		}
	}

	public string RacePreset
	{
		get
		{
			return activeRace.name;
		}
		set
		{
			activeRace.name = value;
		}
	}

	public Dictionary<string, List<TextRecipe>> AvailableRecipes
	{
		get
		{
			if (context == null)
			{
				context = ContextBase.Instance;
			}
			return context.GetRecipes(activeRace.name);
		}
	}

	public List<string> CurrentWardrobeSlots => activeRace.racedata.wardrobeSlots;

	public OverlayColorData[] CurrentSharedColors
	{
		get
		{
			if (avatarData != null)
			{
				return avatarData.umaRecipe.sharedColors;
			}
			return new OverlayColorData[0];
		}
	}

	public List<ColorValue> ActiveColors => characterColors.Colors;

	public Dictionary<string, TextRecipe> WardrobeRecipes => _wardrobeRecipes;

	public Dictionary<string, WardrobeCollection> WardrobeCollections => _wardrobeCollections;

	public bool BuildCharacterEnabled
	{
		get
		{
			return _buildCharacterEnabled;
		}
		set
		{
			if (!_buildCharacterEnabled && value)
			{
				_buildCharacterEnabled = value;
				if (!Application.isPlaying)
				{
					return;
				}
				if (_isFirstSettingsBuild)
				{
					if (BuildUsingComponentSettings)
					{
						_isFirstSettingsBuild = false;
						BuildFromComponentSettings();
					}
					else
					{
						_isFirstSettingsBuild = false;
						BuildFromStartingFileOrRecipe();
					}
				}
				else
				{
					SetAnimatorController(addAnimator: true);
					BuildCharacter(RestoreDNA: true, !BundleCheck);
				}
			}
			else
			{
				_buildCharacterEnabled = value;
			}
		}
	}

	private bool BuildUsingComponentSettings
	{
		get
		{
			bool flag = loadString == "" && loadFilename == "";
			if (loadFileOnStart && !flag)
			{
				return false;
			}
			return true;
		}
	}

	public void Awake()
	{
		AvatarData component = GetComponent<AvatarData>();
		if (component != null)
		{
			List<SkinnedMeshRenderer> renderers = GetRenderers(gameObject);
			Hide(true);
			foreach (SkinnedMeshRenderer item in renderers)
			{
				item.bones = new Transform[0];
				AvatarUtils.DestroySceneObject(item.sharedMesh);
			}
			component.umaRoot = null;
		}
		cacheStates = new Dictionary<string, string>();
		context = ContextBase.Instance;
		lastHide = !hide;
		if (generator == null && ContextBase.Instance != null)
		{
			ContextBase.Instance.TryGetComponent<GeneratorBase>(out generator);
		}
		if (avatarEffect == null)
		{
			TryGetComponent<AvatarEffectModel>(out avatarEffect);
		}
	}

	public override void Start()
	{
		AddCharacterStateCache("NULL");
		InitializeAvatar();
		avatarData.blendShapeSettings.ignoreBlendShapes = !loadBlendShapes;
		if (animationController == null && TryGetComponent<Animator>(out var component))
		{
			animationController = component.runtimeAnimatorController;
		}
		if (raceAnimationControllers.defaultAnimationController == null && animationController != null)
		{
			raceAnimationControllers.defaultAnimationController = animationController;
		}
		if (BuildCharacterEnabled && Application.isPlaying && _isFirstSettingsBuild)
		{
			if (BuildUsingComponentSettings)
			{
				_isFirstSettingsBuild = false;
				BuildFromComponentSettings();
			}
			else
			{
				_isFirstSettingsBuild = false;
				BuildFromStartingFileOrRecipe();
			}
		}
	}

	private List<SkinnedMeshRenderer> GetRenderers(GameObject parent)
	{
		List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
		foreach (Transform item in parent.transform)
		{
			if (item.TryGetComponent<SkinnedMeshRenderer>(out var component))
			{
				list.Add(component);
			}
		}
		return list;
	}

	public void InitializeFromPreset(AvatarPreset preset)
	{
		preloadWardrobeRecipes = preset.DefaultWardrobe;
		predefinedDNA = preset.PredefinedDNA;
		characterColors = preset.DefaultColors;
	}

	public void InitializeFromPreset(string presetstring)
	{
		AvatarPreset preset = JsonUtility.FromJson<AvatarPreset>(presetstring);
		InitializeFromPreset(preset);
	}

	private void Update()
	{
		if (!(avatarData != null))
		{
			return;
		}
		avatarData.blendShapeSettings.ignoreBlendShapes = !loadBlendShapes;
		if (avatarData.rendererCount <= 0)
		{
			return;
		}
		SkinnedMeshRenderer renderer = avatarData.GetRenderer(0);
		SkinnedMeshRenderer[] renderers;
		if (renderer.enabled && hide)
		{
			renderers = avatarData.GetRenderers();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in renderers)
			{
				if (skinnedMeshRenderer != null && skinnedMeshRenderer.enabled == hide)
				{
					skinnedMeshRenderer.enabled = !hide;
				}
			}
		}
		if (renderer.enabled || hide)
		{
			return;
		}
		renderers = avatarData.GetRenderers();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in renderers)
		{
			if (skinnedMeshRenderer2 != null && skinnedMeshRenderer2.enabled == hide)
			{
				skinnedMeshRenderer2.enabled = !hide;
			}
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		Cleanup();
	}

	private void BuildFromComponentSettings()
	{
		if (SetActiveRace())
		{
			if (WardrobeRecipes.Count == 0)
			{
				LoadDefaultWardrobe();
			}
			SetAnimatorController(addAnimator: true);
			BuildCharacter(RestoreDNA: false, !BundleCheck);
		}
	}

	private void BuildFromStartingFileOrRecipe()
	{
		if ((loadFilename != "" && loadFileOnStart) || loadPathType == loadPathTypes.String)
		{
			DoLoad();
		}
		else if (recipe != null)
		{
			LoadFromRecipe(recipe);
		}
	}

	private bool isDefaultDna(float val)
	{
		if (val >= 0.4999f && val < 0.502f)
		{
			return true;
		}
		return false;
	}

	public AvatarDefinition GetAvatarDefinition(bool skipRaceDefaults)
	{
		RaceData data = activeRace.data;
		Dictionary<string, DnaSetter> dictionary = new Dictionary<string, DnaSetter>();
		if (skipRaceDefaults)
		{
			AvatarData.Recipe cachedRecipe = data.baseRaceRecipe.GetCachedRecipe(ContextBase.Instance);
			dictionary = GetDNA(cachedRecipe);
		}
		List<string> list = new List<string>();
		foreach (TextRecipe value in WardrobeRecipes.Values)
		{
			list.Add(value.name);
		}
		List<DnaDef> list2 = new List<DnaDef>();
		foreach (DnaSetter value2 in GetDNA().Values)
		{
			if (skipRaceDefaults)
			{
				if (dictionary.ContainsKey(value2.Name) && value2.Value != dictionary.get_Item(value2.Name).Value)
				{
					DnaDef item = new DnaDef(value2.Name, value2.Value);
					list2.Add(item);
				}
			}
			else
			{
				DnaDef item2 = new DnaDef(value2.Name, value2.Value);
				list2.Add(item2);
			}
		}
		List<SharedColorDef> list3 = new List<SharedColorDef>();
		foreach (ColorValue color3 in characterColors.Colors)
		{
			SharedColorDef item3 = new SharedColorDef(color3.name, color3.channelCount);
			List<ColorDef> list4 = new List<ColorDef>();
			for (int i = 0; i < color3.channelCount; i++)
			{
				if (!color3.isDefault(i))
				{
					Color color = color3.channelMask[i];
					Color color2 = color3.channelAdditiveMask[i];
					list4.Add(new ColorDef(i, ColorDef.ToUInt(color), ColorDef.ToUInt(color2)));
				}
			}
			if (list4.Count > 0)
			{
				item3.SetChannels(list4.ToArray());
				list3.Add(item3);
			}
		}
		return new AvatarDefinition
		{
			RaceName = activeRace.name,
			Wardrobe = list.ToArray(),
			Dna = list2.ToArray(),
			Colors = list3.ToArray()
		};
	}

	public string GetAvatarDefinitionString(bool skipDefaults)
	{
		return JsonUtility.ToJson(GetAvatarDefinition(skipDefaults));
	}

	private void LoadColors(AvatarDefinition adf, bool resetColors)
	{
		if (adf.Colors == null)
		{
			return;
		}
		if (resetColors && activeRace.data != null)
		{
			characterColors.Colors.Clear();
			foreach (OverlayColorData defaultColor in activeRace.data.GetDefaultColors())
			{
				if (defaultColor.HasName())
				{
					characterColors.SetRawColor(defaultColor.name, defaultColor);
				}
			}
		}
		SharedColorDef[] colors = adf.Colors;
		for (int i = 0; i < colors.Length; i++)
		{
			SharedColorDef sharedColorDef = colors[i];
			if (characterColors.GetColor(sharedColorDef.name, out OverlayColorData c))
			{
				if (sharedColorDef.channels != null)
				{
					c.EnsureChannels(sharedColorDef.count);
					for (int j = 0; j < c.channelCount; j++)
					{
						c.channelMask[j] = Color.white;
						c.channelAdditiveMask[j] = new Color(0f, 0f, 0f, 0f);
					}
					ColorDef[] channels = sharedColorDef.channels;
					for (int k = 0; k < channels.Length; k++)
					{
						ColorDef colorDef = channels[k];
						c.channelMask[colorDef.chan] = ColorDef.ToColor(colorDef.mCol);
						c.channelAdditiveMask[colorDef.chan] = ColorDef.ToColor(colorDef.aCol);
					}
				}
			}
			else
			{
				OverlayColorData overlayColorData = new OverlayColorData(sharedColorDef.count);
				ColorDef[] channels = sharedColorDef.channels;
				for (int k = 0; k < channels.Length; k++)
				{
					ColorDef colorDef2 = channels[k];
					overlayColorData.channelMask[colorDef2.chan] = ColorDef.ToColor(colorDef2.mCol);
					overlayColorData.channelAdditiveMask[colorDef2.chan] = ColorDef.ToColor(colorDef2.aCol);
				}
				characterColors.SetRawColor(sharedColorDef.name, overlayColorData);
			}
		}
	}

	private void LoadWardrobe(AvatarDefinition adf, bool loadDefaultWardobe, bool ResetWardrobe)
	{
		if (ResetWardrobe)
		{
			ClearSlots();
		}
		if (loadDefaultWardobe)
		{
			LoadDefaultWardrobe();
		}
		if (adf.Wardrobe == null)
		{
			return;
		}
		ContextBase.Instance.GetRecipes(adf.RaceName);
		string[] wardrobe = adf.Wardrobe;
		foreach (string filename in wardrobe)
		{
			TextRecipe textRecipe = ContextBase.Instance.GetRecipe(filename, dynamicallyAdd: false);
			if (textRecipe != null)
			{
				SetSlot(textRecipe);
			}
		}
	}

	private void PreloadAvatarDefinition(AvatarDefinition adf, bool loadDefaultWardrobe, bool resetDNA, bool resetWardrobe, bool resetColors)
	{
		RacePreset = adf.RaceName;
		LoadColors(adf, resetColors);
		LoadWardrobe(adf, loadDefaultWardrobe, resetWardrobe);
		PreloadDNA(adf, resetDNA);
	}

	private void PreloadDNA(AvatarDefinition adf, bool resetDNA)
	{
		if (resetDNA)
		{
			predefinedDNA = new PredefinedDNA();
			if (activeRace.data != null)
			{
				foreach (KeyValuePair<string, float> item in activeRace.data.GetDefaultDNA())
				{
					predefinedDNA.AddDNA(item.Key, item.Value);
				}
			}
		}
		if (adf.Dna != null)
		{
			DnaDef[] dna = adf.Dna;
			for (int i = 0; i < dna.Length; i++)
			{
				DnaDef dnaDef = dna[i];
				predefinedDNA.AddDNA(dnaDef.Name, dnaDef.Value);
			}
		}
	}

	public void LoadAvatarDefinition(AvatarDefinition adf, bool loadDefaultWardrobe = false, bool ResetDNA = true, bool ResetWardrobe = true, bool ResetColors = true)
	{
		if (avatarData == null)
		{
			PreloadAvatarDefinition(adf, loadDefaultWardrobe, ResetDNA, ResetWardrobe, ResetColors);
			return;
		}
		if (adf.RaceName != null)
		{
			activeRace.name = adf.RaceName;
			activeRace.SetRaceData();
		}
		LoadColors(adf, ResetColors);
		WardrobeRecipes.Clear();
		LoadWardrobe(adf, loadDefaultWardrobe, ResetWardrobe);
		PreloadDNA(adf, ResetDNA);
	}

	public void LoadAvatarDefinition(string adfstring, bool loadDefaultWardrobe = false, bool ResetDNA = true, bool ResetWardrobe = true, bool ResetColors = true)
	{
		if (adfstring.StartsWith("AA*"))
		{
			AvatarDefinition adf = AvatarDefinition.FromCompressedString(adfstring);
			LoadAvatarDefinition(adf, loadDefaultWardrobe, ResetDNA, ResetWardrobe, ResetColors);
		}
		else
		{
			AvatarDefinition adf2 = JsonUtility.FromJson<AvatarDefinition>(adfstring);
			LoadAvatarDefinition(adf2, loadDefaultWardrobe, ResetDNA, ResetWardrobe, ResetColors);
		}
	}

	private bool SetActiveRace()
	{
		if (activeRace.name == "" || activeRace.name == "None Set")
		{
			activeRace.data = null;
			_ = Debug.isDebugBuild;
			return false;
		}
		if (activeRace.data != null && activeRace.name == activeRace.racedata.raceName)
		{
			activeRace.name = activeRace.racedata.raceName;
			recipe = activeRace.racedata.baseRaceRecipe;
		}
		else if (activeRace.name != "")
		{
			activeRace.data = context.GetRace(activeRace.name);
			if (activeRace.racedata != null)
			{
				recipe = activeRace.racedata.baseRaceRecipe;
			}
		}
		if (recipe == null)
		{
			_ = Debug.isDebugBuild;
			return false;
		}
		return true;
	}

	public void ChangeRace(string racename, bool force)
	{
		ChangeRace(racename, ChangeRaceOptions.useDefaults, force);
	}

	public bool ChangeRace(string racename, ChangeRaceOptions customChangeRaceOptions = ChangeRaceOptions.useDefaults, bool ForceChange = false)
	{
		if (activeRace.racedata == null && !ForceChange)
		{
			RacePreset = racename;
			return true;
		}
		if (UpdatePending())
		{
			return false;
		}
		RaceData race = null;
		if (racename != "None Set")
		{
			race = context.GetRace(racename);
		}
		ChangeRace(race, customChangeRaceOptions, ForceChange);
		return true;
	}

	public void ChangeRaceData(string raceName)
	{
		if (activeRace.racedata == null)
		{
			RacePreset = raceName;
			return;
		}
		activeRace.name = raceName;
		SetActiveRace();
	}

	public void ChangeRace(RaceData race, ChangeRaceOptions customChangeRaceOptions = ChangeRaceOptions.useDefaults, bool ForceChange = false)
	{
		bool flag = ForceChange;
		if (race == null)
		{
			if (Application.isPlaying)
			{
				if (cacheCurrentState && BuildCharacterEnabled && activeRace.racedata != null)
				{
					AddCharacterStateCache();
				}
				UnloadAvatar();
			}
			activeRace.data = null;
			activeRace.name = "";
		}
		else
		{
			if (activeRace.racedata == null)
			{
				flag = true;
			}
			else if (activeRace.name != race.raceName)
			{
				flag = true;
			}
			if (flag)
			{
				PerformRaceChange(race, customChangeRaceOptions);
			}
		}
	}

	private void PerformRaceChange(RaceData race, ChangeRaceOptions customChangeRaceOptions = ChangeRaceOptions.useDefaults)
	{
		ChangeRaceOptions changeRaceOptions = ((customChangeRaceOptions == ChangeRaceOptions.useDefaults) ? defaultChangeRaceOptions : customChangeRaceOptions);
		LoadOptions loadOptions = LoadOptions.loadDNA | LoadOptions.loadWardrobe | LoadOptions.loadBodyColors | LoadOptions.loadWardrobeColors;
		if (changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepBodyColors) && activeRace.racedata != null)
		{
			loadOptions &= ~LoadOptions.loadBodyColors;
		}
		if (changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepDNA) && activeRace.racedata != null)
		{
			loadOptions &= ~LoadOptions.loadDNA;
		}
		if (changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepWardrobe) && activeRace.racedata != null)
		{
			loadOptions &= ~LoadOptions.loadWardrobe;
			loadOptions &= ~LoadOptions.loadWardrobeColors;
		}
		if (Application.isPlaying)
		{
			if (cacheCurrentState && BuildCharacterEnabled && activeRace.racedata != null)
			{
				AddCharacterStateCache();
			}
			if (cacheCurrentState && cacheStates.ContainsKey(race.raceName))
			{
				previousRace = activeRace.racedata;
				activeRace.name = race.raceName;
				activeRace.data = race;
				SetActiveRace();
				if (!changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepWardrobe))
				{
					_wardrobeRecipes.Clear();
				}
				LoadFromRecipeString(cacheStates.get_Item(race.raceName), loadOptions);
				return;
			}
		}
		previousRace = activeRace.racedata;
		activeRace.name = race.raceName;
		activeRace.data = race;
		if (Application.isPlaying)
		{
			SetActiveRace();
			if (!changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepBodyColors))
			{
				loadOptions &= ~LoadOptions.loadBodyColors;
				RestoreCachedBodyColors(apply: false, fullRestore: true);
			}
			if (!changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepWardrobe))
			{
				loadOptions &= ~LoadOptions.loadWardrobeColors;
				RestoreCachedWardrobeColors(apply: false, fullRestore: true);
			}
			if (!changeRaceOptions.HasFlagSet(ChangeRaceOptions.keepWardrobe))
			{
				_wardrobeRecipes.Clear();
			}
			ImportSettings(TextRecipe.PackedLoadDCS(context, (race.baseRaceRecipe as TextRecipe).recipeString), loadOptions, forceDCSLoad: true);
		}
	}

	public void LoadDefaultWardrobe()
	{
		if (activeRace.name == "" || activeRace.name == "None Set" || (!preloadWardrobeRecipes.loadDefaultRecipes && preloadWardrobeRecipes.recipes.Count == 0))
		{
			return;
		}
		if (activeRace.racedata == null)
		{
			activeRace.SetRaceData();
		}
		List<WardrobeRecipeListItem> recipesForRace = preloadWardrobeRecipes.GetRecipesForRace(activeRace.name, activeRace.racedata);
		if (recipesForRace.Count <= 0)
		{
			return;
		}
		foreach (WardrobeRecipeListItem item in recipesForRace)
		{
			if (item._recipe != null)
			{
				if (item._recipe.compatibleRaces.Count != 0 && !item._recipe.compatibleRaces.Contains(activeRace.name) && (!activeRace.racedata.IsCrossCompatibleWith(item._recipe.compatibleRaces) || !activeRace.racedata.wardrobeSlots.Contains(item._recipe.wardrobeSlot)))
				{
					continue;
				}
				if (activeRace.racedata.IsCrossCompatibleWith(item._recipe.compatibleRaces) && activeRace.racedata.wardrobeSlots.Contains(item._recipe.wardrobeSlot))
				{
					if (!WardrobeRecipes.ContainsKey(item._recipe.wardrobeSlot))
					{
						SetSlot(item._recipe);
					}
				}
				else
				{
					SetSlot(item._recipe);
				}
			}
			else
			{
				_ = Debug.isDebugBuild;
			}
		}
	}

	public TextRecipe FindSlotRecipe(string Slotname, string Recipename)
	{
		Dictionary<string, List<TextRecipe>> availableRecipes = AvailableRecipes;
		if (!availableRecipes.ContainsKey(Slotname))
		{
			return null;
		}
		List<TextRecipe> list = availableRecipes.get_Item(Slotname);
		for (int i = 0; i < list.Count; i++)
		{
			TextRecipe textRecipe = list.get_Item(i);
			if (textRecipe.name == Recipename)
			{
				return textRecipe;
			}
		}
		return null;
	}

	public string GetWardrobeItemName(string SlotName)
	{
		TextRecipe wardrobeItem = GetWardrobeItem(SlotName);
		if (wardrobeItem != null)
		{
			return wardrobeItem.name;
		}
		return "";
	}

	public TextRecipe GetWardrobeItem(string SlotName)
	{
		if (WardrobeRecipes.ContainsKey(SlotName))
		{
			return WardrobeRecipes.get_Item(SlotName);
		}
		return null;
	}

	private void internalSetSlot(TextRecipe utr, string thisRecipeSlot)
	{
		if (_wardrobeRecipes.ContainsKey(thisRecipeSlot))
		{
			if (WardrobeRemoved != null)
			{
				WardrobeRemoved.Invoke(avatarData, _wardrobeRecipes.get_Item(thisRecipeSlot) as WardrobeRecipe);
			}
			_wardrobeRecipes.set_Item(thisRecipeSlot, utr);
			if (WardrobeAdded != null)
			{
				WardrobeAdded.Invoke(avatarData, utr as WardrobeRecipe);
			}
		}
		else
		{
			_wardrobeRecipes.Add(thisRecipeSlot, utr);
			if (WardrobeAdded != null)
			{
				WardrobeAdded.Invoke(avatarData, utr as WardrobeRecipe);
			}
		}
	}

	public void AppendSlot(WardrobeRecipe utr, string RecipeSlot)
	{
	}

	public bool SetSlot(TextRecipe utr)
	{
		if (utr is WardrobeCollection)
		{
			LoadWardrobeCollection(utr as WardrobeCollection);
			return true;
		}
		if (utr.wardrobeSlot == "None")
		{
			return false;
		}
		if (string.IsNullOrEmpty(activeRace.name))
		{
			internalSetSlot(utr, utr.wardrobeSlot);
			return true;
		}
		if (utr.compatibleRaces.Count == 0)
		{
			internalSetSlot(utr, utr.wardrobeSlot);
			return true;
		}
		if (activeRace.racedata == null)
		{
			activeRace.SetRaceData();
		}
		if (utr.compatibleRaces.Contains(activeRace.name) || activeRace.racedata.IsCrossCompatibleWith(utr.compatibleRaces))
		{
			internalSetSlot(utr, utr.wardrobeSlot);
			return true;
		}
		return false;
	}

	public void SetSlot(string Slotname, string Recipename)
	{
		TextRecipe textRecipe = FindSlotRecipe(Slotname, Recipename);
		if (!textRecipe)
		{
			_ = Debug.isDebugBuild;
		}
		else
		{
			SetSlot(textRecipe);
		}
	}

	public void ClearSlot(string ws)
	{
		if (_wardrobeRecipes.ContainsKey(ws))
		{
			_wardrobeRecipes.Remove(ws);
		}
	}

	public void ClearSlots(List<string> slotsToClear)
	{
		foreach (string item in slotsToClear)
		{
			ClearSlot(item);
		}
	}

	public void ClearSlots()
	{
		WardrobeRecipes.Clear();
	}

	public void LoadWardrobeCollection(string collectionName)
	{
		TextRecipe textRecipe = FindSlotRecipe("WardrobeCollection", collectionName);
		if ((bool)textRecipe && textRecipe is WardrobeCollection)
		{
			LoadWardrobeCollection(textRecipe as WardrobeCollection);
		}
	}

	public void LoadWardrobeCollection(WardrobeCollection uwr)
	{
		if (_wardrobeCollections.ContainsKey(uwr.wardrobeSlot))
		{
			UnloadWardrobeCollectionGroup(uwr.wardrobeSlot);
		}
		_wardrobeCollections.Add(uwr.wardrobeSlot, uwr);
		TextRecipe.DCSUniversalPackRecipe universalPackRecipe = uwr.GetUniversalPackRecipe(this, context);
		if (universalPackRecipe.wardrobeSet.Count > 0)
		{
			LoadWardrobeSet(universalPackRecipe.wardrobeSet);
			if (universalPackRecipe.sharedColorCount > 0)
			{
				ImportSharedColors(universalPackRecipe.sharedColors, LoadOptions.loadWardrobeColors);
			}
		}
	}

	public void ReapplyWardrobeCollections()
	{
		if (_wardrobeCollections.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
		{
			List<WardrobeSettings> racesWardrobeSet = wardrobeCollection.Value.GetRacesWardrobeSet(activeRace.racedata);
			if (racesWardrobeSet.Count <= 0)
			{
				continue;
			}
			foreach (WardrobeSettings item in racesWardrobeSet)
			{
				if (!_wardrobeRecipes.ContainsKey(item.slot) && !string.IsNullOrEmpty(item.recipe))
				{
					SetSlot(item.slot, item.recipe);
				}
			}
		}
	}

	public WardrobeCollection GetWardrobeCollection(string collectionName)
	{
		foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
		{
			if (wardrobeCollection.Value.name == collectionName)
			{
				return wardrobeCollection.Value;
			}
		}
		return null;
	}

	public bool IsCollectionApplied(string collectionName, bool fullyApplied = false)
	{
		if (!GetWardrobeCollection(collectionName))
		{
			return false;
		}
		List<WardrobeSettings> racesWardrobeSet = GetWardrobeCollection(collectionName).GetRacesWardrobeSet(activeRace.racedata);
		if (racesWardrobeSet.Count == 0)
		{
			return false;
		}
		foreach (WardrobeSettings item in racesWardrobeSet)
		{
			bool flag = false;
			foreach (TextRecipe value in _wardrobeRecipes.Values)
			{
				if (item.recipe == value.name)
				{
					if (!fullyApplied)
					{
						return true;
					}
					flag = true;
				}
			}
			if (!flag & fullyApplied)
			{
				return false;
			}
		}
		return fullyApplied;
	}

	public WardrobeCollection GetWardrobeCollectionGroup(string groupToCheck)
	{
		if (_wardrobeCollections.ContainsKey(groupToCheck))
		{
			return _wardrobeCollections.get_Item(groupToCheck);
		}
		return null;
	}

	public void UnloadWardrobeCollection(string collectionToUnload)
	{
		foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
		{
			if (!(wardrobeCollection.Value.name == collectionToUnload))
			{
				continue;
			}
			List<WardrobeSettings> racesWardrobeSet = wardrobeCollection.Value.GetRacesWardrobeSet(activeRace.racedata);
			if (racesWardrobeSet.Count > 0)
			{
				for (int i = 0; i < racesWardrobeSet.Count; i++)
				{
					if (_wardrobeRecipes.ContainsKey(racesWardrobeSet.get_Item(i).slot) && _wardrobeRecipes.get_Item(racesWardrobeSet.get_Item(i).slot).name == racesWardrobeSet.get_Item(i).recipe)
					{
						ClearSlot(racesWardrobeSet.get_Item(i).slot);
					}
				}
			}
			_wardrobeCollections.Remove(wardrobeCollection.Value.wardrobeSlot);
			break;
		}
	}

	public void RemoveUnusedCollections()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
		{
			if (!IsCollectionApplied(wardrobeCollection.Value.name))
			{
				list.Add(wardrobeCollection.Key);
			}
		}
		foreach (string item in list)
		{
			_wardrobeCollections.Remove(item);
		}
	}

	public void UnloadAllWardrobeCollections()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
		{
			list.Add(wardrobeCollection.Value.name);
		}
		foreach (string item in list)
		{
			UnloadWardrobeCollection(item);
		}
	}

	public void UnloadWardrobeCollectionGroup(string collectionGroupToUnload)
	{
		foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
		{
			if (wardrobeCollection.Key == collectionGroupToUnload)
			{
				UnloadWardrobeCollection(wardrobeCollection.Value.name);
				break;
			}
		}
	}

	private void ApplyCurrentWardrobeToNewRace(List<WardrobeSettings> fallbackSet = null)
	{
		Dictionary<string, TextRecipe> dictionary = new Dictionary<string, TextRecipe>();
		List<WardrobeRecipeListItem> recipesForRace = preloadWardrobeRecipes.GetRecipesForRace(activeRace.name, activeRace.racedata);
		fallbackSet = fallbackSet ?? new List<WardrobeSettings>();
		if (ContextBase.Instance == null)
		{
			return;
		}
		Dictionary<string, TextRecipe> dictionary2 = new Dictionary<string, TextRecipe>(_wardrobeRecipes);
		ClearWardrobeCollectionsRecipes();
		ClearSlots();
		if (previousRace != null && _wardrobeCollections.Count > 0 && dictionary2.Count > 0)
		{
			foreach (KeyValuePair<string, WardrobeCollection> wardrobeCollection in _wardrobeCollections)
			{
				List<WardrobeSettings> racesWardrobeSet = wardrobeCollection.Value.GetRacesWardrobeSet(previousRace);
				List<WardrobeSettings> racesWardrobeSet2 = wardrobeCollection.Value.GetRacesWardrobeSet(activeRace.racedata);
				if (racesWardrobeSet.Count > 0 && racesWardrobeSet2.Count > 0)
				{
					if (dictionary2.Count <= 0)
					{
						continue;
					}
					foreach (KeyValuePair<string, TextRecipe> item in dictionary2)
					{
						bool flag = false;
						for (int i = 0; i < racesWardrobeSet.Count; i++)
						{
							if (racesWardrobeSet.get_Item(i).slot == item.Key && racesWardrobeSet.get_Item(i).recipe == item.Value.name)
							{
								flag = true;
							}
						}
						if (!flag)
						{
							continue;
						}
						for (int j = 0; j < racesWardrobeSet2.Count; j++)
						{
							if (!dictionary.ContainsKey(racesWardrobeSet2.get_Item(j).slot))
							{
								TextRecipe value = ContextBase.Instance.GetRecipe(racesWardrobeSet2.get_Item(j).recipe, dynamicallyAdd: false);
								dictionary.Add(racesWardrobeSet2.get_Item(j).slot, value);
							}
						}
					}
				}
				else
				{
					if (racesWardrobeSet.Count <= 0 || racesWardrobeSet2.Count != 0)
					{
						continue;
					}
					foreach (WardrobeSettings item2 in racesWardrobeSet)
					{
						if (dictionary2.ContainsKey(item2.slot) && dictionary2.get_Item(item2.slot).name == item2.recipe)
						{
							dictionary2.Remove(item2.slot);
						}
					}
				}
			}
		}
		if (dictionary2.Count > 0)
		{
			foreach (KeyValuePair<string, TextRecipe> item3 in dictionary2)
			{
				if ((item3.Value.compatibleRaces.Contains(activeRace.name) || activeRace.racedata.IsCrossCompatibleWith(item3.Value.compatibleRaces)) && !dictionary.ContainsKey(item3.Key))
				{
					dictionary.Add(item3.Key, item3.Value);
				}
			}
		}
		if (fallbackSet.Count > 0)
		{
			for (int k = 0; k < fallbackSet.Count; k++)
			{
				if (!dictionary.ContainsKey(fallbackSet.get_Item(k).slot))
				{
					TextRecipe value2 = ContextBase.Instance.GetRecipe(fallbackSet.get_Item(k).recipe, dynamicallyAdd: false);
					dictionary.Add(fallbackSet.get_Item(k).slot, value2);
				}
			}
		}
		if (preloadWardrobeRecipes.loadDefaultRecipes)
		{
			for (int l = 0; l < recipesForRace.Count; l++)
			{
				if (!dictionary.ContainsKey(recipesForRace.get_Item(l)._recipe.wardrobeSlot))
				{
					dictionary.Add(recipesForRace.get_Item(l)._recipe.wardrobeSlot, recipesForRace.get_Item(l)._recipe);
				}
			}
		}
		_wardrobeRecipes = dictionary;
		ReapplyWardrobeCollections();
	}

	public void LoadWardrobeSet(List<WardrobeSettings> wardrobeSet, bool clearExisting = false)
	{
		if (clearExisting || wardrobeSet.Count == 0)
		{
			_wardrobeRecipes.Clear();
		}
		if (wardrobeSet.Count <= 0)
		{
			return;
		}
		foreach (WardrobeSettings item in wardrobeSet)
		{
			if (item.slot == "WardrobeCollection" && !string.IsNullOrEmpty(item.recipe))
			{
				LoadWardrobeCollection(item.recipe);
			}
		}
		foreach (WardrobeSettings item2 in wardrobeSet)
		{
			if (item2.slot != "WardrobeCollection")
			{
				if (!string.IsNullOrEmpty(item2.recipe))
				{
					SetSlot(item2.slot, item2.recipe);
				}
				else
				{
					ClearSlot(item2.slot);
				}
			}
		}
	}

	private void ClearWardrobeCollectionsRecipes(bool removeUnappliedCollections = false)
	{
		List<string> list = new List<string>();
		if (_wardrobeCollections.Count > 0)
		{
			foreach (WardrobeCollection value in _wardrobeCollections.Values)
			{
				List<WardrobeSettings> racesWardrobeSet = value.GetRacesWardrobeSet(activeRace.racedata);
				if (racesWardrobeSet.Count <= 0)
				{
					continue;
				}
				bool flag = false;
				foreach (WardrobeSettings item in racesWardrobeSet)
				{
					if (_wardrobeRecipes.ContainsKey(item.slot) && _wardrobeRecipes.get_Item(item.slot).name == item.recipe)
					{
						ClearSlot(item.slot);
						flag = true;
					}
				}
				if (!flag)
				{
					list.Add(value.wardrobeSlot);
				}
			}
		}
		if (removeUnappliedCollections && list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				_wardrobeCollections.Remove(list.get_Item(i));
			}
		}
	}

	public OverlayColorData GetColor(string Name)
	{
		if (characterColors.GetColor(Name, out OverlayColorData c))
		{
			return c;
		}
		return null;
	}

	public void SetColor(string SharedColorName, Color AlbedoColor, Color MetallicRGB = default(Color), float Gloss = 0f, bool UpdateTexture = false)
	{
		OverlayColorData overlayColorData = new OverlayColorData(3);
		MetallicRGB.a = Gloss;
		overlayColorData.channelMask[0] = AlbedoColor;
		overlayColorData.channelAdditiveMask[2] = MetallicRGB;
		SetColor(SharedColorName, overlayColorData, UpdateTexture);
	}

	public void SetColor(string Name, OverlayColorData colorData, bool UpdateTexture = true)
	{
		characterColors.SetColor(Name, colorData);
		if (UpdateTexture)
		{
			UpdateColors();
			ForceUpdate(DnaDirty: false, UpdateTexture);
		}
	}

	public void SetRawColor(string Name, OverlayColorData colorData, bool UpdateTexture = true)
	{
		characterColors.SetRawColor(Name, colorData);
		if (UpdateTexture)
		{
			UpdateColors();
			ForceUpdate(DnaDirty: false, UpdateTexture);
		}
	}

	public void ClearColor(string Name, bool Update = true)
	{
		characterColors.RemoveColor(Name);
		if (Update)
		{
			BuildCharacter(RestoreDNA: true, !BundleCheck);
		}
	}

	public void UpdateColors(bool triggerDirty = false)
	{
		if (avatarData.umaRecipe.sharedColors == null)
		{
			return;
		}
		OverlayColorData[] sharedColors = avatarData.umaRecipe.sharedColors;
		foreach (OverlayColorData overlayColorData in sharedColors)
		{
			if (overlayColorData.HasName() && overlayColorData.PropertyBlock != null && overlayColorData.PropertyBlock.alwaysUpdate)
			{
				characterColors.SetColor(overlayColorData.name, overlayColorData);
			}
		}
		sharedColors = avatarData.umaRecipe.sharedColors;
		foreach (OverlayColorData overlayColorData2 in sharedColors)
		{
			if (overlayColorData2.HasName() && (overlayColorData2.PropertyBlock == null || !overlayColorData2.PropertyBlock.alwaysUpdate))
			{
				if (characterColors.GetColor(overlayColorData2.name, out OverlayColorData c))
				{
					overlayColorData2.AssignFrom(c);
				}
				else
				{
					characterColors.SetColor(overlayColorData2.name, overlayColorData2);
				}
			}
		}
		if (triggerDirty)
		{
			ForceUpdate(DnaDirty: false, TextureDirty: true);
		}
	}

	private void EnsureSharedColors()
	{
		List<OverlayColorData> list = new List<OverlayColorData>(characterColors.Colors.Count);
		for (int i = 0; i < characterColors.Colors.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < avatarData.umaRecipe.sharedColors.Length; j++)
			{
				if (avatarData.umaRecipe.sharedColors[j].HasName() && characterColors.Colors.get_Item(i).name == avatarData.umaRecipe.sharedColors[j].name)
				{
					avatarData.umaRecipe.sharedColors[j].AssignFrom(characterColors.Colors.get_Item(i));
					list.Add(avatarData.umaRecipe.sharedColors[j]);
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(characterColors.Colors.get_Item(i));
			}
		}
		avatarData.umaRecipe.sharedColors = list.ToArray();
	}

	private OverlayColorData[] ImportSharedColors(OverlayColorData[] colorsToLoad, LoadOptions thisLoadOptions)
	{
		List<OverlayColorData> list = new List<OverlayColorData>();
		if (thisLoadOptions.HasFlagSet(LoadOptions.loadBodyColors) && thisLoadOptions.HasFlagSet(LoadOptions.loadWardrobeColors) && colorsToLoad.Length != 0)
		{
			characterColors.Colors.Clear();
		}
		if (thisLoadOptions.HasFlagSet(LoadOptions.loadBodyColors) && colorsToLoad.Length != 0)
		{
			list.AddRange(LoadBodyColors(colorsToLoad));
		}
		if (thisLoadOptions.HasFlagSet(LoadOptions.loadWardrobeColors) && colorsToLoad.Length != 0)
		{
			list.AddRange(LoadWardrobeColors(colorsToLoad));
		}
		if (!thisLoadOptions.HasFlagSet(LoadOptions.loadBodyColors) || !thisLoadOptions.HasFlagSet(LoadOptions.loadWardrobeColors) || colorsToLoad.Length == 0)
		{
			if (!thisLoadOptions.HasFlagSet(LoadOptions.loadBodyColors) || colorsToLoad.Length == 0)
			{
				list.AddRange(RestoreCachedBodyColors());
			}
			if (!thisLoadOptions.HasFlagSet(LoadOptions.loadWardrobeColors) || colorsToLoad.Length == 0)
			{
				list.AddRange(RestoreCachedWardrobeColors());
			}
		}
		return list.ToArray();
	}

	private List<string> GetBodyColorNames()
	{
		List<string> list = new List<string>();
		OverlayColorData[] sharedColors = TextRecipe.PackedLoadDCS(context, (activeRace.data.baseRaceRecipe as TextRecipe).recipeString).sharedColors;
		foreach (OverlayColorData overlayColorData in sharedColors)
		{
			list.Add(overlayColorData.name);
		}
		return list;
	}

	public List<OverlayColorData> LoadBodyColors(OverlayColorData[] colorsToLoad, bool apply = false)
	{
		return LoadBodyOrWardrobeColors(colorsToLoad, loadingBody: true, apply);
	}

	public List<OverlayColorData> LoadWardrobeColors(OverlayColorData[] colorsToLoad, bool apply = false)
	{
		return LoadBodyOrWardrobeColors(colorsToLoad, loadingBody: false, apply);
	}

	private List<OverlayColorData> LoadBodyOrWardrobeColors(OverlayColorData[] colorsToLoad, bool loadingBody = true, bool apply = false)
	{
		List<string> bodyColorNames = GetBodyColorNames();
		List<OverlayColorData> list = new List<OverlayColorData>();
		if (loadingBody)
		{
			OverlayColorData[] array = colorsToLoad;
			foreach (OverlayColorData overlayColorData in array)
			{
				if (bodyColorNames.Contains(overlayColorData.name))
				{
					SetColor(overlayColorData.name, overlayColorData, UpdateTexture: false);
					if (!list.Contains(overlayColorData))
					{
						list.Add(overlayColorData);
					}
				}
			}
		}
		else if (!loadingBody)
		{
			OverlayColorData[] array = colorsToLoad;
			foreach (OverlayColorData overlayColorData2 in array)
			{
				if (!bodyColorNames.Contains(overlayColorData2.name))
				{
					SetColor(overlayColorData2.name, overlayColorData2, UpdateTexture: false);
					if (!list.Contains(overlayColorData2))
					{
						list.Add(overlayColorData2);
					}
				}
			}
		}
		if (apply)
		{
			avatarData.umaRecipe.sharedColors = list.ToArray();
		}
		return list;
	}

	public List<OverlayColorData> RestoreCachedBodyColors(bool apply = false, bool fullRestore = false)
	{
		return RestoreCachedBodyOrWardrobeColors(restoringBody: true, apply, fullRestore);
	}

	public List<OverlayColorData> RestoreCachedWardrobeColors(bool apply = false, bool fullRestore = false)
	{
		return RestoreCachedBodyOrWardrobeColors(restoringBody: false, apply, fullRestore);
	}

	private List<OverlayColorData> RestoreCachedBodyOrWardrobeColors(bool restoringBody = true, bool apply = false, bool fullRestore = false)
	{
		List<OverlayColorData> list = new List<OverlayColorData>();
		if (!cacheStates.ContainsKey("NULL"))
		{
			return list;
		}
		TextRecipe.DCSPackRecipe dCSPackRecipe = JsonUtility.FromJson<TextRecipe.DCSPackRecipe>(cacheStates.get_Item("NULL"));
		List<string> bodyColorNames = GetBodyColorNames();
		if (restoringBody)
		{
			OverlayColorData[] sharedColors = dCSPackRecipe.sharedColors;
			foreach (OverlayColorData overlayColorData in sharedColors)
			{
				if (bodyColorNames.Contains(overlayColorData.name) && (!GetColor(overlayColorData.name) | fullRestore))
				{
					SetColor(overlayColorData.name, overlayColorData, UpdateTexture: false);
					if (!list.Contains(overlayColorData))
					{
						list.Add(overlayColorData);
					}
				}
			}
		}
		else
		{
			OverlayColorData[] sharedColors = dCSPackRecipe.sharedColors;
			foreach (OverlayColorData overlayColorData2 in sharedColors)
			{
				if (!bodyColorNames.Contains(overlayColorData2.name) && (!GetColor(overlayColorData2.name) | fullRestore))
				{
					SetColor(overlayColorData2.name, overlayColorData2, UpdateTexture: false);
					if (!list.Contains(overlayColorData2))
					{
						list.Add(overlayColorData2);
					}
				}
			}
		}
		if (apply)
		{
			avatarData.umaRecipe.sharedColors = list.ToArray();
		}
		return list;
	}

	public void AddCustomColorList(CustomColorValue[] colors)
	{
		for (int i = 0; i < colors.Length; i++)
		{
			customColorValueList.AddColorName(colors[i].colorName);
		}
		UpdateCustomColors();
	}

	public void AddCustomColor(string colorName)
	{
		if (!customColorValueList.HasColorByName(colorName))
		{
			customColorValueList.AddColorName(colorName);
			UpdateCustomColors();
		}
	}

	public void RemoveCustomColorByName(string colorName)
	{
		if (customColorValueList.HasColorByName(colorName))
		{
			customColorValueList.RemoveColorByName(colorName);
			UpdateCustomColors();
		}
	}

	public void ClearCustomColor()
	{
		if (customColorValueList.GetLength() > 0)
		{
			customColorValueList.ClearAll();
			UpdateCustomColors();
		}
	}

	public void HasCustomColorByName(string colorName)
	{
		customColorValueList.HasColorByName(colorName);
	}

	public void UpdateCustomColors()
	{
		if (!(avatarData == null) && avatarData.umaRecipe != null)
		{
			avatarData.umaRecipe.selectColorNames = customColorValueList.GetSelectColorNames();
			avatarData.Dirty(dnaDirty: false, textureDirty: true, meshDirty: false, additionalSkeletonDirty: false);
		}
	}

	public void AdditionalSkeletonList(AdditionalSkeletonData[] datas)
	{
		additionalSkeletonList.AddBoneArray(datas);
		UpdateAdditionalSkeleton();
	}

	public void AddAdditionalSkeleton(string parentBoneName, string boneName)
	{
		if (!additionalSkeletonList.HasBoneByName(boneName))
		{
			additionalSkeletonList.AddBone(parentBoneName, boneName);
			UpdateAdditionalSkeleton();
		}
	}

	public void RemoveAdditionalSkeleton(string boneName)
	{
		if (additionalSkeletonList.HasBoneByName(boneName))
		{
			additionalSkeletonList.RemoveBone(boneName);
			UpdateAdditionalSkeleton();
		}
	}

	public void ClearAdditionalSkeleton()
	{
		if (additionalSkeletonList.GetLength() > 0)
		{
			additionalSkeletonList.ClearAll();
			UpdateAdditionalSkeleton();
		}
	}

	public void HasAdditionalSkeletonByName(string boneName)
	{
		additionalSkeletonList.HasBoneByName(boneName);
	}

	public void UpdateAdditionalSkeleton()
	{
		if (!(avatarData == null) && avatarData.umaRecipe != null)
		{
			avatarData.umaRecipe.additionalSkeletonDatas = additionalSkeletonList.ToArray();
			avatarData.Dirty(dnaDirty: false, textureDirty: false, meshDirty: false, additionalSkeletonDirty: true);
		}
	}

	private void TryImportDNAValues(DnaBase[] prevDna)
	{
		if (prevDna.Length == 0)
		{
			return;
		}
		DnaBase[] allDna = avatarData.umaRecipe.GetAllDna();
		for (int i = 0; i < allDna.Length; i++)
		{
			if (allDna[i] is DynamicDnaBase)
			{
				foreach (DnaBase dna in prevDna)
				{
					((DynamicDnaBase)allDna[i]).ImportDnaValues(dna);
				}
			}
		}
	}

	public Dictionary<string, DnaSetter> GetDNA(AvatarData.Recipe recipe = null)
	{
		Dictionary<string, DnaSetter> dictionary = new Dictionary<string, DnaSetter>();
		if (avatarData == null)
		{
			return dictionary;
		}
		DnaBase[] allDna = avatarData.GetAllDna();
		allDna = ((recipe != null) ? recipe.GetAllDna() : avatarData.GetAllDna());
		DnaBase[] array = allDna;
		foreach (DnaBase dnaBase in array)
		{
			string category = dnaBase.GetType().ToString();
			IDNAConverter[] converters = activeRace.racedata.GetConverters(dnaBase);
			if (converters.Length != 0 && converters[0] != null && !string.IsNullOrEmpty(converters[0].DisplayValue))
			{
				category = converters[0].DisplayValue;
			}
			for (int j = 0; j < dnaBase.Count; j++)
			{
				if (dictionary.ContainsKey(dnaBase.Names[j]))
				{
					dictionary.set_Item(dnaBase.Names[j], new DnaSetter(dnaBase.Names[j], dnaBase.Values[j], j, dnaBase, category));
				}
				else
				{
					dictionary.Add(dnaBase.Names[j], new DnaSetter(dnaBase.Names[j], dnaBase.Values[j], j, dnaBase, category));
				}
			}
		}
		return dictionary;
	}

	public DnaBase[] GetAllDNA()
	{
		return avatarData.GetAllDna();
	}

	public void SetAnimatorController(bool addAnimator = false)
	{
		if (this == null || (KeepAnimatorController && animationController != null) || activeRace == null)
		{
			return;
		}
		RuntimeAnimatorController animatorForRace = raceAnimationControllers.GetAnimatorForRace(activeRace.name);
		if (animatorForRace == null)
		{
			foreach (string crossCompatibleRace in activeRace.data.GetCrossCompatibleRaces())
			{
				animatorForRace = raceAnimationControllers.GetAnimatorForRace(crossCompatibleRace);
				if ((bool)animatorForRace)
				{
					break;
				}
			}
			_ = animatorForRace == null;
		}
		Quaternion localRotation = Quaternion.identity;
		animationController = animatorForRace;
		if (avatarData != null)
		{
			localRotation = avatarData.transform.localRotation;
		}
		Animator animator = gameObject.GetComponent<Animator>();
		if (animatorForRace != null)
		{
			if ((animator == null) & addAnimator)
			{
				animator = gameObject.AddComponent<Animator>();
			}
			if (animator != null)
			{
				animator.runtimeAnimatorController = animatorForRace;
			}
		}
		else if (animator != null)
		{
			animator.runtimeAnimatorController = null;
		}
		if (avatarData != null)
		{
			avatarData.transform.localRotation = localRotation;
			avatarData.animationController = animator.runtimeAnimatorController;
		}
	}

	public static SaveOptions GetSaveOptionsFlags(bool saveDNA, bool saveWardrobe, bool saveColors)
	{
		if (saveDNA && !saveWardrobe && !saveColors)
		{
			return SaveOptions.useDefaults;
		}
		SaveOptions saveOptions = SaveOptions.useDefaults;
		if (saveDNA)
		{
			saveOptions |= SaveOptions.saveDNA;
		}
		if (saveWardrobe)
		{
			saveOptions |= SaveOptions.saveWardrobe;
		}
		if (saveColors)
		{
			saveOptions |= SaveOptions.saveColors;
		}
		return saveOptions & (SaveOptions)(-1);
	}

	public string GetCurrentWardrobeRecipe(string recipeName = "", bool includeColors = false, params string[] slotsToSave)
	{
		SaveOptions saveOptions = SaveOptions.saveWardrobe;
		if (includeColors)
		{
			saveOptions |= SaveOptions.saveColors;
		}
		return DoPartialSave(recipeName, saveOptions);
	}

	public string GetCurrentColorsRecipe(string recipeName = "")
	{
		SaveOptions thisSaveOpts = SaveOptions.saveColors;
		return DoPartialSave(recipeName, thisSaveOpts);
	}

	public string GetCurrentDNARecipe(string recipeName = "")
	{
		SaveOptions thisSaveOpts = SaveOptions.saveDNA;
		return DoPartialSave(recipeName, thisSaveOpts);
	}

	private string DoPartialSave(string recipeName, SaveOptions thisSaveOpts)
	{
		Dictionary<string, TextRecipe> wardrobeRecipes = new Dictionary<string, TextRecipe>(_wardrobeRecipes);
		Dictionary<string, WardrobeCollection> wardrobeCollections = new Dictionary<string, WardrobeCollection>(_wardrobeCollections);
		OverlayColorData[] sharedColors = avatarData.umaRecipe.sharedColors;
		if (ensureSharedColors)
		{
			EnsureSharedColors();
		}
		ClearWardrobeCollectionsRecipes(removeUnappliedCollections: true);
		TextRecipe.DCSPackRecipe obj = new TextRecipe.DCSPackRecipe(this, recipeName, "DynamicCharacterAvatar", thisSaveOpts, (string[])null);
		if (ensureSharedColors)
		{
			avatarData.umaRecipe.sharedColors = sharedColors;
			UpdateColors();
		}
		_wardrobeRecipes = wardrobeRecipes;
		_wardrobeCollections = wardrobeCollections;
		return JsonUtility.ToJson(obj);
	}

	public string GetCurrentRecipe(bool backwardsCompatible = false)
	{
		Dictionary<string, TextRecipe> wardrobeRecipes = new Dictionary<string, TextRecipe>(_wardrobeRecipes);
		Dictionary<string, WardrobeCollection> wardrobeCollections = new Dictionary<string, WardrobeCollection>(_wardrobeCollections);
		OverlayColorData[] sharedColors = avatarData.umaRecipe.sharedColors;
		if (ensureSharedColors)
		{
			EnsureSharedColors();
		}
		ClearWardrobeCollectionsRecipes(removeUnappliedCollections: true);
		string text = "";
		if (backwardsCompatible)
		{
			text = JsonUtility.ToJson(new TextRecipe.DCSUniversalPackRecipe(avatarData.umaRecipe, WardrobeRecipes));
		}
		else
		{
			SaveOptions saveOptions = SaveOptions.saveDNA | SaveOptions.saveWardrobe | SaveOptions.saveColors | SaveOptions.saveAnimator;
			text = JsonUtility.ToJson(new TextRecipe.DCSPackRecipe(this, name, "DynamicCharacterAvatar", saveOptions));
		}
		if (ensureSharedColors)
		{
			avatarData.umaRecipe.sharedColors = sharedColors;
			UpdateColors();
		}
		_wardrobeRecipes = wardrobeRecipes;
		_wardrobeCollections = wardrobeCollections;
		return text;
	}

	public void DoSave(bool saveAsAsset = false, string filePath = "", SaveOptions customSaveOptions = SaveOptions.useDefaults)
	{
		saveAsAsset = false;
		SaveOptions saveOptions = ((customSaveOptions == SaveOptions.useDefaults) ? defaultSaveOptions : customSaveOptions);
		Dictionary<string, TextRecipe> wardrobeRecipes = new Dictionary<string, TextRecipe>(_wardrobeRecipes);
		Dictionary<string, WardrobeCollection> wardrobeCollections = new Dictionary<string, WardrobeCollection>(_wardrobeCollections);
		OverlayColorData[] sharedColors = avatarData.umaRecipe.sharedColors;
		if (ensureSharedColors)
		{
			EnsureSharedColors();
		}
		ClearWardrobeCollectionsRecipes(removeUnappliedCollections: true);
		string extension = (saveAsAsset ? "asset" : "txt");
		savePathTypes savePathTypes2 = savePathType;
		if (saveAsAsset)
		{
			savePathType = savePathTypes.FileSystem;
		}
		if (filePath == "")
		{
			filePath = GetSavePath(extension);
		}
		savePathType = savePathTypes2;
		if (filePath != "")
		{
			DynamicCharacterAvatarRecipe dynamicCharacterAvatarRecipe = ScriptableObject.CreateInstance<DynamicCharacterAvatarRecipe>();
			string recipeName = ((saveFilename != "") ? saveFilename : (gameObject.name + "_DCSRecipe"));
			dynamicCharacterAvatarRecipe.SaveDCS(this, recipeName, saveOptions);
			FileUtils.WriteAllText(filePath, dynamicCharacterAvatarRecipe.recipeString);
			_ = Debug.isDebugBuild;
			_ = savePathType;
			_ = 1;
			if (!saveAsAsset)
			{
				AvatarUtils.DestroySceneObject(dynamicCharacterAvatarRecipe);
			}
		}
		if (ensureSharedColors)
		{
			avatarData.umaRecipe.sharedColors = sharedColors;
			UpdateColors();
		}
		_wardrobeRecipes = wardrobeRecipes;
		_wardrobeCollections = wardrobeCollections;
	}

	private string GetSavePath(string extension)
	{
		string text = "";
		string text2 = "";
		if (savePathType == savePathTypes.FileSystem)
		{
			savePathType = savePathTypes.persistentDataPath;
		}
		if (savePathType == savePathTypes.Resources)
		{
			savePathType = savePathTypes.persistentDataPath;
		}
		if (savePathType == savePathTypes.Resources)
		{
			text = Path.Combine(Application.dataPath, "Resources");
		}
		else if (savePathType == savePathTypes.persistentDataPath)
		{
			text = Application.persistentDataPath;
		}
		if (text != "")
		{
			if (savePathType != savePathTypes.FileSystem && !Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			if (makeUniqueFilename || (saveFilename == "" && savePathType != savePathTypes.FileSystem))
			{
				saveFilename += Guid.NewGuid().ToString();
			}
			if (savePathType != savePathTypes.FileSystem)
			{
				text = ((savePath != "") ? Path.Combine(text, savePath.TrimStart('\\', '/').TrimEnd('\\', '/').Trim()) : text);
				text2 = Path.Combine(text, saveFilename + "." + extension);
				FileUtils.EnsurePath(text);
			}
			else
			{
				text2 = text;
			}
			return text2;
		}
		if (Debug.isDebugBuild)
		{
			Debug.LogError("CharacterSystem Save Error! Could not save file, check you have set the filename and path correctly...");
		}
		return "";
	}

	public static LoadOptions GetLoadOptionsFlags(bool loadRace, bool loadDNA, bool loadWardrobe, bool loadBodyColors, bool loadWardrobeColors)
	{
		if (!loadRace && !loadDNA && !loadWardrobe && !loadBodyColors && !loadWardrobeColors)
		{
			return LoadOptions.useDefaults;
		}
		LoadOptions loadOptions = LoadOptions.useDefaults;
		if (loadRace)
		{
			loadOptions |= LoadOptions.loadRace;
		}
		if (loadDNA)
		{
			loadOptions |= LoadOptions.loadDNA;
		}
		if (loadWardrobe)
		{
			loadOptions |= LoadOptions.loadWardrobe;
		}
		if (loadBodyColors)
		{
			loadOptions |= LoadOptions.loadBodyColors;
		}
		if (loadWardrobeColors)
		{
			loadOptions |= LoadOptions.loadWardrobeColors;
		}
		return loadOptions & (LoadOptions)(-1);
	}

	public void LoadWardrobeFromRecipeString(string recipeString, bool loadColors = true, bool clearExisting = false)
	{
		if (clearExisting)
		{
			ClearSlots();
		}
		LoadFromRecipeString(recipeString, GetLoadOptionsFlags(loadRace: false, loadDNA: false, loadWardrobe: true, loadBodyColors: false, loadColors));
	}

	public void LoadColorsFromRecipeString(string recipeString, bool loadBodyColors = true, bool loadWardrobeColors = true)
	{
		LoadFromRecipeString(recipeString, GetLoadOptionsFlags(loadRace: false, loadDNA: false, loadWardrobe: false, loadBodyColors, loadWardrobeColors));
	}

	public void LoadDNAFromRecipeString(string recipeString)
	{
		LoadFromRecipeString(recipeString, GetLoadOptionsFlags(loadRace: false, loadDNA: true, loadWardrobe: false, loadBodyColors: false, loadWardrobeColors: false));
	}

	public void InitializeAvatar()
	{
		Initialize();
		avatarData.OnCharacterBegun += SaveOverrideDNA;
		avatarData.OnCharacterDnaUpdated += RestoreOverrideDna;
	}

	public void Preload(string Recipe)
	{
		_ = Debug.isDebugBuild;
		loadString = Recipe;
		loadPathType = loadPathTypes.String;
		loadFileOnStart = true;
	}

	public void SetLoadString(string recipeString)
	{
		if (_isFirstSettingsBuild)
		{
			loadString = recipeString;
			loadPathType = loadPathTypes.String;
			loadFileOnStart = true;
		}
		else
		{
			LoadFromRecipeString(recipeString);
		}
	}

	public void SetLoadFilename(string filename, loadPathTypes newLoadPathType)
	{
		loadFilename = filename;
		loadPathType = newLoadPathType;
		loadFileOnStart = true;
	}

	public void LoadFromRecipe(RecipeBase settingsToLoad, LoadOptions customLoadOptions = LoadOptions.useDefaults)
	{
		if (TextRecipe.GetRecipesType((settingsToLoad as TextRecipe).recipeString) == "Wardrobe" || (settingsToLoad as TextRecipe).recipeType == "Wardrobe")
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("The assigned UMATextRecipe was a Wardrobe Recipe. You cannot load a character from a Wardrobe Recipe");
			}
		}
		else
		{
			ImportSettings(TextRecipe.PackedLoadDCS(context, (settingsToLoad as TextRecipe).recipeString), customLoadOptions);
		}
	}

	public void LoadFromRecipeString(string settingsToLoad, LoadOptions customLoadOptions = LoadOptions.useDefaults, bool ClearWardrobe = false)
	{
		if (ClearWardrobe)
		{
			_wardrobeRecipes.Clear();
		}
		ImportSettings(TextRecipe.PackedLoadDCS(context, settingsToLoad), customLoadOptions);
	}

	private bool ImportSettings(TextRecipe.DCSUniversalPackRecipe settingsToLoad, LoadOptions customLoadOptions = LoadOptions.useDefaults, bool forceDCSLoad = false)
	{
		LoadOptions loadOptions = ((customLoadOptions == LoadOptions.useDefaults) ? defaultLoadOptions : customLoadOptions);
		if (forceDCSLoad && settingsToLoad.wardrobeSet == null)
		{
			settingsToLoad.wardrobeSet = new List<WardrobeSettings>();
		}
		bool buildCharacterEnabled = _buildCharacterEnabled;
		_isFirstSettingsBuild = false;
		DnaBase[] array = new DnaBase[0];
		if (generator == null)
		{
			generator = GeneratorBase.FindInstance();
		}
		if (avatarData == null)
		{
			InitializeAvatar();
		}
		if ((!loadOptions.HasFlagSet(LoadOptions.loadDNA) || settingsToLoad.packedDna.Count == 0) && activeRace.racedata != null)
		{
			array = avatarData.umaRecipe.GetAllDna();
		}
		if (loadOptions.HasFlagSet(LoadOptions.loadRace))
		{
			if (settingsToLoad.race == null || settingsToLoad.race == "")
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError("The sent recipe did not have an assigned Race. Avatar could not be created from the recipe");
				}
				return false;
			}
			activeRace.name = settingsToLoad.race;
			SetActiveRace();
			if (recipe == null)
			{
				return false;
			}
		}
		if (settingsToLoad.wardrobeSet != null)
		{
			if (loadOptions.HasFlagSet(LoadOptions.loadWardrobe))
			{
				_buildCharacterEnabled = false;
				LoadWardrobeSet(settingsToLoad.wardrobeSet);
				if (_wardrobeRecipes.Count == 0)
				{
					if (preloadWardrobeRecipes.loadDefaultRecipes)
					{
						LoadDefaultWardrobe();
					}
					ReapplyWardrobeCollections();
				}
				else
				{
					ReapplyWardrobeCollections();
				}
				_buildCharacterEnabled = buildCharacterEnabled;
			}
			else
			{
				_buildCharacterEnabled = false;
				ApplyCurrentWardrobeToNewRace(settingsToLoad.wardrobeSet);
				_buildCharacterEnabled = buildCharacterEnabled;
			}
			if (buildCharacterEnabled)
			{
				SetAnimatorController(addAnimator: true);
			}
			avatarData.umaRecipe.sharedColors = ImportSharedColors(settingsToLoad.sharedColors, loadOptions);
			UpdateColors();
			if (loadOptions.HasFlagSet(LoadOptions.loadDNA) && settingsToLoad.packedDna.Count > 0)
			{
				avatarData.umaRecipe.ClearDna();
				DnaBase[] allDna = settingsToLoad.GetAllDna();
				foreach (DnaBase dna in allDna)
				{
					avatarData.umaRecipe.AddDna(dna);
				}
			}
			else if (array.Length != 0)
			{
				TryImportDNAValues(array);
			}
			if (buildCharacterEnabled)
			{
				BuildCharacter(RestoreDNA: true, !BundleCheck);
			}
			if (cacheCurrentState)
			{
				AddCharacterStateCache();
			}
		}
		else
		{
			ImportOldUma(settingsToLoad, loadOptions, buildCharacterEnabled);
		}
		return true;
	}

	private void ImportOldUma(TextRecipe.DCSUniversalPackRecipe settingsToLoad, LoadOptions thisLoadOptions, bool wasBuildCharacterEnabled = true)
	{
		_isFirstSettingsBuild = false;
		DnaBase[] array = new DnaBase[0];
		if ((!thisLoadOptions.HasFlagSet(LoadOptions.loadDNA) || settingsToLoad.packedDna.Count == 0) && activeRace.racedata != null)
		{
			array = avatarData.umaRecipe.GetAllDna();
		}
		settingsToLoad.race = activeRace.name;
		PackedRecipeBase.UnpackRecipe(avatarData.umaRecipe, settingsToLoad, context);
		ClearSlots();
		SetAnimatorController(addAnimator: true);
		avatarData.umaRecipe.sharedColors = ImportSharedColors(settingsToLoad.sharedColors, thisLoadOptions);
		UpdateColors();
		avatarData.AddAdditionalRecipes(additionalRecipes, context, mergeMatchingOverlays: false);
		if ((array.Length != 0 && !thisLoadOptions.HasFlagSet(LoadOptions.loadDNA)) & wasBuildCharacterEnabled)
		{
			TryImportDNAValues(array);
		}
		if (wasBuildCharacterEnabled)
		{
			RecipeUpdated.Invoke(avatarData);
			if (umaRace != avatarData.umaRecipe.raceData)
			{
				UpdateNewRace();
			}
			else
			{
				UpdateSameRace();
			}
		}
	}

	public void DoLoad()
	{
		GetRecipeStringToLoad();
	}

	public void LoadFromAssetFile(string Name)
	{
		AssetItem assetItem = AssetIndexer.Instance.GetAssetItem<TextRecipe>(Name.Trim());
		if (assetItem != null)
		{
			string recipeString = (assetItem.Item as TextRecipe).recipeString;
			LoadFromRecipeString(recipeString);
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
	}

	public void LoadFromTextFile(string Name)
	{
		AssetItem assetItem = AssetIndexer.Instance.GetAssetItem<TextAsset>(Name.Trim());
		if (assetItem != null)
		{
			string text = (assetItem.Item as TextAsset).text;
			LoadFromRecipeString(text);
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
	}

	private void GetRecipeStringToLoad()
	{
		string text = "";
		string text2 = "";
		if (!string.IsNullOrEmpty(loadString) && loadPathType == loadPathTypes.String)
		{
			text2 = loadString;
		}
		if (loadPathType == loadPathTypes.CharacterSystem)
		{
			AssetIndexer instance = AssetIndexer.Instance;
			AssetItem assetItem = instance.GetAssetItem<TextRecipe>(loadFilename.Trim());
			if (assetItem != null)
			{
				text2 = (assetItem.Item as TextRecipe).recipeString;
			}
			else
			{
				assetItem = instance.GetAssetItem<TextAsset>(loadFilename.Trim());
				text2 = ((assetItem == null) ? ContextBase.Instance.GetCharacterRecipe(loadFilename.Trim()) : (assetItem.Item as TextAsset).text);
			}
		}
		if (loadPathType == loadPathTypes.FileSystem)
		{
			loadPathType = loadPathTypes.persistentDataPath;
		}
		if (loadPathType == loadPathTypes.persistentDataPath)
		{
			text = Application.persistentDataPath;
		}
		if (text != "" || loadPathType == loadPathTypes.Resources)
		{
			if (loadPathType == loadPathTypes.Resources)
			{
				TextAsset[] array = Resources.LoadAll<TextAsset>(loadPath);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].name == loadFilename.Trim() || array[i].name.ToLower() == loadFilename.Trim())
					{
						text2 = array[i].text;
					}
				}
			}
			else
			{
				text = ((loadPath != "") ? Path.Combine(text, loadPath.TrimStart('\\', '/').TrimEnd('\\', '/').Trim()) : text);
				if (loadFilename == "")
				{
					_ = Debug.isDebugBuild;
					BuildFromComponentSettings();
					return;
				}
				if (text.Contains("://"))
				{
					StartCoroutine(DoWebLoad(text));
				}
				else
				{
					text2 = FileUtils.ReadAllText(Path.Combine(text, loadFilename));
				}
			}
		}
		if (text2 != "")
		{
			LoadFromRecipeString(text2);
			return;
		}
		_ = Debug.isDebugBuild;
		BuildFromComponentSettings();
	}

	private IEnumerator DoWebLoad(string path)
	{
		UnityWebRequest www = UnityWebRequest.Get(path + loadFilename);
		yield return www.SendWebRequest();
		LoadFromRecipeString(www.downloadHandler.text);
	}

	public void BuildCharacter(bool RestoreDNA = true, bool skipBundleCheck = false, bool useBundleParameter = true)
	{
		overrideDNA.Clear();
		if (activeRace.racedata == null)
		{
			activeRace.SetRaceData();
		}
		recipe = activeRace.racedata.baseRaceRecipe;
		List<string> list = new List<string>();
		_isFirstSettingsBuild = false;
		wasCrossCompatibleBuild = false;
		crossCompatibleRaces.Clear();
		list.Clear();
		Dictionary<string, List<MeshHideAsset>> dictionary = new Dictionary<string, List<MeshHideAsset>>();
		DnaBase[] array = null;
		if (avatarData != null && avatarData.umaRecipe != null)
		{
			array = avatarData.umaRecipe.GetDefinedDna();
		}
		if (array == null)
		{
			RestoreDNA = false;
		}
		List<WardrobeRecipe> list2 = new List<WardrobeRecipe>();
		List<RecipeBase> list3 = new List<RecipeBase>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		if (WardrobeRecipes.Count > 0 && activeRace.racedata != null)
		{
			foreach (TextRecipe value in WardrobeRecipes.Values)
			{
				if (value.OverrideDNA != null && value.OverrideDNA.Count > 0)
				{
					overrideDNA.AddRange(value.OverrideDNA);
				}
				if (value.suppressWardrobeSlots == null || (!(activeRace.name == "") && value.compatibleRaces.Count != 0 && !value.compatibleRaces.Contains(activeRace.name) && (!activeRace.racedata.IsCrossCompatibleWith(value.compatibleRaces) || !activeRace.racedata.wardrobeSlots.Contains(value.wardrobeSlot))) || list4.Contains(value.wardrobeSlot))
				{
					continue;
				}
				foreach (string suppressWardrobeSlot in value.suppressWardrobeSlots)
				{
					list4.Add(suppressWardrobeSlot);
				}
			}
			foreach (TextRecipe value2 in WardrobeRecipes.Values)
			{
				if (list4.Contains(value2.wardrobeSlot))
				{
					continue;
				}
				if (value2.HideTags.Count > 0)
				{
					list5.AddRange(value2.HideTags);
				}
				if (value2.MeshHideAssets == null)
				{
					continue;
				}
				foreach (MeshHideAsset meshHideAsset in value2.MeshHideAssets)
				{
					if (meshHideAsset != null)
					{
						if (!dictionary.ContainsKey(meshHideAsset.AssetSlotName))
						{
							dictionary.Add(meshHideAsset.AssetSlotName, new List<MeshHideAsset>());
						}
						if (!dictionary.get_Item(meshHideAsset.AssetSlotName).Contains(meshHideAsset))
						{
							dictionary.get_Item(meshHideAsset.AssetSlotName).Add(meshHideAsset);
						}
					}
				}
			}
			foreach (string wardrobeSlot in activeRace.racedata.wardrobeSlots)
			{
				if (list4.Contains(wardrobeSlot) || !WardrobeRecipes.ContainsKey(wardrobeSlot))
				{
					continue;
				}
				TextRecipe textRecipe = WardrobeRecipes.get_Item(wardrobeSlot);
				if (!(activeRace.name == "") && textRecipe.compatibleRaces.Count != 0 && !textRecipe.compatibleRaces.Contains(activeRace.name) && (!activeRace.racedata.IsCrossCompatibleWith(textRecipe.compatibleRaces) || !activeRace.racedata.wardrobeSlots.Contains(textRecipe.wardrobeSlot)))
				{
					continue;
				}
				WardrobeRecipe wardrobeRecipe = textRecipe as WardrobeRecipe;
				bool flag = activeRace.racedata.IsCrossCompatibleWith(textRecipe.compatibleRaces) && activeRace.racedata.wardrobeSlots.Contains(textRecipe.wardrobeSlot);
				if (flag)
				{
					wasCrossCompatibleBuild = true;
					for (int i = 0; i < textRecipe.compatibleRaces.Count; i++)
					{
						if (!crossCompatibleRaces.Contains(textRecipe.compatibleRaces.get_Item(i)))
						{
							crossCompatibleRaces.Add(textRecipe.compatibleRaces.get_Item(i));
						}
					}
				}
				if (wardrobeRecipe != null && wardrobeRecipe.HasReplaces)
				{
					list2.Add(wardrobeRecipe);
				}
				else
				{
					list3.Add(textRecipe);
				}
				if (textRecipe.Hides.Count <= 0)
				{
					continue;
				}
				foreach (string hide in textRecipe.Hides)
				{
					list.Add(hide);
					if (flag)
					{
						string text = activeRace.racedata.FindEquivalentSlot(textRecipe.compatibleRaces, hide, overlaysMustMatch: false);
						if (!string.IsNullOrEmpty(text))
						{
							list.Add(text);
						}
					}
				}
			}
		}
		if (additionalRecipes != null)
		{
			RecipeBase[] array2 = additionalRecipes;
			for (int j = 0; j < array2.Length; j++)
			{
				TextRecipe textRecipe2 = (TextRecipe)array2[j];
				if (!textRecipe2 || textRecipe2.Hides.Count <= 0)
				{
					continue;
				}
				foreach (string hide2 in textRecipe2.Hides)
				{
					list.Add(hide2);
				}
			}
		}
		if (useBundleParameter)
		{
			skipBundleCheck = !BundleCheck;
		}
		LoadCharacter(recipe, list2, list3, additionalRecipes, dictionary, list, list5, array, RestoreDNA, skipBundleCheck);
	}

	public void SaveOverrideDNA(AvatarData udata)
	{
		savedDNA.Clear();
		if (overrideDNA.Count <= 0)
		{
			return;
		}
		Dictionary<string, DnaSetter> dNA = GetDNA();
		foreach (DnaValue preloadValue in overrideDNA.PreloadValues)
		{
			if (dNA.ContainsKey(preloadValue.Name) && !savedDNA.ContainsName(preloadValue.Name))
			{
				savedDNA.AddDNA(preloadValue.Name, dNA.get_Item(preloadValue.Name).Value);
				dNA.get_Item(preloadValue.Name).Set(preloadValue.Value);
			}
		}
	}

	public void RestoreOverrideDna(AvatarData udata)
	{
		if (savedDNA.Count <= 0)
		{
			return;
		}
		Dictionary<string, DnaSetter> dNA = GetDNA();
		foreach (DnaValue preloadValue in savedDNA.PreloadValues)
		{
			if (dNA.ContainsKey(preloadValue.Name))
			{
				dNA.get_Item(preloadValue.Name).Set(preloadValue.Value);
			}
		}
	}

	private void ApplyPredefinedDNA()
	{
		if (predefinedDNA == null || predefinedDNA.PreloadValues.Count <= 0)
		{
			return;
		}
		Dictionary<string, DnaSetter> dNA = GetDNA();
		foreach (DnaValue preloadValue in predefinedDNA.PreloadValues)
		{
			if (dNA.ContainsKey(preloadValue.Name))
			{
				dNA.get_Item(preloadValue.Name).Set(preloadValue.Value);
			}
		}
		predefinedDNA.Clear();
	}

	public override void Load(RecipeBase recipe, params RecipeBase[] umaAdditionalSerializedRecipes)
	{
		_ = Debug.isDebugBuild;
	}

	private void LoadCharacter(RecipeBase recipe, List<WardrobeRecipe> Replaces, List<RecipeBase> umaAdditionalSerializedRecipes, RecipeBase[] AdditionalRecipes, Dictionary<string, List<MeshHideAsset>> MeshHideDictionary, List<string> hiddenSlots, List<string> HideTags, DnaBase[] CurrentDNA, bool restoreDNA, bool skipBundleCheck)
	{
		if (activeRace.racedata != null && !restoreDNA)
		{
			SetAnimatorController(addAnimator: true);
		}
		if (avatarData == null)
		{
			InitializeAvatar();
		}
		avatarData.defaultRendererAsset = defaultRendererAsset;
		if (AtlasResolutionScale != 1f)
		{
			avatarData.atlasResolutionScale = AtlasResolutionScale;
		}
		if ((bool)gameObject.GetComponent<Animator>())
		{
			avatarData.animator = gameObject.GetComponent<Animator>();
		}
		base.recipe = recipe;
		recipe.Load(avatarData.umaRecipe, context);
		avatarData.umaRecipe.MeshHideDictionary = MeshHideDictionary;
		avatarData.AddAdditionalRecipes(AdditionalRecipes, context, mergeMatchingOverlays: false);
		if (umaAdditionalSerializedRecipes != null)
		{
			AddAdditionalSerializedRecipes(umaAdditionalSerializedRecipes);
		}
		if (wasCrossCompatibleBuild)
		{
			FixCrossCompatibleSlots(hiddenSlots);
		}
		PostProcessSlots(hiddenSlots, HideTags);
		foreach (WardrobeRecipe Replace in Replaces)
		{
			ReplaceSlot(Replace);
		}
		SlotData[] slotDataList = avatarData.umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (slotData.OverlayCount <= 1)
			{
				continue;
			}
			List<OverlayData> overlayList = slotData.GetOverlayList();
			List<OverlayData> list = new List<OverlayData>(overlayList.Count);
			foreach (OverlayData item in overlayList)
			{
				if (item.asset.overlayType != OverlayDataAsset.OverlayType.Cutout)
				{
					list.Add(item);
				}
			}
			foreach (OverlayData item2 in overlayList)
			{
				if (item2.asset.overlayType == OverlayDataAsset.OverlayType.Cutout)
				{
					list.Add(item2);
				}
			}
			slotData.altMaterial = list.get_Item(0).asset.material;
			slotData.UpdateOverlayList(list);
		}
		UpdateColors();
		UpdateCustomColors();
		UpdateAdditionalSkeleton();
		if (RecipeUpdated != null)
		{
			RecipeUpdated.Invoke(avatarData);
		}
		if (umaRace != avatarData.umaRecipe.raceData)
		{
			avatarData.RebuildSkeleton = rebuildSkeleton;
			UpdateNewRace();
		}
		else
		{
			avatarData.RebuildSkeleton = false;
			UpdateSameRace();
		}
		if (alwaysRebuildSkeleton)
		{
			avatarData.RebuildSkeleton = true;
		}
		ApplyPredefinedDNA();
		avatarData.KeepAvatar = keepAvatar;
		if (restoreDNA)
		{
			avatarData.umaRecipe.ClearDna();
			foreach (DnaBase dna in CurrentDNA)
			{
				avatarData.umaRecipe.AddDna(dna);
			}
		}
	}

	private void UpdateBounds()
	{
		IDNAConverter[] dnaConverterList = activeRace.data.dnaConverterList;
		foreach (IDNAConverter iDNAConverter in dnaConverterList)
		{
			if (iDNAConverter is DynamicDNAConverterController)
			{
				(iDNAConverter as DynamicDNAConverterController).overallModifiers.UpdateCharacter(avatarData, avatarData.skeleton, asReset: false);
			}
		}
	}

	private void UnloadAvatar()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		foreach (Transform item in gameObject.transform)
		{
			AvatarUtils.DestroySceneObject(item.gameObject);
		}
		ClearSlots();
		recipe = null;
		avatarData.umaRecipe.ClearDna();
		avatarData.umaRecipe.SetSlots(new SlotData[0]);
		avatarData.umaRecipe.sharedColors = new OverlayColorData[0];
		animationController = null;
	}

	public void AddAdditionalSerializedRecipes(List<RecipeBase> umaAdditionalSerializedRecipes)
	{
		if (umaAdditionalSerializedRecipes == null)
		{
			return;
		}
		foreach (RecipeBase umaAdditionalSerializedRecipe in umaAdditionalSerializedRecipes)
		{
			AvatarData.Recipe cachedRecipe = umaAdditionalSerializedRecipe.GetCachedRecipe(context);
			avatarData.umaRecipe.Merge(cachedRecipe, dontSerialize: false, mergeMatchingOverlays: true, mergeDNA: false, activeRace.racedata.name);
		}
	}

	private void FixCrossCompatibleSlots(List<string> hiddenSlots)
	{
		SlotData[] slotDataList = avatarData.umaRecipe.slotDataList;
		string text = "";
		for (int i = 0; i < slotDataList.Length; i++)
		{
			text = "";
			SlotData slotData = slotDataList[i];
			if (slotData == null)
			{
				continue;
			}
			text = activeRace.racedata.FindEquivalentSlot(crossCompatibleRaces, slotData.slotName, overlaysMustMatch: false);
			if (!(text != ""))
			{
				continue;
			}
			SlotData slotData2 = null;
			for (int j = 0; j < slotDataList.Length; j++)
			{
				if (!(slotDataList[j] == null) && slotDataList[j].slotName == text)
				{
					slotData2 = slotDataList[j];
					break;
				}
			}
			if (!(slotData2 != null))
			{
				continue;
			}
			if (activeRace.racedata.GetOverlayCompatibility(slotData.slotName))
			{
				List<OverlayData> overlayList = slotData.GetOverlayList();
				List<OverlayData> overlayList2 = slotData2.GetOverlayList();
				for (int k = 0; k < overlayList.Count; k++)
				{
					if (!overlayList2.Contains(overlayList.get_Item(k)))
					{
						slotData2.AddOverlay(overlayList.get_Item(k));
					}
				}
			}
			if (!hiddenSlots.Contains(slotData.slotName) && text != slotData.slotName)
			{
				hiddenSlots.Add(slotData.slotName);
			}
		}
		RemoveHiddenSlots(hiddenSlots);
	}

	private void ReplaceSlot(WardrobeRecipe Replacer)
	{
		bool num = activeRace.racedata.IsCrossCompatibleWith(Replacer.compatibleRaces) && activeRace.racedata.wardrobeSlots.Contains(Replacer.wardrobeSlot);
		string text = Replacer.replaces;
		if (num)
		{
			string text2 = activeRace.racedata.FindEquivalentSlot(Replacer.compatibleRaces, text);
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2;
			}
		}
		for (int i = 0; i < avatarData.umaRecipe.slotDataList.Length; i++)
		{
			SlotData slotData = avatarData.umaRecipe.slotDataList[i];
			if (slotData == null || !(slotData.slotName == text))
			{
				continue;
			}
			AvatarData.Recipe recipe = PackedRecipeBase.UnpackRecipe(Replacer.PackedLoad(context), context);
			if (recipe.slotDataList.Length == 0)
			{
				continue;
			}
			List<OverlayData> overlayList = slotData.GetOverlayList();
			SlotData[] slotDataList = recipe.slotDataList;
			foreach (SlotData slotData2 in slotDataList)
			{
				if (slotData2 != null)
				{
					slotData2.SetOverlayList(overlayList);
					avatarData.umaRecipe.slotDataList[i] = slotData2;
					break;
				}
			}
		}
	}

	private void PostProcessSlots(List<string> hiddenSlots, List<string> hideTags = null)
	{
		List<SlotData> list = null;
		List<SlotData> list2 = new List<SlotData>();
		SlotData[] slotDataList = avatarData.umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (slotData == null || slotData.asset == null || slotData.HasTag(hideTags) || hiddenSlots.Contains(slotData.asset.slotName))
			{
				continue;
			}
			if (slotData.asset.isWildCardSlot)
			{
				if (slotData.Races.Length != 0)
				{
					string[] races = slotData.Races;
					for (int j = 0; j < races.Length; j++)
					{
						if (races[j] == activeRace.racedata.raceName)
						{
							if (list == null)
							{
								list = new List<SlotData>();
							}
							list.Add(slotData);
							break;
						}
					}
				}
				else
				{
					if (list == null)
					{
						list = new List<SlotData>();
					}
					list.Add(slotData);
				}
			}
			else
			{
				list2.Add(slotData);
			}
		}
		if (list != null && list.Count > 0)
		{
			foreach (SlotData item in list)
			{
				foreach (SlotData item2 in list2)
				{
					if (item2.tags != null && item2.tags.Length != 0 && item2.HasTag(item.tags))
					{
						item2.AddOverlayList(item.GetOverlayList());
					}
				}
			}
		}
		avatarData.umaRecipe.slotDataList = list2.ToArray();
	}

	private void RemoveHiddenSlots(List<string> hiddenSlots)
	{
		List<SlotData> list = new List<SlotData>();
		SlotData[] slotDataList = avatarData.umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (!(slotData == null) && !hiddenSlots.Contains(slotData.asset.slotName))
			{
				list.Add(slotData);
			}
		}
		avatarData.umaRecipe.slotDataList = list.ToArray();
	}

	public void UpdateUMA()
	{
		if (umaRace != avatarData.umaRecipe.raceData)
		{
			UpdateNewRace();
		}
		else
		{
			UpdateSameRace();
		}
	}

	public void ForceUpdate(bool DnaDirty, bool TextureDirty = false, bool MeshDirty = false, bool AdditionalSkeletonDirty = false)
	{
		avatarData.Dirty(DnaDirty, TextureDirty, MeshDirty, AdditionalSkeletonDirty);
	}

	public void AvatarCreated(AvatarData uMAData)
	{
		ApplyBounds();
	}

	public void ApplyBounds()
	{
		SkinnedMeshRenderer componentInChildren = gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
		componentInChildren.localBounds = new Bounds(componentInChildren.localBounds.center + BoundsOffset, componentInChildren.localBounds.size);
	}

	private void AddCharacterStateCache(string cacheStateName = "")
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (cacheStateName == "NULL")
		{
			TextRecipe.DCSPackRecipe dCSPackRecipe = new TextRecipe.DCSPackRecipe();
			List<PackedRecipeBase.PackedOverlayColorDataV3> list = new List<PackedRecipeBase.PackedOverlayColorDataV3>();
			foreach (ColorValue color in characterColors.Colors)
			{
				list.Add(new PackedRecipeBase.PackedOverlayColorDataV3(color));
			}
			dCSPackRecipe.characterColors = list;
			if (cacheStates.ContainsKey("NULL"))
			{
				cacheStates.set_Item("NULL", JsonUtility.ToJson(dCSPackRecipe));
			}
			else
			{
				cacheStates.Add("NULL", JsonUtility.ToJson(dCSPackRecipe));
			}
		}
		else
		{
			bool flag = ensureSharedColors;
			ensureSharedColors = true;
			string currentRecipe = GetCurrentRecipe();
			if (cacheStates.ContainsKey(activeRace.name))
			{
				cacheStates.set_Item(activeRace.name, currentRecipe);
			}
			else
			{
				cacheStates.Add(activeRace.name, currentRecipe);
			}
			ensureSharedColors = flag;
		}
	}

	private void UpdateSetSlots()
	{
		Dictionary<string, TextRecipe> dictionary = new Dictionary<string, TextRecipe>();
		foreach (KeyValuePair<string, TextRecipe> wardrobeRecipe in _wardrobeRecipes)
		{
			if (!dictionary.ContainsKey(wardrobeRecipe.Key))
			{
				dictionary.Add(wardrobeRecipe.Key, ContextBase.Instance.GetRecipe(wardrobeRecipe.Value.name, dynamicallyAdd: false));
			}
			else
			{
				dictionary.set_Item(wardrobeRecipe.Key, ContextBase.Instance.GetRecipe(wardrobeRecipe.Value.name, dynamicallyAdd: false));
			}
		}
		_wardrobeRecipes = dictionary;
		if (_wardrobeCollections.Count <= 0)
		{
			return;
		}
		Dictionary<string, WardrobeCollection> dictionary2 = new Dictionary<string, WardrobeCollection>();
		foreach (WardrobeCollection value in _wardrobeCollections.Values)
		{
			dictionary2.Add(value.wardrobeSlot, ContextBase.Instance.GetRecipe(value.name, dynamicallyAdd: false) as WardrobeCollection);
			List<WardrobeSettings> racesWardrobeSet = dictionary2.get_Item(value.wardrobeSlot).GetRacesWardrobeSet(activeRace.racedata);
			if (racesWardrobeSet.Count <= 0)
			{
				continue;
			}
			foreach (WardrobeSettings item in racesWardrobeSet)
			{
				if (!WardrobeRecipes.ContainsKey(item.slot))
				{
					SetSlot(item.slot, item.recipe);
				}
			}
		}
		_wardrobeCollections = dictionary2;
	}

	public void Cleanup()
	{
		if (avatarData != null && avatarData.generator != null)
		{
			avatarData.generator.remove(avatarData);
		}
	}

	public bool UpdatePending()
	{
		if (avatarData != null)
		{
			if (avatarData == null)
			{
				return false;
			}
			if (avatarData.generator == null)
			{
				return false;
			}
			return avatarData.generator.updatePending(avatarData);
		}
		return false;
	}
}
