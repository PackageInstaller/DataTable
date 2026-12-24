namespace UnityEngine
{
	[NativeHeader("Modules/TextRendering/Public/Font.h")]
	[StaticAccessor("TextRenderingPrivate", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/TextRendering/Public/FontImpl.h")]
	[NativeClass("TextRendering::Font")]
	public sealed class Font : Object
	{
		public delegate void FontTextureRebuildCallback();

		public extern Material material
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern string[] fontNames
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			[param: Unmarshalled]
			set;
		}

		public extern bool dynamic
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern int ascent
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern int fontSize
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern CharacterInfo[] characterInfo
		{
			[MethodImpl((MethodImplOptions)4096)]
			[FreeFunction("TextRenderingPrivate::GetFontCharacterInfo", HasExplicitThis = true)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			[FreeFunction("TextRenderingPrivate::SetFontCharacterInfo", HasExplicitThis = true)]
			[param: Unmarshalled]
			set;
		}

		[NativeProperty("LineSpacing", false, TargetType.Function)]
		public extern int lineHeight
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[Obsolete("Font.textureRebuildCallback has been deprecated. Use Font.textureRebuilt instead.")]
		public FontTextureRebuildCallback textureRebuildCallback
		{
			get
			{
				return m_FontTextureRebuildCallback;
			}
			set
			{
				m_FontTextureRebuildCallback = value;
			}
		}

		public static event Action<Font> textureRebuilt;

		private event FontTextureRebuildCallback m_FontTextureRebuildCallback;

		public Font()
		{
			Internal_CreateFont(this, null);
		}

		public Font(string name)
		{
			if (Path.GetDirectoryName(name) == string.Empty)
			{
				Internal_CreateFont(this, name);
			}
			else
			{
				Internal_CreateFontFromPath(this, name);
			}
		}

		private Font(string[] names, int size)
		{
			Internal_CreateDynamicFont(this, names, size);
		}

		public static Font CreateDynamicFontFromOSFont(string fontname, int size)
		{
			return new Font(new string[1] { fontname }, size);
		}

		public static Font CreateDynamicFontFromOSFont(string[] fontnames, int size)
		{
			return new Font(fontnames, size);
		}

		[RequiredByNativeCode]
		internal static void InvokeTextureRebuilt_Internal(Font font)
		{
			textureRebuilt?.Invoke(font);
			font.m_FontTextureRebuildCallback?.Invoke();
		}

		public static int GetMaxVertsForString(string str)
		{
			return str.Length * 4 + 4;
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern Font GetDefault();

		public bool HasCharacter(char c)
		{
			return HasCharacter((int)c);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private extern bool HasCharacter(int c);

		[MethodImpl((MethodImplOptions)4096)]
		public static extern string[] GetOSInstalledFontNames();

		[MethodImpl((MethodImplOptions)4096)]
		public static extern string[] GetPathsToOSFonts();

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Internal_CreateFont([Writable] Font self, string name);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Internal_CreateFontFromPath([Writable] Font self, string fontPath);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Internal_CreateDynamicFont([Writable] Font self, [Unmarshalled] string[] _names, int size);

		[MethodImpl((MethodImplOptions)4096)]
		[FreeFunction("TextRenderingPrivate::GetCharacterInfo", HasExplicitThis = true)]
		public extern bool GetCharacterInfo(char ch, out CharacterInfo info, [DefaultValue("0")] int size, [DefaultValue("FontStyle.Normal")] FontStyle style);

		[ExcludeFromDocs]
		public bool GetCharacterInfo(char ch, out CharacterInfo info, int size)
		{
			return GetCharacterInfo(ch, out info, size, FontStyle.Normal);
		}

		[ExcludeFromDocs]
		public bool GetCharacterInfo(char ch, out CharacterInfo info)
		{
			return GetCharacterInfo(ch, out info, 0, FontStyle.Normal);
		}

		[MethodImpl((MethodImplOptions)4096)]
		public extern void RequestCharactersInTexture(string characters, [DefaultValue("0")] int size, [DefaultValue("FontStyle.Normal")] FontStyle style);

		[ExcludeFromDocs]
		public void RequestCharactersInTexture(string characters, int size)
		{
			RequestCharactersInTexture(characters, size, FontStyle.Normal);
		}

		[ExcludeFromDocs]
		public void RequestCharactersInTexture(string characters)
		{
			RequestCharactersInTexture(characters, 0, FontStyle.Normal);
		}
	}
}
