using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BroadCastBlock : MonoBehaviour, IBlock
{
	public enum BroadCastType
	{
		KillInfo,
		FormationChange
	}

	private struct BroadCastInfo
	{
		public string srcName;

		public LTextColorStyle srcColor;

		public string targetName;

		public LTextColorStyle targetColor;

		public float endTime;

		public BroadCastType type;
	}

	public List<BroadCastItem> broadCastItems;

	private List<string> m_formationSolidersName = new List<string>();

	public LTextColorStyle enemyColor;

	public LTextColorStyle friendColor;

	private Queue<BroadCastInfo> m_broadCastQueue = new Queue<BroadCastInfo>();

	private List<BroadCastInfo> m_currentBroadCast;

	void IBlock.Initialize()
	{
		for (int i = 0; i < broadCastItems.Count; i++)
		{
			broadCastItems.get_Item(i).SetActive(b: false);
		}
		m_currentBroadCast = new List<BroadCastInfo>();
	}

	public void OnStart()
	{
		m_broadCastQueue.Clear();
		m_currentBroadCast.Clear();
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	public void OnReset()
	{
		for (int i = 0; i < broadCastItems.Count; i++)
		{
			broadCastItems.get_Item(i).SetActive(b: false);
		}
	}

	public void Dispose()
	{
	}
}
