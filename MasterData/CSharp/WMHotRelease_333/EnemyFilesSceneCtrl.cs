using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyFilesSceneCtrl : WMBaseScene
{
	public Toggle ToggleLand;

	public GameObject LandLight;

	public GameObject LandHide;

	public Toggle ToggleAir;

	public GameObject AirLight;

	public GameObject AirHide;

	public Toggle ToggleSea;

	public GameObject SeaLight;

	public GameObject SeaHide;

	public GameObject ContentGrid;

	public GameObject ItemHideParent;

	public WMScrollGridGroup ScrollGridGroup;

	public Text AllCount;

	public ToggleGroup TrunkGroup;

	public ToggleGroup ExtendGroup;

	public ToggleGroup SecretGroup;

	public Text ChapterName;

	public Text ChapterEnglishName;

	public GameObject NoEnemy;

	public GameObject MainBtn;

	public GameObject ExtendBtn;

	public GameObject ScretBtn;

	private Dictionary<int, EnemyFileItemCtrl> _cardItemDic = new Dictionary<int, EnemyFileItemCtrl>();

	private List<int> _selectCardId = new List<int>();

	private Queue<EnemyFileItemCtrl> _itemQueue = new Queue<EnemyFileItemCtrl>();

	private ArmyType _selectType = ArmyType.Undefined;

	private int _selectChapter = -1;

	private Dictionary<int, FileButtomItemCtrl> _trunkChapterItem = new Dictionary<int, FileButtomItemCtrl>();

	private Dictionary<int, FileButtomItemCtrl> _extendChapterItem = new Dictionary<int, FileButtomItemCtrl>();

	private Dictionary<int, FileButtomItemCtrl> _secretTigerChapterItem = new Dictionary<int, FileButtomItemCtrl>();

	private Dictionary<int, List<int>> _trunkMonster = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> _extendMonster = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> _secretMonster = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> _selectMonster;

	private List<int> _unLockMonsterId = new List<int>();

	private Dictionary<int, int> _monsterChapterDic = new Dictionary<int, int>();

	private bool _isTrunk;

	private MapType _mapType = MapType.Main;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
	}

	private void Start()
	{
		ToggleSea.transform.parent.gameObject.SetActive(value: false);
		RpcClient.inst.Rpc("main.logic_chapter.on_getMapsTrunkExtend", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("trunkMonsters") as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary.get_Item("extendMonsters") as Dictionary<string, object>;
			Dictionary<string, object> dictionary4 = dictionary.get_Item("secretMonsters") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item4 in dictionary2)
			{
				int num = int.Parse(item4.Key);
				if (_selectChapter == -1)
				{
					_selectChapter = num;
				}
				List<object> list = item4.Value as List<object>;
				for (int i = 0; i < list.Count; i++)
				{
					int item = int.Parse(list.get_Item(i).ToString());
					if (!_unLockMonsterId.Contains(item))
					{
						_unLockMonsterId.Add(item);
					}
				}
				if (!_trunkMonster.ContainsKey(num))
				{
					_trunkMonster.Add(num, new List<int>());
				}
				List<IReadOnlyDictionary<string, string>> list2 = LogicCache.DicMapsByTypeChapterIdConfig.get_Item(1 + "_" + num);
				for (int j = 0; j < list2.Count; j++)
				{
					string text = list2.get_Item(j).get_Item("monster_info");
					if (!string.IsNullOrEmpty(text))
					{
						string[] array = text.Split(';');
						for (int k = 0; k < array.Length; k++)
						{
							int num2 = int.Parse(array[k]);
							if (!_monsterChapterDic.ContainsKey(num2))
							{
								_monsterChapterDic.Add(num2, num);
								_trunkMonster.get_Item(num).Add(num2);
							}
						}
					}
				}
				if (LogicCache.DicEliteMapsByTypeChapterIdConfig.ContainsKey(6 + "_" + num))
				{
					List<IReadOnlyDictionary<string, string>> list3 = LogicCache.DicEliteMapsByTypeChapterIdConfig.get_Item(6 + "_" + num);
					for (int l = 0; l < list3.Count; l++)
					{
						string text2 = list3.get_Item(l).get_Item("monster_info");
						if (!string.IsNullOrEmpty(text2))
						{
							string[] array2 = text2.Split(';');
							for (int m = 0; m < array2.Length; m++)
							{
								int num3 = int.Parse(array2[m]);
								if (!_monsterChapterDic.ContainsKey(num3))
								{
									_monsterChapterDic.Add(num3, num);
									_trunkMonster.get_Item(num).Add(num3);
								}
							}
						}
					}
				}
			}
			foreach (KeyValuePair<string, object> item5 in dictionary3)
			{
				int num4 = int.Parse(item5.Key);
				List<object> list4 = item5.Value as List<object>;
				for (int n = 0; n < list4.Count; n++)
				{
					int item2 = int.Parse(list4.get_Item(n).ToString());
					if (!_unLockMonsterId.Contains(item2))
					{
						_unLockMonsterId.Add(item2);
					}
				}
				if (list4.Count != 0)
				{
					if (!_extendMonster.ContainsKey(num4))
					{
						_extendMonster.Add(num4, new List<int>());
					}
					IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + num4);
					bool flag = readOnlyDictionary.ContainsKey("is_extra_chapter") && readOnlyDictionary.get_Item("is_extra_chapter") == "1";
					int num5 = num4;
					if (flag)
					{
						num5 = int.Parse(readOnlyDictionary.get_Item("main_chapter"));
					}
					List<IReadOnlyDictionary<string, string>> list5 = LogicCache.DicExtendMapsByTypeChapterIdConfig.get_Item(4 + "_" + num4);
					for (int num6 = 0; num6 < list5.Count; num6++)
					{
						string text3 = list5.get_Item(num6).get_Item("monster_info");
						if (!string.IsNullOrEmpty(text3))
						{
							string[] array3 = text3.Split(';');
							for (int num7 = 0; num7 < array3.Length; num7++)
							{
								int num8 = int.Parse(array3[num7]);
								if (!_monsterChapterDic.ContainsKey(num8))
								{
									_monsterChapterDic.Add(num8, num5);
									_extendMonster.get_Item(num5).Add(num8);
								}
							}
						}
					}
					if (LogicCache.DicExtendEliteMapsByTypeChapterIdConfig.ContainsKey(9 + "_" + num4))
					{
						List<IReadOnlyDictionary<string, string>> list6 = LogicCache.DicExtendEliteMapsByTypeChapterIdConfig.get_Item(9 + "_" + num4);
						for (int num9 = 0; num9 < list6.Count; num9++)
						{
							string text4 = list6.get_Item(num9).get_Item("monster_info");
							if (!string.IsNullOrEmpty(text4))
							{
								string[] array4 = text4.Split(';');
								for (int num10 = 0; num10 < array4.Length; num10++)
								{
									int num11 = int.Parse(array4[num10]);
									if (!_monsterChapterDic.ContainsKey(num11))
									{
										_monsterChapterDic.Add(num11, num5);
										_extendMonster.get_Item(num5).Add(num11);
									}
								}
							}
						}
					}
				}
			}
			foreach (KeyValuePair<string, object> item6 in dictionary4)
			{
				int num12 = int.Parse(item6.Key);
				if (_selectChapter == -1)
				{
					_selectChapter = num12;
				}
				List<object> list7 = item6.Value as List<object>;
				for (int num13 = 0; num13 < list7.Count; num13++)
				{
					int item3 = int.Parse(list7.get_Item(num13).ToString());
					if (!_unLockMonsterId.Contains(item3))
					{
						_unLockMonsterId.Add(item3);
					}
				}
				if (!_secretMonster.ContainsKey(num12))
				{
					_secretMonster.Add(num12, new List<int>());
				}
				List<IReadOnlyDictionary<string, string>> list8 = LogicCache.DicSecretMapsByTypeChapterIdConfig.get_Item(14 + "_" + num12);
				for (int num14 = 0; num14 < list8.Count; num14++)
				{
					string text5 = list8.get_Item(num14).get_Item("monster_info");
					if (!string.IsNullOrEmpty(text5))
					{
						string[] array5 = text5.Split(';');
						for (int num15 = 0; num15 < array5.Length; num15++)
						{
							int num16 = int.Parse(array5[num15]);
							if (!_monsterChapterDic.ContainsKey(num16))
							{
								_monsterChapterDic.Add(num16, num12);
								_secretMonster.get_Item(num12).Add(num16);
							}
						}
					}
				}
				if (LogicCache.DicEliteSecretMapsByTypeChapterIdConfig.ContainsKey(15 + "_" + num12))
				{
					List<IReadOnlyDictionary<string, string>> list9 = LogicCache.DicEliteSecretMapsByTypeChapterIdConfig.get_Item(15 + "_" + num12);
					for (int num17 = 0; num17 < list9.Count; num17++)
					{
						string text6 = list9.get_Item(num17).get_Item("monster_info");
						if (!string.IsNullOrEmpty(text6))
						{
							string[] array6 = text6.Split(';');
							for (int num18 = 0; num18 < array6.Length; num18++)
							{
								int num19 = int.Parse(array6[num18]);
								if (!_monsterChapterDic.ContainsKey(num19))
								{
									_monsterChapterDic.Add(num19, num12);
									_secretMonster.get_Item(num12).Add(num19);
								}
							}
						}
					}
				}
			}
			Init();
		}, (string err) =>
		{
			Debug.LogError("MainScene get data error: " + err);
		});
	}

	private void OnDestroy()
	{
		ToggleLand.onValueChanged.RemoveAllListeners();
		ToggleAir.onValueChanged.RemoveAllListeners();
		ToggleSea.onValueChanged.RemoveAllListeners();
	}

	private void Init()
	{
		_selectMonster = _trunkMonster;
		_isTrunk = true;
		ShowChapterInfo();
		_selectCardId.Clear();
		_selectCardId.AddRange(_selectMonster.get_Item(_selectChapter));
		AllCount.text = "<color=#ff7000>" + _unLockMonsterId.Count + "</color>/" + _monsterChapterDic.Count;
		ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
		ToggleSea.onValueChanged.AddListener(ToggleSeaChanged);
		ToggleLand.onValueChanged.AddListener(ToggleLandChanged);
		ToggleAir.onValueChanged.AddListener(ToggleAirChanged);
		ToggleLand.isOn = true;
		int num = -1;
		_trunkChapterItem.Clear();
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicChapterConfig.get_Item(1.ToString());
		for (int i = 0; i < list.Count; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(i);
			int num2 = int.Parse(readOnlyDictionary.get_Item("chapterId"));
			FileButtomItemCtrl item = FileButtomItemCtrl.GetItem(TrunkGroup.transform);
			item.Init(num2, readOnlyDictionary.get_Item("chapterName"), readOnlyDictionary.get_Item("english_name"), TrunkGroup, SelectArea);
			if (!_trunkMonster.ContainsKey(num2))
			{
				item.LockItem();
			}
			_trunkChapterItem.Add(num2, item);
			num = num2;
		}
		if (num != -1)
		{
			_trunkChapterItem.get_Item(num).HideLine();
		}
		num = -1;
		_extendChapterItem.Clear();
		List<IReadOnlyDictionary<string, string>> list2 = LogicCache.DicExtendChapterConfig.get_Item(4.ToString());
		List<int> list3 = new List<int>();
		for (int j = 0; j < list2.Count; j++)
		{
			list3.Add(int.Parse(list2.get_Item(j).get_Item("chapterId")));
		}
		list3.Sort(SortByExtendOrder);
		for (int k = 0; k < list3.Count; k++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + list3.get_Item(k));
			int num3 = int.Parse(readOnlyDictionary2.get_Item("chapterId"));
			if (_extendMonster.ContainsKey(num3) && (!readOnlyDictionary2.ContainsKey("is_extra_chapter") || !(readOnlyDictionary2.get_Item("is_extra_chapter") == "1")))
			{
				string text = 2 + "_" + num3;
				int key = int.Parse(readOnlyDictionary2.get_Item("activityId"));
				if (LogicCache.DicActivityOpenTimeConfig.ContainsKey(key))
				{
					FileButtomItemCtrl item2 = FileButtomItemCtrl.GetItem(ExtendGroup.transform);
					item2.Init(num3, readOnlyDictionary2.get_Item("chapterName"), readOnlyDictionary2.get_Item("english_name"), ExtendGroup, SelectArea);
					_extendChapterItem.Add(num3, item2);
					num = num3;
				}
			}
		}
		if (num != -1)
		{
			_extendChapterItem.get_Item(num).HideLine();
		}
		num = -1;
		_secretTigerChapterItem.Clear();
		if (LogicCache.DicSecretChapterConfigByType.ContainsKey(14.ToString()))
		{
			List<IReadOnlyDictionary<string, string>> list4 = LogicCache.DicSecretChapterConfigByType.get_Item(14.ToString());
			for (int l = 0; l < list4.Count; l++)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary3 = list4.get_Item(l);
				int num4 = int.Parse(readOnlyDictionary3.get_Item("chapterId"));
				string text2 = 6 + "_" + num4;
				FileButtomItemCtrl item3 = FileButtomItemCtrl.GetItem(SecretGroup.transform);
				item3.Init(num4, readOnlyDictionary3.get_Item("chapterName"), readOnlyDictionary3.get_Item("english_name"), SecretGroup, SelectArea);
				if (!_secretMonster.ContainsKey(num4))
				{
					item3.LockItem();
				}
				_secretTigerChapterItem.Add(num4, item3);
				num = num4;
			}
		}
		if (num != -1)
		{
			_secretTigerChapterItem.get_Item(num).HideLine();
		}
		_trunkChapterItem.get_Item(_selectChapter).ToggleItem.isOn = true;
		LayoutRebuilder.ForceRebuildLayoutImmediate(TrunkGroup.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(ExtendGroup.GetComponent<RectTransform>());
		LayoutRebuilder.ForceRebuildLayoutImmediate(SecretGroup.GetComponent<RectTransform>());
		ExtendGroup.transform.parent.gameObject.SetActive(value: false);
		SecretGroup.transform.parent.gameObject.SetActive(value: false);
		ExtendBtn.SetActive(_extendMonster.Count > 0);
		ScretBtn.SetActive(_secretMonster.Count > 0);
	}

	public void ChangeTrunkExtend()
	{
		_isTrunk = !_isTrunk;
		TrunkGroup.transform.parent.gameObject.SetActive(_isTrunk);
		ExtendGroup.transform.parent.gameObject.SetActive(!_isTrunk);
		_selectMonster = ((!_isTrunk) ? _extendMonster : _trunkMonster);
		_selectChapter = -1;
		if (_isTrunk)
		{
			using (Dictionary<int, FileButtomItemCtrl>.Enumerator enumerator = _trunkChapterItem.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<int, FileButtomItemCtrl> current = enumerator.Current;
					current.Value.ToggleItem.isOn = true;
					current.Value.OnSelect(isChange: true);
				}
				return;
			}
		}
		using Dictionary<int, FileButtomItemCtrl>.Enumerator enumerator2 = _extendChapterItem.GetEnumerator();
		if (enumerator2.MoveNext())
		{
			KeyValuePair<int, FileButtomItemCtrl> current2 = enumerator2.Current;
			current2.Value.ToggleItem.isOn = true;
			current2.Value.OnSelect(isChange: true);
		}
	}

	public void ClickMain()
	{
		_selectMonster = _trunkMonster;
		_selectChapter = -1;
		_mapType = MapType.Main;
		MainBtn.SetActive(value: false);
		ExtendBtn.SetActive(true && _extendMonster.Count > 0);
		ScretBtn.SetActive(true && _secretMonster.Count > 0);
		TrunkGroup.transform.parent.gameObject.SetActive(value: true);
		ExtendGroup.transform.parent.gameObject.SetActive(value: false);
		SecretGroup.transform.parent.gameObject.SetActive(value: false);
		using Dictionary<int, FileButtomItemCtrl>.Enumerator enumerator = _trunkChapterItem.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, FileButtomItemCtrl> current = enumerator.Current;
			current.Value.ToggleItem.isOn = true;
			current.Value.OnSelect(isChange: true);
		}
	}

	public void ClickExtend()
	{
		_selectMonster = _extendMonster;
		_selectChapter = -1;
		_mapType = MapType.Gainden;
		MainBtn.SetActive(value: true);
		ExtendBtn.SetActive(value: false);
		ScretBtn.SetActive(true && _secretMonster.Count > 0);
		TrunkGroup.transform.parent.gameObject.SetActive(value: false);
		ExtendGroup.transform.parent.gameObject.SetActive(true && _extendMonster.Count > 0);
		SecretGroup.transform.parent.gameObject.SetActive(value: false);
		using Dictionary<int, FileButtomItemCtrl>.Enumerator enumerator = _extendChapterItem.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, FileButtomItemCtrl> current = enumerator.Current;
			current.Value.ToggleItem.isOn = true;
			current.Value.OnSelect(isChange: true);
		}
	}

	public void ClickScret()
	{
		if (_secretMonster.Count <= 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1566"));
			return;
		}
		_selectMonster = _secretMonster;
		_selectChapter = -1;
		MainBtn.SetActive(value: true);
		ExtendBtn.SetActive(true && _extendMonster.Count > 0);
		ScretBtn.SetActive(value: false);
		TrunkGroup.transform.parent.gameObject.SetActive(value: false);
		ExtendGroup.transform.parent.gameObject.SetActive(value: false);
		SecretGroup.transform.parent.gameObject.SetActive(true && _secretMonster.Count > 0);
		_mapType = MapType.Secret;
		using Dictionary<int, FileButtomItemCtrl>.Enumerator enumerator = _secretTigerChapterItem.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, FileButtomItemCtrl> current = enumerator.Current;
			current.Value.ToggleItem.isOn = true;
			current.Value.OnSelect(isChange: true);
		}
	}

	private EnemyFileItemCtrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return EnemyFileItemCtrl.GetItem(parent);
		}
		return _itemQueue.Dequeue();
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int num = _selectCardId.get_Item(index);
		EnemyFileItemCtrl item = GetItem(ContentGrid);
		item.transform.SetParent(ScrollGridGroup.transform);
		item.transform.localPosition = pos;
		item.ShowCard(num, OnClickCard, !_unLockMonsterId.Contains(num));
		_cardItemDic.Add(num, item);
	}

	private void HideItem(int index)
	{
		int key = _selectCardId.get_Item(index);
		EnemyFileItemCtrl enemyFileItemCtrl = _cardItemDic.get_Item(key);
		enemyFileItemCtrl.transform.SetParent(ItemHideParent.transform);
		_cardItemDic.Remove(key);
		_itemQueue.Enqueue(enemyFileItemCtrl);
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		int key = _selectCardId.get_Item(index);
		EnemyFileItemCtrl enemyFileItemCtrl = _cardItemDic.get_Item(key);
		int num = _selectCardId.get_Item(newIndex);
		enemyFileItemCtrl.transform.localPosition = pos;
		enemyFileItemCtrl.ShowCard(num, OnClickCard, !_unLockMonsterId.Contains(num));
		_cardItemDic.Remove(key);
		_cardItemDic.Add(num, enemyFileItemCtrl);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		int key = _selectCardId.get_Item(index);
		EnemyFileItemCtrl enemyFileItemCtrl = _cardItemDic.get_Item(key);
		enemyFileItemCtrl.transform.localPosition = pos;
	}

	private void OnClickCard(int cardId)
	{
		EnemyInfoPanelCtrl.GetPanel().Init(cardId, _selectCardId.IndexOf(cardId), _selectCardId, _unLockMonsterId);
	}

	private void ToggleLandChanged(bool isChange)
	{
		LandLight.SetActive(isChange);
		LandHide.SetActive(!isChange);
		if (isChange && _selectType != ArmyType.Land)
		{
			_selectType = ArmyType.Land;
			ShowCards();
		}
	}

	private void ToggleAirChanged(bool isChange)
	{
		AirLight.SetActive(isChange);
		AirHide.SetActive(!isChange);
		if (isChange && _selectType != ArmyType.Air)
		{
			_selectType = ArmyType.Air;
			ShowCards();
		}
	}

	private void ToggleSeaChanged(bool isChange)
	{
		SeaLight.SetActive(isChange);
		SeaHide.SetActive(!isChange);
		if (isChange && _selectType != ArmyType.Sea)
		{
			_selectType = ArmyType.Sea;
			ShowCards();
		}
	}

	private void SelectArea(int defenceId)
	{
		if (defenceId != _selectChapter)
		{
			_selectChapter = defenceId;
			ShowChapterInfo();
			ShowCards();
		}
	}

	private void ShowChapterInfo()
	{
		if (_mapType == MapType.Main)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicChapterConfigByTypeChapter.get_Item(1 + "_" + _selectChapter);
			ChapterName.text = readOnlyDictionary.get_Item("chapterName");
			ChapterEnglishName.text = readOnlyDictionary.get_Item("english_name");
		}
		else if (_mapType == MapType.Gainden)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + _selectChapter);
			ChapterName.text = readOnlyDictionary2.get_Item("chapterName");
			ChapterEnglishName.text = readOnlyDictionary2.get_Item("english_name");
		}
		else if (_mapType == MapType.Secret)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary3 = LogicCache.DicSecretChapterConfigByTypeChapter.get_Item(14 + "_" + _selectChapter);
			ChapterName.text = readOnlyDictionary3.get_Item("chapterName");
			ChapterEnglishName.text = readOnlyDictionary3.get_Item("english_name");
		}
	}

	private void ShowCards()
	{
		NoEnemy.SetActive(value: false);
		List<int> list = new List<int>();
		List<int> list2 = _selectMonster.get_Item(_selectChapter);
		foreach (int item in list2)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMonsterConfig.get_Item(item);
			string[] array = readOnlyDictionary.get_Item("army_type").Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.Parse(array[i]) == (int)_selectType)
				{
					list.Add(item);
					break;
				}
			}
		}
		_selectCardId.Clear();
		_selectCardId.AddRange(list);
		if (_cardItemDic.Count > 0)
		{
			foreach (KeyValuePair<int, EnemyFileItemCtrl> item2 in _cardItemDic)
			{
				EnemyFileItemCtrl value = item2.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_cardItemDic.Clear();
		}
		if (_selectCardId.Count == 0)
		{
			NoEnemy.SetActive(value: true);
		}
		ScrollGridGroup.RefreshShow(_selectCardId.Count);
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene(sceneData.objParam);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private int SortByExtendOrder(int id1, int id2)
	{
		int num = int.Parse(LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + id1).get_Item("order"));
		int num2 = int.Parse(LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(4 + "_" + id2).get_Item("order"));
		if (num >= num2)
		{
			return 1;
		}
		return -1;
	}
}
