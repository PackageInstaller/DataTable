using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers;

[Serializable]
public class FsmSVCShaderList : ScriptableObject
{
	public List<string> SVCNameList = new List<string>();

	public List<Shader> ShaderList = new List<Shader>();
}
