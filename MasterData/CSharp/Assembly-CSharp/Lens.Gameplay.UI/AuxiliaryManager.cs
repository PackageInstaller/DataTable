using System.Collections.Generic;
using Lens.Framework.Core;

namespace Lens.Gameplay.UI;

public class AuxiliaryManager : Singleton<AuxiliaryManager>
{
	private List<IAuxiliary> m_auxiliaries = new List<IAuxiliary>();

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_auxiliaries.Add(new ServerListener());
		foreach (IAuxiliary auxiliary in m_auxiliaries)
		{
			auxiliary.Initialize();
		}
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Dispose()
	{
		foreach (IAuxiliary auxiliary in m_auxiliaries)
		{
			auxiliary.Dispose();
		}
		base.Dispose();
	}
}
