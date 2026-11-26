using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class BuffStore : BaseStore
{
	private Dictionary<uint, WordBuffInfo> _worlfBuffs = new Dictionary<uint, WordBuffInfo>();

	public override void Initialize()
	{
	}

	public void SyncWorldBuff(CSWordBuffSync info)
	{
		if (info.updateBuffs != null)
		{
			foreach (WordBuffInfo updateBuff in info.updateBuffs)
			{
				if (_worlfBuffs.ContainsKey(updateBuff.buffId))
				{
					_worlfBuffs.set_Item(updateBuff.buffId, updateBuff);
				}
				else
				{
					_worlfBuffs.Add(updateBuff.buffId, updateBuff);
				}
			}
		}
		if (info.delBuffs == null)
		{
			return;
		}
		uint[] delBuffs = info.delBuffs;
		foreach (uint key in delBuffs)
		{
			if (_worlfBuffs.ContainsKey(key))
			{
				_worlfBuffs.Remove(key);
			}
		}
	}

	public Dictionary<uint, WordBuffInfo> GetBuffs()
	{
		return _worlfBuffs;
	}

	public override void Clear()
	{
		_worlfBuffs.Clear();
	}
}
