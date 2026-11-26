using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("PageMultiMvp")]
public class PageMultiMvp : Page
{
	private LTextMeshProUGUI m_TxtName;

	private LTextMeshProUGUI m_TxtHeroName;

	private ModuleHeroShow m_ModuleHeroShow;

	private ModuleHeroShow m_ModuleHeroShow2;

	private ModuleHeroShow m_ModuleHeroShow3;

	private TimerComponent m_TimerComponent;

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public override void Created()
	{
		InitStaticUI();
		m_TimerComponent = AddComponent<TimerComponent>();
		m_TimerComponent.AddTimer("timer_mvp", (float t) =>
		{
			UIManager.Open("PageMultiSettlement");
			UIManager.Close("PageMultiMvp");
		}, 2f);
	}

	public override void OnOpen()
	{
		ulong mvp = m_MultiTeamStore.GetMvp();
		ActorLoadSpec actorLoadSpec = new ActorLoadSpec
		{
			AssetType = EAssetType.Actor,
			HeroConfigId = 199001,
			Sex = 1
		};
		if (m_MultiTeamStore.TryGetTeamData((int)mvp, out var data))
		{
			m_TxtName.text = data.PlayerName;
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.MainHeroPos);
			m_TxtHeroName.text = data2.name.ToString();
			HeroShowData data3 = new HeroShowData
			{
				Id = data.MainHeroPos,
				PlayerId = (long)mvp
			};
			if (data.TryGetHeroById(data.MainHeroPos, out var data4))
			{
				data3.ClothingId = ((data4.ClothingId != 0) ? data4.ClothingId : data.MainHeroPos);
			}
			data3.PosName = "Mvp";
			m_ModuleHeroShow.InitData(data3);
		}
		List<MultTeamNumData> dataList = null;
		m_MultiTeamStore.GetAllTeamData(ref dataList);
		bool flag = false;
		foreach (MultTeamNumData item in dataList)
		{
			if ((int)mvp != item.PlayerId)
			{
				HeroShowData data5 = new HeroShowData
				{
					Id = item.MainHeroPos,
					PlayerId = item.PlayerId,
					PosName = "nonMvp"
				};
				if (data.TryGetHeroById(data.MainHeroPos, out var data6))
				{
					data5.ClothingId = ((data6.ClothingId != 0) ? data6.ClothingId : data.MainHeroPos);
				}
				if (flag)
				{
					m_ModuleHeroShow3.InitData(data5);
					break;
				}
				m_ModuleHeroShow2.InitData(data5);
				flag = true;
			}
		}
		TimelineModule module = AddModule<TimelineModule>(this);
		module.InitTimeline(new InitLoadParams
		{
			TimelinePath = "Timeline/UI/Hero/101004",
			StateConfigPath = "UI/Hero/timeline_hero_stateMachine.asset",
			InitState = "Face",
			ScenePath = "Assets/.../scene_prefab",
			MainActor = new ActorLoadSpec
			{
				AssetType = EAssetType.Actor,
				HeroConfigId = 199001,
				Sex = 1
			}
		}, () =>
		{
			module.Play("Default");
		});
	}

	public override void OnClose()
	{
		m_TimerComponent.RemoveTimer("timer_mvp");
		OnCloseCallback();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void InitStaticUI()
	{
		m_TxtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_TxtHeroName = bind.GetComponent<LTextMeshProUGUI>("txt_heroname");
		m_ModuleHeroShow = AddModule<ModuleHeroShow, GameObject>(this, bind.GetComponent<RectTransform>("moduleHeroShow")?.gameObject);
		m_ModuleHeroShow2 = AddModule<ModuleHeroShow, GameObject>(this, bind.GetComponent<RectTransform>("moduleHeroShow2")?.gameObject);
		m_ModuleHeroShow3 = AddModule<ModuleHeroShow, GameObject>(this, bind.GetComponent<RectTransform>("moduleHeroShow3")?.gameObject);
		if (m_TxtName == null)
		{
			MJLog.LogError("Failed to initialize m_TxtName elements for PageMultiMvp");
		}
		if (m_TxtHeroName == null)
		{
			MJLog.LogError("Failed to initialize m_TxtHeroName elements for PageMultiMvp");
		}
		if (m_ModuleHeroShow == null)
		{
			MJLog.LogError("Failed to initialize m_ModuleHeroShow elements for PageMultiMvp");
		}
		if (m_ModuleHeroShow2 == null)
		{
			MJLog.LogError("Failed to initialize m_ModuleHeroShow2 elements for PageMultiMvp");
		}
		if (m_ModuleHeroShow3 == null)
		{
			MJLog.LogError("Failed to initialize m_ModuleHeroShow3 elements for PageMultiMvp");
		}
	}
}
