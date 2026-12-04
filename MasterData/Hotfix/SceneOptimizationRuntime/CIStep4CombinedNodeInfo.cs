using System.Collections.Generic;
using UnityEngine;

public class CIStep4CombinedNodeInfo : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> noAlphaTestObjects = new List<GameObject>();

	[SerializeField]
	private List<GameObject> alphaTestObjects = new List<GameObject>();

	public List<GameObject> NoAlphaTestObjects => noAlphaTestObjects;

	public List<GameObject> AlphaTestObjects => alphaTestObjects;
}
