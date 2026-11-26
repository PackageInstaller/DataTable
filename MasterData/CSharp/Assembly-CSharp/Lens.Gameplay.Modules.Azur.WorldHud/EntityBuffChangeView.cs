using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class EntityBuffChangeView : HudSysView
{
	private struct tipsCd
	{
		public float cd;

		public int configId;
	}

	private enum EHudBuffLoadState
	{
		None,
		Loading,
		Done,
		Failed
	}

	private Stack<GameObject> m_hudBuffComponentPool = new Stack<GameObject>();

	private Dictionary<int, GameObject> m_activeGoPool = new Dictionary<int, GameObject>();

	private Dictionary<int, HudBuffComponent> m_activeBuffComponentPool = new Dictionary<int, HudBuffComponent>();

	private List<tipsCd> m_elementTipCd = new List<tipsCd>();

	private List<int> m_removeList = new List<int>();

	private EntityHandle m_EntityHandle;

	private AliveEntity m_aliveEntity;

	private AssetOperation m_hudBuffHandle;

	private EHudBuffLoadState m_loadState;

	private int m_componentIndex = 1;

	private Action<int> m_cachedOnHudBuffHide;

	private int m_pendingConfigId;

	private bool m_contentVisibilityInitialized;

	private bool m_contentVisible;

	private const string path = "Program/HudMsg/pre_entityBuffNode.prefab";

	private int m_monitorId;

	private int m_entityId;

	private Vector3 _randomPos = new Vector3(0f, 0f, 0f);

	private List<int> m_cacheElementIds = new List<int>();

	private float m_popTimer;

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		SetContentVisible(visible: false);
		m_EntityHandle = (m_DataHandler.UserToken as EntityToken).owner;
		TryInit();
	}

	private void TryInit()
	{
		m_entityId = m_EntityHandle.entity.data.entityId;
		m_monitorId = ElementMonitorManager.RegisterCheck(m_entityId, OnElementCheck, OnAddElement);
		m_aliveEntity = m_EntityHandle.GetEntity<AliveEntity>();
		m_cachedOnHudBuffHide = OnHudBuffHide;
		PreloadGo();
	}

	private void PreloadGo()
	{
		m_loadState = EHudBuffLoadState.Loading;
		m_hudBuffHandle = ExternalManager.LoadAssetAsyncNew("Program/HudMsg/pre_entityBuffNode.prefab", null);
		m_hudBuffHandle.Completed += (AssetHandle handle) =>
		{
			m_loadState = EHudBuffLoadState.Done;
			GameObject assetObject = handle.GetAssetObject<GameObject>();
			if (!(assetObject == null))
			{
				for (int i = 0; i < ResStrategyMgr.PreloadUI.BuffHudPreload; i++)
				{
					GameObject go = UnityEngine.Object.Instantiate(assetObject);
					AddHudBuffComponent(go);
				}
			}
		};
	}

	private bool OnElementCheck(ElementSnapshot element)
	{
		if (Macro.OPEN_BloackBattleUIMask == -1)
		{
			return false;
		}
		if (!DamageTextManager.enableDamageText || DamageTextManager.gmBlockDamageText)
		{
			return false;
		}
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementId);
		if (data == null || string.IsNullOrEmpty(data.tips.value))
		{
			return false;
		}
		return true;
	}

	private void OnAddElement(ElementSnapshot element)
	{
		if (m_aliveEntity.data.controlProperty.background)
		{
			return;
		}
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(element.elementId);
		bool flag = false;
		for (int i = 0; i < m_elementTipCd.Count; i++)
		{
			tipsCd tipsCd2 = m_elementTipCd.get_Item(i);
			if (element.elementId == tipsCd2.configId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_cacheElementIds.Add(element.elementId);
			AddToView();
			if (data.tipsCd > 0f)
			{
				m_elementTipCd.Add(new tipsCd
				{
					cd = data.tipsCd,
					configId = element.elementId
				});
			}
		}
	}

	private void AddToView()
	{
		if (m_popTimer > 0f || m_cacheElementIds.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < m_cacheElementIds.Count; i++)
		{
			int num2 = m_cacheElementIds.get_Item(i);
			bool flag = false;
			foreach (tipsCd item in m_elementTipCd)
			{
				if (num2 == item.configId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return;
		}
		int num3 = m_cacheElementIds.get_Item(num);
		if (m_hudBuffComponentPool.Count > 0)
		{
			TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(num3);
			GameObject gameObject = m_hudBuffComponentPool.Pop();
			gameObject.SetActive(value: true);
			HudBuffComponent component = gameObject.GetComponent<HudBuffComponent>();
			_randomPos.Set(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f);
			_randomPos.Normalize();
			SetContentVisible(visible: true);
			component.Show(data, m_cachedOnHudBuffHide);
			m_activeGoPool.Add(component.GetIndex(), gameObject);
			m_activeBuffComponentPool.Add(component.GetIndex(), component);
		}
		else
		{
			if (m_loadState == EHudBuffLoadState.Loading)
			{
				m_pendingConfigId = num3;
				m_hudBuffHandle.Completed += OnHudBuffLoadDoneForPending;
				return;
			}
			GameObject asset = m_hudBuffHandle.GetAsset<GameObject>();
			if (asset == null)
			{
				return;
			}
			GameObject go = UnityEngine.Object.Instantiate(asset);
			AddHudBuffComponent(go, isShow: true, num3);
		}
		m_cacheElementIds.RemoveAt(num);
		m_popTimer = BattleConfigManager.Data.buffTipsCd;
	}

	private void AddHudBuffComponent(GameObject go, bool isShow = false, int configId = 0)
	{
		Transform transform = go.transform;
		transform.SetParent(m_gameObject.transform);
		transform.localScale = new Vector3(0.44f, 0.44f, 0.44f);
		transform.localPosition = Vector3.zero;
		go.gameObject.SetActive(isShow);
		if (go == null)
		{
			return;
		}
		HudBuffComponent component = go.GetComponent<HudBuffComponent>();
		new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f).Normalize();
		component.SetIndex(m_componentIndex);
		m_componentIndex++;
		if (!isShow)
		{
			m_hudBuffComponentPool.Push(go);
			return;
		}
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(configId);
		if (data == null)
		{
			m_hudBuffComponentPool.Push(go);
			return;
		}
		SetContentVisible(visible: true);
		component.Show(data, m_cachedOnHudBuffHide);
		m_activeGoPool.Add(component.GetIndex(), go);
		m_activeBuffComponentPool.Add(component.GetIndex(), component);
	}

	private void SetContentVisible(bool visible)
	{
		if (!m_contentVisibilityInitialized || m_contentVisible != visible)
		{
			m_contentVisibilityInitialized = true;
			m_contentVisible = visible;
			m_DataHandler.SetVisible(visible, WorldHudDefine.EHudHideReason.AllChildHide);
			parent?.DoCulling(force: true);
		}
	}

	public override void OnReset()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		base.OnReset();
		m_contentVisibilityInitialized = false;
		m_contentVisible = false;
		if (m_monitorId != 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_entityId, m_monitorId);
		}
		m_monitorId = 0;
		m_entityId = 0;
		m_EntityHandle = null;
		foreach (GameObject value in m_activeGoPool.Values)
		{
			UnityEngine.Object.Destroy(value);
		}
		Enumerator<GameObject> enumerator2 = m_hudBuffComponentPool.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				UnityEngine.Object.Destroy(enumerator2.Current);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
		m_hudBuffHandle.Dispose();
		m_activeGoPool.Clear();
		m_activeBuffComponentPool.Clear();
		m_hudBuffComponentPool.Clear();
		m_removeList.Clear();
		m_aliveEntity = null;
		m_cacheElementIds.Clear();
		m_elementTipCd.Clear();
		m_popTimer = 0f;
	}

	public override void RefreshView()
	{
		base.RefreshView();
		m_popTimer -= Time.deltaTime;
		for (int num = m_elementTipCd.Count - 1; num >= 0; num--)
		{
			tipsCd value = m_elementTipCd.get_Item(num);
			value.cd -= Time.deltaTime;
			m_elementTipCd.set_Item(num, value);
			if (value.cd < 0f)
			{
				m_elementTipCd.RemoveAt(num);
			}
		}
		AddToView();
		foreach (KeyValuePair<int, HudBuffComponent> item in m_activeBuffComponentPool)
		{
			item.Value.Tick();
		}
		for (int i = 0; i < m_removeList.Count; i++)
		{
			int key = m_removeList.get_Item(i);
			if (m_activeGoPool.TryGetValue(key, out var value2))
			{
				value2.SetActive(value: false);
				m_hudBuffComponentPool.Push(value2);
				m_activeGoPool.Remove(key);
				m_activeBuffComponentPool.Remove(key);
			}
		}
		m_removeList.Clear();
		if (m_activeBuffComponentPool.Count == 0)
		{
			SetContentVisible(visible: false);
		}
		AliveEntity aliveEntity = m_aliveEntity;
		if (aliveEntity == null || aliveEntity.isAlive)
		{
			return;
		}
		foreach (KeyValuePair<int, HudBuffComponent> item2 in m_activeBuffComponentPool)
		{
			item2.Value.Hide();
		}
	}

	public override void CaculateTransform()
	{
		base.CaculateTransform();
		foreach (KeyValuePair<int, HudBuffComponent> item in m_activeBuffComponentPool)
		{
			HudBuffComponent value = item.Value;
			value.gameObject.transform.localRotation = Quaternion.identity;
			value.gameObject.transform.position = GetHitPosition();
		}
	}

	private void OnHudBuffLoadDoneForPending(AssetHandle handle)
	{
		m_hudBuffHandle.Completed -= OnHudBuffLoadDoneForPending;
		GameObject assetObject = handle.GetAssetObject<GameObject>();
		if (!(assetObject == null))
		{
			GameObject go = UnityEngine.Object.Instantiate(assetObject);
			AddHudBuffComponent(go, isShow: true, m_pendingConfigId);
		}
	}

	private void OnHudBuffHide(int index)
	{
		m_removeList.Add(index);
	}

	protected override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			return;
		}
		foreach (KeyValuePair<int, HudBuffComponent> item in m_activeBuffComponentPool)
		{
			item.Value.Hide();
		}
	}

	private Vector3 GetHitPosition()
	{
		Vector3 vector = m_EntityHandle.entity.data.transform.position;
		IModel model = (m_EntityHandle.entity as AliveEntity)?.model;
		if (model.gameObject.activeInHierarchy && model is ICollider collider)
		{
			Collider collider2 = collider.GetCollider(null);
			if (!collider2.IsNull() && collider2.enabled)
			{
				vector = collider2.bounds.center;
			}
		}
		Transform transform = model?.GetTransform("HitPoint");
		if ((bool)transform)
		{
			vector = transform.position;
		}
		Vector3 vector2 = CameraManager.mainCamera.transform.position - vector;
		return vector + vector2 * 0.5f;
	}
}
