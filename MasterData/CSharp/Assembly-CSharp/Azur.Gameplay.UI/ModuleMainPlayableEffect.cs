using Azur.Gameplay.WorldPlayable;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableEffect : UIModule, IUpdateSystem
{
	protected const string EFFECT_RED_SCREEN = "effect_red_screen";

	protected GameObjectBinderWrapBool m_effectRedScreen;

	private EPlayableUIEffectType m_ActiveEffectType;

	private int m_OwnerPlayableId;

	private float m_RemainingTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_effectRedScreen = new GameObjectBinderWrapBool("effect_red_screen", bind);
	}

	public override void Created()
	{
		ResetEffectState();
	}

	public override void OnHide()
	{
		ResetEffectState();
		base.OnHide();
	}

	public override void OnClose()
	{
		ResetEffectState();
		base.OnClose();
	}

	public override void Destroy()
	{
		ResetEffectState();
		base.Destroy();
	}

	public void PlayEffect(int ownerPlayableId, EPlayableUIEffectType effectType, float duration)
	{
		if (IsSupportedEffect(effectType))
		{
			if (m_ActiveEffectType != EPlayableUIEffectType.None)
			{
				SetEffectVisible(m_ActiveEffectType, visible: false);
			}
			m_OwnerPlayableId = ownerPlayableId;
			m_ActiveEffectType = effectType;
			m_RemainingTime = ((duration > 0f) ? duration : (-1f));
			SetEffectVisible(effectType, visible: true);
		}
	}

	public void StopEffect(int ownerPlayableId, EPlayableUIEffectType effectType)
	{
		if (m_OwnerPlayableId == ownerPlayableId && m_ActiveEffectType == effectType)
		{
			ResetEffectState();
		}
	}

	public void StopAllEffects(int ownerPlayableId)
	{
		if (m_OwnerPlayableId == ownerPlayableId)
		{
			ResetEffectState();
		}
	}

	void IUpdateSystem.OnUpdate(float time)
	{
		if (!(m_RemainingTime <= 0f))
		{
			m_RemainingTime -= time;
			if (m_RemainingTime <= 0f)
			{
				ResetEffectState();
			}
		}
	}

	private static bool IsSupportedEffect(EPlayableUIEffectType effectType)
	{
		return effectType == EPlayableUIEffectType.RedScreen;
	}

	private void SetEffectVisible(EPlayableUIEffectType effectType, bool visible)
	{
		if (effectType == EPlayableUIEffectType.RedScreen)
		{
			m_effectRedScreen.Value = visible;
		}
	}

	private void ResetEffectState()
	{
		m_effectRedScreen.Value = false;
		m_ActiveEffectType = EPlayableUIEffectType.None;
		m_OwnerPlayableId = 0;
		m_RemainingTime = 0f;
	}
}
