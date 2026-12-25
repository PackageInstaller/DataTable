using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

[Serializable]
public class DemonRefiningFurnace
{
	public enum State
	{
		Idle,
		Refining,
		Complete,
		Failure
	}

	public RefineDemonGameContext m_refineDemonGameContext;

	public int m_index;

	public RefineDemonFireLevel m_fireLevel;

	public int m_refineMillSeconds;

	public int m_weaponId;

	public List<int> m_gemIds;

	public int m_demonId;

	public State m_state;

	public int m_completeStartSeconds;

	public int m_completeEndSeconds;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace, State> _0024SRb;

	public event Action<DemonRefiningFurnace, State> EventOnFurnaceStateUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace, State> action = _0024SRb;
			Action<DemonRefiningFurnace, State> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace, State> value2 = (Action<DemonRefiningFurnace, State>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024SRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace, State> action = _0024SRb;
			Action<DemonRefiningFurnace, State> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace, State> value2 = (Action<DemonRefiningFurnace, State>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024SRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static DemonRefiningFurnace _0024NSc(RefineDemonGameContext p1, int p2)
	{
		return new DemonRefiningFurnace
		{
			m_refineDemonGameContext = p1,
			m_index = p2,
			m_fireLevel = RefineDemonFireLevel.RefineDemonFireLevel_LowFire,
			m_refineMillSeconds = 0,
			m_weaponId = 0,
			m_gemIds = new List<int>(),
			m_demonId = 0,
			m_state = State.Idle,
			m_completeStartSeconds = 0,
			m_completeEndSeconds = 0
		};
	}

	public void _0024oSc(int p1)
	{
		if (m_state == State.Idle)
		{
			return;
		}
		m_refineMillSeconds += p1;
		if (m_refineMillSeconds < m_completeStartSeconds * 1000)
		{
			return;
		}
		if (m_completeEndSeconds == 0 || m_refineMillSeconds < m_completeEndSeconds * 1000)
		{
			if (m_state != State.Complete)
			{
				_0024rSc(State.Complete);
			}
		}
		else if (m_state != State.Failure)
		{
			_0024rSc(State.Failure);
		}
	}

	public bool _0024OSc()
	{
		m_weaponId = 0;
		m_gemIds.Clear();
		m_demonId = 0;
		m_completeStartSeconds = 0;
		m_completeEndSeconds = 0;
		m_refineMillSeconds = 0;
		_0024rSc(State.Idle);
		return true;
	}

	public int _0024pSc()
	{
		int num = _0024QSc();
		if (num != 0)
		{
			return num;
		}
		int num2 = 2 + m_gemIds.Count;
		if (num2 < 3 || num2 > 5)
		{
			DebugUtility._0024WDb($"炼妖材料数量错误 matCount:{num2}");
			return -1;
		}
		ConfigDataRefineDemonOrderRecipeFireInfo configDataRefineDemonOrderRecipeFireInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderRecipeFireInfo(num2);
		if (configDataRefineDemonOrderRecipeFireInfo == null)
		{
			DebugUtility._0024WDb($"炼妖材料数量错误 matCount:{num2}");
			return -1;
		}
		List<int> list = null;
		switch (m_fireLevel)
		{
		case RefineDemonFireLevel.RefineDemonFireLevel_LowFire:
			list = configDataRefineDemonOrderRecipeFireInfo.LowFireRefineTime;
			break;
		case RefineDemonFireLevel.RefineDemonFireLevel_MediumFire:
			list = configDataRefineDemonOrderRecipeFireInfo.MediumFireRefineTime;
			break;
		case RefineDemonFireLevel.RefineDemonFireLevel_HighFire:
			list = configDataRefineDemonOrderRecipeFireInfo.HighFireRefineTime;
			break;
		}
		m_completeStartSeconds = list.get_Item(0);
		m_completeEndSeconds = ((list.Count == 2) ? list.get_Item(1) : 0);
		m_refineMillSeconds = 0;
		_0024rSc(State.Refining);
		return 0;
	}

	public RefineDemonOrder _0024PSc()
	{
		if (m_refineDemonGameContext.m_receivedOrders.Count == 0)
		{
			return null;
		}
		RefineDemonOrder refineDemonOrder = _0024qSc(p1: true);
		if (refineDemonOrder != null)
		{
			return refineDemonOrder;
		}
		return _0024qSc(p1: false);
	}

	private RefineDemonOrder _0024qSc(bool p1)
	{
		foreach (RefineDemonOrder receivedOrder in m_refineDemonGameContext.m_receivedOrders)
		{
			if (receivedOrder.m_isConditionalOrder != p1 || receivedOrder.m_requiredWeaponId != m_weaponId || receivedOrder.m_requiredDemonId != m_demonId || receivedOrder.m_requiredGemIds.Count != m_gemIds.Count)
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < receivedOrder.m_requiredGemIds.Count; i++)
			{
				if (receivedOrder.m_requiredGemIds.get_Item(i) != m_gemIds.get_Item(i))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return receivedOrder;
			}
		}
		return null;
	}

	private int _0024QSc()
	{
		if (m_state != State.Idle)
		{
			return 1;
		}
		if (m_weaponId == 0)
		{
			return 2;
		}
		if (m_gemIds.Count == 0)
		{
			return 3;
		}
		if (m_demonId == 0)
		{
			return 4;
		}
		return 0;
	}

	private void _0024rSc(State p1)
	{
		State state = m_state;
		m_state = p1;
		if (_0024SRb != null)
		{
			_0024SRb(this, state);
		}
	}

	public bool _0024RSc()
	{
		if (m_demonId == 0 && m_weaponId == 0)
		{
			return m_gemIds.Count == 0;
		}
		return false;
	}

	public float _0024sSc()
	{
		if (m_state == State.Idle)
		{
			return 0f;
		}
		int num = 0;
		num = ((m_fireLevel != RefineDemonFireLevel.RefineDemonFireLevel_LowFire) ? (m_completeEndSeconds + 3) : (m_completeStartSeconds * 2));
		float val = (float)m_refineMillSeconds * 1f / (float)(num * 1000);
		return Math.Min(1f, val);
	}

	public int _0024SSc()
	{
		return 0 + ((m_weaponId != 0) ? 1 : 0) + ((m_demonId != 0) ? 1 : 0) + m_gemIds.Count;
	}

	public ConfigDataRefineDemonOrderRecipeFireInfo _0024tSc()
	{
		return ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(m_refineDemonGameContext.m_entryId).GetRecipeFireInfo(_0024SSc());
	}
}
