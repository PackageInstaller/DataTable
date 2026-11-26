using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugFormationPanel : MonoBehaviour
{
	private const string tableFile = "Config/Table/Battle/soldier.bytes";

	private const string weaponFile = "Config/Table/Battle/weapon.bytes";

	public Transform scrollViewContent;

	public DebugFormationTroopItem item;

	public Dictionary<int, DebugFormationTroopItem> items = new Dictionary<int, DebugFormationTroopItem>();

	public Weapon weaponTable;

	public GameObject editPage;

	public List<DebugFormationHeroItem> heroItems;

	private AssetOperation m_weaponOperation;

	private AssetOperation m_tableOperation;

	public static int currentSelectTroop = 0;

	public static string currentSelectTroopName = string.Empty;

	private void Start()
	{
	}

	public void Init()
	{
		m_weaponOperation = AssetManager.Instance.LoadAssetSync<TextAsset>("Config/Table/Battle/weapon.bytes", EAssetOperationModule.UI);
		byte[] bytes = m_weaponOperation.GetAsset<TextAsset>().bytes;
		weaponTable = BinaryUtility.Deserialize(bytes) as Weapon;
		weaponTable.Init();
		m_tableOperation = AssetManager.Instance.LoadAssetSync<TextAsset>("Config/Table/Battle/soldier.bytes", EAssetOperationModule.UI);
		Soldier soldier = BinaryUtility.Deserialize(m_tableOperation.GetAsset<TextAsset>().bytes) as Soldier;
		soldier.Init();
		if (items.Count > 0)
		{
			foreach (KeyValuePair<int, DebugFormationTroopItem> item in items)
			{
				Object.Destroy(item.Value.gameObject);
			}
		}
		items.Clear();
		foreach (int key in soldier.GetKeyList())
		{
			TSoldier troop = soldier[key];
			DebugFormationTroopItem it = Object.Instantiate(this.item, scrollViewContent);
			it.gameObject.SetActive(value: true);
			it.name.text = troop.name.value;
			it.troopId = troop.id;
			it.dragButton.onDragBegin.RemoveAllListeners();
			it.dragButton.onDrag.AddListener((Vector2 pos) =>
			{
				RectTransform dragRectForm = it.dragButton.GetDragRectForm();
				dragRectForm.SetParent(transform);
				dragRectForm.gameObject.GetComponent<LImage>().raycastTarget = false;
				currentSelectTroop = troop.id;
				currentSelectTroopName = troop.name.value;
			});
			it.dragButton.onDragEnd.RemoveAllListeners();
			it.dragButton.onDragEnd.AddListener((Vector2 pos) =>
			{
				currentSelectTroop = 0;
				currentSelectTroopName = string.Empty;
			});
		}
		foreach (DebugFormationHeroItem heroItem in heroItems)
		{
			heroItem.Init(weaponTable);
		}
	}

	public void OnOpenClick()
	{
		editPage.SetActive(!editPage.activeSelf);
	}

	public MyDictionary<int, InjectData.PlayerFormationData> GetFormationData()
	{
		MyDictionary<int, InjectData.PlayerFormationData> myDictionary = new MyDictionary<int, InjectData.PlayerFormationData>();
		InjectData.PlayerFormationData playerFormationData = new InjectData.PlayerFormationData();
		playerFormationData.playerIndex = 0;
		playerFormationData.isMaster = true;
		playerFormationData.index = 1;
		playerFormationData.championFormationDatas = new MyDictionary<int, InjectData.ChampionFormationData>();
		myDictionary.Add(0, playerFormationData);
		for (int i = 0; i < heroItems.Count; i++)
		{
			InjectData.ChampionFormationData playerFormationData2 = heroItems.get_Item(i).GetPlayerFormationData();
			if (playerFormationData2 != null)
			{
				playerFormationData.championFormationDatas.Add(playerFormationData2.championId, playerFormationData2);
			}
		}
		if (playerFormationData.championFormationDatas.Count <= 0)
		{
			return null;
		}
		return myDictionary;
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		m_weaponOperation.Dispose();
		m_tableOperation.Dispose();
	}
}
