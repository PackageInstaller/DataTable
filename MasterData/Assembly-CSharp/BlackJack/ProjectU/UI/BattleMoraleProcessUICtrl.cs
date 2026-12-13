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
			m_closeSelfUI.SetActiveSafely(_1: false);
		};
	}

	public static BattleMoraleProcessUICtrl Create(Transform _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleshiqizhiUIPrefab.prefab");
		if (asset == null)
		{
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<BattleMoraleProcessUICtrl>(Object.Instantiate(asset, _1));
	}

	private BattleMoraleBarUICtrl CreateBarCtrl(string _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(_1), m_clickBtn.transform);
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

	public void InitInfo(ConfigDataBattleSceneMoraleInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("moraleConfigInfo is null");
			return;
		}
		ConfigDataMoraleEffectInfo configDataMoraleEffectInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectInfo(_1.EffectInfo);
		if (configDataMoraleEffectInfo == null)
		{
			Debug.LogError("moraleEffectInfo is null");
			return;
		}
		m_curConfigId = _1.ID;
		string efx = configDataMoraleEffectInfo.Efx;
		if (!string.IsNullOrEmpty(efx))
		{
			m_barCtrl = CreateBarCtrl(efx);
			m_barCtrl.InitInfo(configDataMoraleEffectInfo);
			m_barCtrl.SetActiveSafely(_1: true);
		}
		m_itemCtrls.Clear();
		foreach (int item in configDataMoraleEffectInfo.ItemInfo)
		{
			ConfigDataMoraleEffectItemInfo configDataMoraleEffectItemInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectItemInfo(item);
			if (configDataMoraleEffectItemInfo != null)
			{
				BattleMoraleItemInfoUICtrl battleMoraleItemInfoUICtrl = GameObjectUtility.AddControllerToGameObject<BattleMoraleItemInfoUICtrl>(GameObjectInstanteUtil.Instantiate(m_part, m_part.transform.parent));
				battleMoraleItemInfoUICtrl.InitInfo(configDataMoraleEffectItemInfo);
				battleMoraleItemInfoUICtrl.SetActiveSafely(_1: true);
				m_itemCtrls.Add(battleMoraleItemInfoUICtrl);
			}
		}
	}

	public void ChangeInfo(int _1)
	{
		if (_1 == m_curConfigId)
		{
			return;
		}
		m_curConfigId = _1;
		if (_1 == 0)
		{
			return;
		}
		ConfigDataBattleSceneMoraleInfo configDataBattleSceneMoraleInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneMoraleInfo(_1);
		ConfigDataMoraleEffectInfo configDataMoraleEffectInfo = ConfigDataLoader.Instance.GetConfigDataMoraleEffectInfo(configDataBattleSceneMoraleInfo.EffectInfo);
		if (configDataMoraleEffectInfo == null)
		{
			Debug.LogError("moraleEffectInfo is null");
			return;
		}
		m_barCtrl.SetActiveSafely(_1: false);
		if (!m_moraleBarUIPool.TryGetValue(_1, out m_barCtrl))
		{
			string efx = configDataMoraleEffectInfo.Efx;
			if (!string.IsNullOrEmpty(efx))
			{
				m_barCtrl = CreateBarCtrl(efx);
				m_barCtrl.InitInfo(configDataMoraleEffectInfo);
			}
		}
		m_barCtrl.SetActiveSafely(_1: true);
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
				battleMoraleItemInfoUICtrl.SetActiveSafely(_1: true);
				num++;
			}
		}
		for (int i = num; i < m_itemCtrls.Count; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	public void RefreshInfo(int _1, int _1, int _1)
	{
		m_barCtrl.RefreshInfo(_1, _1, _1);
		foreach (BattleMoraleItemInfoUICtrl itemCtrl in m_itemCtrls)
		{
			if (itemCtrl.gameObject.activeSelf)
			{
				itemCtrl.RefreshInfo(_1);
			}
		}
	}

	public void ShowOrHide(bool _1)
	{
		if (m_curConfigId != 0)
		{
			m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", false, false);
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
