using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streamix.Archetype;

[CreateAssetMenu(fileName = "ast_streamix_shaders", menuName = "大世界/渲染/Streamix/Shader替换名单")]
public class ShaderOverridePreload : ScriptableObject
{
	[Tooltip("允许作为替换目标的 Shader 资产列表。业务侧传 shader 声明名（Shader \"...\" 那行）。")]
	public List<Shader> PreloadShaders = new List<Shader>();
}
