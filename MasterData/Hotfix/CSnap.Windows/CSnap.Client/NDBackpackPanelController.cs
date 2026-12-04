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

public class NDBackpackPanelController : APanelController
{
	private MonoNDBackpackPanelController monoData;

	private List<GameObject> _uiItemList = new List<GameObject>();

	private IMatcher matcher = CommonMatcher.AllPawnNotOBMatcher;

	protected override void OnOpen()
	{
		monoData.transBG.GetComponent<Button>().onClick.AddListener(OnBtnClickClose);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		PbConfigService service = world.GetService<PbConfigService>(EServiceType.PbConfig);
		TbItemsBase tbItemsBase = service.GetTables().TbItemsBase;
		TBIcon tBIcon = service.GetTables().TBIcon;
		Entity entity = world.GetEntity(world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId);
		PlayerPropertyAvartarComponent component = entity.GetComponent<PlayerPropertyAvartarComponent, Game>();
		VersionList<ItemData> itemsBag = entity.GetComponent<ItemsBagComponent, Game>().ItemsBag;
		for (int i = 0; i < itemsBag.Count; i++)
		{
			string spritePath = string.Empty;
			uint itemId = itemsBag.get_Item(i)._itemId;
			ItemsBase itemsBase = tbItemsBase.Get((int)itemId);
			if (itemsBase != null)
			{
				spritePath = tBIcon.Get(itemsBase.Icon)?.SpritePath;
			}
			InstantItem(monoData.contentItemListPerson, spritePath, itemsBase.Name);
		}
		List<ItemData> list = new List<ItemData>();
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		foreach (Entity entity2 in entities)
		{
			PlayerPropertyAvartarComponent component2 = entity2.GetComponent<PlayerPropertyAvartarComponent, Game>();
			if (component.GroupId != component2.GroupId)
			{
				continue;
			}
			foreach (ItemData item in entity2.GetComponent<ItemsBagComponent, Game>().ItemsBag)
			{
				ItemsBase itemsBase2 = tbItemsBase.Get((int)item._itemId);
				if (itemsBase2 != null && itemsBase2.Type == 107)
				{
					list.Add(item);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			string spritePath2 = string.Empty;
			uint itemId2 = list.get_Item(k)._itemId;
			ItemsBase itemsBase3 = tbItemsBase.Get((int)itemId2);
			if (itemsBase3 != null)
			{
				spritePath2 = tBIcon.Get(itemsBase3.Icon)?.SpritePath;
			}
			InstantItem(monoData.contentItemListTeam, spritePath2, itemsBase3.Name);
		}
	}

	protected override void OnClose()
	{
		monoData.transBG.GetComponent<Button>().onClick.RemoveAllListeners();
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

	private void InstantItem(Transform root, string spritePath, int itemName)
	{
		Transform transform = Object.Instantiate(monoData.transItem, root);
		transform.Find("#img_icon").GetComponent<Image>().sprite = AssetFacade4Battle.LoadSprite(spritePath);
		transform.gameObject.SetActive(value: true);
		transform.Find("txt_name").GetComponent<UITextMeshPro>().SetText((ulong)itemName);
		_uiItemList.Add(transform.gameObject);
	}

	protected void OnBtnClickClose()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNDBackpackPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
