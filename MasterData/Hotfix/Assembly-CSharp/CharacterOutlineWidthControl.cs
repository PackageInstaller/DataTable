using UnityEngine;

[ExecuteAlways]
public class CharacterOutlineWidthControl : MonoBehaviour
{
	[Range(0.1f, 2f)]
	[Tooltip("防止意外，只在编辑器中生效，运行时不修改材质属性")]
	public float scale = 1f;
}
