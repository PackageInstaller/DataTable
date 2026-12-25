using System;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridGuidePath : BattleGridPrefab
{
	private float m_rotate;

	public override Vector3 Offset => new Vector3(0f, 0.004f, 0f);

	public BattleGridGuidePath(GameObject p1)
		: base(p1)
	{
		p1.transform.rotation = Quaternion.identity;
		p1.transform.localScale = Vector3.one;
	}

	public void InitRendererComponent(Mesh p1)
	{
		m_decalMeshFilter = m_gameObject.GetOrAddComponent<MeshFilter>();
		m_decalMeshFilter.sharedMesh = p1;
		m_decalMeshRenderer = m_gameObject.GetOrAddComponent<MeshRenderer>();
		m_decalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		m_decalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		m_decalMeshRenderer.receiveShadows = false;
		m_decalMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	public void UpdateGridMaterial(Color p1, ref Material p2)
	{
		m_decalMeshRenderer.material = p2;
		UpdateVertexColor(p1);
	}

	public GuideGridType CalculateGridTypeAndRotation(BattleGrid p1, BattleGrid p2, BattleGrid p3)
	{
		GuideGridType result;
		if (p1 == null)
		{
			result = GuideGridType.Begin;
			int num = p3._0024DH().m_x - p2._0024DH().m_x;
			int num2 = p3._0024DH().m_y - p2._0024DH().m_y;
			if (num != 0 && num2 != 0)
			{
				throw new Exception("error data!");
			}
			switch (num)
			{
			case 1:
				m_rotate = -90f;
				break;
			case -1:
				m_rotate = 90f;
				break;
			default:
				switch (num2)
				{
				case 1:
					m_rotate = 180f;
					break;
				case -1:
					m_rotate = 0f;
					break;
				}
				break;
			}
		}
		else if (p3 == null)
		{
			result = GuideGridType.End;
			int num3 = p2._0024DH().m_x - p1._0024DH().m_x;
			int num4 = p2._0024DH().m_y - p1._0024DH().m_y;
			if (num3 != 0 && num4 != 0)
			{
				throw new Exception("error data!");
			}
			switch (num3)
			{
			case 1:
				m_rotate = 90f;
				break;
			case -1:
				m_rotate = -90f;
				break;
			default:
				switch (num4)
				{
				case 1:
					m_rotate = 0f;
					break;
				case -1:
					m_rotate = 180f;
					break;
				}
				break;
			}
		}
		else
		{
			int num5 = p2._0024DH().m_x - p1._0024DH().m_x;
			int num6 = p2._0024DH().m_y - p1._0024DH().m_y;
			if (num5 != 0 && num6 != 0)
			{
				throw new Exception("error data!");
			}
			int num7 = p3._0024DH().m_x - p2._0024DH().m_x;
			int num8 = p3._0024DH().m_y - p2._0024DH().m_y;
			if (num7 != 0 && num8 != 0)
			{
				throw new Exception("error data!");
			}
			if (num5 == num7 && num7 != 0)
			{
				result = GuideGridType.Straight;
				m_rotate = 90f;
			}
			else if (num6 == num8 && num8 != 0)
			{
				result = GuideGridType.Straight;
				m_rotate = 0f;
			}
			else
			{
				result = GuideGridType.Turn;
				if (num5 == 1 && num8 == 1)
				{
					m_rotate = 180f;
				}
				else if (num5 == 1 && num8 == -1)
				{
					m_rotate = 90f;
				}
				else if (num5 == -1 && num8 == 1)
				{
					m_rotate = -90f;
				}
				else if (num5 == -1 && num8 == -1)
				{
					m_rotate = 0f;
				}
				else if (num6 == -1 && num7 == -1)
				{
					m_rotate = -180f;
				}
				else if (num6 == -1 && num7 == 1)
				{
					m_rotate = -90f;
				}
				else if (num6 == 1 && num7 == -1)
				{
					m_rotate = 90f;
				}
				else if (num6 == 1 && num7 == 1)
				{
					m_rotate = 0f;
				}
			}
		}
		return result;
	}

	public override void Dispose()
	{
		UnityEngine.Object.Destroy(m_gameObject);
	}

	protected override void UpdateVertexColor(Color p1)
	{
		p1.b = m_rotate;
		base.UpdateVertexColor(p1);
	}
}
