using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[CreateAssetMenu(fileName = "ast_ui_shadermap_setting", menuName = "CreateCustomAsset/Rendering/UIMaskConfig")]
public class UIMaskConfig : ScriptableObject
{
	public List<Shader> origin = new List<Shader>();

	public List<Shader> target = new List<Shader>();
}
