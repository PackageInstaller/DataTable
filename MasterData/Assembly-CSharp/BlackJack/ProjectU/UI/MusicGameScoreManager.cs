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

	public void SetComboMax(int _1)
	{
		if (_1 > m_comboMax.Value)
		{
			m_comboMax.Value = _1;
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

	public void AddScore(int _1)
	{
		if (_1 > 0)
		{
			int value = m_score.Value;
			m_score.Value += _1;
			if (OnScoreChanged != null)
			{
				OnScoreChanged(m_score.Value, value);
			}
		}
	}

	public void AddScore(float _1)
	{
		int num = Mathf.CeilToInt(_1);
		AddScore(num);
	}

	public void AddScoreGeneral(MusicalNoteType _1, MusicalEvaluateType _1, int _1)
	{
		int scoreValue = MusicGameHelper.GetScoreValue(_1, _1);
		if (MusicGameHelper.IsHitMusicalNote(_1))
		{
			if (_1 == 1)
			{
				AddScore(scoreValue);
			}
		}
		else
		{
			AddScore(scoreValue);
		}
	}

	public void AddScoreForCombo(int _1)
	{
		int num = MusicGameHelper.CalculateComboScore(_1);
		AddScore(num);
	}

	public void AddScoreForHit(int _1, int _1)
	{
		float num = MusicGameHelper.CalculateHitScore(_1, _1);
		AddScore(num);
	}

	public void AddEvaluate(MusicalNoteType _1, MusicGamePointerEvt _1, int _1, MusicalEvaluateType _1, int _1 = 1)
	{
		if (!m_evaluateDic.ContainsKey(_1))
		{
			m_evaluateDic.Add(_1, new Dictionary<MusicalNoteType, int>(7));
		}
		if (!m_evaluateDic.get_Item(_1).ContainsKey(_1))
		{
			m_evaluateDic.get_Item(_1).Add(_1, 0);
		}
		bool flag = false;
		if (MusicGameHelper.IsHitMusicalNote(_1))
		{
			if ((_1 <= 0 && _1 == MusicalEvaluateType.MusicalEvaluateType_Miss) || _1 == 1)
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
			int evaluateCount = GetEvaluateCount(_1);
			m_evaluateDic.get_Item(_1).get_Item(_1) += _1;
			int evaluateCount2 = GetEvaluateCount(_1);
			if (OnEvaluateChanged != null)
			{
				OnEvaluateChanged(_1, _1, evaluateCount2, evaluateCount, _1);
			}
		}
	}

	public int GetEvaluateCount(MusicalEvaluateType _1)
	{
		if (!m_evaluateDic.ContainsKey(_1))
		{
			return 0;
		}
		Dictionary<MusicalNoteType, int> dictionary = m_evaluateDic.get_Item(_1);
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

	public int GetEvaluateCountByNote(MusicalEvaluateType _1, MusicalNoteType _1)
	{
		if (!m_evaluateDic.ContainsKey(_1))
		{
			return 0;
		}
		Dictionary<MusicalNoteType, int> dictionary = m_evaluateDic.get_Item(_1);
		if (dictionary == null || !dictionary.ContainsKey(_1))
		{
			return 0;
		}
		return dictionary.get_Item(_1);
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
