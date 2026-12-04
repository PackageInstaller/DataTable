using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SkinModule : Singleton<SkinModule>, CNetSkin, INetClientModule
{
	private SkinModuleData skin => GameDataCenter.PlayerData?.skin;

	public static CNetSkin NetCore => Singleton<SkinModule>.Instance;

	private SkinModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.skin = new SkinModuleData(playerPOD.kanban, playerPOD.skins, playerPOD.unlockedAccessory);
	}

	public void ClearModule()
	{
		skin.Clear();
	}

	public void GetAllOwnerSkins(List<SkinData> outSkins)
	{
		outSkins.Clear();
		Dictionary<int, SkinData> skins = skin.skins;
		outSkins.AddRange(skins.Values);
		foreach (HeroData value in GameDataCenter.PlayerData.hero.dicCidHero.Values)
		{
			if (value.isGeted)
			{
				outSkins.Add(value.cacheDefaultSkin);
			}
		}
	}

	ISession CNetSkin.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetSkin.SC_notifyUpdateSkin(ISession session, int type, SkinPOD skin)
	{
		SkinData skinData = this.skin.UpdateSKin(skin, type);
		if (skinData != null)
		{
			MsgDispatcher.Broadcast(MsgEventType.SkinUpdate, skinData);
		}
	}

	public void AddAccessory(int accessoryId)
	{
		skin.AddAccessory(accessoryId);
	}

	public int GetSkinIdByGender(int skinId)
	{
		if (GameDataCenter.PlayerData.gender == RoleGender.Male)
		{
			CfgSkin cfgSkin = TableCenter.skin.Get(skinId);
			if (cfgSkin.MaleSkin > 0)
			{
				return cfgSkin.MaleSkin;
			}
		}
		return skinId;
	}

	public List<int> GetAllAccessory()
	{
		return skin.accessories;
	}

	public HeroData GetAccessoryUsed(int cid)
	{
		List<HeroData> list = ListPool<HeroData>.Get();
		try
		{
			Singleton<HeroModule>.Instance.GetHeros(HeroClassType.None, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).accessories.Contains(cid))
				{
					return list.get_Item(i);
				}
			}
			return null;
		}
		finally
		{
			ListPool<HeroData>.Put(list);
		}
	}
}
