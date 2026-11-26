using UnityEngine;

namespace Azur.Gameplay.EditorTool.World;

[DisallowMultipleComponent]
[AddComponentMenu("")]
public class NodeRemark : MonoBehaviour
{
	[SerializeField]
	private string m_Remark = "";

	public string Remark
	{
		get
		{
			return m_Remark;
		}
		set
		{
			m_Remark = value;
		}
	}
}
