namespace UnityEngine
{
	[ExcludeFromPreset]
	[NativeHeader("Runtime/Graphics/Texture2DArray.h")]
	public sealed class Texture2DArray : Texture
	{
		public static extern int allSlices
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("GetAllTextureLayersIdentifier")]
			get;
		}

		public extern int depth
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("GetTextureLayerCount")]
			get;
		}

		public extern TextureFormat format
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("GetTextureFormat")]
			get;
		}

		public override extern bool isReadable
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("Texture2DArrayScripting::Create")]
		private static extern bool Internal_CreateImpl([Writable] Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags);

		private static void Internal_Create([Writable] Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureColorSpace colorSpace, TextureCreationFlags flags)
		{
			if (!Internal_CreateImpl(mono, w, h, d, mipCount, format, colorSpace, flags))
			{
				throw new UnityException("Failed to create 2D array texture because of invalid parameters.");
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::Apply", HasExplicitThis = true)]
		private extern void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::GetPixels", HasExplicitThis = true, ThrowsException = true)]
		public extern Color[] GetPixels(int arrayElement, int miplevel);

		public Color[] GetPixels(int arrayElement)
		{
			return GetPixels(arrayElement, 0);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::SetPixelDataArray", HasExplicitThis = true, ThrowsException = true)]
		private extern bool SetPixelDataImplArray(Array data, int mipLevel, int element, int elementSize, int dataArraySize, int sourceDataStartIndex = 0);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::SetPixelData", HasExplicitThis = true, ThrowsException = true)]
		private extern bool SetPixelDataImpl(IntPtr data, int mipLevel, int element, int elementSize, int dataArraySize, int sourceDataStartIndex = 0);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::GetPixels32", HasExplicitThis = true, ThrowsException = true)]
		public extern Color32[] GetPixels32(int arrayElement, int miplevel);

		public Color32[] GetPixels32(int arrayElement)
		{
			return GetPixels32(arrayElement, 0);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::SetPixels", HasExplicitThis = true, ThrowsException = true)]
		public extern void SetPixels([Unmarshalled] Color[] colors, int arrayElement, int miplevel);

		public void SetPixels(Color[] colors, int arrayElement)
		{
			SetPixels(colors, arrayElement, 0);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction(Name = "Texture2DArrayScripting::SetPixels32", HasExplicitThis = true, ThrowsException = true)]
		public extern void SetPixels32([Unmarshalled] Color32[] colors, int arrayElement, int miplevel);

		public void SetPixels32(Color32[] colors, int arrayElement)
		{
			SetPixels32(colors, arrayElement, 0);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private extern IntPtr GetImageDataPointer();

		internal bool ValidateFormat(TextureFormat format, int width, int height)
		{
			bool flag = ValidateFormat(format);
			if (flag && TextureFormat.PVRTC_RGB2 <= format && format <= TextureFormat.PVRTC_RGBA4 && (width != height || !Mathf.IsPowerOfTwo(width)))
			{
				throw new UnityException($"'{format.ToString()}' demands texture to be square and have power-of-two dimensions");
			}
			return flag;
		}

		internal bool ValidateFormat(GraphicsFormat format, int width, int height)
		{
			bool flag = ValidateFormat(format, FormatUsage.Sample);
			if (flag && GraphicsFormatUtility.IsPVRTCFormat(format) && (width != height || !Mathf.IsPowerOfTwo(width)))
			{
				throw new UnityException($"'{format.ToString()}' demands texture to be square and have power-of-two dimensions");
			}
			return flag;
		}

		[ExcludeFromDocs]
		public Texture2DArray(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags)
			: this(width, height, depth, SystemInfo.GetGraphicsFormat(format), flags)
		{
		}

		[ExcludeFromDocs]
		public Texture2DArray(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags, int mipCount)
			: this(width, height, depth, SystemInfo.GetGraphicsFormat(format), flags)
		{
			GraphicsFormat graphicsFormat = SystemInfo.GetGraphicsFormat(format);
			if (ValidateFormat(graphicsFormat, width, height))
			{
				ValidateIsNotCrunched(flags);
				Internal_Create(this, width, height, depth, mipCount, graphicsFormat, GetTextureColorSpace(graphicsFormat), flags);
			}
		}

		[RequiredByNativeCode]
		public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags)
			: this(width, height, depth, format, flags, Texture.GenerateAllMips)
		{
		}

		[ExcludeFromDocs]
		public Texture2DArray(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount)
		{
			if (ValidateFormat(format, width, height))
			{
				ValidateIsNotCrunched(flags);
				Internal_Create(this, width, height, depth, mipCount, format, GetTextureColorSpace(format), flags);
			}
		}

		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear, bool createUninitialized)
		{
			if (ValidateFormat(textureFormat, width, height))
			{
				GraphicsFormat graphicsFormat = GraphicsFormatUtility.GetGraphicsFormat(textureFormat, !linear);
				TextureCreationFlags textureCreationFlags = ((mipCount != 1) ? TextureCreationFlags.MipChain : TextureCreationFlags.None);
				if (GraphicsFormatUtility.IsCrunchFormat(textureFormat))
				{
					textureCreationFlags |= TextureCreationFlags.Crunch;
				}
				if (createUninitialized)
				{
					textureCreationFlags |= TextureCreationFlags.DontInitializePixels | TextureCreationFlags.DontUploadUponCreate;
				}
				ValidateIsNotCrunched(textureCreationFlags);
				Internal_Create(this, width, height, depth, mipCount, graphicsFormat, GetTextureColorSpace(linear), textureCreationFlags);
			}
		}

		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear)
			: this(width, height, depth, textureFormat, mipCount, linear, createUninitialized: false)
		{
		}

		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, [UnityEngine.Internal.DefaultValue("false")] bool linear, [UnityEngine.Internal.DefaultValue("false")] bool createUninitialized)
			: this(width, height, depth, textureFormat, (!mipChain) ? 1 : Texture.GenerateAllMips, linear, createUninitialized)
		{
		}

		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, [UnityEngine.Internal.DefaultValue("false")] bool linear)
			: this(width, height, depth, textureFormat, (!mipChain) ? 1 : Texture.GenerateAllMips, linear)
		{
		}

		[ExcludeFromDocs]
		public Texture2DArray(int width, int height, int depth, TextureFormat textureFormat, bool mipChain)
			: this(width, height, depth, textureFormat, (!mipChain) ? 1 : Texture.GenerateAllMips, linear: false)
		{
		}

		public void Apply([UnityEngine.Internal.DefaultValue("true")] bool updateMipmaps, [UnityEngine.Internal.DefaultValue("false")] bool makeNoLongerReadable)
		{
			if (!isReadable)
			{
				throw CreateNonReadableException(this);
			}
			ApplyImpl(updateMipmaps, makeNoLongerReadable);
		}

		[ExcludeFromDocs]
		public void Apply(bool updateMipmaps)
		{
			Apply(updateMipmaps, makeNoLongerReadable: false);
		}

		[ExcludeFromDocs]
		public void Apply()
		{
			Apply(updateMipmaps: true, makeNoLongerReadable: false);
		}

		public void SetPixelData<T>(T[] data, int mipLevel, int element, [UnityEngine.Internal.DefaultValue("0")] int sourceDataStartIndex = 0)
		{
			if (sourceDataStartIndex < 0)
			{
				throw new UnityException("SetPixelData: sourceDataStartIndex cannot be less than 0.");
			}
			if (!isReadable)
			{
				throw CreateNonReadableException(this);
			}
			if (data == null || data.Length == 0)
			{
				throw new UnityException("No texture data provided to SetPixelData.");
			}
			SetPixelDataImplArray(data, mipLevel, element, Marshal.SizeOf(data[0]), data.Length, sourceDataStartIndex);
		}

		public unsafe void SetPixelData<T>(NativeArray<T> data, int mipLevel, int element, [UnityEngine.Internal.DefaultValue("0")] int sourceDataStartIndex = 0) where T : struct
		{
			if (sourceDataStartIndex < 0)
			{
				throw new UnityException("SetPixelData: sourceDataStartIndex cannot be less than 0.");
			}
			if (!isReadable)
			{
				throw CreateNonReadableException(this);
			}
			if (!data.IsCreated || data.Length == 0)
			{
				throw new UnityException("No texture data provided to SetPixelData.");
			}
			SetPixelDataImpl((IntPtr)data.GetUnsafeReadOnlyPtr(), mipLevel, element, UnsafeUtility.SizeOf<T>(), data.Length, sourceDataStartIndex);
		}

		public unsafe NativeArray<T> GetPixelData<T>(int mipLevel, int element) where T : struct
		{
			if (!isReadable)
			{
				throw CreateNonReadableException(this);
			}
			if (mipLevel < 0 || mipLevel >= mipmapCount)
			{
				throw new ArgumentException("The passed in miplevel " + mipLevel + " is invalid. The valid range is 0 through " + (mipmapCount - 1));
			}
			if (element < 0 || element >= depth)
			{
				throw new ArgumentException("The passed in element " + element + " is invalid. The valid range is 0 through " + (depth - 1));
			}
			ulong pixelDataOffset = GetPixelDataOffset(mipmapCount, element);
			ulong pixelDataOffset2 = GetPixelDataOffset(mipLevel, element);
			ulong pixelDataSize = GetPixelDataSize(mipLevel, element);
			int num = UnsafeUtility.SizeOf<T>();
			ulong num2 = pixelDataSize / (ulong)num;
			if (num2 > int.MaxValue)
			{
				throw CreateNativeArrayLengthOverflowException();
			}
			IntPtr intPtr = new IntPtr((long)GetImageDataPointer() + ((long)pixelDataOffset * (long)element + (long)pixelDataOffset2));
			return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>((void*)intPtr, (int)num2, Allocator.None);
		}

		private static void ValidateIsNotCrunched(TextureCreationFlags flags)
		{
			if ((flags &= TextureCreationFlags.Crunch) != TextureCreationFlags.None)
			{
				throw new ArgumentException("Crunched Texture2DArray is not supported.");
			}
		}
	}
}
