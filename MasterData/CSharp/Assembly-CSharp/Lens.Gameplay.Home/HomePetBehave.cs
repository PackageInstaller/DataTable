using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Home;

public class HomePetBehave : IClass
{
	private HomePet m_Pet;

	private List<IHomePetBehave> m_behaves = new List<IHomePetBehave>();

	private IHomePetBehave m_CurrentBehave;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public IHomePetBehave CurrentBehave => m_CurrentBehave;

	public bool IsFree => m_CurrentBehave is HomePetBehaveFree;

	public bool IsWork => m_CurrentBehave is HomePetBehaveWork;

	public void OnReset()
	{
		foreach (IHomePetBehave behafe in m_behaves)
		{
			behafe.Stop();
			if (behafe is HomePetBehaveBase behave)
			{
				HomePetBehaveBase.Release(behave);
			}
		}
		m_behaves.Clear();
		m_CurrentBehave = null;
	}

	public void Init(HomePet pet)
	{
		m_Pet = pet;
	}

	public void Update()
	{
		for (int num = m_behaves.Count - 1; num >= 0; num--)
		{
			if (m_behaves.get_Item(num).Stoped)
			{
				HomePetBehaveBase.ReleaseT(m_behaves.get_Item(num));
				m_behaves.RemoveAt(num);
			}
		}
		if (m_behaves.Count > 0)
		{
			IHomePetBehave homePetBehave = m_behaves.get_Item(0);
			if (homePetBehave != m_CurrentBehave)
			{
				if (m_CurrentBehave != null)
				{
					m_CurrentBehave.Pause = true;
				}
				m_CurrentBehave = homePetBehave;
				m_CurrentBehave.Start();
			}
			m_CurrentBehave?.Update();
		}
		else
		{
			m_CurrentBehave = null;
		}
	}

	public T AddBehave<T>(T behave) where T : IHomePetBehave
	{
		if (behave.MutexType == HomePetBehaveMutexType.One)
		{
			IHomePetBehave homePetBehave = null;
			foreach (IHomePetBehave behafe in m_behaves)
			{
				if (behafe.MutexType == HomePetBehaveMutexType.One)
				{
					homePetBehave = behafe;
					break;
				}
			}
			if (homePetBehave != null)
			{
				if (behave.Priority <= homePetBehave.Priority)
				{
					HomePetBehaveBase.ReleaseT(behave);
					return default;
				}
				homePetBehave.Stop();
				m_behaves.Remove(homePetBehave);
				HomePetBehaveBase.ReleaseT(homePetBehave);
			}
		}
		int index = m_behaves.Count;
		for (int i = 0; i < m_behaves.Count; i++)
		{
			if (behave.Priority > m_behaves.get_Item(i).Priority)
			{
				index = i;
				break;
			}
		}
		m_behaves.Insert(index, behave);
		if (m_behaves.get_Item(0) != m_CurrentBehave)
		{
			if (m_CurrentBehave != null)
			{
				m_CurrentBehave.Pause = true;
			}
			m_CurrentBehave = behave;
			m_CurrentBehave.Start();
		}
		return behave;
	}
}
