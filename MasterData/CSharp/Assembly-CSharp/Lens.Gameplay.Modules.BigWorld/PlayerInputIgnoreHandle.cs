using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerInputIgnoreHandle : IClass
{
	private struct Data
	{
		public EPlayerInputType type;

		public int idx;
	}

	private List<Data> m_idx = new List<Data>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void IgnoreInput(EPlayerInputType inputType)
	{
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity != null && playerEntity.IsValid())
		{
			int idx = playerEntity.data.AddPlayerSkillInputIgnore(inputType);
			m_idx.Add(new Data
			{
				type = inputType,
				idx = idx
			});
		}
	}

	public void OnReset()
	{
		PlayerEntity playerEntity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>();
		if (playerEntity == null || !playerEntity.IsValid())
		{
			m_idx.Clear();
			return;
		}
		foreach (Data item in m_idx)
		{
			playerEntity.data.RemovePlayerSkillInputIgnore(item.type, item.idx);
		}
		m_idx.Clear();
	}
}
