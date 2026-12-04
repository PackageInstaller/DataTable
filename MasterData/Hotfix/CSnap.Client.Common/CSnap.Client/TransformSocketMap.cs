using System.Collections.Generic;
using MagicaCloth;
using UnityEngine;

namespace CSnap.Client;

public class TransformSocketMap : MonoBehaviour
{
	[SerializeField]
	public SerializableDictionary<string, Transform> m_SocketMap = new SerializableDictionary<string, Transform>();

	[SerializeField]
	public List<MagicaBoneCloth> m_MagicaBoneClothList = new List<MagicaBoneCloth>();

	[SerializeField]
	public List<SkinnedMeshRenderer> m_SkinedMeshRendererList = new List<SkinnedMeshRenderer>();
}
