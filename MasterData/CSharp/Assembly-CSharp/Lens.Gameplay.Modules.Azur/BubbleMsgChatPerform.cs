using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class BubbleMsgChatPerform : GroupPerformBase
{
	private List<string> m_bubbleSequence;

	private float m_CurTime;

	private float m_NextTimeStep = -1f;

	protected override void OnInit()
	{
		m_bubbleSequence = new List<string>();
		m_bubbleSequence = config.paramList.Split("|").ToList();
		PlayNext();
	}

	protected override void OnUpdate(float dtime)
	{
		if (m_CurTime >= m_NextTimeStep)
		{
			PlayNext();
		}
		m_CurTime += dtime;
	}

	protected override void OnStop()
	{
		if (m_Npcs != null)
		{
			foreach (KeyValuePair<int, WorldNpc> npc in m_Npcs)
			{
				NpcEntity npcEntity = npc.Value?.GetInstance<NpcEntity>();
				if (npcEntity != null)
				{
					WorldHelper.HideBubbleMsg(npcEntity.BindHandle);
				}
			}
		}
		base.OnStop();
	}

	private void PlayNext()
	{
		if (m_bubbleSequence.Count == 0)
		{
			IsStopped = true;
			return;
		}
		string text = m_bubbleSequence.get_Item(0);
		m_bubbleSequence.RemoveAt(0);
		string[] array = text.Split("#");
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		int.TryParse(array[2], out var result3);
		if (m_Npcs.TryGetValue(result, out var value) && CheckNpcCanHandle(value) && value != null)
		{
			NpcEntity instance = value.GetInstance<NpcEntity>();
			if (instance != null)
			{
				WorldHelper.ShowBubbleMsg(instance.BindHandle, result2, result3);
				if (m_NextTimeStep < 0f)
				{
					m_NextTimeStep = result3;
				}
				else
				{
					m_NextTimeStep += result3;
				}
				return;
			}
		}
		PlayNext();
	}
}
