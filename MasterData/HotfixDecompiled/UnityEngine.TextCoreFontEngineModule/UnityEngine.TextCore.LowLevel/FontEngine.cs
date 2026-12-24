namespace UnityEngine.TextCore.LowLevel
{
	[NativeHeader("Modules/TextCoreFontEngine/Native/FontEngine.h")]
	public sealed class FontEngine
	{
		private static Glyph[] s_Glyphs = new Glyph[16];

		private static uint[] s_GlyphIndexes_MarshallingArray_A;

		private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_IN = new GlyphMarshallingStruct[16];

		private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_OUT = new GlyphMarshallingStruct[16];

		private static GlyphRect[] s_FreeGlyphRects = new GlyphRect[16];

		private static GlyphRect[] s_UsedGlyphRects = new GlyphRect[16];

		private static GlyphPairAdjustmentRecord[] s_PairAdjustmentRecords_MarshallingArray;

		private static Dictionary<uint, Glyph> s_GlyphLookupDictionary = new Dictionary<uint, Glyph>();

		public static FontEngineError InitializeFontEngine()
		{
			return (FontEngineError)InitializeFontEngine_Internal();
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::InitFontEngine", IsFreeFunction = true)]
		private static extern int InitializeFontEngine_Internal();

		public static FontEngineError LoadFontFace(string filePath, int pointSize, int faceIndex)
		{
			return (FontEngineError)LoadFontFace_With_Size_And_FaceIndex_Internal(filePath, pointSize, faceIndex);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = true)]
		private static extern int LoadFontFace_With_Size_And_FaceIndex_Internal(string filePath, int pointSize, int faceIndex);

		public static FontEngineError LoadFontFace(Font font, int pointSize)
		{
			return (FontEngineError)LoadFontFace_With_Size_FromFont_Internal(font, pointSize);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = true)]
		private static extern int LoadFontFace_With_Size_FromFont_Internal(Font font, int pointSize);

		public static FontEngineError LoadFontFace(Font font, int pointSize, int faceIndex)
		{
			return (FontEngineError)LoadFontFace_With_Size_and_FaceIndex_FromFont_Internal(font, pointSize, faceIndex);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = true)]
		private static extern int LoadFontFace_With_Size_and_FaceIndex_FromFont_Internal(Font font, int pointSize, int faceIndex);

		public static FontEngineError LoadFontFace(string familyName, string styleName, int pointSize)
		{
			return (FontEngineError)LoadFontFace_With_Size_by_FamilyName_and_StyleName_Internal(familyName, styleName, pointSize);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::LoadFontFace", IsFreeFunction = true)]
		private static extern int LoadFontFace_With_Size_by_FamilyName_and_StyleName_Internal(string familyName, string styleName, int pointSize);

		internal static bool TryGetSystemFontReference(string familyName, string styleName, out FontReference fontRef)
		{
			return TryGetSystemFontReference_Internal(familyName, styleName, out fontRef);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::TryGetSystemFontReference", IsThreadSafe = true, IsFreeFunction = true)]
		private static extern bool TryGetSystemFontReference_Internal(string familyName, string styleName, out FontReference fontRef);

		public static FaceInfo GetFaceInfo()
		{
			FaceInfo faceInfo = default;
			GetFaceInfo_Internal(ref faceInfo);
			return faceInfo;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::GetFaceInfo", IsThreadSafe = true, IsFreeFunction = true)]
		private static extern int GetFaceInfo_Internal(ref FaceInfo faceInfo);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::GetGlyphIndex", IsThreadSafe = true, IsFreeFunction = true)]
		internal static extern uint GetGlyphIndex(uint unicode);

		public static bool TryGetGlyphWithUnicodeValue(uint unicode, GlyphLoadFlags flags, out Glyph glyph)
		{
			GlyphMarshallingStruct glyphStruct = default;
			if (TryGetGlyphWithUnicodeValue_Internal(unicode, flags, ref glyphStruct))
			{
				glyph = new Glyph(glyphStruct);
				return true;
			}
			glyph = null;
			return false;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::TryGetGlyphWithUnicodeValue", IsThreadSafe = true, IsFreeFunction = true)]
		private static extern bool TryGetGlyphWithUnicodeValue_Internal(uint unicode, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct);

		public static bool TryGetGlyphWithIndexValue(uint glyphIndex, GlyphLoadFlags flags, out Glyph glyph)
		{
			GlyphMarshallingStruct glyphStruct = default;
			if (TryGetGlyphWithIndexValue_Internal(glyphIndex, flags, ref glyphStruct))
			{
				glyph = new Glyph(glyphStruct);
				return true;
			}
			glyph = null;
			return false;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::TryGetGlyphWithIndexValue", IsThreadSafe = true, IsFreeFunction = true)]
		private static extern bool TryGetGlyphWithIndexValue_Internal(uint glyphIndex, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::SetTextureUploadMode", IsThreadSafe = true, IsFreeFunction = true)]
		internal static extern void SetTextureUploadMode(bool shouldUploadImmediately);

		internal static bool TryAddGlyphToTexture(uint glyphIndex, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph glyph)
		{
			int freeGlyphRectCount = freeGlyphRects.Count;
			int usedGlyphRectCount = usedGlyphRects.Count;
			int num = freeGlyphRectCount + usedGlyphRectCount;
			if (s_FreeGlyphRects.Length < num || s_UsedGlyphRects.Length < num)
			{
				int num2 = Mathf.NextPowerOfTwo(num + 1);
				s_FreeGlyphRects = new GlyphRect[num2];
				s_UsedGlyphRects = new GlyphRect[num2];
			}
			int num3 = Mathf.Max(freeGlyphRectCount, usedGlyphRectCount);
			for (int i = 0; i < num3; i++)
			{
				if (i < freeGlyphRectCount)
				{
					s_FreeGlyphRects[i] = freeGlyphRects[i];
				}
				if (i < usedGlyphRectCount)
				{
					s_UsedGlyphRects[i] = usedGlyphRects[i];
				}
			}
			if (TryAddGlyphToTexture_Internal(glyphIndex, padding, packingMode, s_FreeGlyphRects, ref freeGlyphRectCount, s_UsedGlyphRects, ref usedGlyphRectCount, renderMode, texture, out var glyph2))
			{
				glyph = new Glyph(glyph2);
				freeGlyphRects.Clear();
				usedGlyphRects.Clear();
				num3 = Mathf.Max(freeGlyphRectCount, usedGlyphRectCount);
				for (int j = 0; j < num3; j++)
				{
					if (j < freeGlyphRectCount)
					{
						freeGlyphRects.Add(s_FreeGlyphRects[j]);
					}
					if (j < usedGlyphRectCount)
					{
						usedGlyphRects.Add(s_UsedGlyphRects[j]);
					}
				}
				return true;
			}
			glyph = null;
			return false;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::TryAddGlyphToTexture", IsThreadSafe = true, IsFreeFunction = true)]
		private static extern bool TryAddGlyphToTexture_Internal(uint glyphIndex, int padding, GlyphPackingMode packingMode, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, out GlyphMarshallingStruct glyph);

		internal static bool TryAddGlyphsToTexture(List<uint> glyphIndexes, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph[] glyphs)
		{
			glyphs = null;
			if (glyphIndexes == null || glyphIndexes.Count == 0)
			{
				return false;
			}
			int glyphCount = glyphIndexes.Count;
			if (s_GlyphIndexes_MarshallingArray_A == null || s_GlyphIndexes_MarshallingArray_A.Length < glyphCount)
			{
				s_GlyphIndexes_MarshallingArray_A = new uint[Mathf.NextPowerOfTwo(glyphCount + 1)];
			}
			int freeGlyphRectCount = freeGlyphRects.Count;
			int usedGlyphRectCount = usedGlyphRects.Count;
			int num = freeGlyphRectCount + usedGlyphRectCount + glyphCount;
			if (s_FreeGlyphRects.Length < num || s_UsedGlyphRects.Length < num)
			{
				int num2 = Mathf.NextPowerOfTwo(num + 1);
				s_FreeGlyphRects = new GlyphRect[num2];
				s_UsedGlyphRects = new GlyphRect[num2];
			}
			if (s_GlyphMarshallingStruct_OUT.Length < glyphCount)
			{
				int num3 = Mathf.NextPowerOfTwo(glyphCount + 1);
				s_GlyphMarshallingStruct_OUT = new GlyphMarshallingStruct[num3];
			}
			int num4 = FontEngineUtilities.MaxValue(freeGlyphRectCount, usedGlyphRectCount, glyphCount);
			for (int i = 0; i < num4; i++)
			{
				if (i < glyphCount)
				{
					s_GlyphIndexes_MarshallingArray_A[i] = glyphIndexes[i];
				}
				if (i < freeGlyphRectCount)
				{
					s_FreeGlyphRects[i] = freeGlyphRects[i];
				}
				if (i < usedGlyphRectCount)
				{
					s_UsedGlyphRects[i] = usedGlyphRects[i];
				}
			}
			bool result = TryAddGlyphsToTexture_Internal(s_GlyphIndexes_MarshallingArray_A, padding, packingMode, s_FreeGlyphRects, ref freeGlyphRectCount, s_UsedGlyphRects, ref usedGlyphRectCount, renderMode, texture, s_GlyphMarshallingStruct_OUT, ref glyphCount);
			if (s_Glyphs == null || s_Glyphs.Length <= glyphCount)
			{
				s_Glyphs = new Glyph[Mathf.NextPowerOfTwo(glyphCount + 1)];
			}
			s_Glyphs[glyphCount] = null;
			freeGlyphRects.Clear();
			usedGlyphRects.Clear();
			num4 = FontEngineUtilities.MaxValue(freeGlyphRectCount, usedGlyphRectCount, glyphCount);
			for (int j = 0; j < num4; j++)
			{
				if (j < glyphCount)
				{
					s_Glyphs[j] = new Glyph(s_GlyphMarshallingStruct_OUT[j]);
				}
				if (j < freeGlyphRectCount)
				{
					freeGlyphRects.Add(s_FreeGlyphRects[j]);
				}
				if (j < usedGlyphRectCount)
				{
					usedGlyphRects.Add(s_UsedGlyphRects[j]);
				}
			}
			glyphs = s_Glyphs;
			return result;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::TryAddGlyphsToTexture", IsThreadSafe = true, IsFreeFunction = true)]
		private static extern bool TryAddGlyphsToTexture_Internal(uint[] glyphIndex, int padding, GlyphPackingMode packingMode, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, [Out] GlyphMarshallingStruct[] glyphs, ref int glyphCount);

		internal static GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentTable(uint[] glyphIndexes)
		{
			PopulatePairAdjustmentRecordMarshallingArray_from_KernTable(glyphIndexes, out var recordCount);
			if (recordCount == 0)
			{
				return null;
			}
			SetMarshallingArraySize(ref s_PairAdjustmentRecords_MarshallingArray, recordCount);
			GetPairAdjustmentRecordsFromMarshallingArray(s_PairAdjustmentRecords_MarshallingArray);
			s_PairAdjustmentRecords_MarshallingArray[recordCount] = default;
			return s_PairAdjustmentRecords_MarshallingArray;
		}

		internal static GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentRecords(List<uint> glyphIndexes, out int recordCount)
		{
			GenericListToMarshallingArray(ref glyphIndexes, ref s_GlyphIndexes_MarshallingArray_A);
			PopulatePairAdjustmentRecordMarshallingArray_from_KernTable(s_GlyphIndexes_MarshallingArray_A, out recordCount);
			if (recordCount == 0)
			{
				return null;
			}
			SetMarshallingArraySize(ref s_PairAdjustmentRecords_MarshallingArray, recordCount);
			GetPairAdjustmentRecordsFromMarshallingArray(s_PairAdjustmentRecords_MarshallingArray);
			s_PairAdjustmentRecords_MarshallingArray[recordCount] = default;
			return s_PairAdjustmentRecords_MarshallingArray;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::PopulatePairAdjustmentRecordMarshallingArrayFromKernTable", IsFreeFunction = true)]
		private static extern int PopulatePairAdjustmentRecordMarshallingArray_from_KernTable(uint[] glyphIndexes, out int recordCount);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::GetGlyphPairAdjustmentRecordsFromMarshallingArray", IsFreeFunction = true)]
		private static extern int GetPairAdjustmentRecordsFromMarshallingArray([Out] GlyphPairAdjustmentRecord[] glyphPairAdjustmentRecords);

		private static void GenericListToMarshallingArray<T>(ref List<T> srcList, ref T[] dstArray)
		{
			int count = srcList.Count;
			if (dstArray == null || dstArray.Length <= count)
			{
				int num = Mathf.NextPowerOfTwo(count + 1);
				if (dstArray == null)
				{
					dstArray = new T[num];
				}
				else
				{
					Array.Resize(ref dstArray, num);
				}
			}
			for (int i = 0; i < count; i++)
			{
				dstArray[i] = srcList[i];
			}
			dstArray[count] = default;
		}

		private static void SetMarshallingArraySize<T>(ref T[] marshallingArray, int recordCount)
		{
			if (marshallingArray == null || marshallingArray.Length <= recordCount)
			{
				int num = Mathf.NextPowerOfTwo(recordCount + 1);
				if (marshallingArray == null)
				{
					marshallingArray = new T[num];
				}
				else
				{
					Array.Resize(ref marshallingArray, num);
				}
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "TextCore::FontEngine::ResetAtlasTexture", IsFreeFunction = true)]
		internal static extern void ResetAtlasTexture(Texture2D texture);
	}
}
