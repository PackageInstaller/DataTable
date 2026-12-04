using UnityEngine;

namespace Flux;

public class FContextEvent : FEvent
{
	[Header("行为,ReadPoint为读取释放点，SavePoint为保存释放点")]
	public EContextEventBehavior ContextBehavior;
}
