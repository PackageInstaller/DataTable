using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gameplay.Utility;

public class PageFullCheck
{
	public bool OpenCheck;

	private int offset = 1;

	private static PageFullCheck instance;

	private string SavePath;

	private List<string> nameList;

	private GraphicRaycaster m_Raycaster;

	private PointerEventData m_PointerEventData;

	private EventSystem m_EventSystem;

	private List<RaycastResult> results;

	private List<Image> arr;

	private Vector3[] corners;

	public static PageFullCheck Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new PageFullCheck();
			}
			return instance;
		}
	}

	private List<string> NameList
	{
		get
		{
			if (nameList == null)
			{
				if (!File.Exists(SavePath))
				{
					File.Create(SavePath).Close();
				}
				nameList = File.ReadAllLines(SavePath).ToList();
			}
			return nameList;
		}
	}

	private int ScreenWith => math.max(Screen.width, Screen.height);

	private int ScreenHeight => math.min(Screen.width, Screen.height);

	private void OnEnable()
	{
	}

	public PageFullCheck()
	{
		string arg = Path.Combine(Application.dataPath, "../../");
		SavePath = $"{arg}/fullScreenCheck.txt";
	}

	private void DeleteLine(string name)
	{
		int num = NameList.FindIndex((string a) => a == name);
		if (num < 0)
		{
			return;
		}
		NameList.RemoveAt(num);
		StreamWriter streamWriter = new StreamWriter(SavePath, append: false);
		foreach (string name2 in NameList)
		{
			streamWriter.WriteLine(name2);
		}
		streamWriter.Flush();
		streamWriter.Close();
	}

	private void WriteLine(string name)
	{
		if (!NameList.Contains(name))
		{
			NameList.Add(name);
			StreamWriter streamWriter = File.AppendText(SavePath);
			streamWriter.WriteLine(name);
			streamWriter.Flush();
			streamWriter.Close();
		}
	}

	public void Check(GameObject gb, bool isFullScreen = false)
	{
		if (!OpenCheck)
		{
			return;
		}
		try
		{
			m_Raycaster = null;
			if (isFullScreen)
			{
				DeleteLine(gb.name);
				return;
			}
			if (arr == null)
			{
				arr = new List<Image>(500);
			}
			gb.GetComponentsInChildren(arr);
			using (List<Image>.Enumerator enumerator = arr.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Image current = enumerator.Current;
					if (m_Raycaster == null)
					{
						m_Raycaster = current.canvas.GetComponent<GraphicRaycaster>();
					}
				}
			}
			if (arr.Count > 0)
			{
				if (CheckRay(gb.transform))
				{
					WriteLine(gb.name);
				}
				else
				{
					DeleteLine(gb.name);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("PageFullCheck:" + ex.Message);
		}
	}

	private bool CheckRay(Transform page)
	{
		if (m_PointerEventData == null)
		{
			m_EventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
			m_PointerEventData = new PointerEventData(m_EventSystem);
			results = new List<RaycastResult>(50);
		}
		results.Clear();
		int screenWith = ScreenWith;
		int screenHeight = ScreenHeight;
		Vector2 vector = new Vector2Int(screenWith, screenHeight);
		int num = 20;
		Vector2 vector2 = vector / num;
		Vector2Int vector2Int = new Vector2Int(Mathf.CeilToInt(vector2.x), Mathf.CeilToInt(vector2.y));
		for (int i = 0; i < num + 1; i++)
		{
			for (int j = 0; j < num + 1; j++)
			{
				Vector2Int vector2Int2 = new Vector2Int(vector2Int.x * j + offset, vector2Int.y * i + offset);
				vector2Int2.x = math.min(screenWith - offset, vector2Int2.x);
				vector2Int2.y = math.min(screenHeight - offset, vector2Int2.y);
				m_PointerEventData.position = vector2Int2;
				m_Raycaster.Raycast(m_PointerEventData, results);
				bool flag = false;
				foreach (RaycastResult result in results)
				{
					if (IsPageUI(page, result.gameObject.transform) && !CheckAlphaPixel(result.gameObject.GetComponent<Image>(), 1))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool IsPageUI(Transform page, Transform ui)
	{
		Transform transform = ui;
		while (transform != null)
		{
			if ((object)transform == page)
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}

	private bool CheckFullImg(GameObject gb)
	{
		Camera component = GameObject.Find("[UI Camera]").GetComponent<Camera>();
		foreach (Image item in arr)
		{
			if (!(item.color.a < 0.9f))
			{
				RectTransform rectTransform = item.transform as RectTransform;
				if (!IsRectFullScreen(component, rectTransform))
				{
					return false;
				}
				if (CheckAlphaPixel(item))
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	private bool IsSetFullScreen(RectTransform rect)
	{
		if (object.Equals(rect.anchorMin.x, 0) && object.Equals(rect.anchorMin.y, 0) && object.Equals(rect.anchorMax.x, 1) && object.Equals(rect.anchorMax.y, 1))
		{
			return true;
		}
		if (rect.sizeDelta.x >= (float)(ScreenWith - offset))
		{
			_ = rect.sizeDelta.y;
			_ = (float)(ScreenHeight - offset);
			return true;
		}
		return true;
	}

	private bool IsRectFullScreen(Camera uiCamera, RectTransform rectTransform)
	{
		if (rectTransform == null)
		{
			return false;
		}
		if (corners == null)
		{
			corners = new Vector3[4];
		}
		rectTransform.GetWorldCorners(corners);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[0]);
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(uiCamera, corners[2]);
		if (vector.x <= (float)offset && vector.y <= (float)offset && vector2.x >= (float)(ScreenWith - offset))
		{
			return vector2.y >= (float)(ScreenHeight - offset);
		}
		return false;
	}

	private bool CheckAlphaPixel(Image img, int maxCount = 20)
	{
		if (img != null && img.sprite != null)
		{
			int width = img.mainTexture.width;
			int height = img.mainTexture.height;
			Texture2D texture2D = duplicateTexture(img.mainTexture as Texture2D);
			Vector2 vector = new Vector2(width, height);
			int value = math.max(width, height) / 100;
			value = Mathf.Clamp(value, 1, maxCount);
			Vector2 vector2 = vector / value;
			for (int i = 0; i < value + 2; i++)
			{
				Vector2 vector3 = vector2 * i;
				Vector2Int vector2Int = new Vector2Int((int)vector3.x + offset, (int)vector3.y + offset);
				vector2Int.x = math.min(width - offset, vector2Int.x);
				vector2Int.y = math.min(height - offset, vector2Int.y);
				if (texture2D.GetPixel(vector2Int.x, vector2Int.y).a < 0.95f)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private static Texture2D duplicateTexture(Texture2D source)
	{
		byte[] rawTextureData = source.GetRawTextureData();
		Texture2D texture2D = new Texture2D(source.width, source.height, source.format, mipChain: false);
		texture2D.LoadRawTextureData(rawTextureData);
		texture2D.Apply();
		return texture2D;
	}

	private static Texture2D duplicateTexture11(Texture2D source)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
		Graphics.Blit(source, temporary);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		Texture2D texture2D = new Texture2D(source.width, source.height);
		texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}
}
