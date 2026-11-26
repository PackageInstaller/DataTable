using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.AssetLoadTest;

[Serializable]
public class FileTypeFilter
{
	[SerializeField]
	private List<FileTypeInfo> m_fileTypes = new List<FileTypeInfo>();

	[SerializeField]
	private bool m_selectAll = true;

	public IReadOnlyList<FileTypeInfo> FileTypes => m_fileTypes.AsReadOnly();

	public bool SelectAll
	{
		get
		{
			return m_selectAll;
		}
		set
		{
			m_selectAll = value;
			SetAllSelection(value);
		}
	}

	public FileTypeFilter()
	{
		InitializeDefaultFileTypes();
	}

	private void InitializeDefaultFileTypes()
	{
		m_fileTypes.Clear();
		foreach (object value in Enum.GetValues(typeof(LoadTestConst.AssetsType)))
		{
			FileTypeInfo item = new FileTypeInfo((LoadTestConst.AssetsType)value, value.ToString());
			m_fileTypes.Add(item);
		}
	}

	public void SetSelection(int index, bool selected)
	{
		if (index >= 0 && index < m_fileTypes.Count)
		{
			m_fileTypes.get_Item(index).isSelected = selected;
			UpdateSelectAllState();
		}
	}

	public void SetAllSelection(bool selected)
	{
		foreach (FileTypeInfo fileType in m_fileTypes)
		{
			fileType.isSelected = selected;
		}
	}

	private void UpdateSelectAllState()
	{
		if (m_fileTypes == null || m_fileTypes.Count == 0)
		{
			m_selectAll = true;
			return;
		}
		bool selectAll = true;
		if (m_fileTypes != null && m_fileTypes.Count > 0)
		{
			for (int i = 0; i < m_fileTypes.Count; i++)
			{
				if (!m_fileTypes.get_Item(i).isSelected)
				{
					selectAll = false;
					break;
				}
			}
		}
		m_selectAll = selectAll;
	}

	public HashSet<string> GetSelectedExtensions()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (FileTypeInfo fileType in m_fileTypes)
		{
			if (fileType.isSelected)
			{
				string[] extensions = fileType.extensions;
				foreach (string text in extensions)
				{
					hashSet.Add(text.ToLower());
				}
			}
		}
		return hashSet;
	}

	public long GetSelectedType()
	{
		long num = 0L;
		foreach (FileTypeInfo fileType in m_fileTypes)
		{
			if (fileType.isSelected)
			{
				num |= (long)fileType.type;
			}
		}
		return num;
	}

	public int GetSelectedCount()
	{
		if (m_fileTypes == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < m_fileTypes.Count; i++)
		{
			if (m_fileTypes.get_Item(i).isSelected)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalCount()
	{
		return m_fileTypes?.Count ?? 0;
	}

	public bool HasSelectedTypes()
	{
		if (m_fileTypes == null)
		{
			return false;
		}
		for (int i = 0; i < m_fileTypes.Count; i++)
		{
			if (m_fileTypes.get_Item(i).isSelected)
			{
				return true;
			}
		}
		return false;
	}

	public void ResetToDefault()
	{
		SetAllSelection(selected: true);
		m_selectAll = true;
	}
}
