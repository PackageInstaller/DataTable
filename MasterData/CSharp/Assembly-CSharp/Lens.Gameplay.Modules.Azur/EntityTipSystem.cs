using System.Collections.Generic;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class EntityTipSystem : ISystem, IClass, IUpdate, ITransmit
{
	protected EntityHandle m_entityHandle;

	protected EntityTipConst.EShowSource m_CurrentSource;

	protected float m_LastTime;

	protected int m_CfgId = -1;

	protected bool m_isShow;

	protected HashSet<EntityTipConst.EHideReason> m_HideReasons = new HashSet<EntityTipConst.EHideReason>();

	protected AliveEntity m_aliveEntityGet => m_entityHandle.GetEntity<AliveEntity>();

	protected WorldEntity m_worldEntityGet => m_entityHandle.GetEntity<WorldEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "EntityTipSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticLateUpdateCondition { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public void OnReset()
	{
		CloseTips();
		m_isShow = false;
		m_LastTime = 0f;
		m_entityHandle = null;
		m_CfgId = -1;
		m_HideReasons.Clear();
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
	}

	public void OnLateUpdate()
	{
		m_LastTime -= TimeManager.globalDeltaTime;
		if (m_LastTime <= 0f)
		{
			m_LastTime = 0f;
			CloseTips();
		}
		else if (m_HideReasons.Count == 0)
		{
			ShowTips();
		}
		else
		{
			CloseTips();
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.ShowEntityTips:
		{
			CommonArgs obj2 = args as CommonArgs;
			EntityTipConst.EShowSource value2 = obj2.GetValue<EntityTipConst.EShowSource>("ShowSource");
			float valueOrDefault2 = obj2.GetValueOrDefault("Duration", 9999999f);
			int num = obj2.GetValueOrDefault("OverrideId", -1);
			if (num <= 0)
			{
				WorldEntity worldEntityGet = m_worldEntityGet;
				if (worldEntityGet != null)
				{
					TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntityGet.worldData.spawnerId);
					if (data != null)
					{
						num = data.entityTip;
					}
				}
			}
			if (num > 0 && (m_LastTime < valueOrDefault2 || m_CfgId != num))
			{
				m_LastTime = valueOrDefault2;
				m_CurrentSource = value2;
				m_CfgId = num;
			}
			break;
		}
		case ETransmitType.CloseEntityTips:
			if ((args as CommonArgs).GetValue<EntityTipConst.EShowSource>("ShowSource") == m_CurrentSource)
			{
				m_LastTime = 0f;
			}
			break;
		case ETransmitType.SetEntityTipsVisible:
		{
			CommonArgs obj = args as CommonArgs;
			bool value = obj.GetValue<bool>("Visible");
			EntityTipConst.EHideReason valueOrDefault = obj.GetValueOrDefault("HideReason", EntityTipConst.EHideReason.Common);
			if (value)
			{
				m_HideReasons.Remove(valueOrDefault);
			}
			else
			{
				m_HideReasons.Add(valueOrDefault);
			}
			if (m_HideReasons.Count != 0)
			{
				CloseTips();
			}
			break;
		}
		case ETransmitType.ChangeModelActiveState:
			if (m_aliveEntityGet.data.controlProperty.show)
			{
				m_HideReasons.Remove(EntityTipConst.EHideReason.EntityHide);
			}
			else
			{
				m_HideReasons.Add(EntityTipConst.EHideReason.EntityHide);
			}
			if (m_HideReasons.Count != 0)
			{
				CloseTips();
			}
			break;
		}
	}

	private void ShowTips()
	{
		if (!m_isShow)
		{
			m_isShow = true;
		}
	}

	private void CloseTips()
	{
		if (m_isShow)
		{
			m_isShow = false;
		}
	}
}
