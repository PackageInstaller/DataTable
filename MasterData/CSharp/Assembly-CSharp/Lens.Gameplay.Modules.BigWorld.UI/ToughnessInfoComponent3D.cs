using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class ToughnessInfoComponent3D : CommonBarComponent3D
{
	private GameObject root;

	private LImage icon;

	private LTextMeshProUGUI num;

	private LImage dynamicNum;

	private bool m_enabled;

	private EWeakBreakState m_lastState;

	private int m_lastCount;

	private AssetOperation m_effectPrefabOperation;

	private GameObject m_effectObject;

	private int m_effectLoadVersion;

	private const string EffectPath = "UI/Pages/BattlePage/cellBossBuffIcon.prefab";

	private const string NumberPathFormat = "Assets/Arts/UI/Icon/BuffS/tex_word_skillsbattlel_{0:00}.png";

	private const int NumberMax = 9;

	private const string IconNodeName = "icon";

	private const string NumberNodeName = "num";

	private const string DynamicNumberNodeName = "dynamic_num";

	public override void Init(IHeadInfoComponent parent)
	{
		ReleaseEffect();
		base.Init(parent);
		if (!(m_aliveEntity.entity is AliveEntity { data: var data }))
		{
			SetVisible(visible: false);
			return;
		}
		m_enabled = IsNeedBreak() && IsDynamicToughnessEnabled(data);
		m_lastState = EWeakBreakState.None;
		m_lastCount = 0;
		if (!m_enabled)
		{
			SetVisible(visible: false);
			return;
		}
		int loadVersion = ++m_effectLoadVersion;
		m_effectPrefabOperation = AssetManager.Instance.LoadAssetAsync<GameObject>("UI/Pages/BattlePage/cellBossBuffIcon.prefab", EAssetOperationModule.UI, (AssetOperation operation) =>
		{
			OnEffectLoaded(loadVersion, operation);
		}, LoadPriority.High);
	}

	public override void MonoUpdate()
	{
		if (m_enabled && !(root == null))
		{
			Refresh();
		}
	}

	public override void Release()
	{
		m_enabled = false;
		m_lastState = EWeakBreakState.None;
		m_lastCount = 0;
		ReleaseEffect();
		base.Release();
	}

	private void OnEffectLoaded(int loadVersion, AssetOperation operation)
	{
		if (!m_enabled || loadVersion != m_effectLoadVersion)
		{
			if (operation.IsValid)
			{
				operation.Dispose(0f);
			}
			return;
		}
		m_effectPrefabOperation = operation;
		GameObject asset = operation.GetAsset<GameObject>();
		if (!operation.Success || asset == null)
		{
			if (m_effectPrefabOperation.IsValid)
			{
				m_effectPrefabOperation.Dispose(0f);
			}
			m_effectPrefabOperation = default;
			return;
		}
		GameObject gameObject = Object.Instantiate(asset, transform);
		gameObject.SetActive(value: false);
		m_effectObject = gameObject;
		ApplyEffectLayout(gameObject);
		if (BindEffect(gameObject))
		{
			m_lastCount = -1;
			Refresh();
		}
	}

	private void ApplyEffectLayout(GameObject effect)
	{
		if (effect.transform is RectTransform rectTransform)
		{
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.sizeDelta = new Vector2(50f, 50f);
		}
		effect.transform.localPosition = Vector3.zero;
		effect.transform.localRotation = Quaternion.identity;
		effect.transform.localScale = Vector3.one * 0.8f;
	}

	private bool BindEffect(GameObject effect)
	{
		root = effect;
		icon = null;
		dynamicNum = null;
		num = null;
		LImage[] componentsInChildren = effect.GetComponentsInChildren<LImage>(includeInactive: true);
		foreach (LImage lImage in componentsInChildren)
		{
			string text = lImage.gameObject.name;
			if (!(text == "icon"))
			{
				if (text == "dynamic_num")
				{
					dynamicNum = lImage;
				}
			}
			else
			{
				icon = lImage;
			}
		}
		LTextMeshProUGUI[] componentsInChildren2 = effect.GetComponentsInChildren<LTextMeshProUGUI>(includeInactive: true);
		foreach (LTextMeshProUGUI lTextMeshProUGUI in componentsInChildren2)
		{
			if (lTextMeshProUGUI.gameObject.name == "num")
			{
				num = lTextMeshProUGUI;
				break;
			}
		}
		if (icon == null || num == null || dynamicNum == null)
		{
			MJLog.LogError("ToughnessInfoComponent3D effect node binding failed", ELogModule.UIMgr);
			SetVisible(visible: false);
			return false;
		}
		return true;
	}

	private void ReleaseEffect()
	{
		m_effectLoadVersion++;
		if (m_effectObject != null)
		{
			Object.Destroy(m_effectObject);
		}
		m_effectObject = null;
		if (m_effectPrefabOperation.IsValid)
		{
			m_effectPrefabOperation.Dispose();
		}
		m_effectPrefabOperation = default;
		root = null;
		icon = null;
		num = null;
		dynamicNum = null;
	}

	private void Refresh()
	{
		if (!(m_aliveEntity.entity is AliveEntity aliveEntity))
		{
			return;
		}
		EWeakBreakState weakState = aliveEntity.data.controlProperty.GetWeakState();
		int breakCount = GetBreakCount(aliveEntity.data);
		if (breakCount < 1)
		{
			SetVisible(visible: false);
			m_lastState = weakState;
			m_lastCount = breakCount;
			return;
		}
		bool flag = weakState == EWeakBreakState.WeakBreaking;
		SetVisible(!flag);
		if (breakCount != m_lastCount)
		{
			if (num != null)
			{
				num.text = breakCount.ToString();
			}
			RefreshNumberImage(breakCount);
		}
		m_lastState = weakState;
		m_lastCount = breakCount;
	}

	private void RefreshNumberImage(int count)
	{
		int num = Mathf.Clamp(count, 0, 9);
		string path = $"Assets/Arts/UI/Icon/BuffS/tex_word_skillsbattlel_{num:00}.png";
		if (dynamicNum != null)
		{
			dynamicNum.LoadSprite(path, isAtlas: true, ELImageLoadType.ForceSync);
		}
	}

	private void SetVisible(bool visible)
	{
		if (root != null && root.activeSelf != visible)
		{
			root.SetActive(visible);
		}
	}

	private int GetBreakCount(AliveData data)
	{
		return data.aliveProperty.lookupBreakCount;
	}

	private bool IsDynamicToughnessEnabled(AliveData data)
	{
		return data.aliveProperty.dynamicToughnessEnabled;
	}
}
