using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryDrawCardPanelController : APanelController
{
	private MonoLotteryDrawCardPanelController monoData;

	private LotteryRewardDrawParamData _data;

	private LotteryDrawCardRewardCell showItem;

	private int _curLotteryId;

	private List<LotteryRewardData> curShowList = new List<LotteryRewardData>();

	private List<int> curRewardIndexList = new List<int>();

	private List<int> curRewardList = new List<int>();

	private List<int> countList = new List<int>();

	private List<bool> processedList = new List<bool>();

	private float moveAnimTime = 3f;

	private float scaleAnimTime = 2f;

	private int curRewardCount;

	private uint timerId;

	public Animation rootAnim;

	public GameObject qualityGameObj;

	public Animation textAnim;

	private Coroutine animCon;

	private static readonly string[] QUALITYPrefab = new string[5] { "LotteryDrawQualityGrayItem", "LotteryDrawQualityGreenItem", "LotteryDrawQualityBlueItem", "LotteryDrawQualityPurpleItem", "LotteryDrawQualityOrangeItem" };

	private GameObject qualPrefab;

	private uint logicTimer;

	protected override void OnOpen()
	{
		if (Data != null)
		{
			monoData.scrollReward.Clear();
			_data = (LotteryRewardDrawParamData)Data;
			if (logicTimer != 0)
			{
				MonoSingleton<TimerManager>.Instance.RemoveTimer(logicTimer);
				logicTimer = 0u;
			}
			MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				SetData(_data.lotteryId, _data.rewards);
			}, 0.3f);
		}
		AudioManager.Instance.PostVFXEvent("play_ui_outside_luckycapsule_PKP_draw_1");
		monoData.txtItemName.gameObject.SetActive(value: false);
	}

	protected override void OnClose()
	{
		ClearData();
		if (logicTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(logicTimer);
			logicTimer = 0u;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public List<bool> MarkRewards(List<int> rewardList)
	{
		List<bool> list = new List<bool>();
		if (rewardList == null || rewardList.Count == 0)
		{
			return list;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int reward in rewardList)
		{
			if (!dictionary.ContainsKey(reward))
			{
				dictionary.set_Item(reward, 1);
			}
			else
			{
				dictionary.get_Item(reward)++;
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (int reward2 in rewardList)
		{
			if (!dictionary2.ContainsKey(reward2))
			{
				dictionary2.set_Item(reward2, 0);
			}
			int num = dictionary.get_Item(reward2);
			int itemIsConvert = ModelFacade4Lobby.GetModel<ModelLottery>().GetItemIsConvert(reward2);
			int num2 = num - itemIsConvert;
			if (num2 < 0)
			{
				num2 = 0;
			}
			bool item = dictionary2.get_Item(reward2) < num2;
			list.Add(item);
			dictionary2.get_Item(reward2)++;
		}
		return list;
	}

	public void SetData(int lotteryId, List<int> indexList)
	{
		ClearData();
		List<int> list = new List<int>();
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(lotteryId);
		foreach (int index in indexList)
		{
			int item = lotteryTable.RewardPool[index][0];
			list.Add(item);
			countList.Add(lotteryTable.RewardPool[index][1]);
		}
		if (list.Count != 0)
		{
			if (showItem == null)
			{
				showItem = monoData.goShowItem.GetComponent<LotteryDrawCardRewardCell>();
			}
			HideRewardAni();
			processedList = MarkRewards(list);
			curRewardList = list;
			_curLotteryId = lotteryId;
			for (int i = 0; i < list.Count; i++)
			{
				AddRandomData(list.get_Item(i), 20, countList.get_Item(i));
			}
			AddRandomData();
			monoData.scrollReward.UpdateScrollView(curShowList);
			ClearAnim();
			animCon = StartCoroutine(ExecuteSequence());
		}
	}

	private void AddRandomData(int rewardId = -1, int randomCount = 20, int rewardCount = 0)
	{
		LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(_curLotteryId);
		int[] array = new int[randomCount];
		for (int i = 0; i < randomCount; i++)
		{
			int num = Random.Range(0, lotteryTable.RewardPool.Length);
			array[i] = lotteryTable.RewardPool[num][0];
			RewardData rewardData = new RewardData((uint)array[i], lotteryTable.RewardPool[num][1]);
			LotteryRewardData lotteryRewardData = new LotteryRewardData();
			lotteryRewardData.rewardData = rewardData;
			lotteryRewardData.isConvert = false;
			curShowList.Add(lotteryRewardData);
		}
		if (rewardId > 0)
		{
			RewardData rewardData2 = new RewardData((uint)rewardId, rewardCount);
			LotteryRewardData lotteryRewardData2 = new LotteryRewardData();
			lotteryRewardData2.rewardData = rewardData2;
			lotteryRewardData2.isConvert = false;
			curShowList.Add(lotteryRewardData2);
			curRewardIndexList.Add(curShowList.Count - 1);
		}
	}

	private IEnumerator ExecuteSequence()
	{
		while (curRewardCount < curRewardIndexList.Count)
		{
			showItem.gameObject.SetActive(value: false);
			monoData.txtItemName.gameObject.SetActive(value: false);
			monoData.scrollReward.ScrollToCenterWithEasingAnim(curRewardIndexList.get_Item(curRewardCount), moveAnimTime);
			int itemID = curRewardList.get_Item(curRewardCount);
			showItem.ShowDataWithAnim(itemID, countList.get_Item(curRewardCount));
			yield return new WaitForSeconds(moveAnimTime);
			ShowRewardAni(itemID, countList.get_Item(curRewardCount));
			yield return new WaitForSeconds(scaleAnimTime);
			HideRewardAni();
			curRewardCount++;
		}
		CloseEvent();
		yield return null;
	}

	private bool CheckNewWindow(int ItemId)
	{
		PbConfigManager.GetTables().TbItemsBase.Get(ItemId);
		if (ModelItem.IsRoleSkin(ItemId))
		{
			return true;
		}
		if (ModelItem.IsWeaponSkin(ItemId))
		{
			return true;
		}
		return false;
	}

	private void StartNextAnim()
	{
		HideRewardAni();
		curRewardCount++;
		if (curRewardCount < curRewardIndexList.Count)
		{
			animCon = StartCoroutine(ExecuteSequence());
		}
		else
		{
			CloseEvent();
		}
	}

	private void ShowRewardAni(int itemid, int count)
	{
		showItem.gameObject.SetActive(value: true);
		monoData.txtItemName.gameObject.SetActive(value: true);
		showItem.ShowAnim();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemid);
		int quality = itemsBase.Quality;
		monoData.transQuality.gameObject.SetActive(value: true);
		qualPrefab = AssetFacade4Lobby.InstantiateGameObject(QUALITYPrefab[quality - 1], monoData.transQuality);
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		if (count > 1)
		{
			value = value + "×" + count;
		}
		monoData.txtItemName.SetText(value);
		string eventName = ((quality >= 5) ? "play_ui_outside_luckycapsule_PKP_obtain_A" : "play_ui_outside_luckycapsule_PKP_obtain_B");
		AudioManager.Instance.PostVFXEvent(eventName);
		rootAnim.Play("Ani_LotteryDrawCardPanelController_Quality_" + quality);
		textAnim.Play("Ani_LotteryDrawCardPanelController_Tips_Quality_" + quality);
		bool flag = processedList.get_Item(curRewardCount);
		if (!flag && itemsBase.Transform.Count > 0)
		{
			monoData.txtConvertNum.SetText(itemsBase.Transform.get_Item(1).ToString());
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Transform.get_Item(0));
			if (itemsBase2 != null)
			{
				UIUtils.SetImage(itemsBase2.Icon, monoData.imgIcon);
			}
		}
		if (count > 1)
		{
			monoData.goNew.SetActive(value: false);
			monoData.goConvert.SetActive(value: false);
		}
		else
		{
			monoData.goNew.SetActive(flag);
			monoData.goConvert.SetActive(!flag);
		}
	}

	private void HideRewardAni()
	{
		showItem.gameObject.SetActive(value: false);
		monoData.txtItemName.gameObject.SetActive(value: false);
		for (int i = 0; i < qualityGameObj.transform.childCount; i++)
		{
			qualityGameObj.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		for (int j = 0; j < textAnim.transform.childCount; j++)
		{
			textAnim.transform.GetChild(j).gameObject.SetActive(value: false);
		}
		if (qualPrefab != null)
		{
			AssetFacade4Lobby.DestroyGameObject(qualPrefab);
			qualPrefab = null;
		}
		monoData.goConvert.SetActive(value: false);
		monoData.goNew.SetActive(value: false);
	}

	private void ClearData()
	{
		curShowList.Clear();
		curRewardIndexList.Clear();
		curRewardList.Clear();
		processedList.Clear();
		countList.Clear();
		curRewardCount = 0;
		if (animCon != null)
		{
			StopCoroutine(animCon);
			animCon = null;
		}
		if (qualPrefab != null)
		{
			AssetFacade4Lobby.DestroyGameObject(qualPrefab);
			qualPrefab = null;
		}
	}

	private void ClearAnim()
	{
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
			timerId = 0u;
		}
	}

	private void OnBtnSkipAllClick()
	{
		CloseEvent();
	}

	private void CloseEvent()
	{
		bool flag = false;
		for (int i = 0; i < processedList.Count; i++)
		{
			if (processedList.get_Item(i) && CheckNewWindow(curRewardList.get_Item(i)))
			{
				flag = true;
			}
		}
		if (flag)
		{
			ModelFacade4Lobby.GetModel<ModelLottery>().DrawCardShowQueue();
			ModelFacade4Lobby.GetModel<ModelLottery>().SetDrawCardShowData(_curLotteryId, _data.rewards);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("LotteryObtainPanelController", new LotteryRewardDrawParamData(_curLotteryId, _data.rewards));
		}
		HideRewardAni();
		Close();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryDrawCardPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSkipAll.onClick.AddListener(OnBtnSkipAllClick);
		monoData.btnClose.onClick.AddListener(OnBtnSkipAllClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSkipAll.onClick.RemoveListener(OnBtnSkipAllClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnSkipAllClick);
	}
}
