using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityPlayMediaPackAction : EEPEntityGroupAction
{
	private string m_MediaPackageName;

	private EEPBindBodyType m_BindBodyType;

	private Vector3 m_BindOffset;

	private Vector3 m_BindRotate;

	private Vector3 m_BindScale;

	private bool m_IsFixedDuration;

	private float m_Duration;

	private Dictionary<int, int> m_MediaPackHandlerIds = new Dictionary<int, int>();

	private float m_PassTime;

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEntityPlayMediaPackActionData configEEPData = GetConfigEEPData<EEPEntityPlayMediaPackActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_MediaPackageName = configEEPData.mediaPackageName;
		m_BindBodyType = configEEPData.bindBodyType;
		m_BindOffset = configEEPData.bindOffset;
		m_BindRotate = configEEPData.bindRotate;
		m_BindScale = configEEPData.bindScale;
		m_IsFixedDuration = configEEPData.isFixedDuration;
		m_Duration = configEEPData.duration;
		if (string.IsNullOrEmpty(m_MediaPackageName))
		{
			MJLog.LogError("EEPEntityPlayMediaPackAction::OnExecute, mediaPackageName is null", ELogModule.EEP);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (m_IsFixedDuration && Mathf.Approximately(m_Duration, 0f))
		{
			MJLog.LogError("EEPEntityPlayMediaPackAction::OnExecute, isFixedDuration but duration is 0", ELogModule.EEP);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		bool flag = InitActionEntities(configEEPData, list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!flag)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_MediaPackHandlerIds.Clear();
		float timeInSeconds = (m_IsFixedDuration ? m_Duration : (-1f));
		string bindPoint = ((m_BindBodyType == EEPBindBodyType.None) ? "" : m_BindBodyType.ToString());
		foreach (int entityId in m_EntityIdList)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity != null)
			{
				int num = MediaPackUtility.MediaPackPlay(m_MediaPackageName, aliveEntity, timeInSeconds, EEffectBindType.Local, bindPoint, m_BindOffset, EEffectBindTarget.Self, isUseWorldEffectScale: false, m_BindRotate, m_BindScale);
				if (num > 0)
				{
					m_MediaPackHandlerIds.set_Item(entityId, num);
				}
			}
		}
		if (m_IsFixedDuration)
		{
			m_PassTime = 0f;
			SetStatus(ECommonActionStatus.Running);
		}
		else
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsFixedDuration)
		{
			m_PassTime += deltaTime;
			if (m_PassTime >= m_Duration)
			{
				SetStatus(ECommonActionStatus.Success);
			}
		}
	}

	protected override void OnStop()
	{
		if (m_IsFixedDuration)
		{
			foreach (KeyValuePair<int, int> mediaPackHandlerId in m_MediaPackHandlerIds)
			{
				int key = mediaPackHandlerId.Key;
				int value = mediaPackHandlerId.Value;
				if (value > 0)
				{
					EntityHandle aliveEntity = EntityManager.GetAliveEntity(key);
					if (aliveEntity != null)
					{
						MediaPackUtility.MediaPackRemove(aliveEntity, value);
					}
				}
			}
		}
		m_MediaPackHandlerIds.Clear();
		base.OnStop();
	}
}
