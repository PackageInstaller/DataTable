using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterEffectQualitySystem : ISystem, IClass, IDeading, ITransmit
{
	private const int LOW_QUALITY_BUFF_ID = 600030;

	private EntityHandle m_entity;

	private AliveHandler m_handler;

	private ControlProperty m_controlProperty;

	public string className { get; set; } = "MonsterEffectQualitySystem";

	public bool isUpdateFrameAble { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_handler = entity.GetEntity<AliveEntity>().handler;
		m_controlProperty = entity.GetEntity<AliveEntity>().data.controlProperty;
		if (m_handler != null)
		{
			m_handler.elementEventHandler.RegisterElementEventHandler(OnElementEvent);
		}
		m_controlProperty?.SetForceLowQuality(force: false);
	}

	private void OnElementEvent(ElementEventInfo info)
	{
		if (Macro.MONSTER_EFFECT_LOW_QUALITY && info.configId == 600030 && m_controlProperty != null && !m_controlProperty.isForceLowQuality)
		{
			m_controlProperty.SetForceLowQuality(force: true);
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.ElementWillFree)
		{
			ElementWillFreeTransmitArgs elementWillFreeTransmitArgs = args as ElementWillFreeTransmitArgs;
			if (elementWillFreeTransmitArgs?.Element != null && elementWillFreeTransmitArgs.Element.elementId == 600030 && m_controlProperty != null && m_controlProperty.isForceLowQuality)
			{
				m_controlProperty.SetForceLowQuality(force: false);
			}
		}
	}

	void IDeading.OnDeading()
	{
		if (m_controlProperty != null && m_controlProperty.isForceLowQuality)
		{
			m_controlProperty.SetForceLowQuality(force: false);
		}
	}

	public void OnReset()
	{
		if (m_controlProperty != null && m_controlProperty.isForceLowQuality)
		{
			m_controlProperty.SetForceLowQuality(force: false);
		}
		if (m_handler != null)
		{
			m_handler.elementEventHandler.UnRegisterElementEventHandle(OnElementEvent);
		}
		m_entity = null;
		m_handler = null;
		m_controlProperty = null;
	}
}
