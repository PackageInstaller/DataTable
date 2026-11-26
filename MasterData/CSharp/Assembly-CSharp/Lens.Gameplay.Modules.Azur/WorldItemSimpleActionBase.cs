using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class WorldItemSimpleActionBase : MonoBehaviour
{
	public abstract void Execute(string actionName);

	public virtual IEnumerable<string> GetAllActionName()
	{
		yield break;
	}
}
public abstract class WorldItemSimpleActionBase<TConfig> : WorldItemSimpleActionBase where TConfig : WorldItemSimpleActionConfigBase
{
	[SerializeField]
	protected List<TConfig> m_Configs = new List<TConfig>();

	public sealed override void Execute(string actionName)
	{
		for (int i = 0; i < m_Configs.Count; i++)
		{
			if (m_Configs.get_Item(i).actionName == actionName)
			{
				OnExecute(m_Configs.get_Item(i));
				break;
			}
		}
	}

	protected virtual void OnExecute(TConfig config)
	{
	}

	public override IEnumerable<string> GetAllActionName()
	{
		int i = 0;
		while (i < m_Configs.Count)
		{
			yield return m_Configs.get_Item(i).actionName;
			int num = i + 1;
			i = num;
		}
	}
}
