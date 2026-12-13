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

		public void UpdateCountText(string _1)
		{
			if (countText != null)
			{
				countText.text = _1;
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
			projectUPlayerContext.GamePlayer._0024lod(OnEnergyChange);
		}
		InitInfoList();
	}

	public void SetInfoList(List<ResourceInfo> _1)
	{
		m_infoList = _1.ToArray();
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
			projectUPlayerContext.GamePlayer._0024Lod(OnEnergyChange);
		}
	}

	private void OnEnergyChange(int _1, int _1)
	{
		UpdateAllCountText();
	}

	private void InitResourceInfo(ResourceInfo _1)
	{
		switch (_1.type)
		{
		case EType.SpiritLight:
		case EType.ArrestWarrant:
		case EType.CreateLife:
		case EType.ExpInstance:
			_1.actionOnAddBtnClick = OnUnchartedCountAddClicked;
			break;
		case EType.Energy:
			_1.actionOnAddBtnClick = OnEnergyAddClicked;
			_1.actionOnDescBtnClick = OnEnergyDescClicked;
			break;
		case EType.AbyssSweepTimes:
			_1.actionOnAddBtnClick = OnAbyssChallengeTimesAddClicked;
			break;
		}
		_1.Init();
	}

	private void OnUnchartedCountAddClicked(ResourceInfo _1)
	{
		SecretsCopyType secretsCopyType = SecretsCopyType.SecretsCopyType_None;
		switch (_1.type)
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
			BagItem bagItem = GameStaticVar.gamePlayer._0024jhD<BagItem>(ItemType.ItemType_Item, num);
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

	private void OnEnergyAddClicked(ResourceInfo _1)
	{
		BuyEnergyUITask.StartUITask();
	}

	private void OnEnergyDescClicked(ResourceInfo _1)
	{
		Vector3[] array = new Vector3[4];
		(_1.root.transform as RectTransform).GetWorldCorners(array);
		EnergyDescUITask.StartTask(array);
	}

	private void OnAbyssChallengeTimesAddClicked(ResourceInfo _1)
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

	private void UpdateCountText(ResourceInfo _1)
	{
		string text = string.Empty;
		if (!((PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer is GamePlayer gamePlayer))
		{
			return;
		}
		switch (_1.type)
		{
		case EType.Gold:
		{
			long num = gamePlayer._0024ajD(CurrencyType.CurrencyType_Gold);
			text = GetResourceCountText(num);
			break;
		}
		case EType.Crystal:
		{
			long num = gamePlayer._0024ajD(CurrencyType.CurrencyType_Crystal);
			text = GetResourceCountText(num);
			break;
		}
		case EType.Energy:
		{
			long num = gamePlayer._0024YiD();
			long num2 = gamePlayer._0024aID();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.CreateLife:
		{
			long num = gamePlayer._0024ZXD(SecretsCopyType.SecretsCopyType_CreateLife);
			long num2 = gamePlayer._0024zXD(SecretsCopyType.SecretsCopyType_CreateLife);
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.ExpInstance:
		{
			long num = gamePlayer._0024ZXD(SecretsCopyType.SecretsCopyType_ExpInstance);
			long num2 = gamePlayer._0024zXD(SecretsCopyType.SecretsCopyType_ExpInstance);
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.SpiritLight:
		{
			long num = gamePlayer._0024ZXD(SecretsCopyType.SecretsCopyType_SpiritLight);
			long num2 = gamePlayer._0024zXD(SecretsCopyType.SecretsCopyType_SpiritLight);
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.ArrestWarrant:
		{
			long num = gamePlayer._0024ByD(SecretsCopyType.SecretsCopyType_ArrestWarrant);
			long num2 = Singleton<UnchartedManager>.Instance.GetArrestWarrantMaxCount();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.SecretsSweep:
		{
			long num = gamePlayer._0024AyD();
			long num2 = gamePlayer._0024ayD();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.CaveRaid:
		{
			long num = UnchartedUIUtility.GetCaveRaidLeftCount();
			long num2 = 1L;
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.AbyssSweepTimes:
		{
			long num = gamePlayer._0024tFD();
			long num2 = gamePlayer._0024SFD();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.JiuruTowerMainTower:
		{
			long num = gamePlayer._0024GAe(JiuruTowerType.JiuruTowerType_Main);
			long num2 = gamePlayer._0024HAe(JiuruTowerType.JiuruTowerType_Main);
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.JiuruTowerPropertyTower:
		{
			long num = gamePlayer._0024GAe(JiuruTowerType.JiuruTowerType_Electricity);
			long num2 = gamePlayer._0024HAe(JiuruTowerType.JiuruTowerType_Electricity);
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.JianghuSweep:
		{
			long num = JianghuPracticeUtil.GetSweepTime();
			long num2 = JianghuPracticeUtil.GetMaxSweepTime();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.JianghuCollect:
		{
			long num = JianghuPracticeUtil.GetCollectTime();
			long num2 = JianghuPracticeUtil.GetMaxCollectTime();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.JianghuPreCollect:
		{
			long num = JianghuPracticeUtil.GetCollectTime();
			long num2 = JianghuPracticeUtil.GetMaxCollectTime();
			text = (_1.showMax ? GetResourceCountText(num, num2) : GetResourceCountText(num));
			break;
		}
		case EType.OldWorldCoin1:
		{
			long num = gamePlayer._0024ajD(CurrencyType.CurrencyType_OldWorldCoin1);
			text = GetResourceCountText(num);
			break;
		}
		case EType.OldWorldCoin2:
		{
			long num = gamePlayer._0024ajD(CurrencyType.CurrencyType_OldWorldCoin2);
			text = GetResourceCountText(num);
			break;
		}
		}
		_1.UpdateCountText(text);
		if (_1.monthCardObj != null)
		{
			MonthCard monthCard = GameStaticVar.gamePlayer._0024aZD(2);
			if (monthCard != null)
			{
				_1.monthCardObj.SetActiveSafely(monthCard.ExpiredTime >= GameStaticVar.playerContext.GetCurrServerTime());
			}
			else
			{
				_1.monthCardObj.SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdateCountText(EType _1)
	{
		ResourceInfo info = GetInfo(_1);
		if (info != null)
		{
			UpdateCountText(info);
		}
	}

	private string GetResourceCountText(long _1)
	{
		return string.Format((_1 == 0L) ? "<color=#F39800FF>{0}</color>" : "{0}", _1);
	}

	private string GetResourceCountText(long _1, long _1)
	{
		return string.Format((_1 == 0L) ? "<color=#F39800FF>{0}</color>/{1}" : "{0}/{1}", _1, _1);
	}

	private ResourceInfo GetInfo(EType _1)
	{
		for (int i = 0; i < m_infoList.Length; i++)
		{
			ResourceInfo resourceInfo = m_infoList[i];
			if (resourceInfo != null && resourceInfo.type == _1)
			{
				return resourceInfo;
			}
		}
		return null;
	}
}
