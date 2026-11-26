using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleDialog : UIModule
{
	private class BattleDialogPlayerArg
	{
		public object photoEntity;

		public string txtColor_name;

		public string txt_name;

		public string txt_content;

		public string img_head;

		public float delayTime;

		public string identify;

		public string moduleName;

		public int heroId;

		public GameObject go;

		public LTextMeshProUGUI txt_name_ui;

		public LTextMeshProUGUI txt_content_ui;

		public LImage img_head_ui;
	}

	public enum Equipment
	{
		pc = 1,
		mobile,
		gameConsole
	}

	public enum ResourceIndexOfAvatarTextureInHeroTpl
	{
		large,
		mid,
		small,
		headBig
	}

	public enum AvatarTextureIndex
	{
		painting = 1,
		half_raffle,
		half_formation,
		head,
		head_circle,
		head_talk,
		head_big,
		body
	}

	private const string ACTIVE_CONTENT = "activeContent";

	private GameObjectBinderWrapBool m_activeContent;

	private const string CONTENT_POS_RECT = "contentPosRect";

	private const string DIALOG_TWEEN = "dialogTween";

	private DialogTween m_dialogTween;

	private RectTransform m_contentPos_Rect;

	private static readonly Dictionary<string, string> PrefabNames = new Dictionary<string, string>
	{
		["empty"] = "emptyprefab",
		["LeftAvatar"] = "LeftAvatarprefab",
		["LeftNoAvatar"] = "LeftNoAvatarprefab",
		["RightAvatar"] = "RightAvatarprefab",
		["RightNoAvatar"] = "RightNoAvatarprefab"
	};

	private static readonly Dictionary<string, string> ColorStyle = new Dictionary<string, string>
	{
		["normal"] = "#FFFFFF",
		["hero"] = "#FFCA11",
		["boss"] = "#B07373"
	};

	private Dictionary<int, object> _dialogIndexDic;

	private BattleDialogPlayerArg _photoCache;

	private LImageCacheComponent _imageCache;

	public override void BindComponent()
	{
		base.BindComponent();
		m_dialogTween = bind.GetComponent<DialogTween>("dialogTween");
		m_contentPos_Rect = bind.GetComponent<RectTransform>("contentPosRect");
		m_activeContent = new GameObjectBinderWrapBool("activeContent", bind);
	}

	public override void Created()
	{
		_dialogIndexDic = new Dictionary<int, object>();
		_photoCache = null;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_dialogIndexDic.Clear();
		AliveVoiceManager.AddVoiceUnitRuleListener(ShowNormalDialog);
		AliveVoiceManager.AddVoiceListener(ShowBattleSpacialDialog);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnEventStoryStartHandle);
		AliveVoiceManager.AddVoiceAllStopListener(OnEventStoryStartHandle);
		_imageCache = new LImageCacheComponent(3);
		if (m_dialogTween != null)
		{
			m_dialogTween.allDialogsEnd = AllDialogsEnd;
		}
		if (AzurWorld.proxyCenter.curWorldType == EWorldType.MultiDungeon)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_contentPos_Rect.anchoredPosition = new Vector2(34.80005f, -160f);
			}
			else
			{
				m_contentPos_Rect.anchoredPosition = new Vector2(138.6f, -134.5f);
			}
		}
		else if (AzurWorld.proxyCenter.curWorldType == EWorldType.Dungeon)
		{
			m_contentPos_Rect.anchoredPosition = new Vector2(129.3f, -46.5f);
		}
	}

	private void OnEventStoryStartHandle()
	{
		if (m_dialogTween != null)
		{
			m_dialogTween.Clear();
		}
	}

	private void OnEventStoryStartHandle(EStoryEvent id, VarList args)
	{
		if (m_dialogTween != null)
		{
			m_dialogTween.Clear();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_dialogTween != null)
		{
			m_dialogTween.Clear();
		}
		if (_photoCache != null)
		{
			PhotoManager.ReleaseTexture(_photoCache.img_head_ui.GetTexture() as Texture2D);
			_photoCache = null;
		}
		_imageCache?.Destroy();
		AliveVoiceManager.RemoveVoiceUnitRuleListener(ShowNormalDialog);
		AliveVoiceManager.RemoveVoiceListener(ShowBattleSpacialDialog);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnEventStoryStartHandle);
		AliveVoiceManager.RemoveVoiceAllStopListener(OnEventStoryStartHandle);
		if (m_dialogTween != null)
		{
			m_dialogTween.allDialogsEnd = null;
		}
	}

	private object CreatePre(string type)
	{
		if (type == PrefabNames.get_Item("empty"))
		{
			return null;
		}
		m_activeContent.Value = true;
		BattleDialogPlayerArg battleDialogPlayerArg = new BattleDialogPlayerArg();
		GameObject gameObject = (battleDialogPlayerArg.go = m_dialogTween.AddDialog(type));
		LTextMeshProUGUI component = gameObject.transform.Find("MovementRoot/AvartarRoot/NameRoot/Name").GetComponent<LTextMeshProUGUI>();
		battleDialogPlayerArg.txt_name_ui = component;
		LTextMeshProUGUI component2 = gameObject.transform.Find("MovementRoot/ContentRoot/animroot/txtPro_content").GetComponent<LTextMeshProUGUI>();
		battleDialogPlayerArg.txt_content_ui = component2;
		Transform transform = gameObject.transform.Find("MovementRoot/AvartarRoot/animroot/img_mask/LeftAvatar");
		if (transform != null)
		{
			LImage component3 = transform.GetComponent<LImage>();
			battleDialogPlayerArg.img_head_ui = component3;
		}
		else
		{
			battleDialogPlayerArg.img_head_ui = null;
		}
		return battleDialogPlayerArg;
	}

	public void ShowNormalDialog(ulong guid, int typeId, int tagID, string content)
	{
		if (!AzurWorld.StoryMgr.IsPlaying && !AzurWorld.FreedomDialogMgr.IsPlayFreedom())
		{
			switch (TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetData(typeId).ruleType)
			{
			case 1:
				ShowHeroNormalDialog(guid, typeId, tagID, content);
				break;
			case 2:
				ShowPetNormalDialog(guid, typeId, tagID, content);
				break;
			}
		}
	}

	private void ShowPetNormalDialog(ulong guid, int typeId, int tagID, string content)
	{
		PetData petItem = AzurWorld.petMgr.GetPetItem(guid);
		if (petItem == null)
		{
			return;
		}
		int configId = petItem.configId;
		TDBattleMessageUnitrule data = TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetData(typeId);
		TDCharVoiceWordsPet data2 = TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>.GetData(configId);
		if (data2 == null)
		{
			return;
		}
		List<string> messageTag = data.messageTag;
		BattleDialogPlayerArg battleDialogPlayerArg = new BattleDialogPlayerArg();
		string text = ((!string.IsNullOrEmpty(content)) ? content : GetFieldValue(data2, messageTag.get_Item(tagID - 1)).ToString());
		if (!string.IsNullOrEmpty(text))
		{
			battleDialogPlayerArg.txt_content = text.ToString();
			PetData petItem2 = AzurWorld.petMgr.GetPetItem(guid);
			int num = 0;
			if (petItem2 != null)
			{
				num = (int)petItem2.IsSpecialPet();
			}
			TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
			string img_head = ((num == 0) ? data3.petTalkIcon[0] : data3.petTalkIconSp.get_Item(0).get_Item(num - 1));
			battleDialogPlayerArg.img_head = img_head;
			int messageTime = data.messageTime;
			battleDialogPlayerArg.delayTime = messageTime;
			battleDialogPlayerArg.identify = PrefabNames.get_Item("LeftAvatar");
			InsertArray(battleDialogPlayerArg);
		}
	}

	public object? GetFieldValue(object obj, string fieldName)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		Type type = obj.GetType();
		PropertyInfo property = type.GetProperty(fieldName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
		if (property != null && property.CanRead)
		{
			return property.GetValue(obj);
		}
		FieldInfo field = type.GetField(fieldName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			return field.GetValue(obj);
		}
		throw new ArgumentException("字段或属性 '" + fieldName + "' 不存在");
	}

	private void ShowHeroNormalDialog(ulong guid, int typeId, int tagID, string content)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(guid);
		int configId;
		if (hero == null)
		{
			if (EntityManager.GetAliveEntityByUUID(guid) == null)
			{
				return;
			}
			configId = EntityManager.GetAliveEntityByUUID(guid).entity.data.configId;
		}
		else
		{
			configId = hero.configId;
		}
		TDBattleMessageUnitrule data = TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetData(typeId);
		TDCharVoiceWordsBattle data2 = TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetData(configId);
		if (data2.Equals(null) || configId == 0)
		{
			return;
		}
		List<string> messageTag = data.messageTag;
		BattleDialogPlayerArg battleDialogPlayerArg = new BattleDialogPlayerArg();
		battleDialogPlayerArg.txtColor_name = ColorStyle.get_Item("hero");
		int defaultHeroId = GetDefaultHeroId();
		string txt_name = ((configId != defaultHeroId) ? data2.name.ToString() : AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName);
		battleDialogPlayerArg.txt_name = txt_name;
		string text = ((!string.IsNullOrEmpty(content)) ? content : GetFieldValue(data2, messageTag.get_Item(tagID - 1)).ToString());
		if (!string.IsNullOrEmpty(text))
		{
			battleDialogPlayerArg.txt_content = text;
			string img_head = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(guid, configId)).avatarTexture[1];
			battleDialogPlayerArg.img_head = img_head;
			int messageTime = data.messageTime;
			battleDialogPlayerArg.delayTime = messageTime;
			if (data.messageType == 1)
			{
				battleDialogPlayerArg.identify = PrefabNames.get_Item("LeftAvatar");
			}
			else
			{
				battleDialogPlayerArg.identify = PrefabNames.get_Item("LeftNoAvatar");
			}
			battleDialogPlayerArg.heroId = configId;
			InsertArray(battleDialogPlayerArg);
		}
	}

	public void ShowBattleSpacialDialog(int id)
	{
		if (!AzurWorld.StoryMgr.IsPlaying && !AzurWorld.FreedomDialogMgr.IsPlayFreedom())
		{
			TDBattleMessage data = TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetData(id);
			_ = data.dialogueId;
			BattleDialogPlayerArg battleDialogPlayerArg = new BattleDialogPlayerArg();
			int messageTime = data.messageTime;
			battleDialogPlayerArg.delayTime = messageTime;
			int characterType = data.characterType;
			int character = data.character;
			string text = ((characterType == 0) ? null : GetHeadIcon(character, characterType));
			battleDialogPlayerArg.heroId = character;
			battleDialogPlayerArg.img_head = text;
			int defaultHeroId = GetDefaultHeroId();
			if (character == defaultHeroId)
			{
				text = "";
			}
			string headName = GetHeadName(character, characterType);
			battleDialogPlayerArg.txt_name = headName;
			switch (data.messageType)
			{
			case 0:
				return;
			case 1:
				battleDialogPlayerArg.identify = ((text != null) ? PrefabNames.get_Item("LeftAvatar") : PrefabNames.get_Item("LeftNoAvatar"));
				battleDialogPlayerArg.txtColor_name = ColorStyle.get_Item("normal");
				break;
			case 2:
				battleDialogPlayerArg.identify = ((text != null) ? PrefabNames.get_Item("LeftAvatar") : PrefabNames.get_Item("LeftNoAvatar"));
				battleDialogPlayerArg.txtColor_name = ColorStyle.get_Item("hero");
				break;
			case 3:
				battleDialogPlayerArg.identify = ((text != null) ? PrefabNames.get_Item("RightAvatar") : PrefabNames.get_Item("RightNoAvatar"));
				battleDialogPlayerArg.txtColor_name = ColorStyle.get_Item("boss");
				break;
			}
			InsertArray(battleDialogPlayerArg);
		}
	}

	private void InsertArray(BattleDialogPlayerArg itemData)
	{
		string identify = itemData.identify;
		if (identify == PrefabNames.get_Item("empty") || !(CreatePre(identify) is BattleDialogPlayerArg battleDialogPlayerArg))
		{
			return;
		}
		battleDialogPlayerArg.txt_name_ui.text = itemData.txt_name;
		if (itemData.txtColor_name != string.Empty)
		{
			string txtColor_name = itemData.txtColor_name;
			battleDialogPlayerArg.txt_name_ui.LoadColorStyle(txtColor_name);
		}
		battleDialogPlayerArg.txt_content_ui.text = itemData.txt_content;
		int heroId = itemData.heroId;
		int defaultHeroId = GetDefaultHeroId();
		if (heroId == defaultHeroId)
		{
			if (_photoCache != null)
			{
				PhotoManager.ReleaseTexture(_photoCache.img_head_ui.GetTexture() as Texture2D);
				_photoCache = null;
			}
			_photoCache = battleDialogPlayerArg;
			if (!(battleDialogPlayerArg.img_head_ui != null))
			{
				return;
			}
			battleDialogPlayerArg.img_head_ui.SetSprite(null);
			battleDialogPlayerArg.img_head_ui.enabled = false;
			LImage imgHeadUi = battleDialogPlayerArg.img_head_ui;
			GameObject t = imgHeadUi.gameObject;
			LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int, Action>("fillMainHead", _photoCache, t, null, 6, () =>
			{
				if (imgHeadUi != null)
				{
					imgHeadUi.enabled = true;
				}
			});
		}
		else if (battleDialogPlayerArg.img_head_ui != null)
		{
			string img_head = itemData.img_head;
			battleDialogPlayerArg.img_head_ui.SetSprite(_imageCache.GetSprite(img_head));
		}
	}

	private string GetHeadIcon(int characterId, int characterType)
	{
		if (characterId == 0)
		{
			return null;
		}
		switch (characterType)
		{
		case 1:
		{
			int defaultHeroId = GetDefaultHeroId();
			if (characterId == defaultHeroId)
			{
				return null;
			}
			return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(characterId).avatarTexture[6];
		}
		case 2:
			return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(characterId).avatarTexture[5];
		default:
			return null;
		}
	}

	private string GetHeadName(int characterId, int characterType)
	{
		if (characterId == 0)
		{
			return "?????";
		}
		switch (characterType)
		{
		case 1:
		{
			int defaultHeroId = GetDefaultHeroId();
			if (characterId == defaultHeroId)
			{
				return AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
			}
			return TDBaseTable<TDHeroTable, TDHero, int>.GetData(characterId).name.ToString();
		}
		case 2:
			return TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(characterId).name.ToString();
		default:
			return null;
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	public void Activate()
	{
		OnOpen();
		OnShow();
	}

	public void DeActivate()
	{
		OnHide();
		OnClose();
	}

	private void AllDialogsEnd()
	{
		m_activeContent.Value = false;
	}
}
