using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleMoraleProcessUICtrl : UIControllerBase
{
	private const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleshiqizhiUIPrefab.prefab";

	private List<BattleMoraleItemInfoUICtrl> m_itemCtrls = new List<BattleMoraleItemInfoUICtrl>();

	private BattleMoraleBarUICtrl m_barCtrl;

	private CloseSelfUIWhenClickOut m_closeSelfUI;

	private int m_curConfigId;

	private Dictionary<int, BattleMoraleBarUICtrl> m_moraleBarUIPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/Content/DescScrollView/Viewport/Content/ListGroup/Part", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_part;

	[AutoBind("./Detail/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./Detail/Content", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_content;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnBtnClick);
		m_closeSelfUI = m_content.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUI.AddSelfUIFromRoot(m_content);
		m_closeSelfUI.EventOnCloseUI += () =>
		{
			m_closeSelfUI.SetActiveSafely(p2: false);
		};
	}

	public static BattleMoraleProcessUICtrl Create(Transform p1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleshiqizhiUIPrefab.prefab");
		if (asset == null)
		{
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<BattleMoraleProcessUICtrl>(Object.Instantiate(asset, p1));
	}

	private BattleMoraleBarUICtrl CreateBarCtrl(string p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(p1), m_clickBtn.transform);
		gameObject.transform.localPosition = Vector3.zero;
		BattleMoraleBarUICtrl battleMoraleBarUICtrl = GameObjectUtility.AddControllerToGameObject<BattleMoraleBarUICtrl>(gameObject);
		if (m_moraleBarUIPool == null)
		{
			m_moraleBarUIPool = new Dictionary<int, BattleMoraleBarUICtrl>();
		}
		if (!m_moraleBarUIPool.ContainsKey(m_curConfigId))
		{
			m_moraleBarUIPool.Add(m_curConfigId, battleMoraleBarUICtrl);
		}
		return battleMoraleBarUICtrl;
	}

	public void InitInfo(ConfigDataBattleSceneMoraleInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("moraleConfigInfo is null");
			return;
		}
		ConfigDataMoraleEffectInfo configDataMoraleEffectInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectInfo(p1.EffectInfo);
		if (configDataMoraleEffectInfo == null)
		{
			Debug.LogError("moraleEffectInfo is null");
			return;
		}
		m_curConfigId = p1.ID;
		string efx = configDataMoraleEffectInfo.Efx;
		if (!string.IsNullOrEmpty(efx))
		{
			m_barCtrl = CreateBarCtrl(efx);
			m_barCtrl.InitInfo(configDataMoraleEffectInfo);
			m_barCtrl.SetActiveSafely(p2: true);
		}
		m_itemCtrls.Clear();
		foreach (int item in configDataMoraleEffectInfo.ItemInfo)
		{
			ConfigDataMoraleEffectItemInfo configDataMoraleEffectItemInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectItemInfo(item);
			if (configDataMoraleEffectItemInfo != null)
			{
				BattleMoraleItemInfoUICtrl battleMoraleItemInfoUICtrl = GameObjectUtility.AddControllerToGameObject<BattleMoraleItemInfoUICtrl>(GameObjectInstanteUtil.Instantiate(m_part, m_part.transform.parent));
				battleMoraleItemInfoUICtrl.InitInfo(configDataMoraleEffectItemInfo);
				battleMoraleItemInfoUICtrl.SetActiveSafely(p2: true);
				m_itemCtrls.Add(battleMoraleItemInfoUICtrl);
			}
		}
	}

	public void ChangeInfo(int p1)
	{
		if (p1 == m_curConfigId)
		{
			return;
		}
		m_curConfigId = p1;
		if (p1 == 0)
		{
			return;
		}
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(p1);
		ConfigDataMoraleEffectInfo configDataMoraleEffectInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectInfo(configDataBattleSceneMoraleInfo.EffectInfo);
		if (configDataMoraleEffectInfo == null)
		{
			Debug.LogError("moraleEffectInfo is null");
			return;
		}
		m_barCtrl.SetActiveSafely(p2: false);
		if (!m_moraleBarUIPool.TryGetValue(p1, out m_barCtrl))
		{
			string efx = configDataMoraleEffectInfo.Efx;
			if (!string.IsNullOrEmpty(efx))
			{
				m_barCtrl = CreateBarCtrl(efx);
				m_barCtrl.InitInfo(configDataMoraleEffectInfo);
			}
		}
		m_barCtrl.SetActiveSafely(p2: true);
		int num = 0;
		foreach (int item in configDataMoraleEffectInfo.ItemInfo)
		{
			ConfigDataMoraleEffectItemInfo configDataMoraleEffectItemInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectItemInfo(item);
			if (configDataMoraleEffectItemInfo != null)
			{
				BattleMoraleItemInfoUICtrl battleMoraleItemInfoUICtrl = null;
				if (num >= m_itemCtrls.Count)
				{
					battleMoraleItemInfoUICtrl = GameObjectUtility.AddControllerToGameObject<BattleMoraleItemInfoUICtrl>(GameObjectInstanteUtil.Instantiate(m_part, m_part.transform.parent));
					m_itemCtrls.Add(battleMoraleItemInfoUICtrl);
				}
				else
				{
					battleMoraleItemInfoUICtrl = m_itemCtrls.get_Item(num);
				}
				battleMoraleItemInfoUICtrl.InitInfo(configDataMoraleEffectItemInfo);
				battleMoraleItemInfoUICtrl.SetActiveSafely(p2: true);
				num++;
			}
		}
		for (int i = num; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	public void RefreshInfo(int p1, int p2, int p3)
	{
		m_barCtrl.RefreshInfo(p1, p2, p3);
		foreach (BattleMoraleItemInfoUICtrl itemCtrl in m_itemCtrls)
		{
			if (itemCtrl.gameObject.activeSelf)
			{
				itemCtrl.RefreshInfo(p1);
			}
		}
	}

	public void ShowOrHide(bool p1)
	{
		if (m_curConfigId != 0)
		{
			m_mainStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: false);
		}
	}

	private void OnBtnClick()
	{
		if (!m_closeSelfUI.m_isOpen)
		{
			m_closeSelfUI.OpenUI();
		}
	}
}
