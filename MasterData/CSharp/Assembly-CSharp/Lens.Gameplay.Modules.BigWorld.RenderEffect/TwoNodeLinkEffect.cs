using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Effect;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class TwoNodeLinkEffect : IClass
{
	private EffectPool.EffectHandleRef m_linkEffect;

	private string m_audioPackName;

	private bool m_playAudio;

	private LightningLine m_lightningLine;

	private EffectOwnerType m_ownerType;

	public LinkNode firstNode { get; private set; }

	public LinkNode nextNode { get; private set; }

	public string mediaPackName { get; private set; }

	public int duration { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetMediaPackName(string mediaPackName)
	{
		this.mediaPackName = mediaPackName;
	}

	public void SetAudioPackName(string audioPackName, bool playAudio)
	{
		m_audioPackName = audioPackName;
		m_playAudio = playAudio;
	}

	public void SetFirstNode(LinkNode linkNode)
	{
		firstNode = linkNode;
	}

	public void SetNextNode(LinkNode linkNode)
	{
		nextNode = linkNode;
	}

	public void Link()
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (!(mediaPack == null))
		{
			string vfxPrefab = mediaPack.GetVfxPrefab(0);
			if (!string.IsNullOrEmpty(vfxPrefab))
			{
				m_linkEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, null);
				m_linkEffect.effectHandle.RegisterComplete(OnEffectLoad);
			}
		}
	}

	private void OnEffectLoad(IEffect arg1, EffectPool.EffectHandleRef arg2)
	{
		arg1.ReBindParent(null);
		AliveEntity entity = firstNode.entityNode?.GetEntity<AliveEntity>();
		m_ownerType = EffectUtil.GetEffectOwnerType(entity);
		arg1.isSkillSourceEffect = true;
		arg1.EffectOwnerType = m_ownerType;
		m_lightningLine = arg1.gameObject.GetComponentInChildren<LightningLine>();
		m_lightningLine.fadeAlpha = GetOwnerOpacity(m_ownerType);
		m_lightningLine.startPoint.transform.position = GetStartPosition();
		m_lightningLine.endPoint.transform.position = GetEndPosition();
		if (m_playAudio)
		{
			AliveEntity aliveEntity = firstNode.entityNode?.GetEntity<AliveEntity>();
			GameObject node = aliveEntity?.model?.gameObject ?? arg1.gameObject;
			bool isLocal = aliveEntity == null || EntityUtility.IsPlayerCampMainControl(aliveEntity.data);
			arg1.atomSourceWrap = ((!string.IsNullOrEmpty(m_audioPackName)) ? MediaPackUtility.MediaPackPlayAudioByAudioPack(node, m_audioPackName, arg1.transform, isLocal) : MediaPackUtility.MediaPackPlayAudioByMediaPack(node, mediaPackName, arg1.transform, isLocal));
		}
	}

	public void Update(float deltaTime)
	{
		if (m_lightningLine != null)
		{
			m_lightningLine.startPoint.transform.position = GetStartPosition();
			m_lightningLine.endPoint.transform.position = GetEndPosition();
			m_lightningLine.fadeAlpha = GetOwnerOpacity(m_ownerType);
		}
		duration += (int)(deltaTime * 1000f);
	}

	private static float GetOwnerOpacity(EffectOwnerType ownerType)
	{
		return ownerType switch
		{
			EffectOwnerType.SelfHero => EffectGlobalConfigData.HeroEffectOpacity, 
			EffectOwnerType.SelfPet => EffectGlobalConfigData.PetEffectOpacity, 
			EffectOwnerType.TeamMate => EffectGlobalConfigData.AllyEffectOpacity, 
			EffectOwnerType.Enemy => EffectGlobalConfigData.EnemyEffectOpacity, 
			_ => 1f, 
		};
	}

	private Vector3 GetStartPosition()
	{
		return firstNode.GetLinkPos();
	}

	private Vector3 GetEndPosition()
	{
		return nextNode.GetLinkPos();
	}

	public void DisLink()
	{
		if (m_linkEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_linkEffect);
			m_linkEffect = default;
		}
	}

	public void OnReset()
	{
		duration = 0;
		firstNode = null;
		nextNode = null;
		mediaPackName = null;
		m_audioPackName = null;
		m_playAudio = false;
		m_ownerType = EffectOwnerType.None;
		m_lightningLine = null;
		if (m_linkEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_linkEffect);
			m_linkEffect = default;
		}
	}
}
