using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class TeamCollectionPanelController : APanelController
{
	private MonoTeamCollectionPanelController monoData;

	private IMatcher matcher = CommonMatcher.AllPawnNotOBMatcher;

	private List<GameObject> _uiItemList = new List<GameObject>();

	protected override void OnOpen()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		PbConfigService service = world.GetService<PbConfigService>(EServiceType.PbConfig);
		TbItemsBase tbItemsBase = service.GetTables().TbItemsBase;
		TBIcon tBIcon = service.GetTables().TBIcon;
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		List<Dictionary<int, int>> list = new List<Dictionary<int, int>>();
		for (int i = 0; i < singletonComponent.TeamNum; i++)
		{
			list.Add(new Dictionary<int, int>());
		}
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		foreach (Entity obj in entities)
		{
			PlayerPropertyAvartarComponent component = obj.GetComponent<PlayerPropertyAvartarComponent, Game>();
			Dictionary<int, int> dictionary = list.get_Item((int)(component.GroupId - 1));
			foreach (ItemData item in obj.GetComponent<ItemsBagComponent, Game>().ItemsBag)
			{
				ItemsBase itemsBase = tbItemsBase.Get((int)item._itemId);
				if (itemsBase != null && itemsBase.Type == 107)
				{
					if (!dictionary.ContainsKey(itemsBase.Id))
					{
						dictionary.Add(itemsBase.Id, item._num);
					}
					else
					{
						dictionary.get_Item(itemsBase.Id) += item._num;
					}
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			Transform root = InstantItemTeam(monoData.transTeamList, k + 1);
			foreach (KeyValuePair<int, int> item2 in list.get_Item(k))
			{
				string empty = string.Empty;
				int key = item2.Key;
				ItemsBase itemsBase2 = tbItemsBase.Get(key);
				if (itemsBase2 != null)
				{
					empty = tBIcon.Get(itemsBase2.Icon)?.SpritePath;
					InstantItemIcon(root, empty, itemsBase2.Name);
				}
			}
		}
	}

	protected override void OnClose()
	{
		foreach (GameObject uiItem in _uiItemList)
		{
			Object.Destroy(uiItem);
		}
		_uiItemList.Clear();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private Transform InstantItemTeam(Transform root, int index)
	{
		Transform transform = Object.Instantiate(monoData.transItemTeam, root);
		transform.Find("txt_name").GetComponent<UITextMeshPro>().text = "Team " + index;
		transform.gameObject.SetActive(value: true);
		_uiItemList.Add(transform.gameObject);
		return transform.Find("trans_itemList");
	}

	private void InstantItemIcon(Transform root, string spritePath, int itemName)
	{
		Transform transform = Object.Instantiate(monoData.transItemIcon, root);
		transform.Find("Icon").GetComponent<Image>().sprite = AssetFacade4Battle.LoadSprite(spritePath);
		transform.Find("name").GetComponent<UITextMeshPro>().SetText((ulong)itemName);
		transform.gameObject.SetActive(value: true);
		_uiItemList.Add(transform.gameObject);
	}

	private void OnBtnCloseClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("TeamCollectionPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeamCollectionPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
