using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class AzurPlayCommonDegradeItem : IWorldDegradeItem
{
	private int m_degradeParam = 100;

	private int m_snapshotParam = 100;

	private int m_updateAccumulator;

	private float m_pendingDeltaTime;

	public string name { get; }

	public Macro.EWorldDegradeSlot slot { get; }

	public EWorldDegradeTiming timing { get; }

	public bool isDegrading { get; private set; }

	public AzurPlayCommonDegradeItem(string name, Macro.EWorldDegradeSlot slot, EWorldDegradeTiming timing = EWorldDegradeTiming.StartBattle)
	{
		this.name = name;
		this.slot = slot;
		this.timing = timing;
	}

	public static AzurPlayCommonDegradeItem Register(string name, Macro.EWorldDegradeSlot slot)
	{
		AzurPlayCommonDegradeItem azurPlayCommonDegradeItem = new AzurPlayCommonDegradeItem(name, slot);
		Singleton<WorldBattleDegradeManager>.GetInstance().RegisterItem(azurPlayCommonDegradeItem);
		return azurPlayCommonDegradeItem;
	}

	public static void Unregister(ref AzurPlayCommonDegradeItem item)
	{
		if (item != null)
		{
			if (Singleton<WorldBattleDegradeManager>.isInstanced)
			{
				Singleton<WorldBattleDegradeManager>.Instance.UnregisterItem(item);
			}
			else
			{
				item.ExitDegrade();
			}
			item = null;
		}
	}

	public void EnterDegrade(int degradeParam)
	{
		if (!isDegrading)
		{
			m_snapshotParam = m_degradeParam;
			m_degradeParam = WorldDegradeParam.Clamp(degradeParam);
			m_updateAccumulator = 0;
			if (m_degradeParam <= 0)
			{
				m_pendingDeltaTime = 0f;
			}
			isDegrading = true;
		}
	}

	public void ExitDegrade()
	{
		if (isDegrading)
		{
			isDegrading = false;
			m_degradeParam = m_snapshotParam;
			m_updateAccumulator = 0;
		}
	}

	public bool TryGetUpdateDeltaTime(float deltaTime, out float updateDeltaTime)
	{
		updateDeltaTime = 0f;
		if (m_degradeParam >= 100)
		{
			updateDeltaTime = m_pendingDeltaTime + deltaTime;
			m_pendingDeltaTime = 0f;
			return true;
		}
		if (m_degradeParam <= 0)
		{
			m_pendingDeltaTime = 0f;
			return false;
		}
		m_pendingDeltaTime += deltaTime;
		m_updateAccumulator += m_degradeParam;
		if (m_updateAccumulator < 100)
		{
			return false;
		}
		m_updateAccumulator -= 100;
		updateDeltaTime = m_pendingDeltaTime;
		m_pendingDeltaTime = 0f;
		return true;
	}
}
