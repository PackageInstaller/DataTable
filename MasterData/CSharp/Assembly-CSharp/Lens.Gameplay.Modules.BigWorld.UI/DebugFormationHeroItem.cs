using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugFormationHeroItem : MonoBehaviour
{
	private const string tableFile = "Config/Table/Battle/hero.bytes";

	private const string petTableFile = "Config/Table/Battle/pet.bytes";

	public LDropDown weaponList;

	public LDropDown heroList;

	[FormerlySerializedAs("posList")]
	public LDropDown petList;

	public Transform dropNode;

	public DebugFormationDropItem troop1;

	public DebugFormationDropItem troop2;

	public int heroId;

	private AssetOperation m_petOperation;

	private AssetOperation m_tableOperation;

	private void Start()
	{
	}

	public void Init(Weapon weapon)
	{
		m_petOperation = AssetManager.Instance.LoadAssetSync<TextAsset>("Config/Table/Battle/hero.bytes", EAssetOperationModule.UI);
		Lens.Gameplay.Modules.BigWorld.Config.Hero hero = BinaryUtility.Deserialize(m_petOperation.GetAsset<TextAsset>().bytes) as Lens.Gameplay.Modules.BigWorld.Config.Hero;
		hero.Init();
		m_tableOperation = AssetManager.Instance.LoadAssetSync<TextAsset>("Config/Table/Battle/pet.bytes", EAssetOperationModule.UI);
		Pet pet = BinaryUtility.Deserialize(m_tableOperation.GetAsset<TextAsset>().bytes) as Pet;
		pet.Init();
		heroList.onValueChanged.RemoveAllListeners();
		heroList.onValueChanged.AddListener(OnHeroListValueChanged);
		heroList.ClearOptions();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		list.Add(new Dropdown.OptionData("None"));
		foreach (int key in hero.GetKeyList())
		{
			THero tHero = hero[key];
			list.Add(new Dropdown.OptionData(tHero.id + "-" + tHero.name.value));
		}
		heroList.AddOptions(list);
		heroList.value = 0;
		petList.options.Clear();
		List<Dropdown.OptionData> list2 = new List<Dropdown.OptionData>();
		list2.Add(new Dropdown.OptionData("None"));
		foreach (int key2 in pet.GetKeyList())
		{
			TPet tPet = pet[key2];
			list2.Add(new Dropdown.OptionData(tPet.id + "-" + tPet.name.value));
		}
		petList.AddOptions(list2);
		petList.value = 0;
		petList.value = 0;
		weaponList.options.Clear();
		weaponList.options.Add(new Dropdown.OptionData(0 + "-空武器"));
		foreach (int key3 in weapon.GetKeyList())
		{
			TWeapon id = weapon.GetId(key3);
			weaponList.options.Add(new Dropdown.OptionData(id.id + "-" + id.name.value));
		}
		weaponList.value = 0;
		heroId = 0;
		troop1.Init();
		troop2.Init();
	}

	public void OnHeroListValueChanged(int index)
	{
		if (heroList.value == 0)
		{
			troop1.NoHero();
			troop2.NoHero();
			heroId = 0;
		}
		else
		{
			heroId = int.Parse(heroList.options.get_Item(index).text.Split('-')[0]);
			troop1.OnChangeHero();
			troop2.OnChangeHero();
		}
	}

	public InjectData.ChampionFormationData GetPlayerFormationData()
	{
		if (heroId <= 0)
		{
			return null;
		}
		InjectData.ChampionFormationData championFormationData = new InjectData.ChampionFormationData();
		championFormationData.championId = heroId;
		championFormationData.championInnerPos = 1;
		championFormationData.championPos = petList.value + 1;
		championFormationData.championLv = 1;
		championFormationData.championRarity = 1;
		championFormationData.championStar = 0;
		championFormationData.championRank = 1;
		championFormationData.weaponData = new InjectData.WeaponData();
		string text = weaponList.options.get_Item(weaponList.value).text;
		championFormationData.weaponData.weaponId = int.Parse(text.Split('-')[0]);
		int.TryParse(petList.options.get_Item(petList.value).text.Split('-')[0], out var result);
		if (result > 0)
		{
			championFormationData.petData = new InjectData.PetData();
			championFormationData.petData.petId = result;
		}
		return championFormationData;
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		m_tableOperation.Dispose();
		m_petOperation.Dispose();
	}
}
