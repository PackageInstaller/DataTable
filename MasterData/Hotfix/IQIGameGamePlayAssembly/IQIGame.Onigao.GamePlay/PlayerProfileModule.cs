using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class PlayerProfileModule : Singleton<PlayerProfileModule>
{
	public const int showHeroPosCount = 3;

	public const int ShowDefaultProfileCardTheme = 1001;

	private PlayerProfileModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.currProfileCardTheme = playerPOD.currProfileCardTheme;
		GameDataCenter.PlayerData.unlockProfileCardThemes = playerPOD.unlockProfileCardThemes ?? new List<int>();
		GameDataCenter.PlayerData.profileShowHeroes = playerPOD.profileShowHeroes ?? new Dictionary<int, int>();
		GameDataCenter.PlayerData.worldBossHighRankType = playerPOD.worldBossHighRankType;
		GameDataCenter.PlayerData.worldBossHighRank = playerPOD.worldBossHighRank;
		AddListeners();
	}

	private void AddListeners()
	{
	}

	private void RemoveListeners()
	{
	}

	public int GetCurrentProfileCardTheme()
	{
		if (GameDataCenter.PlayerData.currProfileCardTheme <= 0)
		{
			return 1001;
		}
		return GameDataCenter.PlayerData.currProfileCardTheme;
	}

	public bool CheckProfileCardThemeIsUnlock(int cardCid)
	{
		if (!TableCenter.playerProfileCard.Get(cardCid).IsLock)
		{
			return true;
		}
		return GameDataCenter.PlayerData.unlockProfileCardThemes.IndexOf(cardCid) != -1;
	}

	public void UpdateCurrentProfileCardTheme(int profileCardID)
	{
		GameDataCenter.PlayerData.currProfileCardTheme = profileCardID;
	}

	public void UpdateProfileShowHeroes(Dictionary<int, int> profileHeros)
	{
		foreach (KeyValuePair<int, int> profileHero in profileHeros)
		{
			GameDataCenter.PlayerData.profileShowHeroes.set_Item(profileHero.Key, profileHero.Value);
		}
	}

	public void AddUnlockProfileCardThemes(int cid)
	{
		List<int> unlockProfileCardThemes = GameDataCenter.PlayerData.unlockProfileCardThemes;
		if (!unlockProfileCardThemes.Contains(cid))
		{
			unlockProfileCardThemes.Add(cid);
			MsgDispatcher.Broadcast(MsgEventType.UnlockProfileCardThemesChanged, cid);
		}
	}

	public void UpdateWorldBossHighestRank(int type, int value)
	{
		GameDataCenter.PlayerData.worldBossHighRankType = type;
		GameDataCenter.PlayerData.worldBossHighRank = value;
	}

	public async UniTask ViewPlayerProfile(string targetServerId, long targetPid, SChatPOD chatPod = null)
	{
		CNetPlayer.GetPlayerProfileResultData getPlayerProfileResultData = await PlayerModule.NetCore.CS_getPlayerProfile(targetServerId, targetPid);
		if (getPlayerProfileResultData.IsSuccess)
		{
			UD_PlayerProfileCardDisplay data = UD_PlayerProfileCardDisplay.Create(getPlayerProfileResultData.playerShow, chatPod);
			ManagerCenter.UI.ShowWindow<UIPlayerProfileCardDisplay>(data);
		}
	}

	public void ClearModule()
	{
		RemoveListeners();
	}
}
