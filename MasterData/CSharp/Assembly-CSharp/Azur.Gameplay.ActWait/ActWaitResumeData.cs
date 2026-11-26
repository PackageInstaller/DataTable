using System;

namespace Azur.Gameplay.ActWait;

public class ActWaitResumeData : ActWaitGroupData
{
	public int conditionId;

	public int taskId;

	public int createNpcId;

	public int uniKey;

	public override void Init(EActWaitCreateOrigin origin, EActWaitObjectType type)
	{
		base.Init(origin, type);
	}

	public override void Clear()
	{
		base.Clear();
		conditionId = 0;
		taskId = 0;
		createNpcId = 0;
		uniKey = 0;
	}

	public override Type GetObjectType()
	{
		return GetType();
	}
}
