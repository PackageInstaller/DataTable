using System;
using System.Linq;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public class RelayValueOutput<T> : RelayValueOutputBase
{
	[SerializeField]
	private string _sourceInputUID;

	private WeakReference<RelayValueInputBase> _sourceInputRef;

	private string sourceInputUID
	{
		get
		{
			return _sourceInputUID;
		}
		set
		{
			_sourceInputUID = value;
		}
	}

	private RelayValueInput<T> sourceInput
	{
		get
		{
			RelayValueInputBase target;
			if (_sourceInputRef == null)
			{
				target = graph.GetAllNodesOfType<RelayValueInput<T>>().FirstOrDefault((RelayValueInput<T> i) => i.UID == sourceInputUID);
				_sourceInputRef = new WeakReference<RelayValueInputBase>(target);
			}
			_sourceInputRef.TryGetTarget(out target);
			return target as RelayValueInput<T>;
		}
	}

	public override string name => string.Format("{0}", (sourceInput != null) ? sourceInput.ToString() : "@ NONE");

	public override void SetSource(RelayValueInputBase source)
	{
		_sourceInputUID = source?.UID;
		_sourceInputRef = new WeakReference<RelayValueInputBase>(source);
		GatherPorts();
	}

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () =>
		{
			if (sourceInput == null)
			{
				return default;
			}
			return (!sourceInput.cached) ? sourceInput.port.value : sourceInput.cachedValue;
		});
	}
}
