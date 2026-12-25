using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MusicGameScoreManager
{
	private EncryptInt m_combo;

	private EncryptInt m_comboSum;

	private EncryptInt m_comboMax;

	private EncryptInt m_hitSum;

	private EncryptInt m_score;

	private Dictionary<MusicalEvaluateType, Dictionary<MusicalNoteType, int>> m_evaluateDic;

	public int Combo => m_combo.Value;

	public int ComboSum => m_comboSum.Value;

	public int ComboMax => m_comboMax.Value;

	public int HitSum => m_hitSum.Value;

	public int Score => m_score.Value;

	public event Action<int, int> OnComboChanged;

	public event Action<int, int> OnScoreChanged;

	public event Action<MusicalEvaluateType, MusicalNoteType, int, int, MusicGamePointerEvt> OnEvaluateChanged;

	public MusicGameScoreManager()
	{
		Init();
	}

	public void Init()
	{
		m_combo.Value = 0;
		m_comboSum.Value = 0;
		m_comboMax.Value = 0;
		m_hitSum.Value = 0;
		m_score.Value = 0;
		if (m_evaluateDic == null)
		{
			m_evaluateDic = new Dictionary<MusicalEvaluateType, Dictionary<MusicalNoteType, int>>(4);
		}
		else
		{
			m_evaluateDic.Clear();
		}
	}

	public void AddCombo()
	{
		int value = m_combo.Value;
		m_combo.Value++;
		m_comboSum.Value++;
		SetComboMax(m_combo.Value);
		if (OnComboChanged != null)
		{
			OnComboChanged(m_combo.Value, value);
		}
	}

	public void SetComboMax(int p1)
	{
		if (p1 > m_comboMax.Value)
		{
			m_comboMax.Value = p1;
		}
	}

	public void ResetCombo()
	{
		int value = m_combo.Value;
		m_combo.Value = 0;
		if (value > 0)
		{
			AddScoreForCombo(value);
		}
		if (OnComboChanged != null)
		{
			OnComboChanged(m_combo.Value, value);
		}
	}

	public void AddHit()
	{
		m_hitSum.Value++;
	}

	public void AddScore(int p1)
	{
		if (p1 > 0)
		{
			int value = m_score.Value;
			m_score.Value += p1;
			if (OnScoreChanged != null)
			{
				OnScoreChanged(m_score.Value, value);
			}
		}
	}

	public void AddScore(float p1)
	{
		int p2 = Mathf.CeilToInt(p1);
		AddScore(p2);
	}

	public void AddScoreGeneral(MusicalNoteType p1, MusicalEvaluateType p2, int p3)
	{
		int scoreValue = MusicGameHelper.GetScoreValue(p1, p2);
		if (MusicGameHelper.IsHitMusicalNote(p1))
		{
			if (p3 == 1)
			{
				AddScore(scoreValue);
			}
		}
		else
		{
			AddScore(scoreValue);
		}
	}

	public void AddScoreForCombo(int p1)
	{
		int p2 = MusicGameHelper.CalculateComboScore(p1);
		AddScore(p2);
	}

	public void AddScoreForHit(int p1, int p2)
	{
		float p3 = MusicGameHelper.CalculateHitScore(p1, p2);
		AddScore(p3);
	}

	public void AddEvaluate(MusicalNoteType p1, MusicGamePointerEvt p2, int p3, MusicalEvaluateType p4, int p5 = 1)
	{
		if (!m_evaluateDic.ContainsKey(p4))
		{
			m_evaluateDic.Add(p4, new Dictionary<MusicalNoteType, int>(7));
		}
		if (!m_evaluateDic.get_Item(p4).ContainsKey(p1))
		{
			m_evaluateDic.get_Item(p4).Add(p1, 0);
		}
		bool flag = false;
		if (MusicGameHelper.IsHitMusicalNote(p1))
		{
			if ((p3 <= 0 && p4 == MusicalEvaluateType.MusicalEvaluateType_Miss) || p3 == 1)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			int evaluateCount = GetEvaluateCount(p4);
			m_evaluateDic.get_Item(p4).get_Item(p1) += p5;
			int evaluateCount2 = GetEvaluateCount(p4);
			if (OnEvaluateChanged != null)
			{
				OnEvaluateChanged(p4, p1, evaluateCount2, evaluateCount, p2);
			}
		}
	}

	public int GetEvaluateCount(MusicalEvaluateType p1)
	{
		if (!m_evaluateDic.ContainsKey(p1))
		{
			return 0;
		}
		Dictionary<MusicalNoteType, int> dictionary = m_evaluateDic.get_Item(p1);
		if (dictionary == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<MusicalNoteType, int> item in dictionary)
		{
			num += item.Value;
		}
		return num;
	}

	public int GetEvaluateCountByNote(MusicalEvaluateType p1, MusicalNoteType p2)
	{
		if (!m_evaluateDic.ContainsKey(p1))
		{
			return 0;
		}
		Dictionary<MusicalNoteType, int> dictionary = m_evaluateDic.get_Item(p1);
		if (dictionary == null || !dictionary.ContainsKey(p2))
		{
			return 0;
		}
		return dictionary.get_Item(p2);
	}

	public void ResetAllEvaluates()
	{
		for (int i = 0; i <= 3; i++)
		{
			MusicalEvaluateType key = (MusicalEvaluateType)i;
			if (m_evaluateDic.ContainsKey(key))
			{
				m_evaluateDic.get_Item(key).Clear();
			}
		}
	}

	private void PrintEvaluateDicLog()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (m_evaluateDic == null)
		{
			stringBuilder.Append("null");
		}
		else
		{
			foreach (KeyValuePair<MusicalEvaluateType, Dictionary<MusicalNoteType, int>> item in m_evaluateDic)
			{
				stringBuilder.Append(MusicGameHelper.EvaluateTypeToString(item.Key));
				stringBuilder.Append(" : {");
				if (item.Value == null)
				{
					stringBuilder.Append("null");
				}
				else
				{
					foreach (KeyValuePair<MusicalNoteType, int> item2 in item.Value)
					{
						stringBuilder.Append(" [");
						stringBuilder.Append(MusicGameHelper.NoteTypeToString(item2.Key));
						stringBuilder.Append(" : ");
						stringBuilder.Append(item2.Value);
						stringBuilder.Append("] ");
					}
				}
				stringBuilder.Append("}\n");
			}
		}
		Debug.Log(stringBuilder);
	}
}
