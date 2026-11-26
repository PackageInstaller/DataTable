using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Lens.Framework;

namespace Azur.Gameplay.Core.CostProfiler;

public class CostProfiler
{
	private static int _OpenFlag = -1;

	private static int _LocalMax = 1024;

	private static Dictionary<object, CostModule> m_Modules;

	public static int MaxCache = 512;

	public static List<CostModule> m_Player2EditorData;

	public static int OpenFlag
	{
		get
		{
			if (_OpenFlag == -1)
			{
				_OpenFlag = 0;
			}
			return _OpenFlag;
		}
		set
		{
		}
	}

	public static bool Open => OpenFlag > 0;

	public static void BeginModule(string moduleName, object key, params object[] others)
	{
	}

	public static void EndModule(object key)
	{
	}

	public static void BeginRecord(object key, string recordKey, CostType mode = CostType.None, object caller = null, [CallerMemberName] string methodName = "")
	{
	}

	public static void EndRecord(object key, string recordKey, CostType mode = CostType.None, string remark = null, object caller = null, [CallerMemberName] string methodName = "")
	{
	}

	public static void AddRecord(int key, string recordKey, CostType mode, double duration)
	{
	}

	private static CostModule GetModule(object key, bool create = false)
	{
		if (m_Modules == null)
		{
			m_Modules = new Dictionary<object, CostModule>(10);
		}
		if (!m_Modules.TryGetValue(key, out var value) & create)
		{
			m_Modules.Add(key, value = ClassManager.Get<CostModule>());
			AddModule2EditorData(value);
		}
		return value;
	}

	private static void AddModule2EditorData(CostModule module)
	{
		if (m_Player2EditorData == null)
		{
			m_Player2EditorData = new List<CostModule>(MaxCache);
		}
		else if (m_Player2EditorData.Count > MaxCache)
		{
			int num = MaxCache / 2;
			for (int i = 0; i < num; i++)
			{
				ClassManager.Free(m_Player2EditorData.get_Item(i));
			}
			m_Player2EditorData = m_Player2EditorData.GetRange(m_Player2EditorData.Count - num, num);
		}
		m_Player2EditorData.Add(module);
	}
}
