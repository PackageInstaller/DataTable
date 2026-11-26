using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.Tools.Stats;

public class StatsViewer : MonoBehaviour
{
	public class Folder
	{
		public ClickHandler handler;

		public RectTransform transform;

		public bool opened;

		public StatsType statsType;
	}

	private static string COLUMN_TEMPLATE_SINGLE = "{0}: <color={1}><b>{2}</b></color>\n";

	private static string COLUMN_TEMPLATE_DOUBLE = "{0}:  <color={1}><b>{2} ({3})</b></color>\n";

	private static string COLUMN_TEMPLATE_TRIBLE = "{0}:  <color={1}><b>{2} + {3} => {4}</b></color>\n";

	private static string FOLDER_TEMPLATE = "<b>{0}{1}</b>\n";

	private static string FOLDER_TEMPLATE2 = "<b>{0}{1} ({2})</b>\n";

	private static string FOLDER_TEMPLATE3 = "<b>{0}{1} ({2}, {3})</b>\n";

	private static string UNIT_TEMPLATE = "<size=28><color={0}>{1}:</color> <color={2}><b>({3}, {4}) => {5}</b></color></size>\n";

	private static string UNIT_TEMPLATE_SINGLE = "<size=28><color={0}>{1}:</color> <color={2}><b>{3}</b></color></size>\n";

	private static string UNIT_TEMPLATE_MEMORY = "<size=28>{0}: <b>{1}</b></size>\n";

	private static string ARROW_ON = "▾";

	private static string ARROW_OFF = "▸";

	private static string STRIP = "----------------------------------\n";

	private static string WARNING_COLOR = "#e6e600";

	private static string ERROR_COLOR = "#ff0000";

	private static string INSTANCED_COLOR = "#7f7f7f";

	private static string NORMAL_COLOR = "#ffffff";

	public RectTransform content;

	public Text text;

	private float heightStep;

	private Dictionary<string, Folder> folderMap;

	protected void Awake()
	{
		TextGenerationSettings generationSettings = text.GetGenerationSettings(new Vector2(text.GetPixelAdjustedRect().size.x, 0f));
		float num = text.cachedTextGeneratorForLayout.GetPreferredHeight("ABC", generationSettings) / text.pixelsPerUnit;
		float num2 = text.cachedTextGeneratorForLayout.GetPreferredHeight("ABC\nBBC", generationSettings) / text.pixelsPerUnit;
		heightStep = num2 - num;
		folderMap = new Dictionary<string, Folder>();
		AddFolder("Visible-Mesh", StatsType.VisibleMesh);
		AddFolder("Visible-Mesh-List", StatsType.VisibleMesh);
		AddFolder("Visible-Shadow", StatsType.VisibleShadow);
		AddFolder("Visible-Shadow-List", StatsType.VisibleShadow);
		AddFolder("Visible-Terrain", StatsType.VisibleTerrain);
		AddFolder("Visible-Terrain-List", StatsType.VisibleTerrain);
		AddFolder("Plant", StatsType.Plant);
		AddFolder("Plant-List", StatsType.Plant);
		AddFolder("Memory", StatsType.Memory);
		AddFolder("Memory-Texture-List", StatsType.MemoryTexture);
		AddFolder("Memory-Mesh-List", StatsType.MemoryMesh);
		AddFolder("Memory-Material-List", StatsType.MemoryMaterial);
	}

	protected void OnEnable()
	{
		StatsManager.TickEvent += Flush;
	}

	protected void OnDisable()
	{
		StatsManager.TickEvent -= Flush;
	}

	private void Flush()
	{
		StatsManager.Counts counts = StatsManager.GetCounts(StatsType.None, instanced: false);
		StatsManager.Counts counts2 = StatsManager.GetCounts(StatsType.None, instanced: true);
		int num = 0;
		using (zstring.Block())
		{
			zstring ret = zstring.Format(COLUMN_TEMPLATE_DOUBLE, "FPS", NORMAL_COLOR, StatsManager.FPS, (zstring)(StatsManager.FrameTime * 1000f) + (zstring)"ms");
			ret += zstring.Format(COLUMN_TEMPLATE_SINGLE, "Resolution", NORMAL_COLOR, (zstring)Screen.width + (zstring)", " + Screen.height);
			ret += zstring.Format(COLUMN_TEMPLATE_TRIBLE, "Total Group", NORMAL_COLOR, counts.groupCount, counts2.groupCount, counts.groupCount + counts2.groupCount);
			ret += zstring.Format(COLUMN_TEMPLATE_TRIBLE, "Total Object", NORMAL_COLOR, counts.objectCount, counts2.objectCount, counts.objectCount + counts2.objectCount);
			string color = GetColor(counts.vertCount + counts2.vertCount, 1000000, 10000000);
			zstring arg = FormatNumber(counts.vertCount);
			zstring arg2 = FormatNumber(counts2.vertCount);
			zstring arg3 = FormatNumber(counts.vertCount + counts2.vertCount);
			ret += zstring.Format(COLUMN_TEMPLATE_TRIBLE, "Total Vert", color, arg, arg2, arg3);
			ret += zstring.Format(COLUMN_TEMPLATE_SINGLE, "Light", NORMAL_COLOR, StatsManager.LightCount);
			ret += (zstring)STRIP;
			num = 7;
			ret = WriteNormal(ret, StatsType.VisibleMesh, "Visible-Mesh", "Visible-Mesh-List", ref num);
			ret = WriteNormal(ret, StatsType.VisibleShadow, "Visible-Shadow", "Visible-Shadow-List", ref num);
			ret = WriteNormal(ret, StatsType.VisibleTerrain, "Visible-Terrain", "Visible-Terrain-List", ref num);
			ret = WriteNormal(ret, StatsType.Plant, "Plant", "Plant-List", ref num);
			ret = WriteMemory(ret, ref num);
			text.text = ret;
			AdjustSize();
			text.cachedTextGenerator.Invalidate();
			text.SetVerticesDirty();
		}
	}

	private void AdjustSize()
	{
		float preferredHeight = text.preferredHeight;
		content.sizeDelta = new Vector2(1920f, preferredHeight);
		text.rectTransform.sizeDelta = new Vector2(1920f, preferredHeight);
	}

	private void AddFolder(string key, StatsType statsType)
	{
		GameObject gameObject = new GameObject("Folder");
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.SetParent(content);
		rectTransform.pivot = new Vector2(0f, 0.5f);
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(0f, 1f);
		rectTransform.sizeDelta = new Vector2(480f, heightStep * 0.75f + 2f);
		rectTransform.position = Vector3.zero;
		gameObject.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
		ClickHandler clickHandler = gameObject.AddComponent<ClickHandler>();
		clickHandler.key = key;
		clickHandler.statsType = statsType;
		clickHandler.viewer = this;
		Folder folder = new Folder();
		folder.opened = true;
		folder.handler = clickHandler;
		folder.transform = rectTransform;
		folder.statsType = statsType;
		folderMap.Add(key, folder);
	}

	private void SetFolder(string key, int line)
	{
		if (folderMap.ContainsKey(key))
		{
			folderMap.get_Item(key).transform.localPosition = new Vector3(0f, (float)(-line) * heightStep - heightStep * 0.5f - 1f, 0f);
		}
	}

	private zstring WriteNormal(zstring ret, StatsType statsType, string folder, string listFolder, ref int lineCount)
	{
		StatsManager.Counts counts = StatsManager.GetCounts(statsType, instanced: false);
		StatsManager.Counts counts2 = StatsManager.GetCounts(statsType, instanced: true);
		if (counts.groupCount + counts2.groupCount == 0)
		{
			return ret;
		}
		bool opened = folderMap.get_Item(folder).opened;
		ret += zstring.Format(arg0: opened ? ARROW_ON : ARROW_OFF, input: FOLDER_TEMPLATE, arg1: folder);
		SetFolder(folder, lineCount++);
		if (opened)
		{
			ret += "\t" + zstring.Format(COLUMN_TEMPLATE_TRIBLE, "Group", NORMAL_COLOR, counts.groupCount, counts2.groupCount, counts.groupCount + counts2.groupCount);
			lineCount++;
			ret += "\t" + zstring.Format(COLUMN_TEMPLATE_TRIBLE, "Object", NORMAL_COLOR, counts.objectCount, counts2.objectCount, counts.objectCount + counts2.objectCount);
			lineCount++;
			string color = GetColor(counts.vertCount + counts2.vertCount, 1000000, 10000000);
			zstring arg = FormatNumber(counts.vertCount);
			zstring arg2 = FormatNumber(counts2.vertCount);
			zstring arg3 = FormatNumber(counts.vertCount + counts2.vertCount);
			ret += "\t" + zstring.Format(COLUMN_TEMPLATE_TRIBLE, "Vert", color, arg, arg2, arg3);
			lineCount++;
			ret = WriteFolder(ret, ref lineCount, listFolder, "List", statsType);
			ret += (zstring)STRIP;
			lineCount++;
		}
		return ret;
	}

	private zstring WriteMemory(zstring ret, ref int lineCount)
	{
		StatsManager.Counts counts = StatsManager.GetCounts(StatsType.None);
		if (counts.vertCount == 0)
		{
			return ret;
		}
		string text = "Memory";
		bool opened = folderMap.get_Item(text).opened;
		string text2 = (opened ? ARROW_ON : ARROW_OFF);
		ret += zstring.Format(arg2: FormatNumber(counts.vertCount, hasByte: true), input: FOLDER_TEMPLATE2, arg0: text2, arg1: text);
		SetFolder(text, lineCount++);
		if (opened)
		{
			ret = WriteFolderMemory(ret, ref lineCount, "Memory-Texture-List", "Texture", StatsType.MemoryTexture);
			ret = WriteFolderMemory(ret, ref lineCount, "Memory-Mesh-List", "Mesh", StatsType.MemoryMesh);
			ret = WriteFolderMemory(ret, ref lineCount, "Memory-Material-List", "Material", StatsType.MemoryMaterial);
			ret += (zstring)STRIP;
			lineCount++;
		}
		return ret;
	}

	private zstring WriteFolder(zstring ret, ref int lineCount, string key, string name, StatsType statsType)
	{
		bool flag = StatsManager.ViewType == statsType;
		string text = (flag ? ARROW_ON : ARROW_OFF);
		ret += "\t" + zstring.Format(FOLDER_TEMPLATE, text, name);
		SetFolder(key, lineCount++);
		if (flag)
		{
			List<StatsManager.Group>.Enumerator enumerator = StatsManager.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (num > 100)
				{
					ret += (zstring)"\t\t......\n";
					lineCount++;
					break;
				}
				StatsManager.Group current = enumerator.Current;
				string text2 = (current.instanced ? INSTANCED_COLOR : NORMAL_COLOR);
				string color = GetColor(current.vertCount, 100000, 500000);
				zstring arg = FormatNumber(current.vertCount);
				zstring arg2 = FormatNumber(current.vertCount * current.count);
				if (current.count > 1)
				{
					ret += "\t\t" + zstring.Format(UNIT_TEMPLATE, text2, current.name, color, arg, current.count, arg2);
				}
				else
				{
					ret += "\t\t" + zstring.Format(UNIT_TEMPLATE_SINGLE, text2, current.name, color, arg);
				}
				num++;
				lineCount++;
			}
		}
		return ret;
	}

	private zstring WriteFolderMemory(zstring ret, ref int lineCount, string key, string name, StatsType statsType)
	{
		bool flag = StatsManager.ViewType == statsType;
		string text = (flag ? ARROW_ON : ARROW_OFF);
		StatsManager.Counts counts = StatsManager.GetCounts(statsType);
		zstring arg = FormatNumber(counts.vertCount, hasByte: true);
		ret += "\t" + zstring.Format(FOLDER_TEMPLATE3, text, name, counts.groupCount, arg);
		SetFolder(key, lineCount++);
		if (flag)
		{
			List<StatsManager.Group>.Enumerator enumerator = StatsManager.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (num > 100)
				{
					ret += (zstring)"\t\t......\n";
					lineCount++;
					break;
				}
				StatsManager.Group current = enumerator.Current;
				arg = FormatNumber(current.vertCount, hasByte: true);
				ret += "\t\t" + zstring.Format(UNIT_TEMPLATE_MEMORY, current.name, arg);
				num++;
				lineCount++;
			}
		}
		return ret;
	}

	private string GetColor(int count, int warning, int error)
	{
		if (count >= error)
		{
			return ERROR_COLOR;
		}
		if (count >= warning)
		{
			return WARNING_COLOR;
		}
		return NORMAL_COLOR;
	}

	private zstring FormatNumber(int value, bool hasByte = false)
	{
		if (hasByte)
		{
			if (value > 1000000)
			{
				return (zstring)FixedNumber(value, 100000, 0.1f) + (zstring)"MB";
			}
			if (value > 1000)
			{
				return (zstring)FixedNumber(value, 100, 0.1f) + (zstring)"KB";
			}
			return (zstring)value + (zstring)"B";
		}
		if (value > 1000000)
		{
			return (zstring)FixedNumber(value, 100000, 0.1f) + (zstring)"M";
		}
		if (value > 1000)
		{
			return (zstring)FixedNumber(value, 100, 0.1f) + (zstring)"k";
		}
		return value;
	}

	private float FixedNumber(int value, int step, float back)
	{
		return (float)(int)((float)value / (float)step) * back;
	}

	public void OnClick(string key, StatsType statsType)
	{
		if (!folderMap.ContainsKey(key))
		{
			return;
		}
		if (key.Contains("-List"))
		{
			StatsManager.ViewType = ((StatsManager.ViewType != statsType) ? statsType : StatsType.None);
		}
		else
		{
			folderMap.get_Item(key).opened = !folderMap.get_Item(key).opened;
			if (!folderMap.get_Item(key).opened && StatsManager.ViewType == statsType)
			{
				StatsManager.ViewType = StatsType.None;
			}
		}
		Flush();
	}
}
