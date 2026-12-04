using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshLinks_AutoPlacer : MonoBehaviour
{
	[Header("Link预制体")]
	public Transform linkPrefab;

	public Transform OnewayLinkPrefab;

	public float tileWidth = 5f;

	[Header("生成配置")]
	public bool enableVerticalLinkGeneration;

	public bool enableHorizontalLinkGeneration;

	public float maxHorizontalCheckCollisionHeight = 2.5f;

	[Header("导航配置索引")]
	public int navmeshAgentIndex;

	[Header("OffMeshLinks")]
	public float maxJumpHeight = 3f;

	public float maxJumpDist = 5f;

	public LayerMask raycastLayerMask = -1;

	public float sphereCastRadius = 1f;

	public float cheatOffsetPercent = 0.25f;

	public float wallCheckYOffset = 0.5f;

	[Header("EdgeNormal")]
	public bool invertFacingNormal;

	public bool dontAllignYAxis;

	private Mesh currMesh;

	private HashSet<NavLinkEdge> edgeSet = new HashSet<NavLinkEdge>();

	private NavMeshBuildSettings AgentSetting;

	private float triggerAngle = 0.999f;

	public int sampleArea => 1 << NavMesh.GetAreaFromName("Fly");

	public void Generate()
	{
		if (!(linkPrefab == null))
		{
			AgentSetting = NavMesh.GetSettingsByIndex(navmeshAgentIndex);
			edgeSet.Clear();
			CalcEdges();
			PlaceTiles();
		}
	}

	public void ClearLinks()
	{
		List<NavMeshLink> list = Enumerable.ToList(GetComponentsInChildren<NavMeshLink>());
		while (list.Count > 0)
		{
			GameObject gameObject = list.get_Item(0).gameObject;
			if (gameObject != null)
			{
				Object.DestroyImmediate(gameObject);
			}
			list.RemoveAt(0);
		}
	}

	private void PlaceTiles()
	{
		if (edgeSet.Count == 0)
		{
			return;
		}
		ClearLinks();
		foreach (NavLinkEdge item in edgeSet)
		{
			int num = (int)Mathf.Clamp(item.length / tileWidth, 0f, 10000f);
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				Vector3 pos = Vector3.Lerp(item.start, item.end, (float)i / (float)num + 0.5f / (float)num) + item.facingNormal * Vector3.up * num2;
				if (enableVerticalLinkGeneration)
				{
					CheckPlacePos(pos, item.facingNormal);
				}
				if (enableHorizontalLinkGeneration)
				{
					CheckPlacePosHorizontal(pos, item.facingNormal);
				}
			}
		}
	}

	private bool CheckPlacePos(Vector3 pos, Quaternion normal)
	{
		Vector3 vector = pos + normal * Vector3.forward * AgentSetting.agentRadius * 2f;
		Vector3 end = vector - Vector3.up * maxJumpHeight * 1.1f;
		RaycastHit hitInfo = default;
		if (Physics.Linecast(vector, end, out hitInfo, raycastLayerMask.value, QueryTriggerInteraction.Ignore) && NavMesh.SamplePosition(hitInfo.point, out var hit, 1f, sampleArea) && Vector3.Distance(pos, hit.position) > 1.1f)
		{
			Vector3 position = pos - normal * Vector3.forward * 0.02f;
			if (position.y - hit.position.y > 1f)
			{
				Transform transform = Object.Instantiate(linkPrefab.transform, position, normal);
				NavMeshLink component = transform.GetComponent<NavMeshLink>();
				component.startPoint = Vector3.zero;
				component.endPoint = component.transform.InverseTransformPoint(hit.position);
				component.UpdateLink();
				transform.SetParent(base.transform);
			}
		}
		return false;
	}

	private bool CheckPlacePosHorizontal(Vector3 pos, Quaternion normalQut)
	{
		float num = maxJumpDist + AgentSetting.agentRadius;
		Vector3 vector = pos + normalQut * Vector3.forward * (AgentSetting.agentRadius * 2f);
		Vector3 vector2 = vector + normalQut * Vector3.forward * num;
		Vector3 vector3 = LerpByDistance(vector, vector2, cheatOffsetPercent);
		Vector3 vector4 = vector2 - vector;
		vector4.y = 0f;
		_ = vector4.normalized;
		_ = new Vector3(vector.x, vector.y + wallCheckYOffset, vector.z) + vector4;
		vector3 = LerpByDistance(vector, vector2, cheatOffsetPercent);
		Vector3 rayDirection = vector2 - vector;
		TryGenerateLink(vector3, pos, rayDirection, vector2 + new Vector3(0f, wallCheckYOffset, 0f), normalQut);
		return false;
	}

	private void TryGenerateLink(Vector3 startPos, Vector3 pos, Vector3 rayDirection, Vector3 endPos, Quaternion normalQut)
	{
		Debug.DrawLine(endPos, endPos + -1f * rayDirection, Color.magenta, 10f);
		Debug.DrawLine(startPos, startPos + Vector3.up, Color.green, 10f);
		Debug.DrawLine(endPos, endPos + Vector3.up, Color.red, 10f);
		if (!Physics.SphereCast(endPos, sphereCastRadius, -1f * rayDirection, out var hitInfo, rayDirection.magnitude, raycastLayerMask.value, QueryTriggerInteraction.Ignore) || hitInfo.collider.bounds.size.y > maxHorizontalCheckCollisionHeight)
		{
			return;
		}
		Debug.DrawLine(hitInfo.point, hitInfo.point + Vector3.up * 2f, Color.cyan, 10f);
		if (Physics.SphereCast(pos, sphereCastRadius, rayDirection, out var hitInfo2, rayDirection.magnitude, raycastLayerMask.value, QueryTriggerInteraction.Ignore) && hitInfo2.collider.bounds.size.y * hitInfo2.collider.transform.localScale.y > maxHorizontalCheckCollisionHeight)
		{
			return;
		}
		Vector3 center = pos + (endPos - pos) / 2f - new Vector3(0f, wallCheckYOffset, 0f);
		RaycastHit[] array = Physics.BoxCastAll(center, new Vector3(rayDirection.magnitude / 2f, maxHorizontalCheckCollisionHeight / 2f, tileWidth), Vector3.forward, Quaternion.LookRotation(rayDirection), rayDirection.magnitude, raycastLayerMask.value, QueryTriggerInteraction.Ignore);
		if (array.Length != 0)
		{
			Bounds bounds = new Bounds(center, Vector3.one * 0.1f);
			RaycastHit[] array2 = array;
			foreach (RaycastHit raycastHit in array2)
			{
				bounds.Encapsulate(raycastHit.collider.bounds);
			}
			if (bounds.size.y > maxHorizontalCheckCollisionHeight)
			{
				return;
			}
		}
		if (NavMesh.SamplePosition(LerpByDistance(hitInfo.point, endPos, 0.2f), out var hit, 2f, sampleArea))
		{
			if (Vector3.Distance(pos, hit.position) > 1.1f)
			{
				Transform transform = Object.Instantiate(OnewayLinkPrefab.transform, pos - normalQut * Vector3.forward * 0.02f, normalQut);
				NavMeshLink component = transform.GetComponent<NavMeshLink>();
				component.startPoint = Vector3.zero;
				component.endPoint = component.transform.InverseTransformPoint(hit.position);
				component.UpdateLink();
				transform.SetParent(base.transform);
			}
			else
			{
				Debug.DrawLine(pos, hit.position, Color.red, 10f);
			}
		}
	}

	public Vector3 LerpByDistance(Vector3 A, Vector3 B, float x)
	{
		return x * Vector3.Normalize(B - A) + A;
	}

	private void CalcEdges()
	{
		NavMeshTriangulation navMeshTriangulation = NavMesh.CalculateTriangulation();
		currMesh = new Mesh
		{
			vertices = navMeshTriangulation.vertices,
			triangles = navMeshTriangulation.indices
		};
		for (int i = 0; i < currMesh.triangles.Length - 1; i += 3)
		{
			TrisToEdge(currMesh, i, i + 1);
			TrisToEdge(currMesh, i + 1, i + 2);
			TrisToEdge(currMesh, i + 2, i);
		}
		foreach (NavLinkEdge item in edgeSet)
		{
			item.length = Vector3.Distance(item.start, item.end);
			if (!item.facingNormalCalculated)
			{
				item.facingNormal = Quaternion.LookRotation(Vector3.Cross(item.end - item.start, Vector3.up));
				if (item.startUp.sqrMagnitude > 0f)
				{
					Vector3 rhs = Vector3.Lerp(item.endUp, item.startUp, 0.5f) - Vector3.Lerp(item.end, item.start, 0.5f);
					item.facingNormal = Quaternion.LookRotation(Vector3.Cross(item.end - item.start, rhs));
					if (Mathf.Abs(Vector3.Dot(Vector3.up, (item.facingNormal * Vector3.forward).normalized)) > triggerAngle)
					{
						item.startUp += new Vector3(0f, 0.1f, 0f);
						rhs = Vector3.Lerp(item.endUp, item.startUp, 0.5f) - Vector3.Lerp(item.end, item.start, 0.5f);
						item.facingNormal = Quaternion.LookRotation(Vector3.Cross(item.end - item.start, rhs));
					}
				}
				if (dontAllignYAxis)
				{
					item.facingNormal = Quaternion.LookRotation(item.facingNormal * Vector3.forward, Quaternion.LookRotation(item.end - item.start) * Vector3.up);
				}
				item.facingNormalCalculated = true;
			}
			if (invertFacingNormal)
			{
				item.facingNormal = Quaternion.Euler(Vector3.up * 180f) * item.facingNormal;
			}
		}
	}

	private void TrisToEdge(Mesh currMesh, int n1, int n2)
	{
		Vector3 vector = currMesh.vertices[currMesh.triangles[n1]];
		Vector3 vector2 = currMesh.vertices[currMesh.triangles[n2]];
		NavLinkEdge item = new NavLinkEdge(vector, vector2);
		edgeSet.Contains(item);
		foreach (NavLinkEdge item2 in edgeSet)
		{
			if (((item2.start == vector) & (item2.end == vector2)) || ((item2.start == vector2) & (item2.end == vector)))
			{
				edgeSet.Remove(item2);
				return;
			}
		}
		edgeSet.Add(item);
	}
}
