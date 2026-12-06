using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Utage;

public class UtageToolKit
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public UnityAction<BaseEventData> action;

		public _003C_003Ec__DisplayClass43_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CAddEventTriggerEntry_003Eb__0(BaseEventData eventData)
		{
			action(eventData);
		}
	}

	private static CultureInfo cultureInfJp = new CultureInfo("ja-JP");

	public static bool IsHankaku(char c)
	{
		if (c > '~')
		{
			switch (c)
			{
			case '¥':
			case '‾':
			case '｡':
			case '｢':
			case '｣':
			case '､':
			case '･':
			case 'ｦ':
			case 'ｧ':
			case 'ｨ':
			case 'ｩ':
			case 'ｪ':
			case 'ｫ':
			case 'ｬ':
			case 'ｭ':
			case 'ｮ':
			case 'ｯ':
			case 'ｰ':
			case 'ｱ':
			case 'ｲ':
			case 'ｳ':
			case 'ｴ':
			case 'ｵ':
			case 'ｶ':
			case 'ｷ':
			case 'ｸ':
			case 'ｹ':
			case 'ｺ':
			case 'ｻ':
			case 'ｼ':
			case 'ｽ':
			case 'ｾ':
			case 'ｿ':
			case 'ﾀ':
			case 'ﾁ':
			case 'ﾂ':
			case 'ﾃ':
			case 'ﾄ':
			case 'ﾅ':
			case 'ﾆ':
			case 'ﾇ':
			case 'ﾈ':
			case 'ﾉ':
			case 'ﾊ':
			case 'ﾋ':
			case 'ﾌ':
			case 'ﾍ':
			case 'ﾎ':
			case 'ﾏ':
			case 'ﾐ':
			case 'ﾑ':
			case 'ﾒ':
			case 'ﾓ':
			case 'ﾔ':
			case 'ﾕ':
			case 'ﾖ':
			case 'ﾗ':
			case 'ﾘ':
			case 'ﾙ':
			case 'ﾚ':
			case 'ﾛ':
			case 'ﾜ':
			case 'ﾝ':
			case 'ﾞ':
			case 'ﾟ':
				break;
			default:
				return false;
			}
		}
		return true;
	}

	public static bool IsPlatformStandAloneOrEditor()
	{
		if (!Application.isEditor)
		{
			return IsPlatformStandAlone();
		}
		return true;
	}

	public static bool IsPlatformStandAlone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = /*Error near IL_0002: Stack underflow*/| 3;
		_ = 808596019;
		/*Error near IL_0008: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public static Texture2D CaptureScreen()
	{
		return CaptureScreen(new Rect(0f, 0f, Screen.width, Screen.height));
	}

	public static Texture2D CaptureScreen(Rect rect)
	{
		return CaptureScreen(TextureFormat.RGB24, rect);
	}

	public static Texture2D CaptureScreen(TextureFormat format, Rect rect)
	{
		Texture2D texture2D = new Texture2D((int)rect.width, (int)rect.height, format, mipChain: false);
		try
		{
			texture2D.ReadPixels(rect, 0, 0);
			texture2D.Apply();
		}
		catch
		{
		}
		return texture2D;
	}

	public static string DateToStringJp(DateTime date)
	{
		return date.ToString(cultureInfJp);
	}

	public static Texture2D CreateResizeTexture(Texture2D tex, int width, int height)
	{
		if (tex == null)
		{
			return null;
		}
		return CreateResizeTexture(tex, width, height, tex.format, tex.mipmapCount > 1);
	}

	public static Texture2D CreateResizeTexture(Texture2D tex, int width, int height, TextureFormat format, bool isMipmap)
	{
		if (tex == null)
		{
			return null;
		}
		TextureWrapMode wrapMode = tex.wrapMode;
		tex.wrapMode = TextureWrapMode.Clamp;
		Color[] array = new Color[width * height];
		int num = 0;
		for (int i = 0; i < height; i++)
		{
			float v = 1f * (float)i / (float)(height - 1);
			for (int j = 0; j < width; j++)
			{
				float u = 1f * (float)j / (float)(width - 1);
				array[num] = tex.GetPixelBilinear(u, v);
				num++;
			}
		}
		tex.wrapMode = wrapMode;
		Texture2D texture2D = new Texture2D(width, height, format, isMipmap);
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	public static Texture2D CreateResizeTexture(Texture2D tex, int width, int height, TextureFormat format)
	{
		return CreateResizeTexture(tex, width, height, format, isMipmap: false);
	}

	public static Sprite CreateSprite(Texture2D tex, float pixelsToUnits)
	{
		return CreateSprite(tex, pixelsToUnits, new Vector2(0.5f, 0.5f));
	}

	public static Sprite CreateSprite(Texture2D tex, float pixelsToUnits, Vector2 pivot)
	{
		if (tex == null)
		{
			Debug.LogError("texture is null");
			tex = Texture2D.whiteTexture;
		}
		_ = tex.mipmapCount;
		_ = 1;
		Rect rect = new Rect(0f, 0f, tex.width, tex.height);
		return Sprite.Create(tex, rect, pivot, pixelsToUnits);
	}

	[Obsolete]
	public static bool TryParaseEnum<T>(string str, out T val)
	{
		try
		{
			val = (T)Enum.Parse(typeof(T), str);
			return true;
		}
		catch (Exception)
		{
			val = default;
			return false;
		}
	}

	[Obsolete]
	public static void SafeSendMessage(GameObject target, string functionName, object obj = null, bool isForceActive = false)
	{
		if (!(target == null))
		{
			LHNGKALMHLN.KCKMMCFDMMA(target, functionName, obj, isForceActive);
		}
	}

	[Obsolete]
	public static void SafeSendMessage(object obj, GameObject target, string functionName, bool isForceActive = false)
	{
		SafeSendMessage(target, functionName, obj, isForceActive);
	}

	[Obsolete]
	public static void DestroyChildren(Transform parent)
	{
		LHNGKALMHLN.FEGOPPKBHKH(parent);
	}

	[Obsolete]
	public static void DestroyChildrenInEditorOrPlayer(Transform parent)
	{
		LHNGKALMHLN.PLAHIPLGBKA(parent);
	}

	[Obsolete]
	public static GameObject AddChild(Transform parent, GameObject go)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[Obsolete]
	public static GameObject AddChild(Transform parent, GameObject go, Vector3 localPosition)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	[Obsolete]
	public static GameObject AddChild(Transform parent, GameObject go, Vector3 localPosition, Vector3 localScale)
	{
		return LHNGKALMHLN.LNILLCFJMOJ(parent, go, localPosition, localScale);
	}

	[Obsolete]
	public static GameObject AddChildPrefab(Transform parent, GameObject prefab)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[Obsolete]
	public static GameObject AddChildPrefab(Transform parent, GameObject prefab, Vector3 localPosition)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	[Obsolete]
	public static GameObject AddChildPrefab(Transform parent, GameObject prefab, Vector3 localPosition, Vector3 localScale)
	{
		return LHNGKALMHLN.JHJLOGNEDBN(parent, prefab, localPosition, localScale);
	}

	[Obsolete]
	public static GameObject AddChildUnityObject(Transform parent, UnityEngine.Object obj)
	{
		return LHNGKALMHLN.KPIDMJAMDAK(parent, obj);
	}

	[Obsolete]
	public static void ChangeLayerAllChildren(Transform trans, int layer)
	{
		LHNGKALMHLN.LBANOHBGCPI(trans.gameObject, layer);
	}

	[Obsolete]
	public static T AddChildGameObjectComponent<T>(Transform parent, string name) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	[Obsolete]
	public static T AddChildGameObjectComponent<T>(Transform parent, string name, Vector3 localPosition) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	[Obsolete]
	public static T AddChildGameObjectComponent<T>(Transform parent, string name, Vector3 localPosition, Vector3 localScale) where T : Component
	{
		return LHNGKALMHLN.DOGLFBDIPAA<T>(parent, name, localPosition, localScale);
	}

	[Obsolete]
	public static GameObject AddChildGameObject(Transform parent, string name)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[Obsolete]
	public static GameObject AddChildGameObject(Transform parent, string name, Vector3 localPosition)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	[Obsolete]
	public static GameObject AddChildGameObject(Transform parent, string name, Vector3 localPosition, Vector3 localScale)
	{
		return LHNGKALMHLN.NPABFKHHAAJ(parent, name, localPosition, localScale);
	}

	[Obsolete]
	public static T FindParentComponent<T>(Transform transform) where T : Component
	{
		return transform.GetComponentInParent<T>();
	}

	[Obsolete]
	public static Transform FindInChirdlen(Transform trasnform, string name)
	{
		return LHNGKALMHLN.KKNMIKDLOGO(trasnform, name, DEGIKJNDPNE: true);
	}

	[Obsolete]
	public static T GetCompoentInChildrenCreateIfMissing<T>(Transform trasnform) where T : Component
	{
		return LHNGKALMHLN.FPDNHHIDDEA<T>(trasnform);
	}

	[Obsolete]
	internal static T GetComponentCreateIfMissing<T>(GameObject go) where T : Component
	{
		return LHNGKALMHLN.FPDNHHIDDEA<T>(go);
	}

	[Obsolete]
	public static T[] GetInterfaceCompoents<T>(GameObject go) where T : class
	{
		return go.GetComponents<T>();
	}

	[Obsolete]
	public static T GetInterfaceCompoent<T>(GameObject go) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[Obsolete]
	public static void WriteLocalTransform(Transform transform, BinaryWriter writer)
	{
		writer.Write(transform.localPosition.x);
		writer.Write(transform.localPosition.y);
		writer.Write(transform.localPosition.z);
		writer.Write(transform.localEulerAngles.x);
		writer.Write(transform.localEulerAngles.y);
		writer.Write(transform.localEulerAngles.z);
		writer.Write(transform.localScale.x);
		writer.Write(transform.localScale.y);
		writer.Write(transform.localScale.z);
	}

	[Obsolete]
	public static void WriteColor(Color color, BinaryWriter writer)
	{
		writer.Write(color.r);
		writer.Write(color.g);
		writer.Write(color.b);
		writer.Write(color.a);
	}

	[Obsolete]
	public static void ReadLocalTransform(Transform transform, BinaryReader reader)
	{
		Vector3 pos = default;
		Vector3 euler = default;
		Vector3 scale = default;
		ReadLocalTransform(reader, out pos, out euler, out scale);
		transform.localPosition = pos;
		transform.localEulerAngles = euler;
		transform.localScale = scale;
	}

	[Obsolete]
	public static void ReadLocalTransform(BinaryReader reader, out Vector3 pos, out Vector3 euler, out Vector3 scale)
	{
		pos.x = reader.ReadSingle();
		pos.y = reader.ReadSingle();
		pos.z = reader.ReadSingle();
		euler.x = reader.ReadSingle();
		euler.y = reader.ReadSingle();
		euler.z = reader.ReadSingle();
		scale.x = reader.ReadSingle();
		scale.y = reader.ReadSingle();
		scale.z = reader.ReadSingle();
	}

	[Obsolete]
	public static Color ReadColor(BinaryReader reader)
	{
		Color result = default;
		result.r = reader.ReadSingle();
		result.g = reader.ReadSingle();
		result.b = reader.ReadSingle();
		result.a = reader.ReadSingle();
		return result;
	}

	[Obsolete]
	public static void AddEventTriggerEntry(EventTrigger eventTrigger, UnityAction<BaseEventData> action, EventTriggerType eventTriggerType)
	{
		_003C_003Ec__DisplayClass43_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass43_0();
		CS_0024_003C_003E8__locals2.action = action;
		EventTrigger.Entry entry = new EventTrigger.Entry();
		EventTrigger.TriggerEvent triggerEvent = new EventTrigger.TriggerEvent();
		triggerEvent.AddListener((BaseEventData eventData) =>
		{
			CS_0024_003C_003E8__locals2.action(eventData);
		});
		entry.callback = triggerEvent;
		entry.eventID = eventTriggerType;
		WrapperUnityVersion.AddEntryToEventTrigger(eventTrigger, entry);
	}

	[Obsolete]
	internal static T[] AddArrayUnique<T>(T[] array, T[] addArray)
	{
		List<T> list = new List<T>(array);
		foreach (T item in addArray)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public UtageToolKit()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
