using UnityEngine;

namespace Lens.Framework.Avatar;

public interface IAvatar
{
	GameObject gameObject { get; }

	Transform transform { get; }

	IAgentProxy agentProxy { get; }
}
