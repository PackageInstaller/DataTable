using System.Collections.Generic;
using UnityEngine;

namespace FloatingTextSystem;

[CreateAssetMenu(fileName = "FloatingTextConfig", menuName = "Game/Floating Text Config")]
public class FloatingTextConfig : ScriptableObject
{
	public List<FloatingTextPreset> presets = new List<FloatingTextPreset>();

	[SerializeReference]
	public List<FloatingTextEmitter> emitters = new List<FloatingTextEmitter>();

	public List<FloatingTextConfigIndex> indexes = new List<FloatingTextConfigIndex>();

	public FloatingTextPreset IPBEMEBOPGP(string HIHOPLBLHGM)
	{
		if (string.IsNullOrEmpty(HIHOPLBLHGM) || presets == null)
		{
			return null;
		}
		for (int i = 0; i < presets.Count; i++)
		{
			FloatingTextPreset floatingTextPreset = presets.get_Item(i);
			if (floatingTextPreset != null && floatingTextPreset.id == HIHOPLBLHGM)
			{
				return floatingTextPreset;
			}
		}
		return null;
	}

	public bool OLKLNBBDJPF(CNDMOGMHCOI PAPJDGEPNMB, bool HKEFFPBCFLD, bool PCLIMCJOOKL, out FloatingTextPreset AIHIBIFENJL)
	{
		AIHIBIFENJL = EJABJCIPNIJ(PAPJDGEPNMB, HKEFFPBCFLD, PCLIMCJOOKL);
		return AIHIBIFENJL != null;
	}

	public FloatingTextPreset EJABJCIPNIJ(CNDMOGMHCOI PAPJDGEPNMB, bool HKEFFPBCFLD, bool PCLIMCJOOKL)
	{
		if (indexes == null || presets == null)
		{
			return null;
		}
		for (int i = 0; i < indexes.Count; i++)
		{
			FloatingTextConfigIndex floatingTextConfigIndex = indexes.get_Item(i);
			if (floatingTextConfigIndex != null && floatingTextConfigIndex.type == PAPJDGEPNMB && floatingTextConfigIndex.isCritical == HKEFFPBCFLD && floatingTextConfigIndex.isPenetrate == PCLIMCJOOKL)
			{
				return IPBEMEBOPGP(floatingTextConfigIndex.configId);
			}
		}
		return null;
	}

	public FloatingTextConfigIndex AMBMAOOHJKJ(CNDMOGMHCOI PAPJDGEPNMB, bool HKEFFPBCFLD, bool PCLIMCJOOKL)
	{
		if (indexes == null)
		{
			return null;
		}
		for (int i = 0; i < indexes.Count; i++)
		{
			FloatingTextConfigIndex floatingTextConfigIndex = indexes.get_Item(i);
			if (floatingTextConfigIndex != null && floatingTextConfigIndex.type == PAPJDGEPNMB && floatingTextConfigIndex.isCritical == HKEFFPBCFLD && floatingTextConfigIndex.isPenetrate == PCLIMCJOOKL)
			{
				return floatingTextConfigIndex;
			}
		}
		return null;
	}

	public bool EAAJJGEMLMA(CNDMOGMHCOI PAPJDGEPNMB, bool HKEFFPBCFLD, bool PCLIMCJOOKL, out FloatingTextPreset AIHIBIFENJL, out FloatingTextEmitter LJOMPOBEGII)
	{
		AIHIBIFENJL = null;
		LJOMPOBEGII = null;
		FloatingTextConfigIndex floatingTextConfigIndex = AMBMAOOHJKJ(PAPJDGEPNMB, HKEFFPBCFLD, PCLIMCJOOKL);
		if (floatingTextConfigIndex == null)
		{
			return false;
		}
		AIHIBIFENJL = IPBEMEBOPGP(floatingTextConfigIndex.configId);
		LJOMPOBEGII = floatingTextConfigIndex.emitter;
		if (AIHIBIFENJL != null)
		{
			return LJOMPOBEGII != null;
		}
		return false;
	}
}
