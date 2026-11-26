using System;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public class MainPlayerResUnit : CharacterResUnit
{
	private readonly StoryController m_StoryController;

	private Transform m_BorrowedFrom;

	protected override string LogTag => "【流式加载】主角";

	protected override bool IsSelfCreatedInstance => false;

	public MainPlayerResUnit(CharacterResEntry e, StoryController storyController)
		: base(e)
	{
		m_StoryController = storyController;
	}

	public override void Load(Action<StoryResUnit> onLoaded)
	{
		state = EResUnitState.Loaded;
		onLoaded?.Invoke(this);
	}

	protected override GameObject CreateInstance(Transform container)
	{
		if (m_StoryController == null)
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}槽位没有 StoryController uid={2}", Time.frameCount, LogTag, entry.uid, ELogModule.Story);
			return null;
		}
		m_StoryController.TryCreateMainPlayer();
		GameObject mainPlayerGo = m_StoryController.mainPlayerGo;
		if (mainPlayerGo == null)
		{
			MJLog.LogError("[StoryProject][f{0}]:{1}槽位取不到动态主角 uid={2}", Time.frameCount, LogTag, entry.uid, ELogModule.Story);
			return null;
		}
		m_BorrowedFrom = mainPlayerGo.transform.parent;
		mainPlayerGo.transform.SetParent(container, worldPositionStays: false);
		return mainPlayerGo;
	}

	protected override void OnMounted(Transform container)
	{
	}

	protected override void DestroyInstance()
	{
		if (!(m_BorrowedFrom == null))
		{
			m_Instance.transform.SetParent(m_BorrowedFrom);
			m_BorrowedFrom = null;
		}
	}
}
