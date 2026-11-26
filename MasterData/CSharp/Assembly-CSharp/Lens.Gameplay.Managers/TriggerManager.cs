using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.Managers;

public class TriggerManager : Singleton<TriggerManager>
{
	public Dictionary<AbsTriggerReceiver, bool> receiverDic = new Dictionary<AbsTriggerReceiver, bool>();

	public static void Regist(AbsTriggerReceiver triggerReceiver)
	{
		if (Singleton<TriggerManager>.p_instance != null)
		{
			Singleton<TriggerManager>.p_instance.receiverDic.Add(triggerReceiver, value: true);
		}
	}

	public static void UnRegist(AbsTriggerReceiver triggerReceiver)
	{
		if (Singleton<TriggerManager>.p_instance != null)
		{
			Singleton<TriggerManager>.p_instance.receiverDic.Remove(triggerReceiver);
		}
	}
}
