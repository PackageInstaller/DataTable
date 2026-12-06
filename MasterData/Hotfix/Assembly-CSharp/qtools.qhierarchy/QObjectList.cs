using System.Collections.Generic;
using UnityEngine;

namespace qtools.qhierarchy;

[AddComponentMenu("")]
[ExecuteInEditMode]
public class QObjectList : MonoBehaviour, ISerializationCallbackReceiver
{
	public static List<QObjectList> instances = new List<QObjectList>();

	public List<GameObject> lockedObjects = new List<GameObject>();

	public List<GameObject> editModeVisibileObjects = new List<GameObject>();

	public List<GameObject> editModeInvisibleObjects = new List<GameObject>();

	public List<GameObject> wireframeHiddenObjects = new List<GameObject>();

	public Dictionary<GameObject, Color> gameObjectColor = new Dictionary<GameObject, Color>();

	public List<GameObject> gameObjectColorKeys = new List<GameObject>();

	public List<Color> gameObjectColorValues = new List<Color>();

	public void OnBeforeSerialize()
	{
		gameObjectColorKeys.Clear();
		gameObjectColorValues.Clear();
		foreach (KeyValuePair<GameObject, Color> item in gameObjectColor)
		{
			gameObjectColorKeys.Add(item.Key);
			gameObjectColorValues.Add(item.Value);
		}
	}

	public void GGCLCNKDCOO()
	{
		lockedObjects.RemoveAll((GameObject item) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		editModeVisibileObjects.RemoveAll((GameObject item) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		editModeInvisibleObjects.RemoveAll((GameObject item) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		wireframeHiddenObjects.RemoveAll((GameObject item) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		for (int num = gameObjectColorKeys.Count - 1; num >= 0; num--)
		{
			if (gameObjectColorKeys.get_Item(num) == null)
			{
				gameObjectColorKeys.RemoveAt(num);
				gameObjectColorValues.RemoveAt(num);
			}
		}
		OnAfterDeserialize();
	}

	public void Awake()
	{
		GGCLCNKDCOO();
		foreach (GameObject editModeVisibileObject in editModeVisibileObjects)
		{
			editModeVisibileObject.SetActive(!Application.isPlaying);
		}
		foreach (GameObject editModeInvisibleObject in editModeInvisibleObjects)
		{
			editModeInvisibleObject.SetActive(Application.isPlaying);
		}
		if (!Application.isEditor && Application.isPlaying)
		{
			instances.Remove(this);
			Object.DestroyImmediate(gameObject);
			return;
		}
		instances.RemoveAll((QObjectList item) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		if (!instances.Contains(this))
		{
			instances.Add(this);
		}
	}

	public void OnDestroy()
	{
		if (Application.isPlaying)
		{
			return;
		}
		GGCLCNKDCOO();
		foreach (GameObject editModeVisibileObject in editModeVisibileObjects)
		{
			editModeVisibileObject.SetActive(value: false);
		}
		foreach (GameObject editModeInvisibleObject in editModeInvisibleObjects)
		{
			editModeInvisibleObject.SetActive(value: true);
		}
		foreach (GameObject lockedObject in lockedObjects)
		{
			lockedObject.hideFlags &= ~HideFlags.NotEditable;
		}
		instances.Remove(this);
	}

	public void OnAfterDeserialize()
	{
		gameObjectColor.Clear();
		for (int i = 0; i < gameObjectColorKeys.Count; i++)
		{
			gameObjectColor.Add(gameObjectColorKeys.get_Item(i), gameObjectColorValues.get_Item(i));
		}
	}

	public void GHLHNNOBKAE(QObjectList OBILGGBGHBO)
	{
		for (int num = OBILGGBGHBO.lockedObjects.Count - 1; num >= 0; num--)
		{
			if (!lockedObjects.Contains(OBILGGBGHBO.lockedObjects.get_Item(num)))
			{
				lockedObjects.Add(OBILGGBGHBO.lockedObjects.get_Item(num));
			}
		}
		for (int num2 = OBILGGBGHBO.editModeVisibileObjects.Count - 1; num2 >= 0; num2--)
		{
			if (!editModeVisibileObjects.Contains(OBILGGBGHBO.editModeVisibileObjects.get_Item(num2)))
			{
				editModeVisibileObjects.Add(OBILGGBGHBO.editModeVisibileObjects.get_Item(num2));
			}
		}
		for (int num3 = OBILGGBGHBO.editModeInvisibleObjects.Count - 1; num3 >= 0; num3--)
		{
			if (!editModeInvisibleObjects.Contains(OBILGGBGHBO.editModeInvisibleObjects.get_Item(num3)))
			{
				editModeInvisibleObjects.Add(OBILGGBGHBO.editModeInvisibleObjects.get_Item(num3));
			}
		}
		for (int num4 = OBILGGBGHBO.wireframeHiddenObjects.Count - 1; num4 >= 0; num4--)
		{
			if (!wireframeHiddenObjects.Contains(OBILGGBGHBO.wireframeHiddenObjects.get_Item(num4)))
			{
				wireframeHiddenObjects.Add(OBILGGBGHBO.wireframeHiddenObjects.get_Item(num4));
			}
		}
		for (int num5 = OBILGGBGHBO.gameObjectColorKeys.Count - 1; num5 >= 0; num5--)
		{
			if (!gameObjectColorKeys.Contains(OBILGGBGHBO.gameObjectColorKeys.get_Item(num5)))
			{
				gameObjectColorKeys.Add(OBILGGBGHBO.gameObjectColorKeys.get_Item(num5));
				gameObjectColorValues.Add(OBILGGBGHBO.gameObjectColorValues.get_Item(num5));
				gameObjectColor.Add(OBILGGBGHBO.gameObjectColorKeys.get_Item(num5), OBILGGBGHBO.gameObjectColorValues.get_Item(num5));
			}
		}
	}

	public void OnEnable()
	{
		if (!instances.Contains(this))
		{
			instances.Add(this);
		}
	}
}
