using System;
using Azur.Gameplay.Task;

namespace Azur.Gameplay.ActWait;

public class ActWaitUIData : ActWaitGroupData
{
	public EDialogType dialogType;

	public override void Init(EActWaitCreateOrigin origin, EActWaitObjectType type)
	{
		base.Init(origin, type);
	}

	public override void Clear()
	{
		base.Clear();
		dialogType = EDialogType.None;
	}

	public override Type GetObjectType()
	{
		return GetType();
	}
}
