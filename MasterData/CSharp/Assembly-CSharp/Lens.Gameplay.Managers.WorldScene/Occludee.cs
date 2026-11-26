using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene;

public class Occludee
{
	private enum DeactiveType
	{
		MeshRendererDisable,
		ShadowsCastOnly,
		GameObjectDeactive
	}

	private enum VolumeType
	{
		Static,
		StaticSpatialPartitioning,
		NonStatic,
		UpdateBoundsAlways
	}

	private class MeshGroup
	{
		public Renderer[] meshrenderer;

		public float[] boundselement = new float[6];

		public float visibletime;

		public bool deactive;
	}

	private class KdNode
	{
		public enum State
		{
			all_visible,
			all_occluded,
			idle,
			lod_enabled,
			lod_occluded
		}

		public KdNode left;

		public KdNode right;

		public int offset;

		public int length;

		public float[] boundselement = new float[6];

		public MeshGroup lodmeshgroup;

		public State state;
	}

	private DeactiveType m_DeactiveType;

	private Renderer[] m_MeshRenderer;

	private GameObject[] m_GameObjects;

	private Bounds m_CustomBounds;

	private float m_LODSwitchDistance;

	private Transform m_Transform;

	private VolumeType m_VolumeType;

	private int m_spatiaImanageDepth;

	private bool m_StaticBatching;

	private MeshGroup[] m_MeshGroup;

	private float[] m_BoundsElement = new float[6];

	private Vector3 m_LocalBoundsCenter;

	private float m_LocalBoundsSize;

	private float m_FrustumDelay;

	private KdNode m_Node;

	private static float m_Seq;

	private int m_DeactiveCount;

	public bool SetMeshRenderer(Renderer[] renderer, Transform transform, bool hideall, int spatialmanage_depth, bool staticbatch, bool statictransform, bool updatebounds)
	{
		if (renderer == null || renderer.Length == 0)
		{
			return false;
		}
		m_MeshRenderer = renderer;
		m_Transform = transform;
		m_DeactiveType = ((!hideall) ? DeactiveType.ShadowsCastOnly : DeactiveType.MeshRendererDisable);
		m_StaticBatching = ((!updatebounds & staticbatch) ? true : false);
		if (spatialmanage_depth > 0 && m_MeshRenderer.Length != 0)
		{
			m_spatiaImanageDepth = spatialmanage_depth;
		}
		else
		{
			m_VolumeType = ((!statictransform) ? (updatebounds ? VolumeType.UpdateBoundsAlways : VolumeType.NonStatic) : VolumeType.Static);
		}
		return true;
	}

	public bool SetMeshRendererWithLOD(Renderer[] renderer, Transform transform, bool hideall, OccludeeMono.Lod lod, bool staticbatch, float switchdistance, bool statictransform)
	{
		if (renderer == null || renderer.Length == 0)
		{
			return false;
		}
		m_MeshRenderer = renderer;
		m_Transform = transform;
		m_DeactiveType = ((!hideall) ? DeactiveType.ShadowsCastOnly : DeactiveType.MeshRendererDisable);
		m_StaticBatching = staticbatch;
		m_LODSwitchDistance = switchdistance;
		if (lod.nodebyes == null || lod.nodebyes.Length == 0)
		{
			m_VolumeType = ((!statictransform) ? VolumeType.NonStatic : VolumeType.Static);
			List<Renderer> list = new List<Renderer>();
			for (int i = 0; i < lod.lodmesh.Length; i++)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = "#" + lod.lodmesh[i].mesh.name;
				gameObject.transform.SetParent(transform);
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.AddComponent<MeshFilter>().sharedMesh = lod.lodmesh[i].mesh;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterials = lod.lodmesh[i].materials;
				meshRenderer.enabled = false;
				list.Add(meshRenderer);
			}
			Build();
			m_Node = new KdNode();
			m_Node.lodmeshgroup = CreateMeshGroup(list.ToArray(), transform, bakeable: false);
			m_Node.offset = 0;
			m_Node.length = m_MeshGroup.Length;
			m_Node.state = KdNode.State.all_visible;
		}
		else
		{
			m_VolumeType = VolumeType.StaticSpatialPartitioning;
			int num = 0;
			for (int j = 0; j < lod.nodelength.Length; j++)
			{
				num += lod.nodelength[j];
			}
			if (num != m_MeshRenderer.Length)
			{
				return false;
			}
			RestoreNode(lod.nodebyes, lod.nodelength, m_MeshRenderer, lod.lodmesh, staticbatch, transform);
		}
		return true;
	}

	public bool SetGameObject(Bounds bounds, Transform transform, GameObject[] o, bool statictransform)
	{
		m_GameObjects = o;
		m_CustomBounds = bounds;
		m_Transform = transform;
		m_DeactiveType = DeactiveType.GameObjectDeactive;
		m_VolumeType = ((!statictransform) ? VolumeType.NonStatic : VolumeType.Static);
		return true;
	}

	public bool Enable()
	{
		if ((m_DeactiveType != DeactiveType.GameObjectDeactive && (m_MeshRenderer == null || m_MeshRenderer.Length == 0)) || (m_DeactiveType == DeactiveType.GameObjectDeactive && (m_GameObjects == null || m_GameObjects.Length == 0)))
		{
			return false;
		}
		if (m_MeshGroup == null)
		{
			if (m_DeactiveType != DeactiveType.GameObjectDeactive)
			{
				if (!Build())
				{
					return false;
				}
			}
			else
			{
				CalculateBounds(m_BoundsElement, m_CustomBounds, m_Transform);
				MeshGroup meshGroup = new MeshGroup();
				meshGroup.meshrenderer = null;
				SetBounds(meshGroup.boundselement, m_BoundsElement);
				m_MeshGroup = new MeshGroup[1] { meshGroup };
			}
			if (m_VolumeType == VolumeType.NonStatic)
			{
				m_LocalBoundsCenter = m_Transform.InverseTransformPoint(new Vector3((m_BoundsElement[0] + m_BoundsElement[1]) * 0.5f, (m_BoundsElement[2] + m_BoundsElement[3]) * 0.5f, (m_BoundsElement[4] + m_BoundsElement[5]) * 0.5f));
				m_LocalBoundsSize = Vector3.Magnitude(new Vector3(m_BoundsElement[1] - m_BoundsElement[0], m_BoundsElement[3] - m_BoundsElement[2], m_BoundsElement[5] - m_BoundsElement[4])) * 0.5f;
			}
		}
		OcclusionCulling.AddOccludee(this);
		if (m_StaticBatching)
		{
			TrunBakeMesh(on: true);
		}
		return true;
	}

	public bool Disable()
	{
		if ((m_DeactiveType != DeactiveType.GameObjectDeactive && (m_MeshRenderer == null || m_MeshRenderer.Length == 0)) || (m_DeactiveType == DeactiveType.GameObjectDeactive && (m_GameObjects == null || m_GameObjects.Length == 0)))
		{
			return false;
		}
		OcclusionCulling.RemoveOccludee(this);
		if (m_Node != null)
		{
			ResetLodMeshGroup(m_Node);
		}
		ResetVisible();
		if (m_StaticBatching)
		{
			TrunBakeMesh(on: false);
		}
		return true;
	}

	public void ForceUpdateBounds()
	{
		if (m_VolumeType == VolumeType.Static)
		{
			CalculateBounds(m_BoundsElement, m_CustomBounds, m_Transform);
			if (m_MeshGroup != null)
			{
				MeshGroup[] meshGroup = m_MeshGroup;
				for (int i = 0; i < meshGroup.Length; i++)
				{
					SetBounds(meshGroup[i].boundselement, m_BoundsElement);
				}
			}
		}
		else if (m_VolumeType == VolumeType.StaticSpatialPartitioning)
		{
			BuildSpatialMeshGroup(m_spatiaImanageDepth);
		}
	}

	private bool Build()
	{
		m_MeshRenderer = ExcludeStaticMesh(m_MeshRenderer);
		if (m_MeshRenderer.Length == 0)
		{
			return false;
		}
		m_MeshGroup = new MeshGroup[1] { CreateMeshGroup(m_MeshRenderer, m_Transform, m_StaticBatching) };
		SetBounds(m_BoundsElement, m_MeshGroup[0].boundselement);
		for (int i = 1; i < m_MeshGroup.Length; i++)
		{
			Encapsulate(m_BoundsElement, m_MeshGroup[i].boundselement);
		}
		return true;
	}

	private bool BuildSpatialMeshGroup(int depth)
	{
		List<MeshGroup> list = new List<MeshGroup>();
		m_Node = SpatialDivision(m_MeshRenderer, depth, list, m_Transform, m_Transform.gameObject.name, m_StaticBatching);
		m_MeshGroup = list.ToArray();
		SetBounds(m_BoundsElement, m_Node.boundselement);
		return true;
	}

	private void TrunBakeMesh(bool on)
	{
		if (on)
		{
			EnableMeshRenderer(m_MeshRenderer, enable: false);
			for (int i = 0; i < m_MeshGroup.Length; i++)
			{
				EnableMeshRenderer(m_MeshGroup[i].meshrenderer, on);
			}
		}
		else
		{
			for (int j = 0; j < m_MeshGroup.Length; j++)
			{
				EnableMeshRenderer(m_MeshGroup[j].meshrenderer, on);
			}
			EnableMeshRenderer(m_MeshRenderer, enable: true);
		}
	}

	public void ResetVisible()
	{
		if (m_DeactiveCount == 0)
		{
			return;
		}
		for (int i = 0; i < m_MeshGroup.Length; i++)
		{
			if (m_MeshGroup[i].deactive)
			{
				Deactive(m_MeshGroup[i], deactive: false);
			}
		}
	}

	private void UpdateBounds()
	{
		if (m_VolumeType == VolumeType.NonStatic)
		{
			Vector3 vector = m_Transform.TransformPoint(m_LocalBoundsCenter);
			m_BoundsElement[0] = vector.x - m_LocalBoundsSize;
			m_BoundsElement[1] = vector.x + m_LocalBoundsSize;
			m_BoundsElement[2] = vector.y - m_LocalBoundsSize;
			m_BoundsElement[3] = vector.y + m_LocalBoundsSize;
			m_BoundsElement[4] = vector.z - m_LocalBoundsSize;
			m_BoundsElement[5] = vector.z + m_LocalBoundsSize;
		}
		else if (m_VolumeType == VolumeType.UpdateBoundsAlways)
		{
			for (int i = 0; i < m_MeshGroup.Length; i++)
			{
				SetBounds(m_MeshGroup[i].boundselement, GetBounds(m_MeshGroup[i].meshrenderer));
			}
			SetBounds(m_BoundsElement, m_MeshGroup[0].boundselement);
			for (int j = 1; j < m_MeshGroup.Length; j++)
			{
				Encapsulate(m_BoundsElement, m_MeshGroup[j].boundselement);
			}
		}
	}

	public void UpdateOcclusion(OcclusionCulling occ, float[] frustumelement, float[] viewboundselement, float culldelay)
	{
		if (m_FrustumDelay != 0f && Time.realtimeSinceStartup < m_FrustumDelay)
		{
			return;
		}
		if (m_VolumeType == VolumeType.UpdateBoundsAlways || m_VolumeType == VolumeType.NonStatic)
		{
			UpdateBounds();
		}
		if (m_Node != null)
		{
			bool flag = UpdateOcclusionRecur(m_Node, m_BoundsElement, occ, frustumelement, viewboundselement, culldelay);
			m_FrustumDelay = ((!flag && m_DeactiveCount == 0) ? (Time.realtimeSinceStartup + culldelay) : 0f);
			return;
		}
		bool flag2 = IntersectsBounds(viewboundselement, m_BoundsElement) && TestPlanesAABB(frustumelement, m_BoundsElement);
		m_FrustumDelay = ((!flag2 && m_DeactiveCount == 0) ? (Time.realtimeSinceStartup + culldelay) : 0f);
		if (flag2 && (m_DeactiveCount != 0 || occ.IsOccludeeeInDistance(m_BoundsElement)))
		{
			for (int i = 0; i < m_MeshGroup.Length; i++)
			{
				UpdateOcclusionMeshGroup(m_MeshGroup[i], occ, frustumelement, viewboundselement, culldelay);
			}
		}
	}

	private bool UpdateOcclusionRecur(KdNode node, float[] boundselement, OcclusionCulling occ, float[] frustumelement, float[] viewboundselement, float culldelay)
	{
		if (IntersectsBounds(viewboundselement, boundselement) && TestPlanesAABB(frustumelement, boundselement))
		{
			if (node.lodmeshgroup != null)
			{
				if (node.state != KdNode.State.lod_enabled && node.state != KdNode.State.lod_occluded)
				{
					if (occ.CheckLodDistance(boundselement, fade: true, m_LODSwitchDistance))
					{
						EnableLodMeshGroup(node, enable: true);
					}
				}
				else if (!occ.CheckLodDistance(boundselement, fade: false, m_LODSwitchDistance))
				{
					EnableLodMeshGroup(node, enable: false);
				}
				if (node.state == KdNode.State.lod_enabled || node.state == KdNode.State.lod_occluded)
				{
					if (node.state == KdNode.State.all_visible && !occ.IsOccludeeeInDistance(boundselement))
					{
						return true;
					}
					node.state = (UpdateOcclusionMeshGroup(node.lodmeshgroup, occ, frustumelement, viewboundselement, culldelay) ? KdNode.State.lod_occluded : KdNode.State.lod_enabled);
					return true;
				}
			}
			if (node.state == KdNode.State.all_occluded && occ.CullTest(boundselement))
			{
				return true;
			}
			if (node.state == KdNode.State.all_visible && !occ.IsOccludeeeInDistance(boundselement))
			{
				return true;
			}
			if (node.left != null)
			{
				UpdateOcclusionRecur(node.left, node.left.boundselement, occ, frustumelement, viewboundselement, culldelay);
				UpdateOcclusionRecur(node.right, node.right.boundselement, occ, frustumelement, viewboundselement, culldelay);
				KdNode.State state = ((node.left.state >= KdNode.State.lod_enabled) ? (node.left.state - 3) : node.left.state);
				KdNode.State state2 = ((node.right.state >= KdNode.State.lod_enabled) ? (node.right.state - 3) : node.right.state);
				node.state = ((state == state2) ? state : KdNode.State.idle);
			}
			else
			{
				int num = 0;
				for (int i = 0; i < node.length; i++)
				{
					num += (UpdateOcclusionMeshGroup(m_MeshGroup[node.offset + i], occ, frustumelement, viewboundselement, culldelay) ? 1 : 0);
				}
				node.state = ((num == node.length) ? KdNode.State.all_occluded : ((num != 0) ? KdNode.State.idle : KdNode.State.all_visible));
			}
			return true;
		}
		return false;
	}

	private bool UpdateOcclusionMeshGroup(MeshGroup g, OcclusionCulling occ, float[] frustumelement, float[] viewboundselement, float culldelay)
	{
		if (!g.deactive && g.visibletime != 0f && Time.realtimeSinceStartup - g.visibletime < culldelay)
		{
			return false;
		}
		float[] array = ((m_DeactiveType == DeactiveType.GameObjectDeactive || m_VolumeType == VolumeType.NonStatic) ? m_BoundsElement : g.boundselement);
		if (IntersectsBounds(viewboundselement, array) && TestPlanesAABB(frustumelement, array))
		{
			if (occ.CullTest(array))
			{
				if (!g.deactive)
				{
					Deactive(g, deactive: true);
				}
				return true;
			}
			if (g.deactive)
			{
				Deactive(g, deactive: false);
			}
		}
		m_Seq = (m_Seq + 1f / 61f) % 1f;
		g.visibletime = Time.realtimeSinceStartup + ((culldelay > 0f) ? (culldelay * 0.25f * m_Seq) : 0f);
		return g.deactive;
	}

	private void Deactive(MeshGroup g, bool deactive)
	{
		if (g.deactive == deactive)
		{
			return;
		}
		m_DeactiveCount += (deactive ? 1 : (-1));
		g.deactive = deactive;
		g.visibletime = 0f;
		switch (m_DeactiveType)
		{
		case DeactiveType.MeshRendererDisable:
		{
			for (int j = 0; j < g.meshrenderer.Length; j++)
			{
				if (g.meshrenderer[j] != null)
				{
					g.meshrenderer[j].enabled = !deactive;
				}
			}
			break;
		}
		case DeactiveType.ShadowsCastOnly:
		{
			for (int k = 0; k < g.meshrenderer.Length; k++)
			{
				if (g.meshrenderer[k] != null)
				{
					g.meshrenderer[k].shadowCastingMode = ((!deactive) ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
				}
			}
			break;
		}
		case DeactiveType.GameObjectDeactive:
		{
			for (int i = 0; i < m_GameObjects.Length; i++)
			{
				if (m_GameObjects[i] != null)
				{
					m_GameObjects[i].SetActive(!deactive);
				}
			}
			break;
		}
		}
	}

	private void EnableLodMeshGroup(KdNode node, bool enable)
	{
		node.state = (enable ? KdNode.State.lod_enabled : KdNode.State.all_visible);
		EnableMeshRenderer(node.lodmeshgroup.meshrenderer, enable);
		int num = 0;
		int num2 = node.offset;
		while (num < node.length)
		{
			if (m_MeshGroup[num2].deactive)
			{
				Deactive(m_MeshGroup[num2], deactive: false);
			}
			EnableMeshRenderer(m_MeshGroup[num2].meshrenderer, !enable);
			num++;
			num2++;
		}
	}

	private void ResetLodMeshGroup(KdNode node)
	{
		if (node != null)
		{
			if (node.state == KdNode.State.lod_enabled || node.state == KdNode.State.lod_occluded)
			{
				EnableLodMeshGroup(node, enable: false);
			}
			if (node.left != null)
			{
				ResetLodMeshGroup(node.left);
				ResetLodMeshGroup(node.right);
			}
		}
	}

	private static void EnableMeshRenderer(Renderer[] renderer, bool enable)
	{
		for (int i = 0; i < renderer.Length; i++)
		{
			if (renderer[i] != null)
			{
				renderer[i].enabled = enable;
			}
		}
	}

	public static Renderer[] ExcludeStaticMesh(Renderer[] renderer)
	{
		List<Renderer> list = null;
		for (int i = 0; i < renderer.Length; i++)
		{
			if (renderer[i] == null || renderer[i].isPartOfStaticBatch)
			{
				if (list == null)
				{
					list = new List<Renderer>(renderer.Length);
					for (int j = 0; j < i; j++)
					{
						list.Add(renderer[j]);
					}
				}
			}
			else
			{
				list?.Add(renderer[i]);
			}
		}
		if (list == null)
		{
			return renderer;
		}
		return list.ToArray();
	}

	private static Bounds GetBounds(Renderer[] items)
	{
		Bounds bounds = items[0].bounds;
		for (int i = 1; i < items.Length; i++)
		{
			bounds.Encapsulate(items[i].bounds);
		}
		return bounds;
	}

	private static void SetBounds(float[] boundselement, Bounds bounds)
	{
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		boundselement[0] = min.x;
		boundselement[1] = max.x;
		boundselement[2] = min.y;
		boundselement[3] = max.y;
		boundselement[4] = min.z;
		boundselement[5] = max.z;
	}

	private static void SetBounds(float[] boundselement, float[] boundselement2)
	{
		for (int i = 0; i < 6; i++)
		{
			boundselement[i] = boundselement2[i];
		}
	}

	private static void SetBounds(float[] boundselement, Vector3[] vertex)
	{
		Vector3 vector = vertex[0];
		boundselement[0] = (boundselement[1] = vector.x);
		boundselement[2] = (boundselement[3] = vector.y);
		boundselement[4] = (boundselement[5] = vector.z);
		for (int i = 1; i < vertex.Length; i++)
		{
			vector = vertex[i];
			if (vector.x < boundselement[0])
			{
				boundselement[0] = vector.x;
			}
			if (vector.x > boundselement[1])
			{
				boundselement[1] = vector.x;
			}
			if (vector.y < boundselement[2])
			{
				boundselement[2] = vector.y;
			}
			if (vector.y > boundselement[3])
			{
				boundselement[3] = vector.y;
			}
			if (vector.z < boundselement[4])
			{
				boundselement[4] = vector.z;
			}
			if (vector.z > boundselement[5])
			{
				boundselement[5] = vector.z;
			}
		}
	}

	private static void Encapsulate(float[] boundselement, float[] boundselement2)
	{
		for (int i = 0; i < 6; i += 2)
		{
			if (boundselement2[i] < boundselement[i])
			{
				boundselement[i] = boundselement2[i];
			}
			if (boundselement2[i + 1] > boundselement[i + 1])
			{
				boundselement[i + 1] = boundselement2[i + 1];
			}
		}
	}

	private static void CalculateBounds(float[] resultelement, Bounds bounds, Transform transform)
	{
		Vector3 min = bounds.min;
		Vector3 max = bounds.max;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		Vector3 vector = localToWorldMatrix.MultiplyPoint3x4(min);
		resultelement[0] = (resultelement[1] = vector.x);
		resultelement[2] = (resultelement[3] = vector.y);
		resultelement[4] = (resultelement[5] = vector.z);
		for (int i = 1; i < 8; i++)
		{
			vector = localToWorldMatrix.MultiplyPoint3x4(new Vector3(((i & 1) == 0) ? min.x : max.x, ((i & 2) == 0) ? min.y : max.y, ((i & 4) == 0) ? min.z : max.z));
			if (vector.x < resultelement[0])
			{
				resultelement[0] = vector.x;
			}
			if (vector.x > resultelement[1])
			{
				resultelement[1] = vector.x;
			}
			if (vector.y < resultelement[2])
			{
				resultelement[2] = vector.y;
			}
			if (vector.y > resultelement[3])
			{
				resultelement[3] = vector.y;
			}
			if (vector.z < resultelement[4])
			{
				resultelement[4] = vector.z;
			}
			if (vector.z > resultelement[5])
			{
				resultelement[5] = vector.z;
			}
		}
	}

	private static bool IntersectsBounds(float[] b1, float[] b2)
	{
		if (!(b1[1] < b2[0]) && !(b1[0] > b2[1]) && !(b1[3] < b2[2]) && !(b1[2] > b2[3]) && !(b1[5] < b2[4]) && !(b1[4] > b2[5]))
		{
			return true;
		}
		return false;
	}

	public static bool TestPlanesAABB(float[] frustumelement, float[] boundelement)
	{
		int num = 0;
		int num2 = 0;
		while (num < 6)
		{
			if (boundelement[(frustumelement[num2] > 0f) ? 1u : 0u] * frustumelement[num2] + boundelement[(frustumelement[num2 + 1] > 0f) ? 3 : 2] * frustumelement[num2 + 1] + boundelement[(frustumelement[num2 + 2] > 0f) ? 5 : 4] * frustumelement[num2 + 2] + frustumelement[num2 + 3] < 0f)
			{
				return false;
			}
			num++;
			num2 += 4;
		}
		return true;
	}

	private void RestoreNode(byte[] nodebytes, int[] nodelen, Renderer[] renderer, OccludeeMono.RenderMesh[] lodmesh, bool staticbatch, Transform parent)
	{
		List<MeshGroup> list = new List<MeshGroup>();
		int off = 0;
		int count = 0;
		m_Node = DecodeRecur(nodebytes, ref off, ref count, lodmesh, parent, nodelen, renderer, list, staticbatch);
		m_MeshGroup = list.ToArray();
		SetBounds(m_BoundsElement, m_MeshGroup[0].boundselement);
		for (int i = 1; i < m_MeshGroup.Length; i++)
		{
			Encapsulate(m_BoundsElement, m_MeshGroup[i].boundselement);
		}
	}

	private static KdNode DecodeRecur(byte[] nodebytes, ref int off, ref int count, OccludeeMono.RenderMesh[] lodmesh, Transform parent, int[] nodelen, Renderer[] renderer, List<MeshGroup> group, bool staticbatch)
	{
		KdNode kdNode = new KdNode();
		if (nodebytes[off++] == 0)
		{
			List<Renderer> list = new List<Renderer>();
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				num += nodelen[i];
			}
			for (int j = 0; j < nodelen[count]; j++)
			{
				list.Add(renderer[num + j]);
			}
			MeshGroup meshGroup = CreateMeshGroup(list.ToArray(), parent, staticbatch);
			group.Add(meshGroup);
			kdNode.offset = count++;
			kdNode.left = null;
			kdNode.right = null;
			SetBounds(kdNode.boundselement, meshGroup.boundselement);
			kdNode.length = 1;
			kdNode.state = KdNode.State.all_visible;
		}
		else
		{
			GameObject gameObject = new GameObject("node");
			gameObject.transform.SetParent(parent);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localPosition = Vector3.zero;
			GameObject gameObject2 = new GameObject("node");
			gameObject2.transform.SetParent(parent);
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localPosition = Vector3.zero;
			kdNode.offset = count;
			kdNode.left = DecodeRecur(nodebytes, ref off, ref count, lodmesh, gameObject.transform, nodelen, renderer, group, staticbatch);
			kdNode.right = DecodeRecur(nodebytes, ref off, ref count, lodmesh, gameObject2.transform, nodelen, renderer, group, staticbatch);
			kdNode.length = count - kdNode.offset;
			kdNode.state = KdNode.State.all_visible;
			SetBounds(kdNode.boundselement, kdNode.left.boundselement);
			Encapsulate(kdNode.boundselement, kdNode.right.boundselement);
		}
		if (lodmesh != null)
		{
			for (int k = 0; k < lodmesh.Length; k++)
			{
				if (kdNode.offset == lodmesh[k].offset && kdNode.length == lodmesh[k].length)
				{
					List<Renderer> list2 = new List<Renderer>();
					for (int l = k; l < lodmesh.Length && kdNode.offset == lodmesh[l].offset && kdNode.length == lodmesh[l].length; l++)
					{
						GameObject gameObject3 = new GameObject();
						gameObject3.name = "#" + lodmesh[l].mesh.name;
						gameObject3.transform.SetParent(parent);
						gameObject3.AddComponent<MeshFilter>().sharedMesh = lodmesh[l].mesh;
						MeshRenderer meshRenderer = gameObject3.AddComponent<MeshRenderer>();
						meshRenderer.sharedMaterials = lodmesh[l].materials;
						meshRenderer.enabled = false;
						list2.Add(meshRenderer);
					}
					MeshGroup lodmeshgroup = CreateMeshGroup(list2.ToArray(), parent, bakeable: false);
					kdNode.lodmeshgroup = lodmeshgroup;
					kdNode.state = KdNode.State.all_visible;
					return kdNode;
				}
			}
		}
		return kdNode;
	}

	private static KdNode SpatialDivision(Renderer[] m, int depth, List<MeshGroup> group, Transform parent, string name, bool bakeable, int axismask = 7)
	{
		if (depth <= 0)
		{
			KdNode kdNode = new KdNode
			{
				offset = group.Count
			};
			MeshGroup meshGroup = CreateMeshGroup(m, parent, bakeable);
			group.Add(meshGroup);
			kdNode.left = (kdNode.right = null);
			kdNode.length = 1;
			SetBounds(kdNode.boundselement, meshGroup.boundselement);
			kdNode.state = KdNode.State.all_visible;
			return kdNode;
		}
		Bounds bounds = GetBounds(m);
		Vector3 rhs = ((((axismask & 1) != 0 && bounds.size.x > bounds.size.z) || (axismask & 2) == 0) ? Vector3.right : Vector3.forward);
		if ((axismask & 4) != 0 && bounds.size.y > bounds.size.x && bounds.size.y > bounds.size.z)
		{
			rhs = Vector3.up;
		}
		List<Renderer> list = new List<Renderer>(m.Length);
		float num = Vector3.Dot(bounds.center, rhs);
		for (int i = 0; i < m.Length; i++)
		{
			if (Vector3.Dot(m[i].bounds.max, rhs) > num)
			{
				list.Add(m[i]);
			}
		}
		if (list.Count == 0 || list.Count == m.Length)
		{
			if (axismask == 7)
			{
				return SpatialDivision(m, depth, group, parent, name, bakeable, (!(rhs.x > 0f)) ? 1 : 2);
			}
			KdNode kdNode2 = new KdNode
			{
				offset = group.Count
			};
			group.Add(CreateMeshGroup(m, parent, bakeable));
			SetBounds(kdNode2.boundselement, bounds);
			kdNode2.left = (kdNode2.right = null);
			kdNode2.length = 1;
			kdNode2.state = KdNode.State.all_visible;
			return kdNode2;
		}
		KdNode kdNode3 = new KdNode();
		kdNode3.offset = group.Count;
		if (parent != null && bakeable)
		{
			GameObject gameObject = new GameObject(name + "/" + list.Count);
			gameObject.transform.SetParent(parent);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localPosition = Vector3.zero;
			kdNode3.left = SpatialDivision(list.ToArray(), depth - 1, group, gameObject.transform, name, bakeable);
		}
		else
		{
			kdNode3.left = SpatialDivision(list.ToArray(), depth - 1, group, parent, name, bakeable);
		}
		List<Renderer> list2 = new List<Renderer>();
		int j = 0;
		int num2 = 0;
		for (; j < m.Length; j++)
		{
			if (num2 < list.Count && m[j] == list.get_Item(num2))
			{
				num2++;
			}
			else
			{
				list2.Add(m[j]);
			}
		}
		if (parent != null && bakeable)
		{
			GameObject gameObject2 = new GameObject(name + "/" + list2.Count);
			gameObject2.transform.SetParent(parent);
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localPosition = Vector3.zero;
			kdNode3.right = SpatialDivision(list2.ToArray(), depth - 1, group, gameObject2.transform, name, bakeable);
		}
		else
		{
			kdNode3.right = SpatialDivision(list2.ToArray(), depth - 1, group, parent, name, bakeable);
		}
		SetBounds(kdNode3.boundselement, bounds);
		kdNode3.length = group.Count - kdNode3.offset;
		kdNode3.state = KdNode.State.all_visible;
		return kdNode3;
	}

	private static MeshGroup CreateMeshGroup(Renderer[] items, Transform parent, bool bakeable)
	{
		MeshGroup meshGroup = new MeshGroup
		{
			meshrenderer = ((bakeable && items.Length > 1) ? CreateMergedMesh(parent, items) : items)
		};
		SetBounds(meshGroup.boundselement, GetBounds(items));
		return meshGroup;
	}

	private static Renderer[] SortByMaterial(Renderer[] renderer)
	{
		List<Material> mat = new List<Material>();
		List<Renderer> list = new List<Renderer>();
		for (int i = 0; i < renderer.Length; i++)
		{
			if (mat.IndexOf(renderer[i].sharedMaterial) == -1)
			{
				mat.Add(renderer[i].sharedMaterial);
			}
			list.Add(renderer[i]);
		}
		list.Sort((Renderer r1, Renderer r2) => mat.IndexOf(r1.sharedMaterial) - mat.IndexOf(r2.sharedMaterial));
		return list.ToArray();
	}

	private static Renderer[] SortByAxis(Renderer[] renderer)
	{
		if (renderer.Length == 0)
		{
			return renderer;
		}
		Bounds bounds = renderer[0].bounds;
		for (int i = 1; i < renderer.Length; i++)
		{
			bounds.Encapsulate(renderer[i].bounds);
		}
		bool xaxis = ((bounds.size.x > bounds.size.z) ? true : false);
		List<Renderer> list = new List<Renderer>(renderer);
		list.Sort((Renderer r1, Renderer r2) => (!xaxis) ? r2.bounds.min.z.CompareTo(r1.bounds.min.z) : r2.bounds.min.x.CompareTo(r1.bounds.min.x));
		return list.ToArray();
	}

	public static Renderer[] CreateMergedMesh(Transform parent, Renderer[] list, bool sort = true, bool groupmaterialonly = false, int maxvertex = 32768)
	{
		if (sort)
		{
			list = SortByAxis(list);
			list = SortByMaterial(list);
		}
		List<Renderer> list2 = new List<Renderer>();
		int num = 0;
		while (num < list.Length)
		{
			List<Renderer> list3 = new List<Renderer>();
			int num2 = 0;
			int i;
			for (i = num; i < list.Length; i++)
			{
				Renderer renderer = list[i];
				MeshFilter component = renderer.GetComponent<MeshFilter>();
				Mesh mesh = null;
				if (component != null)
				{
					mesh = component.sharedMesh;
				}
				else
				{
					SkinnedMeshRenderer component2 = renderer.GetComponent<SkinnedMeshRenderer>();
					if (component2 != null)
					{
						mesh = component2.sharedMesh;
					}
				}
				if (mesh != null)
				{
					if (component.sharedMesh.vertexCount >= maxvertex)
					{
						list2.Add(renderer);
						continue;
					}
					num2 += component.sharedMesh.vertexCount;
					if (list3.Count > 0 && (num2 >= maxvertex || (groupmaterialonly && list3.get_Item(0).sharedMaterial != renderer.sharedMaterial)))
					{
						break;
					}
					list3.Add(renderer);
				}
				else
				{
					list2.Add(renderer);
				}
			}
			if (list3.Count > 0)
			{
				MeshRenderer item = CreateMeshrenderer(parent, list3.ToArray());
				list2.Add(item);
			}
			num = i;
		}
		return list2.ToArray();
	}

	private static MeshRenderer CreateMeshrenderer(Transform parent, Renderer[] m)
	{
		GameObject gameObject = new GameObject();
		if (parent != null)
		{
			gameObject.transform.SetParent(parent);
			gameObject.name = "[" + parent.gameObject.name + "]+" + m.Length;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
		}
		MeshFilter meshfilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		UpdateMesh(meshRenderer, meshfilter, m);
		return meshRenderer;
	}

	private static void UpdateMesh(MeshRenderer meshrenderer, MeshFilter meshfilter, Renderer[] m)
	{
		List<Material> list = new List<Material>();
		for (int i = 0; i < m.Length; i++)
		{
			for (int j = 0; j < m[i].sharedMaterials.Length; j++)
			{
				if (list.IndexOf(m[i].sharedMaterials[j]) == -1)
				{
					list.Add(m[i].sharedMaterials[j]);
				}
			}
		}
		meshrenderer.sharedMaterials = list.ToArray();
		if (list.Count == 1)
		{
			meshfilter.mesh = MergeMesh(m, list.get_Item(0), meshrenderer.transform.worldToLocalMatrix);
			return;
		}
		CombineInstance[] array = new CombineInstance[list.Count];
		for (int k = 0; k < list.Count; k++)
		{
			array[k].mesh = MergeMesh(m, list.get_Item(k), meshrenderer.transform.worldToLocalMatrix);
			array[k].transform = Matrix4x4.identity;
		}
		Mesh mesh = AssetManager.Instance.NewMesh("CustomCollider-updateMesh");
		mesh.CombineMeshes(array, mergeSubMeshes: false);
		meshfilter.sharedMesh = mesh;
		for (int l = 0; l < array.Length; l++)
		{
			Object.DestroyImmediate(array[l].mesh);
		}
	}

	private static Mesh GetMesh(Renderer renderer)
	{
		MeshFilter component = renderer.GetComponent<MeshFilter>();
		if (component != null)
		{
			return component.sharedMesh;
		}
		SkinnedMeshRenderer component2 = renderer.GetComponent<SkinnedMeshRenderer>();
		if (component2 != null)
		{
			return component2.sharedMesh;
		}
		return null;
	}

	private static Mesh MergeMesh(Renderer[] m, Material sharedMaterial, Matrix4x4 worldToLocal)
	{
		List<CombineInstance> list = new List<CombineInstance>();
		List<Mesh> list2 = new List<Mesh>();
		for (int i = 0; i < m.Length; i++)
		{
			Mesh mesh = GetMesh(m[i]);
			for (int j = 0; j < m[i].sharedMaterials.Length; j++)
			{
				if (m[i].sharedMaterials[j] == sharedMaterial)
				{
					CombineInstance item = default;
					if (mesh.subMeshCount == 1)
					{
						item.mesh = mesh;
						item.transform = worldToLocal * m[i].transform.localToWorldMatrix;
					}
					else
					{
						item.mesh = ExtractMesh(mesh, j, worldToLocal * m[i].transform.localToWorldMatrix);
						item.transform = Matrix4x4.identity;
						list2.Add(item.mesh);
					}
					list.Add(item);
				}
			}
		}
		Mesh mesh2 = AssetManager.Instance.NewMesh("CustomCollider-mergeMesh");
		mesh2.CombineMeshes(list.ToArray(), mergeSubMeshes: true);
		for (int k = 0; k < list2.Count; k++)
		{
			Object.DestroyImmediate(list2.get_Item(k));
		}
		return mesh2;
	}

	private static Mesh ExtractMesh(Mesh mesh, int submeshindex, Matrix4x4 tm)
	{
		int[] indices = mesh.GetIndices(submeshindex);
		int[] array = new int[mesh.vertexCount];
		List<int> list = new List<int>(mesh.vertexCount);
		byte[] array2 = new byte[(mesh.vertexCount + 7) / 8];
		int[] array3 = new int[indices.Length];
		for (int i = 0; i < indices.Length; i++)
		{
			int num = indices[i];
			if ((array2[num / 8] & (1 << (num & 7))) == 0)
			{
				array[num] = list.Count;
				list.Add(num);
				array2[num / 8] |= (byte)(1 << (num & 7));
			}
			array3[i] = array[num];
		}
		int[] table = list.ToArray();
		Mesh mesh2 = AssetManager.Instance.NewMesh("CustomCollider-extractMesh");
		mesh2.vertices = TransformPoint(mesh.vertices, table, tm);
		if (mesh.normals != null && mesh.normals.Length != 0)
		{
			mesh2.normals = TransformNormal(mesh.normals, table, tm);
		}
		if (mesh.tangents != null && mesh.tangents.Length != 0)
		{
			mesh2.tangents = TransformTangents(mesh.tangents, table, tm);
		}
		if (mesh.colors != null && mesh.colors.Length != 0)
		{
			mesh2.colors = CopyVertex(mesh.colors, table);
		}
		if (mesh.uv != null && mesh.uv.Length != 0)
		{
			mesh2.uv = CopyVertex(mesh.uv, table);
		}
		if (mesh.uv2 != null && mesh.uv2.Length != 0)
		{
			mesh2.uv2 = CopyVertex(mesh.uv2, table);
		}
		if (mesh.uv3 != null && mesh.uv3.Length != 0)
		{
			mesh2.uv3 = CopyVertex(mesh.uv3, table);
		}
		if (mesh.uv4 != null && mesh.uv4.Length != 0)
		{
			mesh2.uv4 = CopyVertex(mesh.uv4, table);
		}
		mesh2.triangles = array3;
		mesh2.RecalculateBounds();
		return mesh2;
	}

	private static Vector3[] TransformPoint(Vector3[] v, int[] table, Matrix4x4 tm)
	{
		Vector3[] array = new Vector3[table.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = tm.MultiplyPoint3x4(v[table[i]]);
		}
		return array;
	}

	private static Vector3[] TransformNormal(Vector3[] v, int[] table, Matrix4x4 tm)
	{
		Vector3[] array = new Vector3[table.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = tm.MultiplyVector(v[table[i]]);
		}
		return array;
	}

	private static Vector4[] TransformTangents(Vector4[] v, int[] table, Matrix4x4 tm)
	{
		Vector4[] array = new Vector4[table.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Vector4 vector = v[table[i]];
			Vector3 vector2 = tm.MultiplyVector(vector);
			array[i] = new Vector4(vector2.x, vector2.y, vector2.z, vector.w);
		}
		return array;
	}

	private static T[] CopyVertex<T>(T[] v, int[] table)
	{
		T[] array = new T[table.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = v[table[i]];
		}
		return array;
	}
}
