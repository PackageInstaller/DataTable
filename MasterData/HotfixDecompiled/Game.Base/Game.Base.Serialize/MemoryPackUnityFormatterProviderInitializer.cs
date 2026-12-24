namespace Game.Base.Serialize
{
	public static class MemoryPackUnityFormatterProviderInitializer
	{
		public static void RegisterInitialFormatters()
		{
						goto __obf_state_270_default;
			__obf_state_270_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Gradient>())
				{
					goto __obf_state_270_5;
				}
				goto IL_01e7;
			__obf_state_270_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RectOffset>)(new RectOffsetFormatter()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RectOffset[]>)(new ArrayFormatter<RectOffset>()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<RectOffset>>)(new ListFormatter<RectOffset>()));
				return;
			__obf_state_270_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Keyframe>)(new KeyframeFormatter()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Keyframe[]>)(new ArrayFormatter<Keyframe>()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Keyframe>>)(new ListFormatter<Keyframe>()));
				goto IL_0052;
			__obf_state_270_default:
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Vector2>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Vector3>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Vector4>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Quaternion>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Color>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Bounds>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Rect>();
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WrapMode>)(new UnmanagedFormatter<WrapMode>()));
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Matrix4x4>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<GradientColorKey>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<GradientAlphaKey>();
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GradientMode>)(new UnmanagedFormatter<GradientMode>()));
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Color32>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<LayerMask>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Vector2Int>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<Vector3Int>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<RangeInt>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<RectInt>();
				MemoryPackUnityFormatterProviderInitializer.UnityRegister<BoundsInt>();
				if (!MemoryPackFormatterProvider.IsRegistered<Keyframe>())
				{
					goto __obf_state_270_0;
				}
				goto IL_0052;
			__obf_state_270_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Gradient>)(new GradientFormatter()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Gradient[]>)(new ArrayFormatter<Gradient>()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<Gradient>>)(new ListFormatter<Gradient>()));
				goto IL_01e7;
			__obf_state_270_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimationCurve>)(new AnimationCurveFormatter()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnimationCurve[]>)(new ArrayFormatter<AnimationCurve>()));
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<AnimationCurve>>)(new ListFormatter<AnimationCurve>()));
				goto IL_01dc;
			__obf_state_270_1:
				if (!MemoryPackFormatterProvider.IsRegistered<RectOffset>())
				{
					goto __obf_state_270_2;
				}
				return;
			__obf_state_270_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnimationCurve>())
					{
						goto __obf_state_270_4;
					}
					goto IL_01dc;
				}
			IL_01dc:
				goto __obf_state_270_7;
			IL_01e7:
				goto __obf_state_270_1;
			IL_0052:
				goto __obf_state_270_6;


		}

		private static void UnityRegister<T>() where T : unmanaged
		{
			MemoryPackFormatterProvider.Register(new UnmanagedFormatter<T>());
			MemoryPackFormatterProvider.Register(new UnmanagedArrayFormatter<T>());
			MemoryPackFormatterProvider.Register(new ListFormatter<T>());
			MemoryPackFormatterProvider.Register(new NullableFormatter<T>());
		}
	}
}
