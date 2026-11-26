using System;
using Lens.Framework.Extension;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaItemActor : DormProcessActor
{
	public int DynaItemId;

	public DormProcessDynaItemControl control { get; private set; }

	public override int ConfigId => DynaItemId;

	public override void Init()
	{
		base.Init();
		IsLoadCompleted = true;
		control = gameObject.GetOrAddComponent<DormProcessDynaItemControl>();
		control.CheckActorLoaded();
	}

	public override string ToString()
	{
		return $"动态道具{id}";
	}

	public override void Editor_Init()
	{
		base.Editor_Init();
		control = gameObject.GetOrAddComponent<DormProcessDynaItemControl>();
	}
}
