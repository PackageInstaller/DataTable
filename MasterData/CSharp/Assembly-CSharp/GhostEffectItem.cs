using UnityEngine;

public class GhostEffectItem : MonoBehaviour
{
	private void OnDestroy()
	{
		Debug.Log("GhostEffectItem::OnDestroy");
	}
}
