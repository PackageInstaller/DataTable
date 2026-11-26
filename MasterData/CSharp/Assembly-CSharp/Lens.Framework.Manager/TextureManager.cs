using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.I18NManager;
using UnityEngine;
using UnityEngine.U2D;
using YooAsset;

namespace Lens.Framework.Manager;

public static class TextureManager
{
	public static List<string> dynamicTextureIconPathList = new List<string>
	{
		"Abbys", "abbysbuff", "AchievementGroup", "ActivityFollow", "AppLink", "Avatar", "AvatarIcon", "BagIcon", "BannerBg", "BattlePass",
		"BattlePassOption", "BSHud", "BuffS", "ChatBg", "ChatBubble", "CommonIntroduction", "Currency", "Decoration", "DialogIcon", "DormRoleWipe",
		"DungeonItem", "DungeonNum", "EmojiGroup", "EmotionIcon", "EnemyDungeon", "EquipmentItem", "EquipmentRarityep", "EquipmentUI", "EscBgResIcon", "Explore",
		"FastBake", "FishIconMain", "Fishing", "FishingBuff", "GameEventsBanner", "GameEventsTypeIcon", "GamepadIcon_Other", "GamepadIcon_PS4", "GamepadIcon_PS5", "GamepadIcon_Switch",
		"GamepadIcon_Xbox", "GuideIcon", "HeroFavorPlotPic", "HeroGroupLarge", "HeroGroupNormal", "HeroGroupSmall", "HeroHeadBig", "HeroM", "HeroPixelIcon", "HeroRarityFrame",
		"HeroRune", "HeroS", "HeroTalentRankNum", "HomeArea", "HomeAssistance", "HomeBuilding", "HomeBuildingInteract", "HomeCollectionIcon", "HomeExchangeIcon", "HomeFurnitureM",
		"HomeLaborItem", "HomeScienceItem", "HomeTalentItem", "HyperTextIcon", "Interact", "Item", "StarJourney", "JourneyGroup", "JourneyItem", "JourneyTrace",
		"KiboArea", "KiboDuelAvatar", "MapExploration", "MapFilter", "MapNode", "MarqeeLight", "MouseHover", "MultiTeamHub", "Nest", "Option",
		"Order", "PamiLetterHead", "PartyIcon", "Pet", "PetBattle", "PetBoxCard", "PetBoxNew", "PetCatch", "PetDna", "PetDuelAreaLevel",
		"PetDuelCompetitionIcon", "PetDuelIcon", "PetEgg", "PetElem", "PetHomeState", "PetKiboDuelIcon", "PetKiboDuelTagIcon", "PetPixelBase", "PetPixelColorEft", "PetPixelFlashColorEft",
		"PetPixelFlashEft", "PetPixelIcon", "PetScan", "PetScore", "PetSkin", "PetStarColor", "PetTalent", "PetTalk", "PetUpgrade", "PhotoIcon",
		"PlotStartPerformance", "PointArea", "PointDomain", "ProductAccessory", "ProfessionCircle", "ProfessionIcon", "ProfessionRectangle", "ProfessionSquare", "ProfessionTrial", "RarityIcon",
		"Readings", "RepeatEventLevelIcon", "ResType", "RogueIcon", "RogueMapIcon", "RogueStatusIcon", "ScenarioIcon", "ShopGroupIcon", "SituationHead", "SkillIcon",
		"SocialIcon", "SocialRoulette", "SortIcon", "SoulEssenceB", "SoulEssenceS", "StarManualMain", "SystemIcon", "TaskItem", "TaskType", "Vehicle",
		"VehiclePixelIcon", "WorldHudIcon", "", "HeroElement", "ShopHostel", "PlayerDressNum", "PetSkill", "ShopPageDynamic", "VehicleDynamic", "HeroClothingSpecIcon"
	};

	private static readonly string dynamicTexturePath = "Assets/Arts/UI/Icon/{0}/{1}.png";

	private static readonly string spriteAtlasPath = "UI/Atlas/{0}.spriteatlas";

	public static TextureHandleWrapper LoadAsync(string spritePath, ETextureReadType textureReadType = ETextureReadType.SpriteAtlas, LoadPriority priority = LoadPriority.Low)
	{
		return LoadSpriteInternal(spritePath, textureReadType, isAsync: true, priority);
	}

	public static TextureHandleWrapper Load(string spritePath, ETextureReadType textureReadType = ETextureReadType.SpriteAtlas)
	{
		return LoadSpriteInternal(spritePath, textureReadType, isAsync: false);
	}

	public static string GetAssetCheckPath(string spritePath, ETextureReadType textureReadType)
	{
		if (string.IsNullOrEmpty(spritePath))
		{
			return spritePath;
		}
		switch (textureReadType)
		{
		case ETextureReadType.SpriteAtlas:
		case ETextureReadType.DynamicAtlas:
		{
			ParseAtlasInfo(spritePath, out var atlasName);
			if (dynamicTextureIconPathList.Contains(atlasName))
			{
				return string.Format(dynamicTexturePath, atlasName, Path.GetFileNameWithoutExtension(spritePath));
			}
			return spritePath;
		}
		case ETextureReadType.DefaultSprite:
			return spritePath;
		default:
			return spritePath;
		}
	}

	public static void Release(TextureHandleWrapper handleWrapper)
	{
		ReleaseHandle(handleWrapper);
	}

	private static TextureHandleWrapper LoadSpriteInternal(string spritePath, ETextureReadType textureReadType, bool isAsync, LoadPriority priority = LoadPriority.Low)
	{
		if (string.IsNullOrEmpty(spritePath))
		{
			return null;
		}
		TextureHandleWrapper result = null;
		try
		{
			switch (textureReadType)
			{
			case ETextureReadType.SpriteAtlas:
			{
				ParseAtlasInfo(spritePath, out var atlasName2);
				result = ((!dynamicTextureIconPathList.Contains(atlasName2)) ? LoadFromAtlasInternal(spritePath, atlasName2, isAsync, priority) : LoadFromDynamicAtlasInternal(string.Format(dynamicTexturePath, atlasName2, Path.GetFileNameWithoutExtension(spritePath)), isAsync, priority));
				break;
			}
			case ETextureReadType.DynamicAtlas:
			{
				ParseAtlasInfo(spritePath, out var atlasName);
				result = ((!dynamicTextureIconPathList.Contains(atlasName)) ? LoadFromAtlasInternal(spritePath, atlasName, isAsync, priority) : LoadFromDynamicAtlasInternal(string.Format(dynamicTexturePath, atlasName, Path.GetFileNameWithoutExtension(spritePath)), isAsync, priority));
				break;
			}
			case ETextureReadType.DefaultSprite:
				result = LoadSpriteDirectInternal(spritePath, isAsync, priority);
				break;
			default:
				return null;
			}
			return result;
		}
		catch (Exception ex)
		{
			MJLog.LogError("AtlasManager加载Sprite失败:\nspritePath:{0}\nerrorMsg:{1}", spritePath, ex.ToString());
			return result;
		}
	}

	private static void ReleaseHandle(TextureHandleWrapper handleWrapper)
	{
		handleWrapper?.Release();
	}

	private static TextureHandleWrapper LoadFromAtlasInternal(string path, string atlasName, bool isAsync, LoadPriority priority = LoadPriority.Low)
	{
		TextureHandleWrapper textureHandleWrapper = new TextureHandleWrapper(path, ETextureReadType.SpriteAtlas);
		string address = I18NManager.ConvertAssetPath(string.Format(spriteAtlasPath, atlasName));
		if (isAsync)
		{
			textureHandleWrapper.atlasHandle = AssetManager.Instance.LoadAssetAsync<SpriteAtlas>(address, EAssetOperationModule.UI, null, priority);
		}
		else
		{
			textureHandleWrapper.atlasHandle = AssetManager.Instance.LoadAssetSync<SpriteAtlas>(address, EAssetOperationModule.UI);
		}
		return textureHandleWrapper;
	}

	private static TextureHandleWrapper LoadFromDynamicAtlasInternal(string path, bool isAsync, LoadPriority priority = LoadPriority.Low)
	{
		string text = I18NManager.ConvertAssetPath(path);
		TextureHandleWrapper textureHandleWrapper = new TextureHandleWrapper(path, ETextureReadType.DynamicAtlas, text);
		DynamicTextureHandle textureHandle = DynamicAtlasManager.GetTextureHandle(text);
		if (textureHandle != null)
		{
			textureHandleWrapper.dynamicHandle = textureHandle;
		}
		else if (isAsync)
		{
			textureHandleWrapper.dynamicSprHandle = AssetManager.Instance.LoadAssetAsync<Sprite>(text, EAssetOperationModule.UI, null, priority);
		}
		else
		{
			textureHandleWrapper.dynamicSprHandle = AssetManager.Instance.LoadAssetSync<Sprite>(text, EAssetOperationModule.UI);
		}
		return textureHandleWrapper;
	}

	private static TextureHandleWrapper LoadSpriteDirectInternal(string path, bool isAsync, LoadPriority priority = LoadPriority.Low)
	{
		string text = I18NManager.ConvertAssetPath(path);
		TextureHandleWrapper textureHandleWrapper = new TextureHandleWrapper(path, ETextureReadType.DefaultSprite, text);
		if (isAsync)
		{
			textureHandleWrapper.spriteHandle = AssetManager.Instance.LoadAssetAsync<Sprite>(text, EAssetOperationModule.UI, null, priority);
		}
		else
		{
			textureHandleWrapper.spriteHandle = AssetManager.Instance.LoadAssetSync<Sprite>(text, EAssetOperationModule.UI);
		}
		return textureHandleWrapper;
	}

	public static int ParseAtlasInfo(string spritePath, out string atlasName)
	{
		int num = spritePath.LastIndexOf("/", StringComparison.Ordinal);
		int num2 = spritePath.LastIndexOf("/", num - 1, StringComparison.Ordinal);
		if (I18NManager.TryGetI18NSpriteAtlas(spritePath, out var atlasName2))
		{
			atlasName = atlasName2;
		}
		else
		{
			atlasName = spritePath.Substring(num2 + 1, num - num2 - 1);
		}
		return num2;
	}
}
