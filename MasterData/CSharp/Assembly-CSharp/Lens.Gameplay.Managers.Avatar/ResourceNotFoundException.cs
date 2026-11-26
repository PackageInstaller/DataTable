using System;

namespace Lens.Gameplay.Managers.Avatar;

public class ResourceNotFoundException : Exception
{
	public ResourceNotFoundException(string message)
		: base(message)
	{
	}
}
