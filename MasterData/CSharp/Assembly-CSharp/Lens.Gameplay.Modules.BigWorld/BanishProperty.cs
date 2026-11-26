using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BanishProperty : BaseProperty
{
	private int m_canBeSelectedCounter;

	private int m_canShowHPBarCounter;

	private int m_canShowInMiniMapCounter;

	private MixBool m_canBeCollided;

	public bool canBeSelected => m_canBeSelectedCounter == 0;

	public bool canBeCollided => m_canBeCollided.Value;

	public bool canShowHPBar => m_canShowHPBarCounter == 0;

	public bool canShowInMiniMap => m_canShowInMiniMapCounter == 0;

	public BanishProperty()
	{
		m_canBeSelectedCounter = 0;
		m_canShowHPBarCounter = 0;
		m_canShowInMiniMapCounter = 0;
	}

	public override void Initialize(AliveData data)
	{
		base.Initialize(data);
		m_canBeCollided = ClassManager.Get<MixBool>();
		m_canBeCollided.Init(defaultValue: true);
	}

	public void SetCanBeSelected(bool b)
	{
		if (b)
		{
			m_canBeSelectedCounter = MyMath.Max(0, m_canBeSelectedCounter - 1);
		}
		else
		{
			m_canBeSelectedCounter++;
		}
	}

	public void SetCanBeCollided(string tag, MixBool.ETriState eTriState)
	{
		m_canBeCollided?.Set(tag, eTriState);
	}

	public void SetCanShowHPBar(bool b)
	{
		if (b)
		{
			m_canShowHPBarCounter = MyMath.Max(0, m_canShowHPBarCounter - 1);
		}
		else
		{
			m_canShowHPBarCounter++;
		}
	}

	public void SetCanShowInMiniMap(bool b)
	{
		if (b)
		{
			m_canShowInMiniMapCounter = MyMath.Max(0, m_canShowInMiniMapCounter - 1);
		}
		else
		{
			m_canShowInMiniMapCounter++;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_canBeSelectedCounter = 0;
		m_canShowHPBarCounter = 0;
		m_canShowInMiniMapCounter = 0;
		if (m_canBeCollided != null)
		{
			ClassManager.Free(m_canBeCollided);
			m_canBeCollided = null;
		}
	}
}
