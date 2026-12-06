using System.Collections.Generic;
using UnityEngine;

namespace GF2.Audio;

public class CriWareSheetLoader : MonoBehaviour
{
	public List<SheetPath> Paths = new List<SheetPath>();

	private void Start()
	{
		foreach (SheetPath path in Paths)
		{
			CriWareAudioController.DDLOPNNMMJE(path.sheet, path.dir);
		}
	}
}
