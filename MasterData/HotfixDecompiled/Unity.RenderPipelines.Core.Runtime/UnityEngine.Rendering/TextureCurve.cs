namespace UnityEngine.Rendering
{
	[Serializable]
	public class TextureCurve : IDisposable
	{
		private const int k_Precision = 128;

		private const float k_Step = 1f / 128f;

		[SerializeField]
		private bool m_Loop;

		[SerializeField]
		private float m_ZeroValue;

		[SerializeField]
		private float m_Range;

		[SerializeField]
		private AnimationCurve m_Curve;

		private AnimationCurve m_LoopingCurve;

		private Texture2D m_Texture;

		private bool m_IsCurveDirty;

		private bool m_IsTextureDirty;

		[field: SerializeField]
		public int length { get; private set; }

		public Keyframe this[int index]
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1674))
				{
					return WrappersManagerImpl.GetPatch(1674).__Gen_Wrap_654(this, index);
				}
				return m_Curve[index];
			}
		}

		public TextureCurve(AnimationCurve baseCurve, float zeroValue, bool loop, in Vector2 bounds)
			: this(baseCurve.keys, zeroValue, loop, in bounds)
		{
		}

		public TextureCurve(Keyframe[] keys, float zeroValue, bool loop, in Vector2 bounds)
		{
			m_Curve = new AnimationCurve(keys);
			m_ZeroValue = zeroValue;
			m_Loop = loop;
			m_Range = bounds.magnitude;
			length = keys.Length;
			SetDirty();
		}

		~TextureCurve()
		{
		}

		[Obsolete("Please use Release() instead.")]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1675))
			{
				WrappersManagerImpl.GetPatch(1675).__Gen_Wrap_12(this);
			}
		}

		public void Release()
		{
			if (WrappersManagerImpl.IsPatched(1676))
			{
				WrappersManagerImpl.GetPatch(1676).__Gen_Wrap_12(this);
				return;
			}
			CoreUtils.Destroy(m_Texture);
			m_Texture = null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetDirty()
		{
			if (WrappersManagerImpl.IsPatched(1677))
			{
				WrappersManagerImpl.GetPatch(1677).__Gen_Wrap_12(this);
				return;
			}
			m_IsCurveDirty = true;
			m_IsTextureDirty = true;
		}

		private static GraphicsFormat GetTextureFormat()
		{
			if (WrappersManagerImpl.IsPatched(1678))
			{
				return WrappersManagerImpl.GetPatch(1678).__Gen_Wrap_655();
			}
			if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.SetPixels))
			{
				return GraphicsFormat.R16_SFloat;
			}
			if (SystemInfo.IsFormatSupported(GraphicsFormat.R8_UNorm, FormatUsage.SetPixels))
			{
				return GraphicsFormat.R8_UNorm;
			}
			return GraphicsFormat.R8G8B8A8_UNorm;
		}

		public Texture2D GetTexture()
		{
			if (WrappersManagerImpl.IsPatched(1679))
			{
				return WrappersManagerImpl.GetPatch(1679).__Gen_Wrap_656(this);
			}
			if (m_Texture == null)
			{
				m_Texture = new Texture2D(128, 1, GetTextureFormat(), TextureCreationFlags.None);
				m_Texture.name = "CurveTexture";
				m_Texture.hideFlags = HideFlags.HideAndDontSave;
				m_Texture.filterMode = FilterMode.Bilinear;
				m_Texture.wrapMode = TextureWrapMode.Clamp;
				m_Texture.anisoLevel = 0;
				m_IsTextureDirty = true;
			}
			if (m_IsTextureDirty)
			{
				Color[] array = new Color[128];
				for (int i = 0; i < array.Length; i++)
				{
					array[i].r = Evaluate((float)i * (1f / 128f));
				}
				m_Texture.SetPixels(array);
				m_Texture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
				m_IsTextureDirty = false;
			}
			return m_Texture;
		}

		public float Evaluate(float time)
		{
			if (WrappersManagerImpl.IsPatched(1680))
			{
				return WrappersManagerImpl.GetPatch(1680).__Gen_Wrap_219(this, time);
			}
			if (m_IsCurveDirty)
			{
				length = m_Curve.length;
			}
			if (length == 0)
			{
				return m_ZeroValue;
			}
			if (!m_Loop || length == 1)
			{
				return m_Curve.Evaluate(time);
			}
			if (m_IsCurveDirty)
			{
				if (m_LoopingCurve == null)
				{
					m_LoopingCurve = new AnimationCurve();
				}
				Keyframe key = m_Curve[length - 1];
				key.time -= m_Range;
				Keyframe key2 = m_Curve[0];
				key2.time += m_Range;
				m_LoopingCurve.keys = m_Curve.keys;
				m_LoopingCurve.AddKey(key);
				m_LoopingCurve.AddKey(key2);
				m_IsCurveDirty = false;
			}
			return m_LoopingCurve.Evaluate(time);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int AddKey(float time, float value)
		{
			if (WrappersManagerImpl.IsPatched(1683))
			{
				return WrappersManagerImpl.GetPatch(1683).__Gen_Wrap_657(this, time, value);
			}
			int num = m_Curve.AddKey(time, value);
			if (num > -1)
			{
				SetDirty();
			}
			return num;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int MoveKey(int index, in Keyframe key)
		{
			if (WrappersManagerImpl.IsPatched(1684))
			{
				return WrappersManagerImpl.GetPatch(1684).__Gen_Wrap_658(this, index, ref key);
			}
			int result = m_Curve.MoveKey(index, key);
			SetDirty();
			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void RemoveKey(int index)
		{
			if (WrappersManagerImpl.IsPatched(1685))
			{
				WrappersManagerImpl.GetPatch(1685).__Gen_Wrap_53(this, index);
				return;
			}
			m_Curve.RemoveKey(index);
			SetDirty();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SmoothTangents(int index, float weight)
		{
			if (WrappersManagerImpl.IsPatched(1686))
			{
				WrappersManagerImpl.GetPatch(1686).__Gen_Wrap_253(this, index, weight);
				return;
			}
			m_Curve.SmoothTangents(index, weight);
			SetDirty();
		}
	}
}
