using System.Collections.Generic;

namespace Lens.Gameplay.UI;

public class UnlockCSCacheStore : BaseStore
{
	private Dictionary<int, bool> m_unlockCSCache = new Dictionary<int, bool>();

	private SystemUnlockStore _systemUnlockStore;

	private static bool isDirty;

	public override void Initialize()
	{
		isDirty = true;
	}

	public static void SetDirty()
	{
		isDirty = true;
	}

	public bool GetIsUnlock(int sysId)
	{
		if (isDirty)
		{
			m_unlockCSCache.Clear();
			isDirty = false;
		}
		bool value = false;
		if (!m_unlockCSCache.TryGetValue(sysId, out value))
		{
			value = GetIsUnlockFromLua(sysId);
			m_unlockCSCache.set_Item(sysId, value);
		}
		return value;
	}

	public bool GetIsUnlockFromLua(int sysId)
	{
		if (_systemUnlockStore == null)
		{
			_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		}
		return _systemUnlockStore.GetSystemIsOpen(sysId);
	}

	public override void Clear()
	{
		_systemUnlockStore = null;
		m_unlockCSCache.Clear();
		isDirty = true;
	}
}
