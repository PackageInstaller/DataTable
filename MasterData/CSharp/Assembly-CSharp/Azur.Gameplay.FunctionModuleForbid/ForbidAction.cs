using Lens.Framework;

namespace Azur.Gameplay.FunctionModuleForbid;

public abstract class ForbidAction : IClass
{
	public abstract bool allowMultiple { get; }

	public abstract uint objIndex { get; set; }

	public abstract int version { get; set; }

	internal virtual void OnForbid()
	{
	}

	internal virtual void OnForbidEnd()
	{
	}

	internal virtual void OnForbidReasonAdd(bool isCustom, EForbidReasonType reasonType, string customReasonType)
	{
	}

	internal virtual void OnForbidReasonRemove(bool isCustom, EForbidReasonType reasonType, string customReasonType)
	{
	}

	internal virtual void OnReqRefuseWhenForbid()
	{
	}

	public abstract void OnReset();
}
