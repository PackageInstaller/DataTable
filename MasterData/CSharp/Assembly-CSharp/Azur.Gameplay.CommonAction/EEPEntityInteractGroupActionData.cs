using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityInteractGroupActionData : EEPEntityDoubleGroupActionData
{
	[Tooltip("全部正确才算正确；要个体分别处理请用组内Action包裹；目前假设配置的目标组中的对象如果是可破坏物则为正确")]
	public EEPSubActionData correctSubAction = new EEPSubActionData();

	[Tooltip("只要有错误的就算错；要个体分别处理请用组内Action包裹；目前假设配置的目标组中的对象如果非可破坏物则为错误")]
	public EEPSubActionData wrongSubAction = new EEPSubActionData();
}
