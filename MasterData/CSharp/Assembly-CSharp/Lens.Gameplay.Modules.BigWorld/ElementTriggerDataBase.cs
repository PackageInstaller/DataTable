using System;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerDataBase : IClass, IDisposable
{
	public EElementTriggerEventType triggerEventType;

	public EntityHandle source;

	public EntityHandle target;

	public EntityHandle self;

	public EntityHandle creator;

	private ConfigObject _elementParams;

	public ConfigArray<int> types;

	public ulong sourceParam;

	public ulong opTimeMs;

	public ConfigObject elementParams
	{
		get
		{
			return _elementParams;
		}
		set
		{
			_elementParams = value;
			types = default;
			if (!value.isValid)
			{
				return;
			}
			IConfigTElementParams realConfig;
			using (_elementParams.ReadAsInterface<IConfigTElementParams>(out realConfig))
			{
				if (realConfig != null)
				{
					types = realConfig.types;
				}
			}
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		source = null;
		target = null;
		self = null;
		elementParams = default;
		types = default;
		triggerEventType = EElementTriggerEventType.None;
		sourceParam = 0uL;
		opTimeMs = 0uL;
	}

	public void Dispose()
	{
		ClassManager.Free(this);
	}
}
