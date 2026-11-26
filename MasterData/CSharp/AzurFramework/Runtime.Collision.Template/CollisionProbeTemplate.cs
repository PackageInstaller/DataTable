using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Runtime.Collision.Template;

[ExecuteAlways]
public class CollisionProbeTemplate : MonoBehaviour, ICollisionProbe, ICollisionComponent, ICollisionProbeTrigger, ICollisionTrigger
{
	[Min(0f)]
	public float m_Radius;

	public ECollisionMask kMask => ECollisionMask.Default;

	public HashSet<ICollisionField> m_TriggeredFields { get; set; }

	[field: SerializeField]
	[field: Rename("m_Triggered")]
	[field: Readonly]
	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	private void OnEnable()
	{
		this.Register();
	}

	private void OnDisable()
	{
		this.UnRegister();
	}

	public float4 GetProbe()
	{
		return new float4(transform.position, m_Radius);
	}

	public void OnCollisionFieldEnter(ICollisionField _field)
	{
		Debug.LogWarning(string.Format("[{0}] {1} Field Entered: {2}", "CollisionProbeTemplate", name, _field), gameObject);
	}

	public void OnCollisionFieldExit(ICollisionField _field)
	{
		Debug.LogWarning(string.Format("[{0}] {1} Field Exit: {2}", "CollisionProbeTemplate", name, _field), gameObject);
	}

	[InspectorButton(false, "")]
	public void DebugLog()
	{
		Debug.Log("[CollisionProbeTemplate]\n " + CollisionDispatcher.OutputDebugLog(), gameObject);
	}
}
