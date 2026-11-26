using System.Collections.Generic;
using System.IO;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Newtonsoft.Json;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Assets.Scripts.Gameplay.UI;

public class UIUtils
{
	public static void SetRoleHead(LPhotoImage m_img_head, uint heroConfigId, WardrobeInfo wardrobe)
	{
		if (heroConfigId == 199001 || heroConfigId == 199002)
		{
			string text = "";
			int sex = 0;
			text = GetAutoHeadPath(wardrobe, "head3");
			if (string.IsNullOrEmpty(text))
			{
				text = "head3";
				sex = ((heroConfigId == 199002) ? 1 : 2);
			}
			m_img_head.UnLoadPhoto();
			m_img_head.LoadPhoto(text, sex);
		}
		else
		{
			m_img_head.UnLoadPhoto();
			m_img_head.LoadSprite(GameUtil.GetAvatarTexturePath((int)heroConfigId, 1));
		}
	}

	public static string GetAutoHeadPath(WardrobeInfo basicInfo, string avatarType)
	{
		if (basicInfo != null)
		{
			for (int i = 0; i < basicInfo.avatars.Count; i++)
			{
				AvatarPair avatarPair = basicInfo.avatars.get_Item(i);
				if (basicInfo.avatars.get_Item(i).avatarType == avatarType)
				{
					return avatarPair.avatarUrl;
				}
			}
		}
		return "";
	}

	public static LuaTable SetRoleHead(LImage m_img_head, uint heroConfigId, LuaTable photoEntity, int clothingId)
	{
		if (heroConfigId == 199001 || heroConfigId == 199002)
		{
			string text = LuaShitManager.L_PlayerStore.DoFunc<int, string>("getAvatarTexturePath", 6);
			if (!string.IsNullOrEmpty(text))
			{
				if (photoEntity == null)
				{
					photoEntity = LuaShitManager.PhotoManager.DoFunc<GameObject, string, LuaTable>("bindPhotoEntity", m_img_head.gameObject, text);
				}
				else
				{
					photoEntity.DoAction("bindGameObject", m_img_head.gameObject);
					photoEntity.DoAction("setImgName", text);
				}
			}
		}
		else
		{
			m_img_head.LoadSprite(GameUtil.GetAvatarTexturePath(clothingId, 1));
		}
		return photoEntity;
	}

	public static void SetRoleTeamHead(LPhotoImage m_img_head, uint heroConfigId, uint clothingId, string photoPath)
	{
		if (heroConfigId == 199001 || heroConfigId == 199002)
		{
			int sex = 0;
			if (string.IsNullOrEmpty(photoPath))
			{
				photoPath = "head2";
				sex = ((heroConfigId == 199002) ? 1 : 2);
			}
			m_img_head.UnLoadPhoto();
			m_img_head.LoadPhoto(photoPath, sex);
		}
		else
		{
			m_img_head.UnLoadPhoto();
			m_img_head.LoadSprite(GameUtil.GetAvatarTexturePath((int)clothingId, 1));
		}
	}

	public static string GetTeamRoleSkinPic(uint playerId, int heroConfigId, int clothingId)
	{
		TeamMatchDataBeh beh = StoreManager.GetStore<TeamMatchStore>().Beh;
		if (GameUtil.IsMainHero(heroConfigId))
		{
			if (beh.IsCreateSTeamed())
			{
				return GetClothItemPath(GetTeamMainRoleClothItemId(playerId), heroConfigId);
			}
			if (beh.IsMySelf(playerId))
			{
				return GetClothItemPath(GetSelfMainRoleClothItemId(heroConfigId), heroConfigId);
			}
		}
		if (clothingId == 0)
		{
			clothingId = heroConfigId;
		}
		return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId).avatarTexture.SafeGetDataSlient(5);
	}

	public static string GetClothItemPath(int clothingItemId, int heroConfigId)
	{
		if (clothingItemId == 0)
		{
			clothingItemId = 10001;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigId);
		List<List<string>> teamPic = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingItemId).teamPic;
		if (GameUtil.GetSexByHeroId(data.id) != EPlayerSexType.Male)
		{
			return teamPic.get_Item(1).get_Item(0);
		}
		return teamPic.get_Item(0).get_Item(0);
	}

	public static int GetSelfMainRoleClothItemId(int heroConfigId)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigId);
		int num = HeroSkinHelper.GetHeroSkinId(AzurWorld.heroMgr.GetHeroByConfigId(heroConfigId).guid, data.id);
		if (num == 0)
		{
			num = 10001;
		}
		return num;
	}

	public static int GetTeamMainRoleClothItemId(uint playerId)
	{
		TeamV2Member roleInfo = StoreManager.GetStore<TeamMatchStore>().Beh.GetRoleInfo(playerId);
		PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
		playerWardrobeData.Populate(roleInfo.data.wardrobe);
		playerWardrobeData.PopulateDecorate(roleInfo.data.clothes);
		AvatarData avatarData = new AvatarData();
		avatarData.Refresh(playerWardrobeData);
		foreach (List<int> value in avatarData.ClothesDict.Values)
		{
			foreach (int item in value)
			{
				TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(item);
				if (data != null && data.id != 0 && data.typeId == 1)
				{
					return item;
				}
			}
		}
		return 0;
	}

	public static void SetRoleTeamHead(LPhotoImage m_img_head, uint heroConfigId, WardrobeInfo wardrobe, uint clothingId = 0u, string headType = "head2")
	{
		if (clothingId == 0)
		{
			clothingId = (uint)AzurWorld.heroMgr.GetUsingClothingId(0uL, (int)heroConfigId);
		}
		string photoPath = "";
		if (heroConfigId == 199001 || heroConfigId == 199002)
		{
			photoPath = GetAutoHeadPath(wardrobe, headType);
		}
		SetRoleTeamHead(m_img_head, heroConfigId, clothingId, photoPath);
	}

	public static void Print(ProtoPoolBase rsp)
	{
	}

	public static void Print(string rsp, string flag = "")
	{
	}

	private static string _Print(ProtoPoolBase rsp, string pre = "")
	{
		using TextWriter textWriter = new StringWriter();
		using JsonTextWriter jsonWriter = new JsonTextWriter(textWriter)
		{
			Formatting = Formatting.Indented
		};
		new JsonSerializer().Serialize(jsonWriter, rsp);
		pre += "\n";
		pre += textWriter.ToString();
		return pre;
	}
}
