using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapFxEffectNode : MapNode
{
	private int m_worldMapId;

	public int effectId;

	private LSortingOrderFromCanvas sortingOrder;

	private GameObject m_effectGo;

	private uint m_effectInstanceId;

	private TDWorldMapEffect m_effectTpl;

	private const string PATH_MAPNODE_EFFECT = "UI/Pages/Map/BigMap/cellMapFxEffectNode.prefab";

	public MapFxEffectNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapFxEffectNode.prefab";
	}

	public MapFxEffectNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapFxEffectNode.prefab";
	}

	public override void GenerateWithoutIcons(Transform parent, bool bIsMiniMap = false)
	{
		IsMiniMap = bIsMiniMap;
		Generate(parent, bIsMiniMap);
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		IsMiniMap = bIsMiniMap;
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		location = trans.Find("location").gameObject;
		locationTrans = location.GetComponent<RectTransform>();
		LoadEffectConfig();
		trans.Reset(parent);
	}

	private void LoadEffectConfig()
	{
		if (effectId <= 0)
		{
			return;
		}
		m_effectTpl = TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetData(effectId);
		if (m_effectTpl == null)
		{
			return;
		}
		string effectPath = GetEffectPath(m_effectTpl);
		if (string.IsNullOrEmpty(effectPath))
		{
			return;
		}
		m_effectInstanceId = PrefabManager.Instance.InstantiateAsync(effectPath, (uint instanceId, GameObject go) =>
		{
			if (!(go == null) && !(trans == null))
			{
				m_effectGo = go;
				if (m_effectGo != null)
				{
					Transform transform = m_effectGo.transform;
					transform.SetParent(trans, worldPositionStays: false);
					transform.localPosition = new Vector3(0f, 0f, transform.localPosition.z);
					transform.localRotation = Quaternion.identity;
					sortingOrder = m_effectGo.GetComponent<LSortingOrderFromCanvas>();
					CheckAndUpdateEffectState();
					SetVxSortingOrderCanvas();
				}
			}
		});
	}

	public new void SetVxSortingOrderCanvas()
	{
		if ((bool)sortingOrder)
		{
			sortingOrder.parentCanvas = trans.GetComponentInParent<Canvas>();
		}
	}

	public override void GetTraceMiniMapUiRefs(out LImage imgNodeOut, out GameObject locationOut, out RectTransform transOut)
	{
		imgNodeOut = ((trans != null) ? trans.GetComponentInChildren<LImage>(includeInactive: true) : null);
		locationOut = location;
		transOut = trans;
	}

	private string GetEffectPath(TDWorldMapEffect tpl)
	{
		if (tpl == null)
		{
			return null;
		}
		string[] array = (IsMiniMap ? tpl.miniEffect : tpl.effect);
		if ((array == null || array.Length == 0) && IsMiniMap)
		{
			array = tpl.effect;
		}
		if (array == null || array.Length == 0)
		{
			return null;
		}
		return array[0];
	}

	private void CheckAndUpdateEffectState()
	{
		if (!(m_effectTpl == null))
		{
			bool effectActive = CheckEffectCondition();
			SetEffectActive(effectActive);
		}
	}

	private bool CheckEffectCondition()
	{
		if (m_effectTpl == null)
		{
			return false;
		}
		string openCondi = m_effectTpl.openCondi;
		if (!string.IsNullOrEmpty(openCondi) && !WorldAdapter.CheckConditionIsComplete(openCondi, isGroup: true))
		{
			return false;
		}
		string closeCondi = m_effectTpl.closeCondi;
		if (!string.IsNullOrEmpty(closeCondi) && WorldAdapter.CheckConditionIsComplete(closeCondi, isGroup: true))
		{
			return false;
		}
		return true;
	}

	private void SetEffectActive(bool active)
	{
		if (m_effectGo != null)
		{
			m_effectGo.SetActive(active);
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		return CheckEffectCondition();
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		CheckAndUpdateEffectState();
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		if (!(trans == null) && trans.gameObject.activeSelf)
		{
			List<float> position = TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetData(effectId).position;
			trans.SetAnchoredPosition(position.get_Item(0), position.get_Item(1));
			trans.SetScale(1f, 1f, 1f);
		}
	}

	public override void SetName(string name)
	{
		base.name = name;
	}

	public override string GetName()
	{
		return name;
	}

	public override void SetWorldMapId(int worldMapId)
	{
		m_worldMapId = worldMapId;
	}

	public override int GetWorldMapId()
	{
		return m_worldMapId;
	}

	public override float GetAoiScale()
	{
		return 200f;
	}

	public override void OnReset()
	{
		if (m_effectInstanceId != 0)
		{
			PrefabManager.Instance.Destroy(m_effectInstanceId);
			m_effectInstanceId = 0u;
		}
		m_effectGo = null;
		m_effectTpl = default;
		effectId = 0;
		m_worldMapId = 0;
		base.OnReset();
	}

	public override void OnDestroy()
	{
		if (m_effectInstanceId != 0)
		{
			PrefabManager.Instance.Destroy(m_effectInstanceId);
			m_effectInstanceId = 0u;
		}
		m_effectGo = null;
		m_effectTpl = default;
		base.OnDestroy();
	}
}
