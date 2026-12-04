using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EffectPreloadConfig : ScriptableObject
{
	public Dictionary<string, List<string>> effects = new Dictionary<string, List<string>>();
}
