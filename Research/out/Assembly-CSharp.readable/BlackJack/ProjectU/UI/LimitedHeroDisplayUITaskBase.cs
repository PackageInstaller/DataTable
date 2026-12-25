using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public abstract class LimitedHeroDisplayUITaskBase(string p1) : UITask(p1)
{
	protected LimitedHeroDisplayUIControllerBase m_mainUICtrl;

	protected List<ConfigDataCharacterInfo> m_limitedActors = new List<ConfigDataCharacterInfo>();

	protected List<ConfigDataCharacterInfo> m_youChengActors = new List<ConfigDataCharacterInfo>();

	protected List<ConfigDataCharacterInfo> m_ownedActors = new List<ConfigDataCharacterInfo>();

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "RiftReviewLimitedHeroDisplayUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TheShadowPrefab_ABS/TheShadowDefiningHeroUIPrefab.prefab"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "RiftReviewLimitedHeroDisplayUIController",
			m_attachLayerName = "RiftReviewLimitedHeroDisplayUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LimitedHeroDisplayUIControllerBase")
		}
	};

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as LimitedHeroDisplayUIControllerBase;
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_limitedActors.Clear();
		m_youChengActors.Clear();
		m_ownedActors.Clear();
		foreach (CharacterInfo item in m_playerContext.GamePlayer._0024UnD())
		{
			m_ownedActors.Add(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item.CharId));
		}
		InitializeLimitedHeroInfo();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (ConfigDataCharacterInfo limitedActor in m_limitedActors)
		{
			list.Add(limitedActor.GetCharacterCircleHeadIconPath());
		}
		foreach (ConfigDataCharacterInfo youChengActor in m_youChengActors)
		{
			list.Add(youChengActor.GetCharacterCircleHeadIconPath());
		}
		int length = Enum.GetValues(typeof(Rarity)).Length;
		for (int i = 0; i < length; i++)
		{
			if (i != 5)
			{
				list.Add(ConfigDataLoader.Instance.GetConfigDataRarityInfo(i).HeroCircleBg);
			}
		}
		return list;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_youChengActors, m_limitedActors, m_ownedActors);
	}

	protected abstract void InitializeLimitedHeroInfo();

	protected void OnCloseButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
