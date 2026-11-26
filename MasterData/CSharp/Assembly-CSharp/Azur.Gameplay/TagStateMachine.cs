using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay;

public class TagStateMachine : IClass
{
	public Action<ETagStateFsmType, ETagStateFsmType> onFsmChanged;

	private Dictionary<ETagStateFsmType, ITagFsm> m_fsmMap = new Dictionary<ETagStateFsmType, ITagFsm>();

	private ITagState m_tagState;

	private static Dictionary<ETagStateFsmType, Type> typeMap = new Dictionary<ETagStateFsmType, Type>
	{
		{
			ETagStateFsmType.Active,
			typeof(TagStateActive)
		},
		{
			ETagStateFsmType.Inactive,
			typeof(TagStateInactive)
		},
		{
			ETagStateFsmType.Dependence,
			typeof(TagStateDependence)
		},
		{
			ETagStateFsmType.Wait,
			typeof(TagStateWait)
		}
	};

	public ETagStateFsmType preType { get; private set; }

	public ETagStateFsmType curType { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(ITagState tagState)
	{
		m_tagState = tagState;
	}

	public bool ChangeState(ETagStateFsmType stateFsmType)
	{
		if (curType == stateFsmType)
		{
			return false;
		}
		if (m_fsmMap.TryGetValue(curType, out var value))
		{
			value.OnLeave();
		}
		preType = curType;
		curType = stateFsmType;
		if (!m_fsmMap.TryGetValue(curType, out var value2) && typeMap.TryGetValue(curType, out var value3))
		{
			value2 = ClassManager.Get(value3) as ITagFsm;
			value2.tagState = m_tagState;
			m_fsmMap.set_Item(curType, value2);
		}
		value2?.OnEnter();
		onFsmChanged?.Invoke(curType, preType);
		return true;
	}

	public void OnReset()
	{
		foreach (KeyValuePair<ETagStateFsmType, ITagFsm> item in m_fsmMap)
		{
			ClassManager.Free(item.Value);
		}
		curType = ETagStateFsmType.Inactive;
		preType = ETagStateFsmType.Inactive;
		m_tagState = null;
		m_fsmMap.Clear();
	}
}
