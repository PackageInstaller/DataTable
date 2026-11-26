using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.ActWait;

public class ActWaitCreateHandle : ActWaitHandleBase
{
	private Dictionary<EActWaitObjectType, QueueMatrix<IWait>> m_ActWaitListDic;

	private Dictionary<IWait, EActWaitObjectType> m_ActWaitTypes;

	public override void OnCreate()
	{
		base.OnCreate();
		m_ActWaitListDic = new Dictionary<EActWaitObjectType, QueueMatrix<IWait>>();
		m_ActWaitTypes = new Dictionary<IWait, EActWaitObjectType>();
	}

	public override void OnInit()
	{
		base.OnInit();
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		m_ActWaitTypes.Clear();
	}

	public IWait GetIWaitObject(EActWaitObjectType type)
	{
		if (m_ActWaitListDic.ContainsKey(type))
		{
			QueueMatrix<IWait> queueMatrix = m_ActWaitListDic.get_Item(type);
			if (queueMatrix.CanDequeue())
			{
				IWait wait = queueMatrix.Dequeue();
				m_ActWaitTypes.set_Item(wait, type);
				wait.Clear();
				wait.Create();
				return wait;
			}
		}
		IWait actWaitObject = ActWaitDefine.GetActWaitObject(type);
		m_ActWaitTypes.set_Item(actWaitObject, type);
		actWaitObject.Create();
		return actWaitObject;
	}

	public void DeleteIWaitObject(IWait waitObject)
	{
		if (m_ActWaitTypes.ContainsKey(waitObject))
		{
			EActWaitObjectType key = m_ActWaitTypes.get_Item(waitObject);
			m_ActWaitTypes.Remove(waitObject);
			waitObject.Clear();
			waitObject.Destroy();
			if (m_ActWaitListDic.ContainsKey(key))
			{
				m_ActWaitListDic.get_Item(key).Enqueue(waitObject);
				return;
			}
			QueueMatrix<IWait> queueMatrix = new QueueMatrix<IWait>();
			m_ActWaitListDic.set_Item(key, queueMatrix);
			queueMatrix.Enqueue(waitObject);
		}
	}
}
