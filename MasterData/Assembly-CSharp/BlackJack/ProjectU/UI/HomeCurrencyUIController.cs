using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeCurrencyUIController : UIControllerBase
{
	public List<HomeCurrencyItemUIController> m_ctrlLst = new List<HomeCurrencyItemUIController>();

	public UITaskBase m_belongTask;

	[AutoBind("./MaterialGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup1;

	[AutoBind("./MaterialGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup2;

	[AutoBind("./MaterialGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup3;

	[AutoBind("./MaterialGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup4;

	[AutoBind("./MaterialGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup5;

	[AutoBind("./MaterialGroup6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_materialGroup6;

	public void ShowCurrency()
	{
		IEnumerable<KeyValuePair<int, ConfigDataItemInfo>> enumerable = from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataItemInfo()
			where keyValuePair.Value.ItemType == ItemType.ItemType_HomeMaterial
			select keyValuePair;
		m_ctrlLst.ForEach((HomeCurrencyItemUIController homeCurrencyItemUIController2) =>
		{
			homeCurrencyItemUIController2.SetActiveSafely(_1: false);
		});
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataItemInfo> item in enumerable)
		{
			if (num >= m_ctrlLst.Count)
			{
				break;
			}
			HomeCurrencyItemUIController homeCurrencyItemUIController = m_ctrlLst.get_Item(num);
			int key = item.Key;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (GameStaticVar.gamePlayer._0024rtd(configDataItemInfo.ItemType, key) > 0)
			{
				homeCurrencyItemUIController.ShowItem(key);
				homeCurrencyItemUIController.SetActiveSafely(_1: true);
			}
			else
			{
				homeCurrencyItemUIController.SetActiveSafely(_1: false);
			}
			num++;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject[] array = new GameObject[6] { m_materialGroup1, m_materialGroup2, m_materialGroup3, m_materialGroup4, m_materialGroup5, m_materialGroup6 };
		for (int i = 0; i < array.Length; i++)
		{
			HomeCurrencyItemUIController homeCurrencyItemUIController = GameObjectUtility.AddControllerToGameObject<HomeCurrencyItemUIController>(array[i]);
			m_ctrlLst.Add(homeCurrencyItemUIController);
			homeCurrencyItemUIController.EventOnClick += ItemOnPathCb;
		}
	}

	private void ItemOnPathCb(HomeCurrencyItemUIController _1)
	{
		UIIntentReturnable uIIntentReturnable = m_belongTask.CurrentIntent as UIIntentReturnable;
		ItemGetApproachUITask.StartUITask(_1.ConfItem.ItemType, _1.ConfItem.ID, uIIntentReturnable, 0);
	}
}
