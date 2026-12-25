using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonResourceGroupUIController : MonoBehaviour
{
	public enum EType
	{
		Gold,
		Crystal,
		Energy,
		SpiritLight,
		ArrestWarrant,
		CreateLife,
		SecretsSweep,
		CaveRaid,
		ExpInstance,
		AbyssSweepTimes,
		JiuruTowerMainTower,
		JiuruTowerPropertyTower,
		JianghuSweep,
		JianghuCollect,
		JianghuPreCollect,
		OldWorldCoin1,
		OldWorldCoin2
	}

	[Serializable]
	public class ResourceInfo
	{
		public EType type;

		public GameObject root;

		public Text countText;

		public Button addBtn;

		public Button descBtn;

		public GameObject monthCardObj;

		public bool showMax = true;

		public Action<ResourceInfo> actionOnAddBtnClick;

		public Action<ResourceInfo> actionOnDescBtnClick;

		public void Init()
		{
			if (addBtn != null)
			{
				addBtn.onClick.AddListener(OnAddBtnClicked);
			}
			if (descBtn != null)
			{
				descBtn.onClick.AddListener(OnDescBtnClicked);
			}
			if (monthCardObj == null && root != null)
			{
				Transform transform = root.transform.Find("Exclusive");
				if (transform != null)
				{
					monthCardObj = transform.gameObject;
				}
			}
		}

		private void OnAddBtnClicked()
		{
			if (actionOnAddBtnClick != null)
			{
				actionOnAddBtnClick(this);
			}
		}

		private void OnDescBtnClicked()
		{
			if (actionOnDescBtnClick != null)
			{
				actionOnDescBtnClick(this);
			}
		}

		public void UpdateCountText(string p1)
		{
			if (countText != null)
			{
				countText.text = p1;
			}
		}
	}

	[SerializeField]
	private ResourceInfo[] m_infoList = new ResourceInfo[0];

	public Action ActionOnSweepAddBtnClick;

	private void Awake()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024npd(OnEnergyChange);
		}
		InitInfoList();
	}

	public void SetInfoList(List<ResourceInfo> p1)
	{
		m_infoList = p1.ToArray();
		InitInfoList();
	}

	private void InitInfoList()
	{
		if (m_infoList == null || m_infoList.Length == 0)
		{
			return;
		}
		ResourceInfo[] infoList = m_infoList;
		foreach (ResourceInfo resourceInfo in infoList)
		{
			if (resourceInfo != null)
			{
				InitResourceInfo(resourceInfo);
			}
		}
		UpdateAllCountText();
	}

	private void OnDestroy()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024Npd(OnEnergyChange);
		}
	}

	private void OnEnergyChange(int p1, int p2)
	{
		UpdateAllCountText();
	}

	private void InitResourceInfo(ResourceInfo p1)
	{
		switch (p1.type)
		{
		case EType.SpiritLight:
		case EType.ArrestWarrant:
		case EType.CreateLife:
		case EType.ExpInstance:
			p1.actionOnAddBtnClick = OnUnchartedCountAddClicked;
			break;
		case EType.Energy:
			p1.actionOnAddBtnClick = OnEnergyAddClicked;
			p1.actionOnDescBtnClick = OnEnergyDescClicked;
			break;
		case EType.AbyssSweepTimes:
			p1.actionOnAddBtnClick = OnAbyssChallengeTimesAddClicked;
			break;
		}
		p1.Init();
	}

	private void OnUnchartedCountAddClicked(ResourceInfo p1)
	{
		SecretsCopyType secretsCopyType = SecretsCopyType.SecretsCopyType_None;
		switch (p1.type)
		{
		case EType.CreateLife:
			secretsCopyType = SecretsCopyType.SecretsCopyType_CreateLife;
			break;
		case EType.SpiritLight:
			secretsCopyType = SecretsCopyType.SecretsCopyType_SpiritLight;
			break;
		}
		if (secretsCopyType == SecretsCopyType.SecretsCopyType_None)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		List<int> exchangeTicketItemList = ConfigDataLoader.Instance.GetExchangeTicketItemList();
		for (int i = 0; i < exchangeTicketItemList.Count; i++)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(exchangeTicketItemList.get_Item(i));
			if (configDataItemInfo != null && configDataItemInfo.FunParams.GetValueSafely(0, 0) == (int)secretsCopyType)
			{
				num = exchangeTicketItemList.get_Item(i);
				num2 = configDataItemInfo.FunParams.GetValueSafely(1, 0);
				break;
			}
		}
		if (num2 != 0)
		{
			BagItem bagItem = GameStaticVar.gamePlayer._0024liD<BagItem>(ItemType.ItemType_Item, num);
			AddTicketUITask.StartTask(new AddTicketContext
			{
				secretsType = secretsCopyType,
				changeTicketCount = num2,
				needItemCount = 1,
				leftItemCount = (bagItem?.m_count ?? 0),
				itemId = num
			});
		}
	}

	private void OnEnergyAddClicked(ResourceInfo p1)
	{
		BuyEnergyUITask.StartUITask();
	}

	private void OnEnergyDescClicked(ResourceInfo p1)
	{
		Vector3[] array = new Vector3[4];
		(p1.root.transform as RectTransform).GetWorldCorners(array);
		EnergyDescUITask.StartTask(array);
	}

	private void OnAbyssChallengeTimesAddClicked(ResourceInfo p1)
	{
		if (ActionOnSweepAddBtnClick != null)
		{
			ActionOnSweepAddBtnClick();
		}
	}

	public void UpdateAllCountText()
	{
		for (int i = 0; i < m_infoList.Length; i++)
		{
			if (m_infoList[i] != null)
			{
				UpdateCountText(m_infoList[i]);
			}
		}
	}

	private void UpdateCountText(ResourceInfo p1)
	{
		string p2 = string.Empty;
		if (!((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer is GamePlayer gamePlayer))
		{
			return;
		}
		switch (p1.type)
		{
		case EType.Gold:
		{
			long p3 = gamePlayer._0024ckD(CurrencyType.CurrencyType_Gold);
			p2 = GetResourceCountText(p3);
			break;
		}
		case EType.Crystal:
		{
			long p3 = gamePlayer._0024ckD(CurrencyType.CurrencyType_Crystal);
			p2 = GetResourceCountText(p3);
			break;
		}
		case EType.Energy:
		{
			long p3 = gamePlayer._0024AJD();
			long p4 = gamePlayer._0024cJD();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.CreateLife:
		{
			long p3 = gamePlayer._0024BzD(SecretsCopyType.SecretsCopyType_CreateLife);
			long p4 = gamePlayer._0024bzD(SecretsCopyType.SecretsCopyType_CreateLife);
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.ExpInstance:
		{
			long p3 = gamePlayer._0024BzD(SecretsCopyType.SecretsCopyType_ExpInstance);
			long p4 = gamePlayer._0024bzD(SecretsCopyType.SecretsCopyType_ExpInstance);
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.SpiritLight:
		{
			long p3 = gamePlayer._0024BzD(SecretsCopyType.SecretsCopyType_SpiritLight);
			long p4 = gamePlayer._0024bzD(SecretsCopyType.SecretsCopyType_SpiritLight);
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.ArrestWarrant:
		{
			long p3 = gamePlayer._0024DzD(SecretsCopyType.SecretsCopyType_ArrestWarrant);
			long p4 = Singleton<UnchartedManager>.Instance.GetArrestWarrantMaxCount();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.SecretsSweep:
		{
			long p3 = gamePlayer._0024CzD();
			long p4 = gamePlayer._0024czD();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.CaveRaid:
		{
			long p3 = UnchartedUIUtility.GetCaveRaidLeftCount();
			long p4 = 1L;
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.AbyssSweepTimes:
		{
			long p3 = gamePlayer._0024vGD();
			long p4 = gamePlayer._0024UGD();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.JiuruTowerMainTower:
		{
			long p3 = gamePlayer._0024IBe(JiuruTowerType.JiuruTowerType_Main);
			long p4 = gamePlayer._0024JBe(JiuruTowerType.JiuruTowerType_Main);
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.JiuruTowerPropertyTower:
		{
			long p3 = gamePlayer._0024IBe(JiuruTowerType.JiuruTowerType_Electricity);
			long p4 = gamePlayer._0024JBe(JiuruTowerType.JiuruTowerType_Electricity);
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.JianghuSweep:
		{
			long p3 = JianghuPracticeUtil.GetSweepTime();
			long p4 = JianghuPracticeUtil.GetMaxSweepTime();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.JianghuCollect:
		{
			long p3 = JianghuPracticeUtil.GetCollectTime();
			long p4 = JianghuPracticeUtil.GetMaxCollectTime();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.JianghuPreCollect:
		{
			long p3 = JianghuPracticeUtil.GetCollectTime();
			long p4 = JianghuPracticeUtil.GetMaxCollectTime();
			p2 = (p1.showMax ? GetResourceCountText(p3, p4) : GetResourceCountText(p3));
			break;
		}
		case EType.OldWorldCoin1:
		{
			long p3 = gamePlayer._0024ckD(CurrencyType.CurrencyType_OldWorldCoin1);
			p2 = GetResourceCountText(p3);
			break;
		}
		case EType.OldWorldCoin2:
		{
			long p3 = gamePlayer._0024ckD(CurrencyType.CurrencyType_OldWorldCoin2);
			p2 = GetResourceCountText(p3);
			break;
		}
		}
		p1.UpdateCountText(p2);
		if (p1.monthCardObj != null)
		{
			MonthCard monthCard = GameStaticVar.gamePlayer._0024cAe(2);
			if (monthCard != null)
			{
				p1.monthCardObj.SetActiveSafely(monthCard.ExpiredTime >= GameStaticVar.playerContext.GetCurrServerTime());
			}
			else
			{
				p1.monthCardObj.SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdateCountText(EType p1)
	{
		ResourceInfo info = GetInfo(p1);
		if (info != null)
		{
			UpdateCountText(info);
		}
	}

	private string GetResourceCountText(long p1)
	{
		return string.Format((p1 == 0L) ? "<color=#F39800FF>{0}</color>" : "{0}", p1);
	}

	private string GetResourceCountText(long p1, long p2)
	{
		return string.Format((p1 == 0L) ? "<color=#F39800FF>{0}</color>/{1}" : "{0}/{1}", p1, p2);
	}

	private ResourceInfo GetInfo(EType p1)
	{
		for (int i = 0; i < m_infoList.Length; i++)
		{
			ResourceInfo resourceInfo = m_infoList[i];
			if (resourceInfo != null && resourceInfo.type == p1)
			{
				return resourceInfo;
			}
		}
		return null;
	}
}
