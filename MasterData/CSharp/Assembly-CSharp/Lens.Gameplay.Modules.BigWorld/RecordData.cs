using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class RecordData : IClass
{
	public int configId;

	public long guid;

	public float recordDamageValue;

	public float recordReceiveDamageValue;

	public float recordHealValue;

	public float recordKilledPetCount;

	public float recordDesDefTowerCount;

	public float recordDesBaseTowerCount;

	public ECampType campType;

	public bool notRecord;

	public bool dead;

	public EEntityType entityType;

	private float m_curHp;

	public int level;

	public float curHp
	{
		get
		{
			return m_curHp;
		}
		set
		{
			if (value <= 0f)
			{
				m_curHp = 0f;
				return;
			}
			dead = false;
			m_curHp = value;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		guid = 0L;
		recordDamageValue = 0f;
		recordReceiveDamageValue = 0f;
		recordHealValue = 0f;
		recordKilledPetCount = 0f;
		recordDesDefTowerCount = 0f;
		recordDesBaseTowerCount = 0f;
		campType = ECampType.None;
		notRecord = false;
		configId = 0;
		dead = false;
		m_curHp = 0f;
		level = 0;
	}
}
