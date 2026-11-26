using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;

[Category("✫ Blackboard")]
public class SetEnumFlag : ActionTask
{
	[BlackboardOnly]
	[RequiredField]
	public readonly BBObjectParameter Variable = new BBObjectParameter(typeof(Enum));

	public readonly BBObjectParameter Flag = new BBObjectParameter(typeof(Enum));

	public readonly BBParameter<bool> Clear = new BBParameter<bool>();

	protected override string info => string.Format("{0} {1} for {2} flag", Clear.value ? "Clear" : "Set", Variable, Flag);

	protected override void OnExecute()
	{
		int num = (int)Variable.value;
		num = ((!Clear.value) ? (num | (int)Flag.value) : (num & ~(int)Flag.value));
		Variable.value = Enum.ToObject(Variable.varRef.varType, num);
		EndAction();
	}
}
