using System;
using System.Collections.Generic;
using SoftMasking;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Lens.Framework.UI;

internal static class LRendererMaskStackCache
{
	internal readonly struct Candidate(Component component, Graphic graphic, bool hardMask)
	{
		public readonly Component Component = component;

		public readonly Graphic Graphic = graphic;

		public readonly bool HardMask = hardMask;
	}

	internal sealed class Key : IEquatable<Key>
	{
		public readonly Canvas RootCanvas;

		public readonly Candidate[] Candidates;

		private readonly int m_HashCode;

		public Key(IReadOnlyList<Candidate> candidates, Canvas rootCanvas)
		{
			RootCanvas = rootCanvas;
			Candidates = new Candidate[candidates.Count];
			int num = ((rootCanvas != null) ? rootCanvas.GetInstanceID() : 0);
			for (int i = 0; i < candidates.Count; i++)
			{
				Candidate candidate = candidates.get_Item(i);
				Candidates[i] = candidate;
				num = (num * 397) ^ ((candidate.Component != null) ? candidate.Component.GetInstanceID() : 0);
				int num2 = num * 397;
				bool hardMask = candidate.HardMask;
				num = num2 ^ hardMask.GetHashCode();
			}
			m_HashCode = num;
		}

		public bool Equals(Key other)
		{
			if (other == null || RootCanvas != other.RootCanvas || Candidates.Length != other.Candidates.Length)
			{
				return false;
			}
			for (int i = 0; i < Candidates.Length; i++)
			{
				if (Candidates[i].Component != other.Candidates[i].Component || Candidates[i].HardMask != other.Candidates[i].HardMask)
				{
					return false;
				}
			}
			return true;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as Key);
		}

		public override int GetHashCode()
		{
			return m_HashCode;
		}
	}

	internal sealed class Entry
	{
		internal readonly Texture[] Textures = new Texture[4];

		internal readonly Vector4[] Rects = new Vector4[4];

		internal readonly Vector4[] UVRects = new Vector4[4];

		internal readonly Matrix4x4[] WorldToMasks = new Matrix4x4[4];

		internal readonly float[] SdfParams = new float[4];

		internal int RefCount;

		internal readonly Key Key;

		private int m_LastFrame = -1;

		private int m_LastSignature;

		private bool m_Initialized;

		private bool m_ForceUpdate = true;

		private bool m_DepthWarningIssued;

		internal int ActiveDepth { get; private set; } = -1;

		internal int Version { get; private set; }

		internal Vector4 RootCanvasST { get; private set; } = new Vector4(1f, 1f, 0f, 0f);

		internal Entry(Key key)
		{
			Key = key;
		}

		internal void Invalidate()
		{
			m_ForceUpdate = true;
			m_LastFrame = -1;
		}

		internal void Update()
		{
			int frameCount = Time.frameCount;
			if (m_ForceUpdate || m_LastFrame != frameCount)
			{
				m_LastFrame = frameCount;
				int num = CalculateSignature();
				if (m_ForceUpdate || !m_Initialized || num != m_LastSignature)
				{
					m_ForceUpdate = false;
					m_Initialized = true;
					m_LastSignature = num;
					BuildParameters();
					Version++;
				}
			}
		}

		private int CalculateSignature()
		{
			int num = 17;
			Transform transform = ((Key.RootCanvas != null) ? Key.RootCanvas.transform : null);
			num = num * 31 + ((transform != null) ? transform.localToWorldMatrix.GetHashCode() : 0);
			for (int i = 0; i < Key.Candidates.Length; i++)
			{
				Candidate candidate = Key.Candidates[i];
				num = num * 31 + ((candidate.Component != null) ? candidate.Component.GetInstanceID() : 0);
				num = num * 31 + IsActive(candidate).GetHashCode();
				if (candidate.Component is SoftMask softMask)
				{
					num = num * 31 + softMask.sdfParam.GetHashCode();
				}
				if (candidate.Component != null && candidate.Component.transform is RectTransform rectTransform)
				{
					num = num * 31 + rectTransform.localToWorldMatrix.GetHashCode();
					num = num * 31 + rectTransform.rect.GetHashCode();
				}
				if (candidate.Graphic is Image image)
				{
					Sprite sprite = ((image.overrideSprite != null) ? image.overrideSprite : image.sprite);
					num = num * 31 + ((sprite != null) ? sprite.GetInstanceID() : 0);
					num = num * 31 + image.preserveAspect.GetHashCode();
					num = num * 31 + image.pixelsPerUnitMultiplier.GetHashCode();
				}
				else if (candidate.Graphic is RawImage rawImage)
				{
					num = num * 31 + ((rawImage.texture != null) ? rawImage.texture.GetInstanceID() : 0);
					num = num * 31 + rawImage.uvRect.GetHashCode();
				}
			}
			return num;
		}

		private void BuildParameters()
		{
			for (int i = 0; i < 4; i++)
			{
				Textures[i] = null;
				Rects[i] = Vector4.zero;
				UVRects[i] = new Vector4(0f, 0f, 1f, 1f);
				WorldToMasks[i] = Matrix4x4.identity;
				SdfParams[i] = 0f;
			}
			RectTransform rectTransform = ((Key.RootCanvas != null) ? (Key.RootCanvas.transform as RectTransform) : null);
			RootCanvasST = ((rectTransform != null) ? new Vector4(rectTransform.localScale.x, rectTransform.localScale.y, rectTransform.position.x, rectTransform.position.y) : new Vector4(1f, 1f, 0f, 0f));
			int num = 0;
			int num2 = 0;
			for (int j = 0; j < Key.Candidates.Length; j++)
			{
				Candidate candidate = Key.Candidates[j];
				if (IsActive(candidate))
				{
					num2++;
					if (num < 4 && TryFillLayer(candidate, num))
					{
						num++;
					}
				}
			}
			ActiveDepth = num - 1;
			if (num2 > 4 && !m_DepthWarningIssued)
			{
				m_DepthWarningIssued = true;
			}
		}

		private bool TryFillLayer(Candidate candidate, int depth)
		{
			RectTransform rectTransform = ((candidate.Component != null) ? (candidate.Component.transform as RectTransform) : null);
			if (rectTransform == null)
			{
				return false;
			}
			WorldToMasks[depth] = rectTransform.worldToLocalMatrix * ((Key.RootCanvas != null) ? Key.RootCanvas.transform.localToWorldMatrix : Matrix4x4.identity);
			if (candidate.HardMask)
			{
				Rect rect = rectTransform.rect;
				Textures[depth] = Texture2D.whiteTexture;
				Rects[depth] = new Vector4(rect.xMin, rect.yMin, rect.xMax, rect.yMax);
				UVRects[depth] = new Vector4(0f, 0f, 1f, 1f);
				SdfParams[depth] = 0f;
				return true;
			}
			Graphic graphic = candidate.Graphic;
			Rect rect2 = rectTransform.rect;
			Vector4 vector = new Vector4(0f, 0f, 1f, 1f);
			Texture texture = Texture2D.whiteTexture;
			if (graphic is Image image)
			{
				Sprite sprite = ((image.overrideSprite != null) ? image.overrideSprite : image.sprite);
				if (sprite != null)
				{
					texture = sprite.texture;
					vector = DataUtility.GetOuterUV(sprite);
					if (image.preserveAspect)
					{
						rect2 = PreserveSpriteAspectRatio(rect2, sprite.rect.size);
					}
					Vector4 padding = DataUtility.GetPadding(sprite);
					Vector2 size = sprite.rect.size;
					if (size.x > 0f && size.y > 0f)
					{
						rect2 = ApplyNormalizedPadding(padding: new Vector4(padding.x / size.x, padding.y / size.y, padding.z / size.x, padding.w / size.y), rect: rect2);
					}
				}
			}
			else if (graphic is RawImage rawImage)
			{
				texture = ((rawImage.texture != null) ? rawImage.texture : Texture2D.whiteTexture);
				Rect uvRect = rawImage.uvRect;
				vector = new Vector4(uvRect.xMin, uvRect.yMin, uvRect.xMax, uvRect.yMax);
			}
			Textures[depth] = texture;
			Rects[depth] = new Vector4(rect2.xMin, rect2.yMin, rect2.xMax, rect2.yMax);
			UVRects[depth] = vector;
			SdfParams[depth] = ((candidate.Component is SoftMask softMask) ? softMask.sdfParam : 0f);
			return true;
		}

		private static bool IsActive(Candidate candidate)
		{
			if (candidate.Component == null)
			{
				return false;
			}
			if (candidate.Component is SoftMask softMask)
			{
				if (softMask.isActiveAndEnabled)
				{
					return softMask.isMaskingEnabled;
				}
				return false;
			}
			if (candidate.Component is Mask mask)
			{
				if (mask.isActiveAndEnabled)
				{
					return mask.MaskEnabled();
				}
				return false;
			}
			return false;
		}
	}

	internal const int MaxDepth = 4;

	private static readonly Dictionary<Key, Entry> s_Entries = new Dictionary<Key, Entry>();

	internal static Entry Acquire(IReadOnlyList<Candidate> candidates, Canvas rootCanvas)
	{
		if (candidates == null || candidates.Count == 0)
		{
			return null;
		}
		Key key = new Key(candidates, rootCanvas);
		if (!s_Entries.TryGetValue(key, out var value))
		{
			value = new Entry(key);
			s_Entries.Add(key, value);
		}
		value.RefCount++;
		return value;
	}

	internal static void Release(Entry entry)
	{
		if (entry != null)
		{
			entry.RefCount--;
			if (entry.RefCount <= 0)
			{
				s_Entries.Remove(entry.Key);
			}
		}
	}

	private static Rect PreserveSpriteAspectRatio(Rect rect, Vector2 spriteSize)
	{
		float num = spriteSize.x / spriteSize.y;
		float num2 = rect.width / rect.height;
		if (num > num2)
		{
			float num3 = num2 / num;
			return Rect.MinMaxRect(rect.xMin, rect.yMin * num3, rect.xMax, rect.yMax * num3);
		}
		float num4 = num / num2;
		return Rect.MinMaxRect(rect.xMin * num4, rect.yMin, rect.xMax * num4, rect.yMax);
	}

	private static Rect ApplyNormalizedPadding(Rect rect, Vector4 padding)
	{
		return Rect.MinMaxRect(rect.xMin + rect.width * padding.x, rect.yMin + rect.height * padding.y, rect.xMax - rect.width * padding.z, rect.yMax - rect.height * padding.w);
	}
}
