using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRBoxChangeMaterial : MonoBehaviour
{
	[Header("典藏盒预制件")]
	[SerializeField]
	public GameObject m_ulrBox;

	[Header("改变的材质")]
	[SerializeField]
	public Material m_changeMaterial;
}
