using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleNestCoopStatistics : UIModule
{
	private string IMG_HEAD = "img_playerAvatar";

	private string TXT_NAME = "txt_Name";

	private string LIST_STATISTICS = "kiboStatisticsList";

	private LImage imgHead;

	private LTextMeshProUGUI txtName;

	private LList listStatistics;

	private TableComponent<CellPlayerPetStatistics> tableListStatistics;

	private List<PetStatisticsData> data;

	private ulong playerId;

	private string playerName;

	private int npcId;

	private Texture2D texCache;

	private bool m_isDestroy;

	private void BindComponents()
	{
		imgHead = bind.GetComponent<LImage>(IMG_HEAD);
		txtName = bind.GetComponent<LTextMeshProUGUI>(TXT_NAME);
		listStatistics = bind.GetComponent<LList>(LIST_STATISTICS);
		tableListStatistics = AddComponent<TableComponent<CellPlayerPetStatistics>>();
	}

	public override void Created()
	{
		BindComponents();
		m_isDestroy = false;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		listStatistics.onAddHandler = null;
	}

	public void InitPlayerData(ulong playerId, string name, List<PetStatisticsData> allData)
	{
		if (playerId != 0L)
		{
			data = allData;
			this.playerId = playerId;
			playerName = name;
			InitPlayerInfo();
			InitList();
		}
	}

	public void InitNpcData(ulong npcGuid, List<PetStatisticsData> allData)
	{
		if (npcGuid != 0L)
		{
			npcId = AzurWorld.KiboDuelSystemMgr.GetNestNpcIdByGuid(npcGuid);
			if (npcId == 0)
			{
				MJLog.LogError("统计面板获取不到 npcGuid{0}对应的npcId", npcGuid, ELogModule.NestCoop);
				return;
			}
			data = allData;
			InitNpcInfo();
			InitList();
		}
	}

	private void InitPlayerInfo()
	{
		int heroConfigIdByPlayerId = StoreManager.GetStore<KiBoDuelStore>().GetHeroConfigIdByPlayerId(playerId);
		int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
		if (heroConfigIdByPlayerId == num || heroConfigIdByPlayerId == num2)
		{
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 3, (Texture2D tex) =>
			{
				if (!(tex == null))
				{
					if (m_isDestroy || imgHead == null)
					{
						PhotoManager.ReleaseTexture(tex);
					}
					else
					{
						if (texCache != null && texCache != tex)
						{
							PhotoManager.ReleaseTexture(texCache);
						}
						texCache = tex;
						Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
						imgHead.sprite = sprite;
					}
				}
			}, heroConfigIdByPlayerId);
		}
		else
		{
			string path = $"UI/Texture/HeroL/tex_icon_hero_l_{heroConfigIdByPlayerId}.png";
			imgHead.LoadSprite(path, isAtlas: false);
		}
		txtName.text = playerName;
	}

	private void InitNpcInfo()
	{
		TDNestcoopNpc value = TDBaseTable<TDNestcoopNpcTable, TDNestcoopNpc, int>.GetData(npcId);
		if (value != null)
		{
			int heroID = value.heroID;
			TDHero tDHero = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroID);
			string path = $"UI/Texture/HeroL/tex_icon_hero_l_{heroID}.png";
			imgHead.LoadSprite(path, isAtlas: false);
			txtName.text = tDHero.name.value;
		}
	}

	private void InitList()
	{
		listStatistics.totalCount = data.Count;
		LList lList = listStatistics;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddItem));
		listStatistics.ReloadData();
	}

	private void OnAddItem(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < data.Count)
		{
			PetStatisticsData petStatisticsData = data.get_Item(index);
			tableListStatistics.Spawn(go, index).SetData(petStatisticsData);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
		if (texCache != null)
		{
			PhotoManager.ReleaseTexture(texCache);
			texCache = null;
		}
		m_isDestroy = true;
	}
}
