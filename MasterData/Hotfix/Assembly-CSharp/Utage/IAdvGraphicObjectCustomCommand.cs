using System;

namespace Utage;

public interface IAdvGraphicObjectCustomCommand
{
	void SetCommandArg(AdvCommand command, Action onComplete);
}
