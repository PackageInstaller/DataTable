using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleFetterPreviewUIController : UIControllerBase
{
	private List<ConfigDataGuildBattleFetterInfo> m_fetterInfoList = new List<ConfigDataGuildBattleFetterInfo>();

	public GameObjectPool<GuildBattleFetterPreviewItemUIController> m_itemPool = new GameObjectPool<GuildBattleFetterPreviewItemUIController>();

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<GuildBattleFetterPreviewItemUIController>(m_item);
	}

	public void Init()
	{
		m_itemPool.Setup(m_item, m_itemRoot);
		m_item.SetActiveSafely(p2: false);
	}

	public void UpdateItem(List<int> p1)
	{
		List<int> fetterIdList = GuildBattleUtil.GetFetterIdList(p1);
		Dictionary<GuildBattleFetterAttrType, ConfigDataGuildBattleFetterInfo> dictionary = new Dictionary<GuildBattleFetterAttrType, ConfigDataGuildBattleFetterInfo>();
		foreach (int item in fetterIdList)
		{
			ConfigDataGuildBattleFetterInfo configDataGuildBattleFetterInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleFetterInfo(item);
			if (!dictionary.ContainsKey(configDataGuildBattleFetterInfo.FetterAttrType))
			{
				dictionary.set_Item(configDataGuildBattleFetterInfo.FetterAttrType, configDataGuildBattleFetterInfo);
			}
			else if (dictionary.get_Item(configDataGuildBattleFetterInfo.FetterAttrType).UnlockActorCount < configDataGuildBattleFetterInfo.UnlockActorCount)
			{
				dictionary.set_Item(configDataGuildBattleFetterInfo.FetterAttrType, configDataGuildBattleFetterInfo);
			}
		}
		m_fetterInfoList.Clear();
		m_fetterInfoList.AddRange(dictionary.Values);
		m_fetterInfoList.Sort((ConfigDataGuildBattleFetterInfo configDataGuildBattleFetterInfo2, ConfigDataGuildBattleFetterInfo configDataGuildBattleFetterInfo3) => configDataGuildBattleFetterInfo2.ID - configDataGuildBattleFetterInfo3.ID);
		RefreshItemList();
	}

	private void RefreshItemList()
	{
		ShowOrHideItem(m_fetterInfoList.Count > 0);
		m_itemPool.Deactive();
		for (int i = 0; i < m_fetterInfoList.Count; i++)
		{
			bool p = false;
			GuildBattleFetterPreviewItemUIController guildBattleFetterPreviewItemUIController = m_itemPool.Allocate(out p);
			if (p)
			{
				guildBattleFetterPreviewItemUIController.Init();
			}
			guildBattleFetterPreviewItemUIController.UpdateItem(m_fetterInfoList.get_Item(i));
		}
	}

	public void ShowOrHideItem(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}
}
