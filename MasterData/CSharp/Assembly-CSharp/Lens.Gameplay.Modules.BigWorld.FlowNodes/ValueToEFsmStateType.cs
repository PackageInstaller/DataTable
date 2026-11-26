using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("转为类型成3C枚举List", 0)]
[Category("WorldNodes/Variables/ValueChange")]
[Description("输出一个枚举List<T>")]
public class ValueToEFsmStateType : ValueToEnumType<EFsmStateType>
{
	[Name("需要转换的黑板值", 0)]
	[SerializeField]
	[ExposeField]
	protected BBParameter<long> m_stateParams;

	public override string name => $"转为类型{GetChangeValue()}";

	public override EFsmStateType GetChangeValue()
	{
		if (m_stateParams == null)
		{
			return EFsmStateType.None;
		}
		return (EFsmStateType)m_stateParams.GetValue();
	}
}
