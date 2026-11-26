using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

internal class PrioritySelector_0 : BTComposite
{
	[SerializeField]
	public List<BBParameter<float>> priorities;
}
