namespace YIUIFramework
{
	public static class AnimSetterRegistry
	{
		private static readonly Dictionary<int, CurveSetter> curveByHash;

		private static readonly Dictionary<int, CurvePointSetter> curvePointByHash;

		private static readonly Dictionary<string, Type> typeTable;

		static AnimSetterRegistry()
		{
			curveByHash = new Dictionary<int, CurveSetter>(64);
			curvePointByHash = new Dictionary<int, CurvePointSetter>(16);
			typeTable = new Dictionary<string, Type>(20)
			{
				{
					"TMPro.TextMeshProUGUI",
					typeof(TextMeshProUGUI)
				},
				{
					"UnityEngine.CanvasGroup",
					typeof(CanvasGroup)
				},
				{
					"UnityEngine.GameObject",
					typeof(GameObject)
				},
				{
					"UnityEngine.ParticleSystem",
					typeof(ParticleSystem)
				},
				{
					"UnityEngine.RectTransform",
					typeof(RectTransform)
				},
				{
					"UnityEngine.SpriteRenderer",
					typeof(SpriteRenderer)
				},
				{
					"UnityEngine.Transform",
					typeof(Transform)
				},
				{
					"UnityEngine.UI.GridLayoutGroup",
					typeof(GridLayoutGroup)
				},
				{
					"UnityEngine.UI.HorizontalLayoutGroup",
					typeof(HorizontalLayoutGroup)
				},
				{
					"UnityEngine.UI.Image",
					typeof(Image)
				},
				{
					"UnityEngine.UI.Outline",
					typeof(Outline)
				},
				{
					"UnityEngine.UI.ProceduralImage.ProceduralImage",
					typeof(ProceduralImage)
				},
				{
					"UnityEngine.UI.RawImage",
					typeof(RawImage)
				},
				{
					"UnityEngine.UI.Shadow",
					typeof(Shadow)
				},
				{
					"UnityEngine.UI.Text",
					typeof(Text)
				},
				{
					"UnityEngine.UI.VerticalLayoutGroup",
					typeof(VerticalLayoutGroup)
				},
				{
					"YIUIFramework.UIBlock",
					typeof(UIBlock)
				}
			};
			RegisterFloat("UnityEngine.CanvasGroup", "m_Alpha", (UnityEngine.Object c, float v) =>
			{
				((CanvasGroup)c).alpha = v;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_AnchoredPosition.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				anchoredPosition.y = v;
				rectTransform.anchoredPosition = anchoredPosition;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_LocalScale.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localScale = rectTransform.localScale;
				localScale.x = v;
				rectTransform.localScale = localScale;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_LocalScale.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localScale = rectTransform.localScale;
				localScale.y = v;
				rectTransform.localScale = localScale;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_LocalScale.z", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localScale = rectTransform.localScale;
				localScale.z = v;
				rectTransform.localScale = localScale;
			});
			RegisterFloat("UnityEngine.RectTransform", "localEulerAnglesRaw.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localEulerAngles = rectTransform.localEulerAngles;
				localEulerAngles.x = v;
				rectTransform.localEulerAngles = localEulerAngles;
			});
			RegisterFloat("UnityEngine.RectTransform", "localEulerAnglesRaw.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localEulerAngles = rectTransform.localEulerAngles;
				localEulerAngles.y = v;
				rectTransform.localEulerAngles = localEulerAngles;
			});
			RegisterFloat("UnityEngine.RectTransform", "localEulerAnglesRaw.z", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localEulerAngles = rectTransform.localEulerAngles;
				localEulerAngles.z = v;
				rectTransform.localEulerAngles = localEulerAngles;
			});
			RegisterFloat("TMPro.TextMeshProUGUI", "m_fontColor.a", (UnityEngine.Object c, float v) =>
			{
				TextMeshProUGUI textMeshProUGUI = (TextMeshProUGUI)c;
				Color color = textMeshProUGUI.color;
				color.a = v;
				textMeshProUGUI.color = color;
			});
			RegisterFloat("UnityEngine.UI.Image", "m_Color.a", (UnityEngine.Object c, float v) =>
			{
				Image image = (Image)c;
				Color color = image.color;
				color.a = v;
				image.color = color;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_AnchoredPosition.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				anchoredPosition.x = v;
				rectTransform.anchoredPosition = anchoredPosition;
			});
			RegisterFloat("UnityEngine.UI.Image", "m_Color.r", (UnityEngine.Object c, float v) =>
			{
				Image image = (Image)c;
				Color color = image.color;
				color.r = v;
				image.color = color;
			});
			RegisterFloat("UnityEngine.UI.Image", "m_Color.g", (UnityEngine.Object c, float v) =>
			{
				Image image = (Image)c;
				Color color = image.color;
				color.g = v;
				image.color = color;
			});
			RegisterFloat("UnityEngine.UI.Image", "m_Color.b", (UnityEngine.Object c, float v) =>
			{
				Image image = (Image)c;
				Color color = image.color;
				color.b = v;
				image.color = color;
			});
			RegisterFloat("UnityEngine.UI.Image", "m_FillAmount", (UnityEngine.Object c, float v) =>
			{
				((Image)c).fillAmount = v;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_SizeDelta.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.x = v;
				rectTransform.sizeDelta = sizeDelta;
			});
			RegisterFloat("UnityEngine.UI.Shadow", "m_EffectColor.a", (UnityEngine.Object c, float v) =>
			{
				Shadow shadow = (Shadow)c;
				Color effectColor = shadow.effectColor;
				effectColor.a = v;
				shadow.effectColor = effectColor;
			});
			RegisterFloat("UnityEngine.UI.RawImage", "m_Color.a", (UnityEngine.Object c, float v) =>
			{
				RawImage rawImage = (RawImage)c;
				Color color = rawImage.color;
				color.a = v;
				rawImage.color = color;
			});
			RegisterFloat("UnityEngine.GameObject", "m_IsActive", (UnityEngine.Object c, float v) =>
			{
				((GameObject)c).SetActive(v > 0.5f);
			});
			RegisterFloat("UnityEngine.UI.Image", "m_Enabled", (UnityEngine.Object c, float v) =>
			{
				((Image)c).enabled = v > 0.5f;
			});
			RegisterFloat("UnityEngine.Transform", "m_LocalPosition.x", (UnityEngine.Object c, float v) =>
			{
				Transform transform = (Transform)c;
				Vector3 localPosition = transform.localPosition;
				localPosition.x = v;
				transform.localPosition = localPosition;
			});
			RegisterFloat("UnityEngine.Transform", "m_LocalPosition.y", (UnityEngine.Object c, float v) =>
			{
				Transform transform = (Transform)c;
				Vector3 localPosition = transform.localPosition;
				localPosition.y = v;
				transform.localPosition = localPosition;
			});
			RegisterFloat("UnityEngine.Transform", "m_LocalPosition.z", (UnityEngine.Object c, float v) =>
			{
				Transform transform = (Transform)c;
				Vector3 localPosition = transform.localPosition;
				localPosition.z = v;
				transform.localPosition = localPosition;
			});
			RegisterFloat("UnityEngine.Transform", "m_LocalScale.x", (UnityEngine.Object c, float v) =>
			{
				Transform transform = (Transform)c;
				Vector3 localScale = transform.localScale;
				localScale.x = v;
				transform.localScale = localScale;
			});
			RegisterFloat("UnityEngine.Transform", "m_LocalScale.y", (UnityEngine.Object c, float v) =>
			{
				Transform transform = (Transform)c;
				Vector3 localScale = transform.localScale;
				localScale.y = v;
				transform.localScale = localScale;
			});
			RegisterFloat("UnityEngine.Transform", "m_LocalScale.z", (UnityEngine.Object c, float v) =>
			{
				Transform transform = (Transform)c;
				Vector3 localScale = transform.localScale;
				localScale.z = v;
				transform.localScale = localScale;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_Pivot.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 pivot = rectTransform.pivot;
				pivot.y = v;
				rectTransform.pivot = pivot;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_LocalPosition.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localPosition = rectTransform.localPosition;
				localPosition.x = v;
				rectTransform.localPosition = localPosition;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_LocalPosition.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localPosition = rectTransform.localPosition;
				localPosition.y = v;
				rectTransform.localPosition = localPosition;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_LocalPosition.z", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector3 localPosition = rectTransform.localPosition;
				localPosition.z = v;
				rectTransform.localPosition = localPosition;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_Pivot.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 pivot = rectTransform.pivot;
				pivot.x = v;
				rectTransform.pivot = pivot;
			});
			RegisterFloat("UnityEngine.UI.ProceduralImage.ProceduralImage", "m_Color.a", (UnityEngine.Object c, float v) =>
			{
				ProceduralImage proceduralImage = (ProceduralImage)c;
				Color color = proceduralImage.color;
				color.a = v;
				proceduralImage.color = color;
			});
			RegisterFloat("TMPro.TextMeshProUGUI", "m_fontColor.g", (UnityEngine.Object c, float v) =>
			{
				TextMeshProUGUI textMeshProUGUI = (TextMeshProUGUI)c;
				Color color = textMeshProUGUI.color;
				color.g = v;
				textMeshProUGUI.color = color;
			});
			RegisterFloat("TMPro.TextMeshProUGUI", "m_fontColor.b", (UnityEngine.Object c, float v) =>
			{
				TextMeshProUGUI textMeshProUGUI = (TextMeshProUGUI)c;
				Color color = textMeshProUGUI.color;
				color.b = v;
				textMeshProUGUI.color = color;
			});
			RegisterFloat("TMPro.TextMeshProUGUI", "m_fontColor.r", (UnityEngine.Object c, float v) =>
			{
				TextMeshProUGUI textMeshProUGUI = (TextMeshProUGUI)c;
				Color color = textMeshProUGUI.color;
				color.r = v;
				textMeshProUGUI.color = color;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_SizeDelta.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.y = v;
				rectTransform.sizeDelta = sizeDelta;
			});
			RegisterFloat("UnityEngine.ParticleSystem", "InitialModule.startColor.maxColor.a", (UnityEngine.Object c, float v) =>
			{
				ParticleSystem.MainModule main = ((ParticleSystem)c).main;
				ParticleSystem.MinMaxGradient startColor = main.startColor;
				Color colorMax = startColor.colorMax;
				colorMax.a = v;
				startColor.colorMax = colorMax;
				main.startColor = startColor;
			});
			RegisterFloat("UnityEngine.UI.Image", "m_FillOrigin", (UnityEngine.Object c, float v) =>
			{
				((Image)c).fillOrigin = (int)v;
			});
			RegisterFloat("YIUIFramework.UIBlock", "m_Color.a", (UnityEngine.Object c, float v) =>
			{
				UIBlock uIBlock = (UIBlock)c;
				Color color = uIBlock.color;
				color.a = v;
				uIBlock.color = color;
			});
			RegisterFloat("UnityEngine.UI.Shadow", "m_EffectDistance.y", (UnityEngine.Object c, float v) =>
			{
				Shadow shadow = (Shadow)c;
				Vector2 effectDistance = shadow.effectDistance;
				effectDistance.y = v;
				shadow.effectDistance = effectDistance;
			});
			RegisterFloat("UnityEngine.SpriteRenderer", "m_Color.a", (UnityEngine.Object c, float v) =>
			{
				SpriteRenderer spriteRenderer = (SpriteRenderer)c;
				Color color = spriteRenderer.color;
				color.a = v;
				spriteRenderer.color = color;
			});
			RegisterFloat("UnityEngine.UI.VerticalLayoutGroup", "m_Spacing", (UnityEngine.Object c, float v) =>
			{
				((VerticalLayoutGroup)c).spacing = v;
			});
			RegisterFloat("UnityEngine.UI.GridLayoutGroup", "m_Spacing.y", (UnityEngine.Object c, float v) =>
			{
				GridLayoutGroup gridLayoutGroup = (GridLayoutGroup)c;
				Vector2 spacing = gridLayoutGroup.spacing;
				spacing.y = v;
				gridLayoutGroup.spacing = spacing;
			});
			RegisterFloat("UnityEngine.UI.GridLayoutGroup", "m_Spacing.x", (UnityEngine.Object c, float v) =>
			{
				GridLayoutGroup gridLayoutGroup = (GridLayoutGroup)c;
				Vector2 spacing = gridLayoutGroup.spacing;
				spacing.x = v;
				gridLayoutGroup.spacing = spacing;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_AnchorMin.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 anchorMin = rectTransform.anchorMin;
				anchorMin.x = v;
				rectTransform.anchorMin = anchorMin;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_AnchorMax.x", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 anchorMax = rectTransform.anchorMax;
				anchorMax.x = v;
				rectTransform.anchorMax = anchorMax;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_AnchorMin.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 anchorMin = rectTransform.anchorMin;
				anchorMin.y = v;
				rectTransform.anchorMin = anchorMin;
			});
			RegisterFloat("UnityEngine.RectTransform", "m_AnchorMax.y", (UnityEngine.Object c, float v) =>
			{
				RectTransform rectTransform = (RectTransform)c;
				Vector2 anchorMax = rectTransform.anchorMax;
				anchorMax.y = v;
				rectTransform.anchorMax = anchorMax;
			});
			RegisterFloat("UnityEngine.ParticleSystem", "InitialModule.startLifetime.scalar", (UnityEngine.Object c, float v) =>
			{
				ParticleSystem.MainModule main = ((ParticleSystem)c).main;
				ParticleSystem.MinMaxCurve startLifetime = main.startLifetime;
				startLifetime.constantMax = v;
				main.startLifetime = startLifetime;
			});
			RegisterFloat("UnityEngine.ParticleSystem", "InitialModule.startSize.scalar", (UnityEngine.Object c, float v) =>
			{
				ParticleSystem.MainModule main = ((ParticleSystem)c).main;
				ParticleSystem.MinMaxCurve startSize = main.startSize;
				startSize.constantMax = v;
				main.startSize = startSize;
			});
			RegisterFloat("UnityEngine.UI.HorizontalLayoutGroup", "m_Spacing", (UnityEngine.Object c, float v) =>
			{
				((HorizontalLayoutGroup)c).spacing = v;
			});
			RegisterFloat("UnityEngine.UI.ProceduralImage.ProceduralImage", "m_Color.r", (UnityEngine.Object c, float v) =>
			{
				ProceduralImage proceduralImage = (ProceduralImage)c;
				Color color = proceduralImage.color;
				color.r = v;
				proceduralImage.color = color;
			});
			RegisterFloat("UnityEngine.UI.ProceduralImage.ProceduralImage", "m_Color.g", (UnityEngine.Object c, float v) =>
			{
				ProceduralImage proceduralImage = (ProceduralImage)c;
				Color color = proceduralImage.color;
				color.g = v;
				proceduralImage.color = color;
			});
			RegisterFloat("UnityEngine.UI.ProceduralImage.ProceduralImage", "m_Color.b", (UnityEngine.Object c, float v) =>
			{
				ProceduralImage proceduralImage = (ProceduralImage)c;
				Color color = proceduralImage.color;
				color.b = v;
				proceduralImage.color = color;
			});
			RegisterFloat("UnityEngine.UI.Outline", "m_EffectColor.a", (UnityEngine.Object c, float v) =>
			{
				Outline outline = (Outline)c;
				Color effectColor = outline.effectColor;
				effectColor.a = v;
				outline.effectColor = effectColor;
			});
			RegisterFloat("UnityEngine.UI.ProceduralImage.ProceduralImage", "m_FillAmount", (UnityEngine.Object c, float v) =>
			{
				((ProceduralImage)c).fillAmount = v;
			});
			RegisterObject("UnityEngine.SpriteRenderer", "m_Sprite", (UnityEngine.Object c, UnityEngine.Object o) =>
			{
				((SpriteRenderer)c).sprite = (Sprite)o;
			});
			RegisterObject("UnityEngine.UI.Image", "m_Sprite", (UnityEngine.Object c, UnityEngine.Object o) =>
			{
				((Image)c).sprite = (Sprite)o;
			});
		}

		public static int StableSetterKey(string typeName, string propertyName)
		{
			if (WrappersManagerImpl.IsPatched(2173))
			{
				return WrappersManagerImpl.GetPatch(2173).__Gen_Wrap_53(typeName, propertyName);
			}
			uint num = 2166136261u;
			if (typeName != null)
			{
				for (int i = 0; i < typeName.Length; i++)
				{
					num ^= typeName[i];
					num *= 16777619;
				}
			}
			num ^= 0x7C;
			num *= 16777619;
			if (propertyName != null)
			{
				for (int j = 0; j < propertyName.Length; j++)
				{
					num ^= propertyName[j];
					num *= 16777619;
				}
			}
			int num2 = (int)num;
			if (num2 != 0)
			{
				return num2;
			}
			return 1;
		}

		public static void RegisterFloat(string typeName, string propertyName, CurveSetter setter)
		{
			if (WrappersManagerImpl.IsPatched(2174))
			{
				WrappersManagerImpl.GetPatch(2174).__Gen_Wrap_0(typeName, propertyName, setter);
				return;
			}
			int key = StableSetterKey(typeName, propertyName);
			if (curveByHash.TryGetValue(key, out var value) && (object)value != setter)
			{
				throw new InvalidOperationException("自定义hash 冲突: (" + typeName + ", " + propertyName + ") 已注册另一个 setter，请改名或修复算法");
			}
			curveByHash[key] = setter;
		}

		public static void RegisterObject(string typeName, string propertyName, CurvePointSetter setter)
		{
			if (WrappersManagerImpl.IsPatched(2175))
			{
				WrappersManagerImpl.GetPatch(2175).__Gen_Wrap_0(typeName, propertyName, setter);
				return;
			}
			int key = StableSetterKey(typeName, propertyName);
			if (curvePointByHash.TryGetValue(key, out var value) && (object)value != setter)
			{
				throw new InvalidOperationException("自定义hash 冲突: (" + typeName + ", " + propertyName + ") 已注册另一个对象 setter");
			}
			curvePointByHash[key] = setter;
		}

		public static bool TryGetByHash(int hash, out CurveSetter setter)
		{
			if (WrappersManagerImpl.IsPatched(1694))
			{
				return WrappersManagerImpl.GetPatch(1694).__Gen_Wrap_308(hash, out setter);
			}
			return curveByHash.TryGetValue(hash, out setter);
		}

		public static bool TryGetPointByHash(int hash, out CurvePointSetter setter)
		{
			if (WrappersManagerImpl.IsPatched(1695))
			{
				return WrappersManagerImpl.GetPatch(1695).__Gen_Wrap_309(hash, out setter);
			}
			return curvePointByHash.TryGetValue(hash, out setter);
		}

		public static bool TryGetFloat((string typeName, string propertyName) key, out CurveSetter setter)
		{
			if (WrappersManagerImpl.IsPatched(2176))
			{
				return WrappersManagerImpl.GetPatch(2176).__Gen_Wrap_388(key, out setter);
			}
			return curveByHash.TryGetValue(StableSetterKey(key.typeName, key.propertyName), out setter);
		}

		public static bool TryGetObject((string typeName, string propertyName) key, out CurvePointSetter setter)
		{
			if (WrappersManagerImpl.IsPatched(2177))
			{
				return WrappersManagerImpl.GetPatch(2177).__Gen_Wrap_389(key, out setter);
			}
			return curvePointByHash.TryGetValue(StableSetterKey(key.typeName, key.propertyName), out setter);
		}

		public static Type GetType(string typeName)
		{
			if (WrappersManagerImpl.IsPatched(2178))
			{
				return WrappersManagerImpl.GetPatch(2178).__Gen_Wrap_237(typeName);
			}
			if (string.IsNullOrEmpty(typeName))
			{
				return null;
			}
			typeTable.TryGetValue(typeName, out var value);
			return value;
		}
	}
}
