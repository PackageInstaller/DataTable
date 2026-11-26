using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;

[Serializable]
public sealed class SerializationPair
{
	public string _json;

	public List<UnityEngine.Object> _references;

	public SerializationPair()
	{
		_references = new List<UnityEngine.Object>();
	}
}
