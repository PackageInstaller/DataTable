using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "输入系统/键位图片", fileName = "PSHintConfig.asset")]
public class InputHintConfig : ScriptableObject
{
	[SerializeField]
	public List<GamepadInputActionHint> gamepadHints = new List<GamepadInputActionHint>();

	public Dictionary<NDLPBGGFIIO.HACJFDKDGEB, GamepadInputActionHint> hintDict = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, GamepadInputActionHint>();

	public bool FHJPKEAMFIL(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (hintDict.TryGetValue(EKKHGACDHMG, out var value))
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(value.psIconPath))
			{
				return !MFOJJCADFLK.FNGCCMMKDEK(value.coPsIconPath);
			}
			return false;
		}
		return false;
	}

	public string GFKFFHEHHGE(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (hintDict.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.xboxIconPath;
		}
		return null;
	}

	public void LPGHBBNLIFA()
	{
		hintDict.Clear();
		for (int i = 0; i < gamepadHints.Count; i++)
		{
			if (!hintDict.ContainsKey(gamepadHints.get_Item(i).action))
			{
				hintDict.Add(gamepadHints.get_Item(i).action, gamepadHints.get_Item(i));
			}
		}
	}

	public string HKKOMHJGKMC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (hintDict.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.psIconPath;
		}
		return null;
	}

	public string BOJJMGILFGE(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (hintDict.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.coPsIconPath;
		}
		return null;
	}

	public string CDGPAFHKEAN(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG)
	{
		if (hintDict.TryGetValue(EKKHGACDHMG, out var value))
		{
			return value.coXboxIconPath;
		}
		return null;
	}
}
