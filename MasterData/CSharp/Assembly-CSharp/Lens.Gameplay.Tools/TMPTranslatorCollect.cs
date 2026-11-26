using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TMPTranslatorCollect
{
	public GameObject prefab;

	public bool isMulti;

	public List<UIBindindInfo> bdInfo = new List<UIBindindInfo>();
}
