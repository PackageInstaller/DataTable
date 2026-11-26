using System.Collections.Generic;
using Lens.Framework;

public class MixBool : IClass
{
	public enum ETriState
	{
		None,
		False,
		True
	}

	private bool m_value;

	private readonly Dictionary<int, ETriState> m_labels = new Dictionary<int, ETriState>();

	private bool m_defaultValue;

	public bool Value => m_value;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(bool defaultValue = false)
	{
		m_defaultValue = defaultValue;
		UpdateValue();
	}

	public void Set(string tag, ETriState state)
	{
		int hashCode = tag.GetHashCode();
		if (state == ETriState.None)
		{
			if (!m_labels.ContainsKey(hashCode))
			{
				return;
			}
			m_labels.Remove(hashCode);
		}
		else
		{
			m_labels.set_Item(hashCode, state);
		}
		UpdateValue();
	}

	private void Clear()
	{
		m_value = false;
		m_labels.Clear();
	}

	private void UpdateValue()
	{
		bool flag = false;
		foreach (ETriState value in m_labels.Values)
		{
			switch (value)
			{
			case ETriState.False:
				m_value = false;
				return;
			case ETriState.True:
				flag = true;
				break;
			}
		}
		m_value = flag || m_defaultValue;
	}

	public static implicit operator bool(MixBool mix)
	{
		return mix?.Value ?? false;
	}

	public void OnReset()
	{
		Clear();
	}
}
