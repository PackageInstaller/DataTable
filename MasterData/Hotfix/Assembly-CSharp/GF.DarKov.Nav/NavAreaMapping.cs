using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.Nav;

[CreateAssetMenu(fileName = "NavAreaMapping", menuName = "DarKov/RecastNav/Area映射表")]
public class NavAreaMapping : ScriptableObject
{
	[Serializable]
	public class Entry
	{
		[Tooltip("Unity 的 NavMesh area 序号(Navigation 窗口 Areas 页)")]
		public int unityArea;

		[Tooltip("Recast 侧 area id(0~15,poly flags 用同号位)")]
		public byte recastArea;

		[Tooltip("用途说明,如:Walkable/Water/Danger")]
		public string note;

		[Tooltip("编辑器与运行时可视化的染色")]
		public Color debugColor = new Color(0f, 0.75f, 1f, 0.45f);
	}

	[Tooltip("留空 = 恒等映射(unityArea i ↔ recastArea i)")]
	public List<Entry> entries = new List<Entry>();

	private static NavAreaMapping _default;

	public static NavAreaMapping Default
	{
		get
		{
			if (_default == null)
			{
				_default = Resources.Load<NavAreaMapping>("RecastNav/NavAreaMapping");
				if (_default == null)
				{
					_default = ScriptableObject.CreateInstance<NavAreaMapping>();
				}
			}
			return _default;
		}
	}

	public ushort[] CGDLCNAALDG()
	{
		ushort[] array = new ushort[64];
		if (entries == null || entries.Count == 0)
		{
			for (int i = 0; i < 16; i++)
			{
				array[i] = (ushort)(1 << i);
			}
			array[63] = 1;
		}
		else
		{
			foreach (Entry entry in entries)
			{
				array[entry.recastArea & 0x3F] = (ushort)(1 << (entry.recastArea & 0xF));
			}
			array[63] = 1;
		}
		return array;
	}

	public ushort KFFFALHPLJD(int JPGMGGBEMJG)
	{
		if (JPGMGGBEMJG == -1)
		{
			return ushort.MaxValue;
		}
		if (entries == null || entries.Count == 0)
		{
			return (ushort)(JPGMGGBEMJG & 0xFFFF);
		}
		ushort num = 0;
		for (int i = 0; i < entries.Count; i++)
		{
			Entry entry = entries.get_Item(i);
			if ((JPGMGGBEMJG & (1 << entry.unityArea)) != 0)
			{
				num |= (ushort)(1 << (entry.recastArea & 0xF));
			}
		}
		return num;
	}

	public byte BLBPCEEIBCI(int OEFEOCPCLDM)
	{
		if (entries != null)
		{
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries.get_Item(i).unityArea == OEFEOCPCLDM)
				{
					return entries.get_Item(i).recastArea;
				}
			}
		}
		return OEFEOCPCLDM switch
		{
			0 => (byte)63, 
			1 => (byte)0, 
			_ => (byte)Mathf.Clamp(OEFEOCPCLDM, 0, 63), 
		};
	}

	public Color JFNMFOGHCHG(byte CBFPEMHIHCM)
	{
		if (entries != null)
		{
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries.get_Item(i).recastArea == CBFPEMHIHCM)
				{
					return entries.get_Item(i).debugColor;
				}
			}
		}
		Color result = Color.HSVToRGB((float)(int)CBFPEMHIHCM * 0.618034f % 1f, 0.65f, 0.95f);
		result.a = 0.45f;
		return result;
	}
}
