using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class PrefabStreamingDebugUI : MonoBehaviour
{
	private Transform traceTransform;

	public Rect windowRect = Rect.zero;

	public Action OnClosed;

	private List<ITileModuleDebugInterface> modules = new List<ITileModuleDebugInterface>();

	private int currentModuleIdx = -1;

	private Vector2 scrollPos;

	private List<bool> levelEnabled = new List<bool>();

	private int selectedLevelIndex;

	private float tileSizeRatio = 1f;

	private int rangeBias;

	private GUIStyle windowStyle;

	private GUIStyle tooltipStyle;

	private GUIStyle labelStyle;

	private GUIStyle inputStyle;

	private GUIStyle centeredLabelStyle;

	private Texture2D bgTex;

	private int debugRange = 3;

	private float tileTotalPixelSize = 700f;

	private float debugSizeRange = 50f;

	private Vector2 dotSize = new Vector2(4f, 4f);

	private Vector2 currentCenter;

	private readonly Dictionary<string, string> inputCache = new Dictionary<string, string>();

	private readonly HashSet<int> drawnIds = new HashSet<int>();

	private readonly GUIContent cachedContent = new GUIContent();

	private string[] moduleNames = Array.Empty<string>();

	private string[] currentLoadModeOptions = Array.Empty<string>();

	private Vector2 cachedTopLeftWorld;

	private float cachedWorldToPixelScale;

	private Func<Vector3, Vector2> cachedWorldPosToPixelFunc;

	public void RegisterModule(ITileModuleDebugInterface module)
	{
		modules.Add(module);
		Array.Resize(ref moduleNames, modules.Count);
		moduleNames[moduleNames.Length - 1] = module.Name;
	}

	private ITileModuleDebugInterface GetCurrentModule()
	{
		if (currentModuleIdx < 0 || currentModuleIdx >= modules.Count)
		{
			return null;
		}
		return modules.get_Item(currentModuleIdx);
	}

	private void SetSelectLevel(int level)
	{
		selectedLevelIndex = level;
		RefreshTileCenter();
	}

	private void RefreshTileCenter()
	{
		if (traceTransform != null)
		{
			currentCenter = new Vector2(traceTransform.position.x, traceTransform.position.z);
		}
	}

	private Texture2D MakeTex(int width, int height, Color col)
	{
		Color[] array = new Color[width * height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
		texture2D.hideFlags = HideFlags.DontSave;
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	private void InitModuleParam()
	{
		tileSizeRatio = 1f;
		rangeBias = 0;
		inputCache.Clear();
		ITileModuleDebugInterface currentModule = GetCurrentModule();
		currentLoadModeOptions = currentModule?.GetLoadModeOptions().ToArray() ?? Array.Empty<string>();
		if (currentModule != null)
		{
			levelEnabled.Clear();
			foreach (var level in currentModule.GetLevels())
			{
				levelEnabled.Add(level.visible);
			}
		}
		SetSelectLevel(0);
	}

	private void OnGUI()
	{
		if ((object)bgTex == null)
		{
			bgTex = MakeTex(4, 4, new Color(0f, 0f, 0f, 0.72f));
		}
		if (windowStyle == null)
		{
			windowStyle = new GUIStyle(GUI.skin.window)
			{
				normal = 
				{
					background = Texture2D.grayTexture
				},
				border = new RectOffset(6, 6, 20, 6),
				padding = new RectOffset(10, 10, 26, 10)
			};
		}
		if (tooltipStyle == null)
		{
			tooltipStyle = new GUIStyle
			{
				normal = 
				{
					textColor = Color.yellow
				},
				alignment = TextAnchor.MiddleLeft,
				wordWrap = false
			};
		}
		if (labelStyle == null)
		{
			labelStyle = new GUIStyle(GUI.skin.label)
			{
				normal = 
				{
					textColor = Color.white
				},
				alignment = TextAnchor.MiddleLeft,
				fontSize = 14
			};
		}
		if (inputStyle == null)
		{
			inputStyle = new GUIStyle(GUI.skin.textField)
			{
				alignment = TextAnchor.MiddleCenter
			};
		}
		if (centeredLabelStyle == null)
		{
			centeredLabelStyle = new GUIStyle(GUI.skin.label)
			{
				alignment = TextAnchor.MiddleCenter
			};
		}
		if (cachedWorldPosToPixelFunc == null)
		{
			cachedWorldPosToPixelFunc = GetCachedPixelPos;
		}
		if (windowRect == Rect.zero)
		{
			windowRect = new Rect(((float)Screen.width - tileTotalPixelSize) / 2f, 20f, tileTotalPixelSize, 420f);
		}
		if (currentModuleIdx < 0)
		{
			SetCurrentModule(0);
		}
		windowRect = GUILayout.Window(GetInstanceID(), windowRect, DrawWindow, "Prefab Streaming Debug", windowStyle);
	}

	private void SetCurrentModule(int _currentModuleIdx)
	{
		if (currentModuleIdx != _currentModuleIdx)
		{
			currentModuleIdx = _currentModuleIdx;
			InitModuleParam();
		}
	}

	private void DrawWindow(int id)
	{
		GUILayout.BeginVertical();
		DrawTopOptions();
		ITileModuleDebugInterface currentModule = GetCurrentModule();
		if (currentModule == null)
		{
			GUILayout.EndVertical();
			return;
		}
		traceTransform = currentModule.GetTraceTransform();
		if (traceTransform == null)
		{
			GUILayout.EndVertical();
			return;
		}
		DrawLoadModeOptions(currentModule);
		if (currentModule.HasTileGrid())
		{
			DrawRetileController(currentModule);
			if (!currentModule.Enabled)
			{
				GUILayout.EndVertical();
				return;
			}
		}
		currentModule.DrawModuleStats(traceTransform.position);
		GUILayout.Space(6f);
		DrawCurrentLevel(currentModule);
		GUILayout.Space(6f);
		if (currentModule.HasTileGrid())
		{
			DrawTileDebugWindow(currentModule);
		}
		else
		{
			DrawNonTileDebugWindow(currentModule);
		}
		GUILayout.EndVertical();
		GUI.DragWindow(new Rect(0f, 0f, tileTotalPixelSize, 26f));
	}

	private void DrawTopOptions()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Debug Module: ");
		int currentModule = GUILayout.Toolbar(currentModuleIdx, moduleNames);
		SetCurrentModule(currentModule);
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("Dump Prefabs"))
		{
			DumpLevelPrefabInfo(GetCurrentModule());
		}
		if (GUILayout.Button("X", GUILayout.Width(20f), GUILayout.Height(20f)))
		{
			GUILayout.EndHorizontal();
			if (OnClosed != null)
			{
				OnClosed();
			}
			inputCache.Clear();
		}
		else
		{
			GUILayout.EndHorizontal();
		}
	}

	private void DrawLoadModeOptions(ITileModuleDebugInterface module)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Load Mode: ");
		int loadMode = module.LoadMode;
		module.LoadMode = GUILayout.Toolbar(loadMode, currentLoadModeOptions);
		GUILayout.EndHorizontal();
	}

	private void DrawRetileController(ITileModuleDebugInterface module)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Retile All Level");
		GUILayout.Label("Size Ratio: ");
		if (DrawFloatAWithAdjustButton("SizeRatio", labelEditable: true, ref tileSizeRatio))
		{
			module.RetileByRatio(tileSizeRatio, rangeBias);
		}
		GUILayout.Label("Range Bias: ");
		if (DrawIntAWithAdjustButton("RangeBias", labelEditable: false, ref rangeBias, allowNegative: true))
		{
			module.RetileByRatio(tileSizeRatio, rangeBias);
		}
		GUILayout.EndHorizontal();
	}

	private void DrawCurrentLevel(ITileModuleDebugInterface module)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Level:", GUILayout.Width(80f));
		List<(string, bool)> levels = module.GetLevels();
		for (int i = 0; i < levels.Count; i++)
		{
			if (i == 12)
			{
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				GUILayout.Space(80f);
			}
			string item = levels.get_Item(i).Item1;
			GUI.backgroundColor = ((i == selectedLevelIndex) ? Color.cyan : Color.gray);
			if (GUILayout.Button(item, GUILayout.Width(50f)))
			{
				SetSelectLevel(i);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.BeginHorizontal();
		if (levels.Count > 0)
		{
			bool item2 = levels.get_Item(selectedLevelIndex).Item2;
			bool flag = GUILayout.Toggle(item2, " Level Visible");
			if (flag != item2)
			{
				module.SetLevelVisible(selectedLevelIndex, flag);
			}
		}
		GUILayout.Label("Debug Range:");
		DrawIntAWithAdjustButton("range", labelEditable: false, ref debugRange, allowNegative: false);
		GUILayout.EndHorizontal();
		module.DrawLevelStats(traceTransform.position, selectedLevelIndex);
	}

	private void DrawTileDebugWindow(ITileModuleDebugInterface module)
	{
		int runtimeTileSize = module.GetRuntimeTileSize(selectedLevelIndex);
		int runtimeLoadingRange = module.GetRuntimeLoadingRange(selectedLevelIndex);
		GUILayout.BeginHorizontal();
		GUILayout.Label(StringTool.Format("Tile Size: {0}, Range: {1}", runtimeTileSize, runtimeLoadingRange));
		GUILayout.EndHorizontal();
		Rect rect = GUILayoutUtility.GetRect(tileTotalPixelSize, tileTotalPixelSize);
		GUI.BeginGroup(rect);
		Vector2Int vector2Int = new Vector2Int(Mathf.FloorToInt(currentCenter.x / (float)runtimeTileSize), Mathf.FloorToInt(currentCenter.y / (float)runtimeTileSize));
		Vector2Int vector2Int2 = new Vector2Int(vector2Int.x - debugRange, vector2Int.y + debugRange);
		Vector2 topLeftWorld = new Vector2(vector2Int2.x * runtimeTileSize, (vector2Int2.y + 1) * runtimeTileSize);
		float num = tileTotalPixelSize / (float)(debugRange * 2 + 1);
		float worldToPixelScale = num / (float)runtimeTileSize;
		DrawCameraDot(topLeftWorld, worldToPixelScale);
		Vector2Int vector2Int3 = new Vector2Int(Mathf.FloorToInt(traceTransform.position.x / (float)runtimeTileSize), Mathf.FloorToInt(traceTransform.position.z / (float)runtimeTileSize));
		if (Math.Abs(vector2Int3.x - vector2Int.x) >= debugRange || Math.Abs(vector2Int3.y - vector2Int.y) >= debugRange)
		{
			RefreshTileCenter();
			GUI.EndGroup();
			return;
		}
		Vector2 mousePosition = Event.current.mousePosition;
		TileDebugItem hoveredItem = null;
		drawnIds.Clear();
		for (int i = -debugRange; i <= debugRange; i++)
		{
			for (int j = -debugRange; j <= debugRange; j++)
			{
				Vector2Int vector2Int4 = new Vector2Int(vector2Int.x + j, vector2Int.y + i);
				bool num2 = Math.Abs(vector2Int4.x - vector2Int3.x) <= runtimeLoadingRange && Math.Abs(vector2Int4.y - vector2Int3.y) <= runtimeLoadingRange;
				float x = (float)(j + debugRange) * num;
				float y = (float)(debugRange - i) * num;
				Rect rect2 = new Rect(x, y, num - 2f, num - 2f);
				Color color = (num2 ? Color.green : Color.gray);
				DrawTile(rect2, color, vector2Int4);
				DrawItemsPerTile(module, mousePosition, vector2Int4, topLeftWorld, worldToPixelScale, ref hoveredItem, drawnIds);
			}
		}
		if (hoveredItem != null)
		{
			Color color2;
			if (hoveredItem.Status != DebugItemStatus.Loaded)
			{
				color2 = ((hoveredItem.Status == DebugItemStatus.Cached) ? Color.yellow : Color.white);
			}
			else
			{
				color2 = Color.green;
			}
			GUI.color = color2;
			Vector2 vector = CalcContentSize(tooltipStyle, hoveredItem.Name);
			Rect position = new Rect(mousePosition.x + 15f, mousePosition.y - vector.y * 0.5f, vector.x + 8f, vector.y + 4f);
			float num3 = position.max.x - rect.max.x;
			if (num3 > 0f)
			{
				position.x -= num3 + 5f;
			}
			GUI.Box(position, hoveredItem.Name, tooltipStyle);
			SetPixelPosTransform(topLeftWorld, worldToPixelScale);
			module.DrawHoveredItem(hoveredItem, cachedWorldPosToPixelFunc);
		}
		GUI.EndGroup();
	}

	private void DrawNonTileDebugWindow(ITileModuleDebugInterface module)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(StringTool.Format("Debug Range (world): {0}", debugSizeRange));
		DrawFloatAWithAdjustButton("range", labelEditable: true, ref debugSizeRange);
		GUILayout.EndHorizontal();
		Rect rect = GUILayoutUtility.GetRect(tileTotalPixelSize, tileTotalPixelSize);
		GUI.BeginGroup(rect);
		float num = Math.Max(1f, debugSizeRange);
		Vector2 vector = new Vector2(traceTransform.position.x, traceTransform.position.z);
		Vector2 topLeftWorld = new Vector2(vector.x - num, vector.y + num);
		float worldToPixelScale = tileTotalPixelSize / (num * 2f);
		DrawCameraDot(topLeftWorld, worldToPixelScale);
		Vector2 mousePosition = Event.current.mousePosition;
		TileDebugItem tileDebugItem = null;
		drawnIds.Clear();
		foreach (TileDebugItem item in module.GetDebugItemsInRange(selectedLevelIndex, debugSizeRange))
		{
			if (!drawnIds.Add(item.Id))
			{
				continue;
			}
			Vector2 vector2 = new Vector2(item.Position.x, item.Position.z);
			if (!(Math.Abs(vector2.x - vector.x) > num) && !(Math.Abs(vector2.y - vector.y) > num))
			{
				Color color;
				if (item.Status != DebugItemStatus.Loaded)
				{
					color = ((item.Status == DebugItemStatus.Cached) ? Color.yellow : Color.white);
				}
				else
				{
					color = Color.green;
				}
				Vector2 pixelPos = GetPixelPos(item.Position, topLeftWorld, worldToPixelScale);
				Rect position = new Rect(pixelPos, dotSize);
				GUI.color = color;
				GUI.DrawTexture(position, Texture2D.whiteTexture);
				if (position.Contains(mousePosition))
				{
					tileDebugItem = item;
				}
			}
		}
		if (tileDebugItem != null)
		{
			Color color2;
			if (tileDebugItem.Status != DebugItemStatus.Loaded)
			{
				color2 = ((tileDebugItem.Status == DebugItemStatus.Cached) ? Color.yellow : Color.white);
			}
			else
			{
				color2 = Color.green;
			}
			GUI.color = color2;
			Vector2 vector3 = CalcContentSize(tooltipStyle, tileDebugItem.Name);
			Rect position2 = new Rect(mousePosition.x + 15f, mousePosition.y - vector3.y * 0.5f, vector3.x + 8f, vector3.y + 4f);
			float num2 = position2.max.x - rect.max.x;
			if (num2 > 0f)
			{
				position2.x -= num2 + 5f;
			}
			GUI.Box(position2, tileDebugItem.Name, tooltipStyle);
			SetPixelPosTransform(topLeftWorld, worldToPixelScale);
			module.DrawHoveredItem(tileDebugItem, cachedWorldPosToPixelFunc);
		}
		GUI.color = Color.white;
		GUI.EndGroup();
	}

	private bool DrawIntAWithAdjustButton(string id, bool labelEditable, ref int value, bool allowNegative)
	{
		return DrawInputWithAdjustButton(id, labelEditable, ref value, (string s) => (!allowNegative) ? Math.Max(0, s.ToInt()) : s.ToInt(), (int v) => (!allowNegative) ? Math.Max(0, v - 1) : (v - 1), (int v) => v + 1);
	}

	private bool DrawFloatAWithAdjustButton(string id, bool labelEditable, ref float value)
	{
		return DrawInputWithAdjustButton(id, labelEditable, ref value, (string s) => Math.Max(0f, s.ToFloat()), (float v) => Math.Max(0f, v - 0.1f), (float v) => v + 0.1f);
	}

	private bool DrawInputWithAdjustButton<T>(string id, bool labelEditable, ref T value, Func<string, T> editFunc, Func<T, T> decrement, Func<T, T> increment)
	{
		bool result = false;
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("-", GUILayout.Width(30f)))
		{
			value = decrement(value);
			result = true;
			if (labelEditable)
			{
				inputCache.set_Item(id, value.ToString());
			}
		}
		if (labelEditable)
		{
			if (!inputCache.TryGetValue(id, out var value2))
			{
				value2 = value.ToString();
			}
			float width = Mathf.Clamp(CalcContentSize(inputStyle, value2).x + 20f, 50f, 300f);
			string text = GUILayout.TextField(value2, inputStyle, GUILayout.Width(width));
			if (text != value2)
			{
				inputCache.set_Item(id, text);
			}
			if (text != value.ToString() && GUILayout.Button("Set", GUILayout.Width(30f)))
			{
				try
				{
					value = editFunc(text);
					result = true;
					inputCache.set_Item(id, value.ToString());
				}
				catch (Exception)
				{
				}
			}
		}
		else
		{
			string text2 = value.ToString();
			float width2 = Mathf.Clamp(CalcContentSize(centeredLabelStyle, text2).x + 20f, 50f, 300f);
			GUILayout.Label(text2, centeredLabelStyle, GUILayout.Width(width2));
		}
		if (GUILayout.Button("+", GUILayout.Width(30f)))
		{
			value = increment(value);
			result = true;
			if (labelEditable)
			{
				inputCache.set_Item(id, value.ToString());
			}
		}
		GUILayout.EndHorizontal();
		return result;
	}

	private Vector2 GetPixelPos(Vector3 worldPos, Vector2 topLeftWorld, float worldToPixelScale)
	{
		Vector2 result = (new Vector2(worldPos.x, worldPos.z) - topLeftWorld) * worldToPixelScale;
		result.y = 0f - result.y;
		return result;
	}

	private void SetPixelPosTransform(Vector2 topLeftWorld, float worldToPixelScale)
	{
		cachedTopLeftWorld = topLeftWorld;
		cachedWorldToPixelScale = worldToPixelScale;
	}

	private Vector2 GetCachedPixelPos(Vector3 worldPos)
	{
		return GetPixelPos(worldPos, cachedTopLeftWorld, cachedWorldToPixelScale);
	}

	private Vector2 CalcContentSize(GUIStyle style, string text)
	{
		cachedContent.text = text;
		return style.CalcSize(cachedContent);
	}

	private void DrawTile(Rect rect, Color color, Vector2Int coord, float thickness = 2f, bool fill = false, float fillAlpha = 0.2f)
	{
		Color color2 = GUI.color;
		if (fill)
		{
			GUI.color = new Color(color.r, color.g, color.b, fillAlpha);
			GUI.DrawTexture(rect, Texture2D.whiteTexture);
		}
		GUI.color = color;
		GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, rect.width, thickness), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.xMin, rect.yMax - thickness, rect.width, thickness), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, thickness, rect.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.yMin, thickness, rect.height), Texture2D.whiteTexture);
		string text = StringTool.Format("{0}, {1}", coord.x, coord.y);
		Vector2 vector = CalcContentSize(labelStyle, text);
		GUI.color = Color.white;
		GUI.Label(new Rect(rect.x + 4f, rect.yMax - vector.y - 4f, vector.x + 8f, vector.y + 4f), text, labelStyle);
		GUI.color = color2;
	}

	private void DrawItemsPerTile(ITileModuleDebugInterface module, Vector2 mousePos, Vector2Int tileCoord, Vector2 topLeftWorld, float worldToPixelScale, ref TileDebugItem hoveredItem, HashSet<int> drawedId)
	{
		foreach (TileDebugItem item in module.GetDebugItemsPerTile(selectedLevelIndex, tileCoord))
		{
			if (drawedId.Add(item.Id))
			{
				Color color;
				if (item.Status != DebugItemStatus.Loaded)
				{
					color = ((item.Status == DebugItemStatus.Cached) ? Color.yellow : Color.white);
				}
				else
				{
					color = Color.green;
				}
				Vector2 pixelPos = GetPixelPos(item.Position, topLeftWorld, worldToPixelScale);
				Rect position = new Rect(pixelPos, dotSize);
				GUI.color = color;
				GUI.DrawTexture(position, Texture2D.whiteTexture);
				if (position.Contains(mousePos))
				{
					hoveredItem = item;
				}
			}
		}
	}

	private void DumpLevelPrefabInfo(ITileModuleDebugInterface module)
	{
		File.WriteAllText(Application.persistentDataPath + "/" + GetCurrentModule().Name + "_StreamingDump.txt", module.Dump());
	}

	private void DrawCameraDot(Vector2 topLeftWorld, float worldToPixelScale)
	{
		Vector2 pixelPos = GetPixelPos(traceTransform.position, topLeftWorld, worldToPixelScale);
		GUI.color = Color.red;
		GUI.DrawTexture(new Rect(pixelPos - dotSize / 2f, dotSize), Texture2D.whiteTexture);
		Vector2 normalized = new Vector2(traceTransform.forward.x, 0f - traceTransform.forward.z).normalized;
		float num = 12f;
		Vector2 vector = pixelPos + normalized * num;
		DrawLine(pixelPos, vector, Color.red, 1f);
		Vector2 end = vector - normalized * num / 3f + new Vector2(0f - normalized.y, normalized.x) * num / 3f;
		Vector2 end2 = vector - normalized * num / 3f - new Vector2(0f - normalized.y, normalized.x) * num / 3f;
		DrawLine(vector, end, Color.red, 1f);
		DrawLine(vector, end2, Color.red, 1f);
	}

	public static void DrawLine(Vector2 start, Vector2 end, Color color, float width)
	{
		Matrix4x4 matrix = GUI.matrix;
		Color color2 = GUI.color;
		GUI.color = color;
		Vector2 vector = end - start;
		float angle = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		float magnitude = vector.magnitude;
		GUIUtility.RotateAroundPivot(angle, start);
		GUI.DrawTexture(new Rect(start.x, start.y - width / 2f, magnitude, width), Texture2D.whiteTexture);
		GUI.matrix = matrix;
		GUI.color = color2;
	}

	public static void DrawBounds(Vector3 min, Vector3 max, Color color, Func<Vector3, Vector2> worldPos2PixelFunc)
	{
		GUI.color = Color.yellow;
		Vector2 vector = worldPos2PixelFunc(new Vector3(min.x, 0f, min.z));
		Vector2 vector2 = worldPos2PixelFunc(new Vector3(max.x, 0f, min.z));
		Vector2 vector3 = worldPos2PixelFunc(new Vector3(max.x, 0f, max.z));
		Vector2 vector4 = worldPos2PixelFunc(new Vector3(min.x, 0f, max.z));
		DrawLine(vector, vector2, color, 2f);
		DrawLine(vector2, vector3, color, 2f);
		DrawLine(vector3, vector4, color, 2f);
		DrawLine(vector4, vector, color, 2f);
	}
}
