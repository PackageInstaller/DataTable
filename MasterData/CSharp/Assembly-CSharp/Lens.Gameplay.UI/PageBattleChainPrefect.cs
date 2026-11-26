using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.TeamMatch.Material;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageBattleChainPrefect")]
public class PageBattleChainPrefect : Page
{
	protected class Const
	{
		public static string img_heroIcon1 = "img_heroIcon1";

		public static string img_heroIcon2 = "img_heroIcon2";

		public static string img_heroIcon3 = "img_heroIcon3";

		public static string img_lhero = "img_lhero";

		public static string img_mhero = "img_mhero";

		public static string img_rhero = "img_rhero";
	}

	private const int AVATAR_TEXTURE_INDEX = 5;

	private const string CLOSE_TIMER = "PageBattleChainPrefectClose";

	private const float CLOSE_DELAY = 2f;

	private TimerComponent _timer;

	private List<MonsterData.BreakCombinePlayerInfo> _heroIds;

	private CancellationTokenSource _avatarCts;

	private CancellationTokenSource _preloadAvatarCts;

	private readonly HashSet<int> _preloadAvatarRequested = new HashSet<int>();

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_preloadAvatarCts = new CancellationTokenSource();
		PreloadHeroIcons();
	}

	public override void OnOpen()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_Chain_Muster_3People");
		PreloadHeroIcons();
		_heroIds = (options as CommonUIOptions<List<MonsterData.BreakCombinePlayerInfo>>)?.value1;
		_avatarCts = new CancellationTokenSource();
		RefreshHeroIcons();
		_timer.AddTimerOnce("PageBattleChainPrefectClose", OnCloseTimer, 2f);
	}

	public override void OnClose()
	{
		_timer.RemoveTimer("PageBattleChainPrefectClose");
		_avatarCts?.Cancel();
		_avatarCts?.Dispose();
		_avatarCts = null;
		_heroIds = null;
		base.OnClose();
	}

	public override void Destroy()
	{
		_preloadAvatarCts?.Cancel();
		_preloadAvatarCts?.Dispose();
		_preloadAvatarCts = null;
		_preloadAvatarRequested.Clear();
		base.Destroy();
	}

	private void PreloadHeroIcons()
	{
		ITeamMatchBattleAdapter teamMatchBattleAdapter = AzurWorld.MultipleDungeonMgr?.CurBattleAdapter;
		if (teamMatchBattleAdapter == null)
		{
			return;
		}
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			teamMatchBattleAdapter.GetDataList(value);
			foreach (MultTeamNumData item in value)
			{
				if (item == null)
				{
					continue;
				}
				int playerId = item.PlayerId;
				if (playerId != 0 && _preloadAvatarRequested.Add(playerId) && item.TryGetHeroById(item.MainHeroPos, out var data))
				{
					int heroId = data.HeroId;
					if ((heroId == num || heroId == num2) && data.ClothingId > 0)
					{
						AzurWorld.avatarMgr.GetOtherData(playerId, (AvatarData avatarData) =>
						{
						}, _preloadAvatarCts.Token);
					}
				}
			}
		}
	}

	private void OnCloseTimer(float deltaTime)
	{
		UIManager.Close(name);
	}

	private void RefreshHeroIcons()
	{
		SetHeroIcon(Const.img_lhero, Const.img_heroIcon1, _heroIds, 0);
		SetHeroIcon(Const.img_mhero, Const.img_heroIcon2, _heroIds, 1);
		SetHeroIcon(Const.img_rhero, Const.img_heroIcon3, _heroIds, 2);
	}

	protected List<List<float>> PosList(bool isMale, int clothItemId)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothItemId);
		if (isMale)
		{
			return Singleton<TableMgr>.Instance.GetListListFloat(data.comboPicPos2VStr);
		}
		return Singleton<TableMgr>.Instance.GetListListFloat(data.comboPicPos4VStr);
	}

	private void SetHeroIcon(string imgKey, string bgImgKey, List<MonsterData.BreakCombinePlayerInfo> heroIds, int index)
	{
		if (heroIds == null || index >= heroIds.Count || heroIds.get_Item(index).heroId == 0)
		{
			return;
		}
		MultTeamNumData teamDataInPlayerId = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId((uint)heroIds.get_Item(index).playerUuid);
		if (teamDataInPlayerId != null)
		{
			int heroId = (int)heroIds.get_Item(index).heroId;
			if (!teamDataInPlayerId.TryGetHeroById(heroId, out var data))
			{
				return;
			}
			if (data.ClothingId > 0)
			{
				int mainHeroIdMale = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
				int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
				if (heroId == mainHeroIdMale || heroId == num)
				{
					AzurWorld.avatarMgr.GetOtherData((uint)heroIds.get_Item(index).playerUuid, (AvatarData avatarData) =>
					{
						if (avatarData != null)
						{
							string teamPic = avatarData.GetTeamPic();
							if (!string.IsNullOrEmpty(teamPic))
							{
								List<float> list4 = PosList(heroId == mainHeroIdMale, avatarData.GetClothId()).get_Item(index);
								bind.Get<LImage>(bgImgKey).rectTransform.anchoredPosition = new Vector3(list4.get_Item(0), list4.get_Item(1));
								bind.Get<LImage>(bgImgKey).rectTransform.localScale = new Vector3(list4.get_Item(2), list4.get_Item(2), list4.get_Item(2));
								bind.SetString(bgImgKey, teamPic);
								bind.SetString(imgKey, teamPic);
							}
						}
					}, _avatarCts.Token);
				}
				else
				{
					TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.ClothingId);
					if (!(data2 == null) && data2.avatarTexture.Length > 5)
					{
						List<float> list = Singleton<TableMgr>.Instance.GetListListFloat(data2.comboPicPos2VStr).get_Item(index);
						bind.Get<LImage>(bgImgKey).rectTransform.anchoredPosition = new Vector3(list.get_Item(0), list.get_Item(1));
						bind.Get<LImage>(bgImgKey).rectTransform.localScale = new Vector3(list.get_Item(2), list.get_Item(2), list.get_Item(2));
						bind.Get<LImage>(bgImgKey).LoadSprite(data2.avatarTexture[5], isAtlas: false, ELImageLoadType.ForceSync);
						bind.Get<LImage>(imgKey).LoadSprite(data2.avatarTexture[5], isAtlas: false, ELImageLoadType.ForceSync);
					}
				}
			}
			else
			{
				TDHeroClothing data3 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(heroId);
				if (!(data3 == null) && data3.avatarTexture.Length > 5)
				{
					List<float> list2 = Singleton<TableMgr>.Instance.GetListListFloat(data3.comboPicPos2VStr).get_Item(index);
					bind.Get<LImage>(bgImgKey).rectTransform.anchoredPosition = new Vector3(list2.get_Item(0), list2.get_Item(1));
					bind.Get<LImage>(bgImgKey).rectTransform.localScale = new Vector3(list2.get_Item(2), list2.get_Item(2), list2.get_Item(2));
					bind.Get<LImage>(bgImgKey).LoadSprite(data3.avatarTexture[5], isAtlas: false, ELImageLoadType.ForceSync);
					bind.Get<LImage>(imgKey).LoadSprite(data3.avatarTexture[5], isAtlas: false, ELImageLoadType.ForceSync);
				}
			}
		}
		else
		{
			TDHeroClothing data4 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData((int)heroIds.get_Item(index).heroId);
			if (!(data4 == null) && data4.avatarTexture.Length > 5)
			{
				List<float> list3 = Singleton<TableMgr>.Instance.GetListListFloat(data4.comboPicPos2VStr).get_Item(index);
				bind.Get<LImage>(bgImgKey).rectTransform.anchoredPosition = new Vector3(list3.get_Item(0), list3.get_Item(1));
				bind.Get<LImage>(bgImgKey).rectTransform.localScale = new Vector3(list3.get_Item(2), list3.get_Item(2), list3.get_Item(2));
				bind.Get<LImage>(bgImgKey).LoadSprite(data4.avatarTexture[5], isAtlas: false, ELImageLoadType.ForceSync);
				bind.Get<LImage>(imgKey).LoadSprite(data4.avatarTexture[5], isAtlas: false, ELImageLoadType.ForceSync);
			}
		}
	}
}
