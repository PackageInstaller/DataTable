using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class DynamicCreateEntityAndPlayAnimData : CommonActionDataBase
{
	[Serializable]
	public struct AnimData
	{
		public string animName;

		public float waitTime;

		public int weaponeId;

		private bool isDirty;

		private void OnGetEditorDirty()
		{
			isDirty = true;
		}

		public bool GetEditorDirty()
		{
			return isDirty;
		}

		public void SaveAsset()
		{
			isDirty = false;
		}
	}

	public int spawnerId;

	public Vector3 position;

	public Vector3 rotation;

	public List<AnimData> animList;

	private bool m_IsDirty;

	private void ValueChanged()
	{
		m_IsDirty = true;
	}

	protected override bool OnGetEditorDirty()
	{
		if (m_IsDirty)
		{
			return true;
		}
		for (int i = 0; i < animList.Count; i++)
		{
			if (animList.get_Item(i).GetEditorDirty())
			{
				return true;
			}
		}
		return m_IsDirty;
	}

	protected override void OnSaveAsset()
	{
		m_IsDirty = false;
		for (int i = 0; i < animList.Count; i++)
		{
			animList.get_Item(i).SaveAsset();
		}
	}
}
