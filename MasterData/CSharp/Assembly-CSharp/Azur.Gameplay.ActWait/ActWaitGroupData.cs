using System;

namespace Azur.Gameplay.ActWait;

public class ActWaitGroupData
{
	public EActWaitCreateOrigin objOrigin { get; set; }

	public EActWaitObjectType objType { get; set; }

	public virtual void Init(EActWaitCreateOrigin origin, EActWaitObjectType type)
	{
		objOrigin = origin;
		objType = type;
	}

	public virtual void Clear()
	{
		objOrigin = EActWaitCreateOrigin.Invalid;
		objType = EActWaitObjectType.Invalid;
	}

	public virtual Type GetObjectType()
	{
		return GetType();
	}
}
