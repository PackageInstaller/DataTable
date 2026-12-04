#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class GameModeInitWeaponData
{
	public EGameMode m_gameMode;

	protected List<uint> m_canRetainWeaponsID = new List<uint>(8);

	protected List<uint> m_canRetainEquipsID = new List<uint>(4);

	protected List<uint> m_canRetainSpecialWeaponsID = new List<uint>();

	public uint m_firstWeaponID;

	public uint m_KeepWeaponID;

	public List<uint> CanRetainWeaponsID
	{
		get
		{
			return m_canRetainWeaponsID;
		}
		private set
		{
			m_canRetainWeaponsID = value;
		}
	}

	public List<uint> CanRetainEquipsID
	{
		get
		{
			return m_canRetainEquipsID;
		}
		private set
		{
			m_canRetainEquipsID = value;
		}
	}

	public List<uint> CanRetainSpecialWeaponsID
	{
		get
		{
			return m_canRetainSpecialWeaponsID;
		}
		private set
		{
			m_canRetainSpecialWeaponsID = value;
		}
	}

	public GameModeInitWeaponData()
	{
		m_firstWeaponID = 0u;
		m_KeepWeaponID = 0u;
	}

	public GameModeInitWeaponData(List<uint> canRetainWeaponsID, uint firstWeaponID, uint keepWeaponID, List<uint> canRetainEquipsId)
	{
		m_canRetainWeaponsID = new List<uint>(canRetainWeaponsID);
		m_canRetainEquipsID = new List<uint>(canRetainEquipsId);
		m_firstWeaponID = firstWeaponID;
		m_KeepWeaponID = keepWeaponID;
		CheckDataError(ref m_canRetainWeaponsID);
		m_canRetainSpecialWeaponsID = new List<uint>();
	}

	public void Reset()
	{
		m_canRetainWeaponsID.Clear();
		m_canRetainEquipsID.Clear();
		m_canRetainSpecialWeaponsID.Clear();
		m_firstWeaponID = 0u;
		m_KeepWeaponID = 0u;
	}

	public override string ToString()
	{
		string text = string.Empty;
		for (int i = 0; i < m_canRetainWeaponsID.Count; i++)
		{
			text += $"{m_canRetainWeaponsID[i]}_";
		}
		text += $"keep:{m_KeepWeaponID}_";
		return text + $"first:{m_firstWeaponID}";
	}

	private void CheckDataError(ref List<uint> canRetainWeaponsID)
	{
		if (canRetainWeaponsID.Count == 0)
		{
			Log.Error(" GameModeInitWeaponData canRetainWeaponsID == 0");
			return;
		}
		if (!canRetainWeaponsID.Contains(m_firstWeaponID))
		{
			Log.Warning(" GameModeInitWeaponData Not Contains m_firstWeaponID:" + m_firstWeaponID);
			if (m_firstWeaponID != 0)
			{
				canRetainWeaponsID.Add(m_firstWeaponID);
			}
			else
			{
				m_firstWeaponID = canRetainWeaponsID[0];
				Log.Warning(" GameModeInitWeaponData m_firstWeaponID == 0");
			}
		}
		if (!canRetainWeaponsID.Contains(m_KeepWeaponID))
		{
			Log.Warning($"GameModeInitWeaponData Not Conatins m_KeepWeaponID:{m_KeepWeaponID} m_firstWeaponID:{m_firstWeaponID}");
			if (m_KeepWeaponID != 0)
			{
				canRetainWeaponsID.Add(m_KeepWeaponID);
			}
			else
			{
				m_KeepWeaponID = canRetainWeaponsID[0];
				Log.Publish($" GameModeInitWeaponData m_KeepWeaponID = canRetainWeaponsID[0]:{m_KeepWeaponID} m_firstWeaponID:{m_firstWeaponID}");
			}
		}
		for (int num = canRetainWeaponsID.Count - 1; num >= 0; num--)
		{
			int num2 = 0;
			if (canRetainWeaponsID[num] == 0)
			{
				num2++;
				canRetainWeaponsID.RemoveAt(num);
				Log.Warning($"GameModeInitWeaponData canRetainWeaponsID : had 0 counts = {num2}");
			}
		}
	}

	public void Clone(GameModeInitWeaponData data)
	{
		m_canRetainWeaponsID = new List<uint>(data.m_canRetainWeaponsID);
		m_canRetainEquipsID = new List<uint>(data.m_canRetainEquipsID);
		m_firstWeaponID = data.m_firstWeaponID;
		m_KeepWeaponID = data.m_KeepWeaponID;
		CheckDataError(ref m_canRetainWeaponsID);
	}
}
