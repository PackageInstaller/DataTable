using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace GameProject.Script.Runtime.UI.Result;

public class BattleResultCloudGalleryRecActorUIController : BattleResultProcessUIController
{
	public List<BattleResultCloudGalleryRecActorItemUI> m_actorItemList = new List<BattleResultCloudGalleryRecActorItemUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./HeroGroup/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem1;

	[AutoBind("./HeroGroup/HeroItem (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem2;

	[AutoBind("./HeroGroup/HeroItem (2)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem3;

	[AutoBind("./HeroGroup/HeroItem (3)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleResultCloudGalleryRecActorItemUI>(m_heroItem1));
		m_actorItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleResultCloudGalleryRecActorItemUI>(m_heroItem2));
		m_actorItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleResultCloudGalleryRecActorItemUI>(m_heroItem3));
		m_actorItemList.Add(GameObjectUtility.AddControllerToGameObject<BattleResultCloudGalleryRecActorItemUI>(m_heroItem4));
	}

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		CloudGalleryBattleFinishAck cloudGalleryBattleFinishAck = _1.m_cloudGalleryBattleFinishAck;
		int entryIdByDifficultyId = CloudGalleryHelper.GetEntryIdByDifficultyId(cloudGalleryBattleFinishAck.DifficultyId);
		ConfigDataCloudGalleryEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(entryIdByDifficultyId);
		if (entryConfig == null)
		{
			return;
		}
		List<int> list = cloudGalleryBattleFinishAck.CompleteCharIdList.Where((int item) => entryConfig.ScoreUpCharacterIdList.Contains(item)).ToList();
		for (int num = 0; num < 4; num++)
		{
			if (num < list.Count)
			{
				Debug.Log("i:" + num);
				m_actorItemList.get_Item(num).RefreshUI(list.get_Item(num), entryConfig.ScoreUpCharacterAddition);
			}
			else
			{
				m_actorItemList.get_Item(num).RefreshUI(0, 0);
			}
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}
}
