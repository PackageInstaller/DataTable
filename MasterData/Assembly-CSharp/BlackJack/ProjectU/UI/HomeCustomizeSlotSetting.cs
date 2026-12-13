using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class HomeCustomizeSlotSetting : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Tooltip("自定义位置类型")]
	public HomeSceneCustsomizePosType PosType;

	[Tooltip("场景自定义物件类型")]
	public HomeSceneCustsomizeObjectType ObjectType;

	[Tooltip("停留动作")]
	public string Animation;

	public bool mIsInUse;

	private ConfigDataHomeSceneCustsomizePosInfo m_posInfo;

	public Transform m_praticleTransform;

	public ConfigDataHomeSceneCustsomizePosInfo PosInfo => m_posInfo;

	private void OnDestroy()
	{
		DeSpawnEffect();
	}

	public void Init()
	{
		m_posInfo = ConfigDataLoader.Instance.GetConfigDataHomeSceneCustsomizePosInfo((int)PosType);
		if (m_posInfo == null)
		{
			Debug.LogError("in HomeCustomizeSlotSetting, conf is null !");
			return;
		}
		ObjectType = m_posInfo.ObjectType;
		AddSpawnEffect();
	}

	public void DeSpawnEffect()
	{
		if (m_praticleTransform != null)
		{
			Singleton<ParticleManager>.Instance._0024zob(m_praticleTransform);
			m_praticleTransform = null;
		}
	}

	public void AddSpawnEffect()
	{
		if (m_praticleTransform == null && m_posInfo != null && m_posInfo.EffectId != 0)
		{
			m_praticleTransform = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
			{
				EfxId = m_posInfo.EffectId,
				Offset = new Vector3(0f, 0f, 0f),
				Parent = gameObject.transform
			});
		}
	}

	public void UpdateEffectStatus()
	{
		if (m_praticleTransform != null)
		{
			m_praticleTransform.SetActiveSafely(mIsInUse);
		}
	}

	public void SetEffectActive(bool _1)
	{
		if (m_praticleTransform != null)
		{
			m_praticleTransform.SetActiveSafely(_1);
		}
	}

	public void EnableCollider(bool _1)
	{
		Collider component = gameObject.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = _1;
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (m_posInfo != null)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_CustomizeSlotClick, this);
		}
	}
}
