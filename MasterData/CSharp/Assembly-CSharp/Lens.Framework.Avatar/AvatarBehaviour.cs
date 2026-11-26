using UnityEngine;

namespace Lens.Framework.Avatar;

public class AvatarBehaviour : MonoBehaviour, IAvatar
{
	protected AgentProxy m_agentProxy;

	protected RenderBevAgent m_renderBev;

	protected BoneBevAgent m_boneAgent;

	protected BindPointBevAgent m_bindPointBev;

	protected TransformBevAgent m_transformQueryBev;

	protected ActiveBevAgent m_activeBev;

	protected ComponentBevAgent m_componentBev;

	protected ColliderBevAgent m_colliderBev;

	protected AvatarEffectAgent m_effectAgent;

	protected EntityBevAgent m_entityAgent;

	protected ShadowBevAgent m_shadowBev;

	public IAgentProxy agentProxy => m_agentProxy ?? (m_agentProxy = new AgentProxy(this));

	public RenderBevAgent renderBev => m_renderBev ?? (m_renderBev = agentProxy.Get<RenderBevAgent>());

	public BoneBevAgent boneBev => m_boneAgent ?? (m_boneAgent = agentProxy.Get<BoneBevAgent>());

	public BindPointBevAgent bindPointBev => m_bindPointBev ?? (m_bindPointBev = agentProxy.Get<BindPointBevAgent>());

	public TransformBevAgent transformBev => m_transformQueryBev ?? (m_transformQueryBev = agentProxy.Get<TransformBevAgent>());

	public ActiveBevAgent activeBev => m_activeBev ?? (m_activeBev = agentProxy.Get<ActiveBevAgent>());

	public ComponentBevAgent componentBev => m_componentBev ?? (m_componentBev = agentProxy.Get<ComponentBevAgent>());

	public ColliderBevAgent colliderBev => m_colliderBev ?? (m_colliderBev = agentProxy.Get<ColliderBevAgent>());

	public AvatarEffectAgent effectAgent => m_effectAgent ?? (m_effectAgent = agentProxy.Get<AvatarEffectAgent>());

	public EntityBevAgent entityAgent => m_entityAgent ?? (m_entityAgent = agentProxy.Get<EntityBevAgent>());

	public ShadowBevAgent shadowBev => m_shadowBev ?? (m_shadowBev = agentProxy.Get<ShadowBevAgent>());

	protected virtual void OnDestroy()
	{
		m_agentProxy?.RemoveAll();
	}
}
