using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class TalkInteractStateHandler : BaseInteractStateHandler
{
	private List<TalkInteractOptionInfo> m_Options = new List<TalkInteractOptionInfo>();

	private Action<int> m_OnSelectOptional;

	public override void OnReset()
	{
		m_Options.Clear();
		m_OnSelectOptional = null;
		base.OnReset();
	}

	public void Init(List<TalkInteractOptionInfo> options, Action<int> onSelectOptional)
	{
		m_Options.Clear();
		if (options != null)
		{
			m_Options.AddRange(options);
		}
		m_OnSelectOptional = onSelectOptional;
	}

	public void StoryEndCall(int tag)
	{
		Action<int> onSelectOptional = m_OnSelectOptional;
		bool flag = true;
		for (int i = 0; i < m_Options.Count; i++)
		{
			if (m_Options.get_Item(i).tag == tag)
			{
				if (!m_Options.get_Item(i).autoRemove)
				{
					flag = false;
				}
				break;
			}
		}
		if (flag)
		{
			Owner.RemoveInteract(ConfigID);
		}
		onSelectOptional?.Invoke(tag);
	}
}
