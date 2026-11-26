using System.Collections.Generic;

namespace Gameplay.Modules.BigWorld.Core.Effect;

public class EffectGlobalConfigData
{
	private const float DefaultEffectMaxPercent = 1f;

	private const float DefaultHeroEffectOpacity = 1f;

	private const float DefaultPetEffectOpacity = 1f;

	private const float DefaultAllyEffectOpacity = 0.5f;

	private const float DefaultEnemyEffectOpacity = 1f;

	private static HashSet<EEffectGlobalForbidReason> m_ForbidReason = new HashSet<EEffectGlobalForbidReason>();

	private static float HeroEffectBackUp = 1f;

	private static float PetEffectBackUp = 1f;

	private static float AllyEffectBackUp = 0.5f;

	private static float EnemyEffectBackUp = 1f;

	public static float EffectMaxPercent { get; private set; } = 1f;

	public static float HeroEffectOpacity { get; private set; } = 1f;

	public static float PetEffectOpacity { get; private set; } = 1f;

	public static float AllyEffectOpacity { get; private set; } = 0.5f;

	public static float EnemyEffectOpacity { get; private set; } = 1f;

	public static void AddForbid(EEffectGlobalForbidReason reason)
	{
		if (m_ForbidReason.Add(reason) && m_ForbidReason.Count == 1)
		{
			HeroEffectBackUp = HeroEffectOpacity;
			PetEffectBackUp = PetEffectOpacity;
			AllyEffectBackUp = AllyEffectOpacity;
			EnemyEffectBackUp = EnemyEffectOpacity;
			HeroEffectOpacity = 1f;
			PetEffectOpacity = 1f;
			AllyEffectOpacity = 1f;
			EnemyEffectOpacity = 1f;
		}
	}

	public static void RemoveForbid(EEffectGlobalForbidReason reason)
	{
		if (m_ForbidReason.Remove(reason) && m_ForbidReason.Count == 0)
		{
			HeroEffectOpacity = HeroEffectBackUp;
			PetEffectOpacity = PetEffectBackUp;
			AllyEffectOpacity = AllyEffectBackUp;
			EnemyEffectOpacity = EnemyEffectBackUp;
		}
	}

	public void Reset()
	{
		m_ForbidReason.Clear();
		EffectMaxPercent = 1f;
		HeroEffectOpacity = 1f;
		PetEffectOpacity = 1f;
		AllyEffectOpacity = 0.5f;
		EnemyEffectOpacity = 1f;
		HeroEffectBackUp = 1f;
		PetEffectBackUp = 1f;
		AllyEffectBackUp = 0.5f;
		EnemyEffectBackUp = 1f;
	}

	public void SetEffectNumMaxPercent(float value)
	{
		EffectMaxPercent = value;
	}

	public void SetHeroEffectOpacity(float value)
	{
		if (m_ForbidReason.Count > 0)
		{
			HeroEffectBackUp = value;
		}
		else
		{
			HeroEffectOpacity = value;
		}
	}

	public void SetPetEffectOpacity(float value)
	{
		if (m_ForbidReason.Count > 0)
		{
			PetEffectBackUp = value;
		}
		else
		{
			PetEffectOpacity = value;
		}
	}

	public void SetAllyEffectOpacity(float value)
	{
		if (m_ForbidReason.Count > 0)
		{
			AllyEffectBackUp = value;
		}
		else
		{
			AllyEffectOpacity = value;
		}
	}

	public void SetEnemyEffectOpacity(float value)
	{
		if (m_ForbidReason.Count > 0)
		{
			EnemyEffectBackUp = value;
		}
		else
		{
			EnemyEffectOpacity = value;
		}
	}
}
