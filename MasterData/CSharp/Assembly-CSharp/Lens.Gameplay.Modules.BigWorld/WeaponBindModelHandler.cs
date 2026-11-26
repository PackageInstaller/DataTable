using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponBindModelHandler : BaseBindModelHandler
{
	private List<WorldBindModelHandler> m_BindModelHandlers = new List<WorldBindModelHandler>();

	public override bool IsDisappearEnd
	{
		get
		{
			for (int i = 0; i < m_BindModelHandlers.Count; i++)
			{
				if (!m_BindModelHandlers.get_Item(i).IsDisappearEnd)
				{
					return false;
				}
			}
			return true;
		}
	}

	public override void OnReset()
	{
		foreach (WorldBindModelHandler bindModelHandler in m_BindModelHandlers)
		{
			ClassManager.Free(bindModelHandler);
		}
		m_BindModelHandlers.Clear();
		base.OnReset();
	}

	public override void StartDisappear(float disappearTime)
	{
		base.StartDisappear(disappearTime);
		for (int i = 0; i < m_BindModelHandlers.Count; i++)
		{
			m_BindModelHandlers.get_Item(i).StartDisappear(disappearTime);
		}
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		for (int i = 0; i < m_BindModelHandlers.Count; i++)
		{
			m_BindModelHandlers.get_Item(i).SetActive(active);
		}
	}

	public override void Pause()
	{
		base.Pause();
		for (int i = 0; i < m_BindModelHandlers.Count; i++)
		{
			m_BindModelHandlers.get_Item(i).Pause();
		}
	}

	public override void Resume()
	{
		base.Resume();
		for (int i = 0; i < m_BindModelHandlers.Count; i++)
		{
			m_BindModelHandlers.get_Item(i).Resume();
		}
	}

	public void Bind(int weaponID, bool followAnimation)
	{
		TDWeapon data = TDBaseTable<TDWeaponTable, TDWeapon, int>.GetData(weaponID);
		if (data == null)
		{
			return;
		}
		TDWeaponPosition data2 = TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetData(weaponID);
		if (data2 == null)
		{
			data2 = TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetData(0);
		}
		List<List<string>> avatar = data.GetAvatar();
		for (int i = 0; i < avatar.Count; i++)
		{
			string text = avatar.get_Item(i).get_Item(0);
			if (!string.IsNullOrEmpty(text))
			{
				int num = i * 2;
				string slotPath = data2.GetSlot().get_Item(num + 1);
				WorldBindModelHandler worldBindModelHandler = ClassManager.Get<WorldBindModelHandler>();
				worldBindModelHandler.Init(m_EntityHandle, i);
				worldBindModelHandler.Bind(text, slotPath, followAnimation);
				m_BindModelHandlers.Add(worldBindModelHandler);
			}
		}
	}
}
