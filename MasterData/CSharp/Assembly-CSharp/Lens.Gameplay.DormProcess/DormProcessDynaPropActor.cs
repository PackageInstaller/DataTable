using System;
using Lens.Framework.Extension;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaPropActor : DormProcessActor
{
	public string DynaPropPrefabPath;

	public DormProcessDynaPropControl control { get; private set; }

	public override int ConfigId => 0;

	public override void Init()
	{
		base.Init();
		IsLoadCompleted = true;
		control = gameObject.GetOrAddComponent<DormProcessDynaPropControl>();
		control.CheckActorLoaded();
	}

	public override string ToString()
	{
		return $"动态物件{id}";
	}

	public override void Editor_Init()
	{
		base.Editor_Init();
		control = gameObject.GetOrAddComponent<DormProcessDynaPropControl>();
	}
}
