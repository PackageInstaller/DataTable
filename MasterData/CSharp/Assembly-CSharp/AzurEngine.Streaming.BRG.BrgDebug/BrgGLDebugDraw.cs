using AzurEngine.Streaming.HLOD.Runtime;
using Unity.Collections;
using UnityEngine;

namespace AzurEngine.Streaming.BRG.BrgDebug;

public class BrgGLDebugDraw : MonoBehaviour
{
	private Material _glMaterial;

	private Camera _targetCamera;

	private HlodRuntime _hlodRuntime;

	private HlodRuntimeLayout _layout;

	private NativeList<HlodDebugTile> _debugTiles;

	public bool isInRealGameProgress = true;

	private const float MapMinX = 0.65f;

	private const float MapMaxX = 0.98f;

	private const float MapMinY = 0.2f;

	private const float MapMaxY = 0.8f;

	private const float TilePadding = 0.02f;

	private void OnEnable()
	{
		if (!_debugTiles.IsCreated)
		{
			_debugTiles = new NativeList<HlodDebugTile>(128, Allocator.Persistent);
		}
		_targetCamera = GetComponent<Camera>();
		if (_targetCamera == null)
		{
			_targetCamera = Camera.main;
		}
		Shader shader = Shader.Find("Hidden/Internal-Colored");
		_glMaterial = new Material(shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		_glMaterial.SetInt("_SrcBlend", 5);
		_glMaterial.SetInt("_DstBlend", 10);
		_glMaterial.SetInt("_Cull", 0);
		_glMaterial.SetInt("_ZWrite", 0);
		_glMaterial.SetInt("_ZTest", 8);
	}

	private void OnGUI()
	{
		if (Event.current.type == EventType.Repaint)
		{
			DrawHlodTileMap();
		}
	}

	public void Init(HlodRuntime hlodRuntime)
	{
		_hlodRuntime = hlodRuntime;
		if (hlodRuntime != null)
		{
			_layout = hlodRuntime.GetRuntimeLayout();
		}
	}

	private static Color GetLevelColor(int level)
	{
		return level switch
		{
			-1 => new Color(1f, 0f, 0f, 0.3f), 
			0 => new Color(0f, 1f, 0f, 0.3f), 
			1 => new Color(0f, 0.5f, 1f, 0.3f), 
			2 => new Color(1f, 1f, 0f, 0.3f), 
			_ => new Color(1f, 1f, 1f, 0.2f), 
		};
	}

	private void DrawHlodTileMap()
	{
		if (_glMaterial == null)
		{
			return;
		}
		if (!isInRealGameProgress)
		{
			GL.PushMatrix();
			_glMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(7);
			GL.Color(new Color(1f, 0f, 0f, 0.5f));
			GL.Vertex3(0.7f, 0.4f, 0f);
			GL.Vertex3(0.9f, 0.4f, 0f);
			GL.Vertex3(0.9f, 0.6f, 0f);
			GL.Vertex3(0.7f, 0.6f, 0f);
			GL.End();
			GL.PopMatrix();
		}
		else
		{
			if (_hlodRuntime == null || !_debugTiles.IsCreated)
			{
				return;
			}
			_hlodRuntime.FillActiveDebugTiles(_debugTiles);
			if (_debugTiles.Length == 0)
			{
				return;
			}
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			for (int i = 0; i < _debugTiles.Length; i++)
			{
				HlodDebugTile hlodDebugTile = _debugTiles.get_Item(i);
				int level = hlodDebugTile.level;
				int x = hlodDebugTile.x;
				int z = hlodDebugTile.z;
				int debugTileSize = _layout.GetDebugTileSize(level);
				float num5 = x * debugTileSize;
				float num6 = z * debugTileSize;
				float num7 = num5 + (float)debugTileSize;
				float num8 = num6 + (float)debugTileSize;
				if (num5 < num)
				{
					num = num5;
				}
				if (num7 > num2)
				{
					num2 = num7;
				}
				if (num6 < num3)
				{
					num3 = num6;
				}
				if (num8 > num4)
				{
					num4 = num8;
				}
			}
			if (_targetCamera != null)
			{
				Vector3 position = _targetCamera.transform.position;
				if (position.x < num)
				{
					num = position.x;
				}
				if (position.x > num2)
				{
					num2 = position.x;
				}
				if (position.z < num3)
				{
					num3 = position.z;
				}
				if (position.z > num4)
				{
					num4 = position.z;
				}
			}
			float num9 = num2 - num;
			float num10 = num4 - num3;
			if (num9 <= 0f)
			{
				num9 = 1f;
			}
			if (num10 <= 0f)
			{
				num10 = 1f;
			}
			float num11 = 0.6f;
			_ = (float)Screen.width / (float)Screen.height;
			float num12 = 0.33000004f * (float)Screen.width;
			float num13 = num11 * (float)Screen.height;
			float num14 = num9 / num10;
			float num15 = num12 / num13;
			float num16 = 0.65f;
			float num17 = 0.98f;
			float num18 = 0.2f;
			float num19 = 0.8f;
			if (num14 > num15)
			{
				float num20 = num12 / num14 / (float)Screen.height;
				num18 = 0.5f - num20 * 0.5f;
				num19 = 0.5f + num20 * 0.5f;
			}
			else
			{
				float num21 = num13 * num14 / (float)Screen.width;
				num16 = 0.815f - num21 * 0.5f;
				num17 = 0.815f + num21 * 0.5f;
			}
			float num22 = num17 - num16;
			float num23 = num19 - num18;
			GL.PushMatrix();
			_glMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(7);
			GL.Color(new Color(0f, 0f, 0f, 0.4f));
			GL.Vertex3(num16, num18, 0f);
			GL.Vertex3(num17, num18, 0f);
			GL.Vertex3(num17, num19, 0f);
			GL.Vertex3(num16, num19, 0f);
			GL.End();
			GL.Begin(7);
			for (int j = 0; j < _debugTiles.Length; j++)
			{
				HlodDebugTile hlodDebugTile2 = _debugTiles.get_Item(j);
				int level2 = hlodDebugTile2.level;
				int x2 = hlodDebugTile2.x;
				int z2 = hlodDebugTile2.z;
				int debugTileSize2 = _layout.GetDebugTileSize(level2);
				float num24 = x2 * debugTileSize2;
				float num25 = z2 * debugTileSize2;
				float num26 = num24 + (float)debugTileSize2;
				float num27 = num25 + (float)debugTileSize2;
				float num28 = num16 + (num24 - num) / num9 * num22;
				float num29 = num16 + (num26 - num) / num9 * num22;
				float num30 = num18 + (num25 - num3) / num10 * num23;
				float num31 = num18 + (num27 - num3) / num10 * num23;
				float num32 = (num29 - num28) * 0.02f;
				float num33 = (num31 - num30) * 0.02f;
				num28 += num32;
				float x3 = num29 - num32;
				num30 += num33;
				num31 -= num33;
				GL.Color(GetLevelColor(level2));
				GL.Vertex3(num28, num30, 0f);
				GL.Vertex3(x3, num30, 0f);
				GL.Vertex3(x3, num31, 0f);
				GL.Vertex3(num28, num31, 0f);
			}
			GL.End();
			if (_targetCamera != null)
			{
				Vector3 position2 = _targetCamera.transform.position;
				float num34 = num16 + (position2.x - num) / num9 * num22;
				float num35 = num18 + (position2.z - num3) / num10 * num23;
				float num36 = 4f / (float)Screen.width;
				float num37 = 4f / (float)Screen.height;
				GL.Begin(7);
				GL.Color(Color.white);
				GL.Vertex3(num34 - num36, num35 - num37, 0f);
				GL.Vertex3(num34 + num36, num35 - num37, 0f);
				GL.Vertex3(num34 + num36, num35 + num37, 0f);
				GL.Vertex3(num34 - num36, num35 + num37, 0f);
				GL.End();
			}
			GL.PopMatrix();
		}
	}

	private void OnDestroy()
	{
		if (_glMaterial != null)
		{
			Object.DestroyImmediate(_glMaterial);
			_glMaterial = null;
		}
		if (_debugTiles.IsCreated)
		{
			_debugTiles.Dispose();
		}
	}
}
