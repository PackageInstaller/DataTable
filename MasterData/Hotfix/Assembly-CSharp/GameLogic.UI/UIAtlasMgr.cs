using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;
using UnityEngine.U2D;

namespace GameLogic.UI;

public class UIAtlasMgr : MonoBehaviour
{
	public static readonly string AtlasCommon = "AtlasCommon";

	public static readonly string AtlasItem = "AtlasItem";

	public static readonly string AtlasPortraitPlayer = "AtlasPortraitPlayer";

	public static readonly string AtlasSuitIcon = "AtlasSuitIcon";

	public static readonly string AtlasSuitGroup = "AtlasSuitGroup";

	public static readonly string AtlasWeaponIcon = "AtlasWeaponIcon";

	public static readonly string AtlasStampIcon = "AtlasStampIcon";

	public static readonly string AtlasWear = "AtlasWear";

	public static readonly string AtlasCompPortrait = "AtlasCompPortrait";

	public static readonly string AtlasCompPortraitSquare = "AtlasCompPortraitSquare";

	public static readonly string AtlasAttribute = "AtlasAttribute";

	public static readonly string AtlasTutorial = "AtlasTutorial";

	public static readonly string AtlasBuff = "AtlasBuff";

	public static readonly string AtlasEquip = "AtlasEquip";

	public static readonly string AtlasSuit = "AtlasSuit";

	public static readonly string AtlasDungeon = "AtlasDungeon";

	public static readonly string AtlasUI_Shop = "UI_Shop";

	public static readonly string AtlasUI_DungeonResult = "UI_DungeonResult";

	public static readonly string AtlasCombat = "AtlasCombat";

	public static readonly string AtlasCombatHp = "AtlasCombatHp";

	public static readonly string AtlasCombatPortrait = "AtlasCombatPortrait";

	public static readonly string AtlasCombatRank = "AtlasCombatRank";

	public static readonly string AtlasDungeonEntrance = "AtlasDungeonEntrance";

	public static readonly string AtlasDungeonEntrancePop = "AtlasDungeonEntrancePop";

	public static readonly string UI_DailyDungeonEntrance = "UI_DailyDungeonEntrance";

	public static readonly string AtlasUI_Skill = "UI_Skill";

	public static readonly string UI_Tips = "UI_Tips";

	public static readonly string AtlasGrowup = "AtlasGrowup";

	public static readonly string AtlasTeam = "AtlasTeam";

	public static readonly string UI_CharacterAwake = "UI_CharacterAwake";

	public static readonly string AtlasShowGirl = "AtlasShowGirl";

	public static readonly string AtlasDungeonResult = "AtlasDungeonResult";

	public static readonly string AtlasTalent = "AtlasTalent";

	public static readonly string AtlasRogueTalent = "AtlasRogueTalent";

	public static readonly string AtlasCompSuit = "AtlasCompSuit";

	public static readonly string AtlasCompBuddy = "AtlasCompBuddy";

	public static readonly string AtlasCompWeapon = "AtlasCompWeapon";

	public static readonly string AtlasPasterIcon = "AtlasPasterIcon";

	public static readonly string AtlasCoin = "AtlasCoin";

	public static readonly string UI_Gacha = "UI_Gacha";

	public static readonly string AtlasAwakenIcon = "AtlasAwakenIcon";

	public static readonly string AtlasCore = "AtlasCore";

	public static readonly string AtlasEnemy = "AtlasEnemy";

	public static readonly string AtlasTower = "AtlasTower";

	public static readonly string AtlasPlayerInfo = "AtlasPlayerInfo";

	public static readonly string AtlasDispatch = "AtlasDispatch";

	public static readonly string AtlasAbyss = "AtlasAbyss";

	public static readonly string AtlasPassport = "AtlasPassport";

	public static readonly string AtlasCharacterHead = "AtlasCharacterHead";

	public static readonly string AtlasHoldUp = "AtlasHoldUp";

	public static readonly string AtlasHoldUpEnemy = "AtlasHoldUpEnemy";

	public static readonly string AtlasCatalogHistory = "AtlasCatalogHistory";

	public static readonly string AtlasCatalogInfluence = "AtlasCatalogInfluence";

	public static readonly string AtlasCatalogInfluenceSquare = "AtlasCatalogInfluenceSquare";

	public static readonly string AtlasCatalogNouns = "AtlasCatalogNouns";

	public static readonly string AtlasCatalogPortrait = "AtlasCatalogPortrait";

	public static readonly string AtlasLogin = "AtlasLogin";

	public static readonly string AtlasAwakenNode = "AtlasAwakenNode";

	public static readonly string AtlasBountyEvent = "AtlasBountyEvent";

	public static readonly string AtlasBuddyPlay = "AtlasBuddyPlay";

	public static readonly string AtlasRotateActivity = "AtlasRotateActivity";

	public static readonly string AtlasRotateChip = "AtlasRotateChip";

	public static readonly string AtlasActivityDungeonSup = "AtlasActivityDungeonSup";

	public static readonly string AtlasCircuit = "AtlasCircuit";

	public WrapperAtlas UI_Skill = new WrapperAtlas(AtlasUI_Skill);

	public WrapperAtlas Equip = new WrapperAtlas(AtlasEquip);

	public WrapperAtlas Buff = new WrapperAtlas(AtlasBuff);

	public WrapperAtlas Suit = new WrapperAtlas(AtlasSuit);

	public WrapperAtlas Shop = new WrapperAtlas(AtlasUI_Shop);

	public WrapperAtlas Dungeon = new WrapperAtlas(AtlasDungeon);

	public WrapperAtlas Tips = new WrapperAtlas(UI_Tips);

	public WrapperAtlas Combat = new WrapperAtlas(AtlasCombat);

	public WrapperAtlas CombatHpBar = new WrapperAtlas(AtlasCombatHp);

	public WrapperAtlas CombatPortrait = new WrapperAtlas(AtlasCombatPortrait);

	public WrapperAtlas CombatRank = new WrapperAtlas(AtlasCombatRank);

	public WrapperAtlas DungeonEntrance = new WrapperAtlas(AtlasDungeonEntrance);

	public WrapperAtlas DungeonEntrancePop = new WrapperAtlas(AtlasDungeonEntrancePop);

	public WrapperAtlas DailyDungeonEntrance = new WrapperAtlas(UI_DailyDungeonEntrance);

	public WrapperAtlas Growup = new WrapperAtlas(AtlasGrowup);

	public WrapperAtlas Team = new WrapperAtlas(AtlasTeam);

	public WrapperAtlas CharacterAwake = new WrapperAtlas(UI_CharacterAwake);

	public WrapperAtlas ShowGirl = new WrapperAtlas(AtlasShowGirl);

	public WrapperAtlas DungeonResult = new WrapperAtlas(AtlasDungeonResult);

	public WrapperAtlas Talent = new WrapperAtlas(AtlasTalent);

	public WrapperAtlas RogueTalent = new WrapperAtlas(AtlasRogueTalent);

	public WrapperAtlas CompSuit = new WrapperAtlas(AtlasCompSuit);

	public WrapperAtlas CompBuddy = new WrapperAtlas(AtlasCompBuddy);

	public WrapperAtlas CompWeapon = new WrapperAtlas(AtlasCompWeapon);

	public WrapperAtlas PasterIcon = new WrapperAtlas(AtlasPasterIcon);

	public WrapperAtlas Coin = new WrapperAtlas(AtlasCoin);

	public WrapperAtlas Gacha = new WrapperAtlas(UI_Gacha);

	public WrapperAtlas AwakenIcon = new WrapperAtlas(AtlasAwakenIcon);

	public WrapperAtlas Core = new WrapperAtlas(AtlasCore);

	public WrapperAtlas Enemy = new WrapperAtlas(AtlasEnemy);

	public WrapperAtlas Tower = new WrapperAtlas(AtlasTower);

	public WrapperAtlas PlayerInfo = new WrapperAtlas(AtlasPlayerInfo);

	public WrapperAtlas Dispatch = new WrapperAtlas(AtlasDispatch);

	public WrapperAtlas Abyss = new WrapperAtlas(AtlasAbyss);

	public WrapperAtlas Passport = new WrapperAtlas(AtlasPassport);

	public WrapperAtlas CharacterHead = new WrapperAtlas(AtlasCharacterHead);

	public WrapperAtlas HoldUpEnemy = new WrapperAtlas(AtlasHoldUpEnemy);

	public WrapperAtlas CatalogHistory = new WrapperAtlas(AtlasCatalogHistory);

	public WrapperAtlas CatalogInfluence = new WrapperAtlas(AtlasCatalogInfluence);

	public WrapperAtlas CatalogInfluenceSquare = new WrapperAtlas(AtlasCatalogInfluenceSquare);

	public WrapperAtlas CatalogNouns = new WrapperAtlas(AtlasCatalogNouns);

	public WrapperAtlas CatalogPortrait = new WrapperAtlas(AtlasCatalogPortrait);

	public WrapperAtlas Login = new WrapperAtlas(AtlasLogin);

	public WrapperAtlas AwakenNode = new WrapperAtlas(AtlasAwakenNode);

	public WrapperAtlas BountyEvent = new WrapperAtlas(AtlasBountyEvent);

	public WrapperAtlas BuddyPlay = new WrapperAtlas(AtlasBuddyPlay);

	public WrapperAtlas RotateActivity = new WrapperAtlas(AtlasRotateActivity);

	public WrapperAtlas RotateChip = new WrapperAtlas(AtlasRotateChip);

	public WrapperAtlas ActivityDungeonSup = new WrapperAtlas(AtlasActivityDungeonSup);

	public WrapperAtlas Circuit = new WrapperAtlas(AtlasCircuit);

	public FakeAtlas Skill = new FakeAtlas("UI/texture/Skill/");

	public FakeAtlas Portrait = new FakeAtlas("UI/texture/PortraitIcon/");

	public FakeAtlas Chapter = new FakeAtlas("UI/texture/ChapterIcon/");

	public FakeAtlas CharacterDrawing = new FakeAtlas("UI/texture/PortraitIcon/");

	private static Dictionary<string, LocalizationSpriteAtlas> _dictConstantAtlas;

	private static readonly string[] _preloadAtlas = new string[14]
	{
		AtlasCommon, AtlasItem, AtlasPortraitPlayer, AtlasSuitIcon, AtlasSuitGroup, AtlasWeaponIcon, AtlasStampIcon, AtlasWear, AtlasCompPortrait, AtlasAttribute,
		AtlasTutorial, AtlasCompPortraitSquare, AtlasBuff, AtlasCombatHp
	};

	public LocalizationSpriteAtlas Common => LoadLocalizationAtlas(AtlasCommon);

	public LocalizationSpriteAtlas Item => LoadLocalizationAtlas(AtlasItem);

	public LocalizationSpriteAtlas PortraitPlayer => LoadLocalizationAtlas(AtlasPortraitPlayer);

	public LocalizationSpriteAtlas SuitIcon => LoadLocalizationAtlas(AtlasSuitIcon);

	public LocalizationSpriteAtlas SuitGroup => LoadLocalizationAtlas(AtlasSuitGroup);

	public LocalizationSpriteAtlas WeaponIcon => LoadLocalizationAtlas(AtlasWeaponIcon);

	public LocalizationSpriteAtlas StampIcon => LoadLocalizationAtlas(AtlasStampIcon);

	public LocalizationSpriteAtlas Wear => LoadLocalizationAtlas(AtlasWear);

	public LocalizationSpriteAtlas CompPortrait => LoadLocalizationAtlas(AtlasCompPortrait);

	public LocalizationSpriteAtlas Attribute => LoadLocalizationAtlas(AtlasAttribute);

	public LocalizationSpriteAtlas Tutorial => LoadLocalizationAtlas(AtlasTutorial);

	public LocalizationSpriteAtlas CompPortraitSquare => LoadLocalizationAtlas(AtlasCompPortraitSquare);

	private void Awake()
	{
		SpriteAtlasManager.atlasRequested += RequestAtlas;
		_dictConstantAtlas = new Dictionary<string, LocalizationSpriteAtlas>();
	}

	private void OnDestroy()
	{
		SpriteAtlasManager.atlasRequested -= RequestAtlas;
		foreach (KeyValuePair<string, LocalizationSpriteAtlas> dictConstantAtla in _dictConstantAtlas)
		{
			dictConstantAtla.Value.Term();
		}
		_dictConstantAtlas.Clear();
		_dictConstantAtlas = null;
	}

	private void RequestAtlas(string in_atlasName, Action<SpriteAtlas> in_callback)
	{
		SpriteAtlas obj = LoadAtlas(in_atlasName);
		in_callback(obj);
	}

	public void Init()
	{
		StartCoroutine(PreloadAtlas());
	}

	public static SpriteAtlas LoadAtlas(string in_atlasName)
	{
		bool flag = _preloadAtlas.ArrayContains(in_atlasName);
		if (flag && _dictConstantAtlas.ContainsKey(in_atlasName))
		{
			return _dictConstantAtlas.get_Item(in_atlasName).Atlas;
		}
		SpriteAtlas spriteAtlas = Singleton<AssetsManager>.Get().Load<SpriteAtlas>("UI/atlas/" + in_atlasName);
		if (spriteAtlas == null)
		{
			Debug.LogError(in_atlasName);
		}
		else if (flag)
		{
			_dictConstantAtlas.Add(in_atlasName, new LocalizationSpriteAtlas(spriteAtlas));
		}
		return spriteAtlas;
	}

	private LocalizationSpriteAtlas LoadLocalizationAtlas(string in_atlasName)
	{
		if (_dictConstantAtlas.TryGetValue(in_atlasName, out var value))
		{
			return value;
		}
		LoadAtlas(in_atlasName);
		return _dictConstantAtlas.get_Item(in_atlasName);
	}

	private IEnumerator PreloadAtlas()
	{
		WaitForEndOfFrame wait = new WaitForEndOfFrame();
		for (int i = 0; i < _preloadAtlas.Length; i++)
		{
			LoadAtlas(_preloadAtlas[i]);
			yield return wait;
		}
	}
}
