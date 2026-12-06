using System.Collections.Generic;

public class SkillInfoManager
{
	private static SkillInfoManager _inst;

	private Dictionary<int, Dictionary<int, SkillInfo>> _dicSkillPool = new Dictionary<int, Dictionary<int, SkillInfo>>();

	public static SkillInfoManager inst
	{
		get
		{
			if (_inst == null)
			{
				_inst = new SkillInfoManager();
			}
			return _inst;
		}
	}

	public SkillInfo GetSkillInfo(SkillMode type, int skId, int skLv)
	{
		if (skId == 0 || skId == -1)
		{
			return null;
		}
		if (!_dicSkillPool.ContainsKey(skId))
		{
			_dicSkillPool.set_Item(skId, new Dictionary<int, SkillInfo>());
		}
		if (!_dicSkillPool.get_Item(skId).ContainsKey(skLv))
		{
			_dicSkillPool.get_Item(skId).set_Item(skLv, SkillInfo.Create(type, skId, skLv));
		}
		return _dicSkillPool.get_Item(skId).get_Item(skLv);
	}

	public void Clear()
	{
		_dicSkillPool.Clear();
	}
}
