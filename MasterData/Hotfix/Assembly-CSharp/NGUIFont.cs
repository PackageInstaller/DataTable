using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class NGUIFont : ScriptableObject, INGUIFont
{
	[HideInInspector]
	[SerializeField]
	private NGUIFontType mType;

	[HideInInspector]
	[SerializeField]
	private Material mMat;

	[HideInInspector]
	[SerializeField]
	private Rect mUVRect = new Rect(0f, 0f, 1f, 1f);

	[HideInInspector]
	[SerializeField]
	private BMFont mFont = new BMFont();

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mAtlas;

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mReplacement;

	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mSybolAtlas;

	[HideInInspector]
	[SerializeField]
	private float mSymbolScale = 1f;

	[HideInInspector]
	[SerializeField]
	private int mSymbolOffset;

	[HideInInspector]
	[SerializeField]
	private int mSymbolMaxHeight;

	[HideInInspector]
	[SerializeField]
	private List<BMSymbol> mSymbols = new List<BMSymbol>();

	[NonSerialized]
	private List<BMSymbol> mEmbeddedSymbols;

	[HideInInspector]
	[SerializeField]
	private Font mDynamicFont;

	[HideInInspector]
	[SerializeField]
	private int mDynamicFontSize = 16;

	[HideInInspector]
	[SerializeField]
	private FontStyle mDynamicFontStyle;

	[HideInInspector]
	[SerializeField]
	private int mSpaceWidth;

	[NonSerialized]
	private UISpriteData mSprite;

	[NonSerialized]
	private int mPMA = -1;

	[NonSerialized]
	private int mPacked = -1;

	public NGUIFontType type
	{
		get
		{
			if (mType == NGUIFontType.Auto)
			{
				if (mReplacement != null)
				{
					return NGUIFontType.Reference;
				}
				if (mDynamicFont != null)
				{
					return NGUIFontType.Dynamic;
				}
				return NGUIFontType.Bitmap;
			}
			return mType;
		}
		set
		{
			if (mType != value)
			{
				if (mType == NGUIFontType.Bitmap)
				{
					mMat = null;
				}
				mType = value;
			}
		}
	}

	public BMFont bmFont
	{
		get
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont == null)
			{
				return mFont;
			}
			return iNGUIFont.bmFont;
		}
		set
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont != null)
			{
				iNGUIFont.bmFont = value;
			}
			else
			{
				mFont = value;
			}
		}
	}

	public int texWidth
	{
		get
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont == null)
			{
				if (mFont == null)
				{
					return 1;
				}
				return mFont.texWidth;
			}
			return iNGUIFont.texWidth;
		}
		set
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont != null)
			{
				iNGUIFont.texWidth = value;
			}
			else if (mFont != null)
			{
				mFont.texWidth = value;
			}
		}
	}

	public int texHeight
	{
		get
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont == null)
			{
				if (mFont == null)
				{
					return 1;
				}
				return mFont.texHeight;
			}
			return iNGUIFont.texHeight;
		}
		set
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont != null)
			{
				iNGUIFont.texHeight = value;
			}
			else if (mFont != null)
			{
				mFont.texHeight = value;
			}
		}
	}

	public bool hasSymbols
	{
		get
		{
			if (symbolAtlas != null)
			{
				if (mSymbols != null)
				{
					return mSymbols.Count != 0;
				}
				return false;
			}
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont == null)
			{
				if (mSymbols != null)
				{
					return mSymbols.Count != 0;
				}
				return false;
			}
			return iNGUIFont.hasSymbols;
		}
	}

	public List<BMSymbol> symbols
	{
		get
		{
			if (symbolAtlas != null)
			{
				return mSymbols;
			}
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont == null)
			{
				return mSymbols;
			}
			return iNGUIFont.symbols;
		}
		set
		{
			if (symbolAtlas != null)
			{
				mSymbols = value;
				return;
			}
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont != null)
			{
				iNGUIFont.symbols = value;
			}
			else
			{
				mSymbols = value;
			}
		}
	}

	public INGUIAtlas atlas
	{
		get
		{
			switch (type)
			{
			case NGUIFontType.Reference:
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					return iNGUIFont.atlas;
				}
				break;
			}
			case NGUIFontType.Bitmap:
				return mAtlas as INGUIAtlas;
			}
			return null;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.atlas = value;
				}
			}
			else
			{
				if (mAtlas as INGUIAtlas == value)
				{
					return;
				}
				mPMA = -1;
				mAtlas = value as UnityEngine.Object;
				if (value != null)
				{
					mMat = value.spriteMaterial;
					if (sprite != null)
					{
						mUVRect = uvRect;
					}
				}
				else
				{
					mAtlas = null;
					mMat = null;
				}
				MarkAsChanged();
			}
		}
	}

	public INGUIAtlas symbolAtlas
	{
		get
		{
			return mSybolAtlas as INGUIAtlas;
		}
		set
		{
			if (mSybolAtlas as INGUIAtlas != value)
			{
				mSybolAtlas = value as UnityEngine.Object;
				MarkAsChanged();
			}
		}
	}

	public Material material
	{
		get
		{
			switch (type)
			{
			case NGUIFontType.Reference:
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					return iNGUIFont.material;
				}
				break;
			}
			case NGUIFontType.Bitmap:
				if (mAtlas is INGUIAtlas iNGUIAtlas)
				{
					return iNGUIAtlas.spriteMaterial;
				}
				break;
			case NGUIFontType.Dynamic:
				if (!(mDynamicFont != null))
				{
					break;
				}
				if (mMat != null)
				{
					if (mMat != mDynamicFont.material)
					{
						mMat.mainTexture = mDynamicFont.material.mainTexture;
					}
					return mMat;
				}
				return mDynamicFont.material;
			}
			return null;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.material = value;
				}
			}
			else if (mMat != value)
			{
				mPMA = -1;
				mMat = value;
				MarkAsChanged();
			}
		}
	}

	public Material symbolMaterial => symbolAtlas?.spriteMaterial;

	[Obsolete("Use premultipliedAlphaShader instead")]
	public bool premultipliedAlpha => premultipliedAlphaShader;

	public bool premultipliedAlphaShader
	{
		get
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont != null)
			{
				return iNGUIFont.premultipliedAlphaShader;
			}
			if (mAtlas is INGUIAtlas iNGUIAtlas)
			{
				return iNGUIAtlas.premultipliedAlpha;
			}
			if (mPMA == -1)
			{
				Material material = this.material;
				mPMA = ((material != null && material.shader != null && material.shader.name.Contains("Premultiplied")) ? 1 : 0);
			}
			return mPMA == 1;
		}
	}

	public bool packedFontShader
	{
		get
		{
			switch (type)
			{
			case NGUIFontType.Reference:
				return replacement?.packedFontShader ?? false;
			case NGUIFontType.Dynamic:
				return false;
			default:
				if (mAtlas != null)
				{
					return false;
				}
				if (mPacked == -1)
				{
					Material material = this.material;
					mPacked = ((material != null && material.shader != null && material.shader.name.Contains("Packed")) ? 1 : 0);
				}
				return mPacked == 1;
			}
		}
	}

	public Texture2D texture
	{
		get
		{
			Material material = this.material;
			if (!(material != null))
			{
				return null;
			}
			return material.mainTexture as Texture2D;
		}
	}

	public Texture2D symbolTexture
	{
		get
		{
			Material material = symbolMaterial;
			if (!(material != null))
			{
				return null;
			}
			return material.mainTexture as Texture2D;
		}
	}

	public Rect uvRect
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					return iNGUIFont.uvRect;
				}
			}
			if (!(mAtlas != null) || sprite == null)
			{
				return new Rect(0f, 0f, 1f, 1f);
			}
			return mUVRect;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.uvRect = value;
				}
			}
			else if (sprite == null && mUVRect != value)
			{
				mUVRect = value;
				MarkAsChanged();
			}
		}
	}

	public float symbolScale
	{
		get
		{
			return mSymbolScale;
		}
		set
		{
			value = Mathf.Clamp(value, 0.05f, 5f);
			if (mSymbolScale != value)
			{
				mSymbolScale = value;
				MarkAsChanged();
			}
		}
	}

	public int symbolOffset
	{
		get
		{
			return mSymbolOffset;
		}
		set
		{
			if (mSymbolOffset != value)
			{
				mSymbolOffset = value;
				MarkAsChanged();
			}
		}
	}

	public int symbolMaxHeight
	{
		get
		{
			return mSymbolMaxHeight;
		}
		set
		{
			if (mSymbolMaxHeight != value)
			{
				mSymbolMaxHeight = value;
				MarkAsChanged();
			}
		}
	}

	public string spriteName
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont == null)
				{
					return "";
				}
				return iNGUIFont.spriteName;
			}
			return mFont.spriteName;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.spriteName = value;
				}
			}
			else if (mFont.spriteName != value)
			{
				mFont.spriteName = value;
				MarkAsChanged();
			}
		}
	}

	public bool isValid
	{
		get
		{
			if (!(mDynamicFont != null))
			{
				return mFont.isValid;
			}
			return true;
		}
	}

	[Obsolete("Use defaultSize instead")]
	public int size
	{
		get
		{
			return defaultSize;
		}
		set
		{
			defaultSize = value;
		}
	}

	public int defaultSize
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					return iNGUIFont.defaultSize;
				}
			}
			else if (isDynamic || mFont == null)
			{
				return mDynamicFontSize;
			}
			return mFont.charSize;
		}
		set
		{
			INGUIFont iNGUIFont = replacement;
			if (iNGUIFont != null)
			{
				iNGUIFont.defaultSize = value;
			}
			else
			{
				mDynamicFontSize = value;
			}
		}
	}

	public int spaceWidth
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					return iNGUIFont.spaceWidth;
				}
			}
			return mSpaceWidth;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.spaceWidth = value;
				}
			}
			else
			{
				mSpaceWidth = value;
			}
		}
	}

	public UISpriteData sprite
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				return replacement?.sprite;
			}
			INGUIAtlas iNGUIAtlas = mAtlas as INGUIAtlas;
			if (mSprite == null && iNGUIAtlas != null && mFont != null && !string.IsNullOrEmpty(mFont.spriteName))
			{
				mSprite = iNGUIAtlas.GetSprite(mFont.spriteName);
				if (mSprite == null)
				{
					mSprite = iNGUIAtlas.GetSprite(name);
				}
				if (mSprite == null)
				{
					mFont.spriteName = null;
				}
				else
				{
					UpdateUVRect();
				}
				List<BMSymbol> list = symbols;
				int i = 0;
				for (int count = list.Count; i < count; i++)
				{
					list.get_Item(i).MarkAsChanged();
				}
			}
			return mSprite;
		}
	}

	public INGUIFont replacement
	{
		get
		{
			if (mReplacement == null)
			{
				return null;
			}
			return mReplacement as INGUIFont;
		}
		set
		{
			INGUIFont iNGUIFont = value;
			if (iNGUIFont == this)
			{
				iNGUIFont = null;
			}
			if (mReplacement as INGUIFont != iNGUIFont)
			{
				if (iNGUIFont != null && iNGUIFont.replacement == this)
				{
					iNGUIFont.replacement = null;
				}
				if (mReplacement != null)
				{
					MarkAsChanged();
				}
				mReplacement = iNGUIFont as UnityEngine.Object;
				if (iNGUIFont != null)
				{
					mPMA = -1;
					mMat = null;
					mFont = null;
					mDynamicFont = null;
				}
				MarkAsChanged();
			}
		}
	}

	public INGUIFont finalFont
	{
		get
		{
			INGUIFont iNGUIFont = this;
			for (int i = 0; i < 10; i++)
			{
				INGUIFont iNGUIFont2 = iNGUIFont.replacement;
				if (iNGUIFont2 != null)
				{
					iNGUIFont = iNGUIFont2;
				}
			}
			return iNGUIFont;
		}
	}

	public bool isDynamic => type switch
	{
		NGUIFontType.Reference => replacement?.isDynamic ?? false, 
		NGUIFontType.Dynamic => mDynamicFont != null, 
		_ => false, 
	};

	public Font dynamicFont
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				return replacement?.dynamicFont;
			}
			return mDynamicFont;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.dynamicFont = value;
				}
			}
			else if (mDynamicFont != value)
			{
				if (mDynamicFont != null)
				{
					material = null;
				}
				mDynamicFont = value;
				MarkAsChanged();
			}
		}
	}

	public FontStyle dynamicFontStyle
	{
		get
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					return iNGUIFont.dynamicFontStyle;
				}
			}
			return mDynamicFontStyle;
		}
		set
		{
			if (type == NGUIFontType.Reference)
			{
				INGUIFont iNGUIFont = replacement;
				if (iNGUIFont != null)
				{
					iNGUIFont.dynamicFontStyle = value;
				}
			}
			else if (mDynamicFontStyle != value)
			{
				mDynamicFontStyle = value;
				MarkAsChanged();
			}
		}
	}

	public UISpriteData GetSprite(string spriteName)
	{
		INGUIAtlas iNGUIAtlas = symbolAtlas;
		if (iNGUIAtlas == null)
		{
			iNGUIAtlas = atlas;
		}
		return iNGUIAtlas?.GetSprite(spriteName);
	}

	private void Trim()
	{
		Texture texture = null;
		if (mAtlas is INGUIAtlas iNGUIAtlas)
		{
			texture = iNGUIAtlas.texture;
		}
		if (texture != null && mSprite != null)
		{
			Rect rect = NGUIMath.ConvertToPixels(mUVRect, this.texture.width, this.texture.height, round: true);
			Rect rect2 = new Rect(mSprite.x, mSprite.y, mSprite.width, mSprite.height);
			int xMin = Mathf.RoundToInt(rect2.xMin - rect.xMin);
			int yMin = Mathf.RoundToInt(rect2.yMin - rect.yMin);
			int xMax = Mathf.RoundToInt(rect2.xMax - rect.xMin);
			int yMax = Mathf.RoundToInt(rect2.yMax - rect.yMin);
			mFont.Trim(xMin, yMin, xMax, yMax);
		}
	}

	public bool References(INGUIFont font)
	{
		if (font == null)
		{
			return false;
		}
		if (font == this)
		{
			return true;
		}
		return replacement?.References(font) ?? false;
	}

	public void MarkAsChanged()
	{
		replacement?.MarkAsChanged();
		mSprite = null;
		UILabel[] array = NGUITools.FindActive<UILabel>();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			UILabel uILabel = array[i];
			if (uILabel.enabled && NGUITools.GetActive(uILabel.gameObject) && NGUITools.CheckIfRelated(this, uILabel.font))
			{
				INGUIFont font = uILabel.font;
				uILabel.font = null;
				uILabel.font = font;
			}
		}
		List<BMSymbol> list = symbols;
		int j = 0;
		for (int count = list.Count; j < count; j++)
		{
			list.get_Item(j).MarkAsChanged();
		}
		mEmbeddedSymbols = null;
	}

	public void UpdateUVRect()
	{
		if (mAtlas == null)
		{
			return;
		}
		Texture texture = null;
		if (mAtlas is INGUIAtlas iNGUIAtlas)
		{
			texture = iNGUIAtlas.texture;
		}
		if (texture != null)
		{
			mUVRect = new Rect(mSprite.x - mSprite.paddingLeft, mSprite.y - mSprite.paddingTop, mSprite.width + mSprite.paddingLeft + mSprite.paddingRight, mSprite.height + mSprite.paddingTop + mSprite.paddingBottom);
			mUVRect = NGUIMath.ConvertToTexCoords(mUVRect, texture.width, texture.height);
			if (mSprite.hasPadding)
			{
				Trim();
			}
		}
	}

	private BMSymbol GetSymbol(string sequence, bool createIfMissing)
	{
		List<BMSymbol> list = symbols;
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			BMSymbol bMSymbol = list.get_Item(i);
			if (bMSymbol.sequence == sequence)
			{
				return bMSymbol;
			}
		}
		if (createIfMissing)
		{
			BMSymbol bMSymbol2 = new BMSymbol();
			bMSymbol2.sequence = sequence;
			list.Add(bMSymbol2);
			return bMSymbol2;
		}
		return null;
	}

	public BMSymbol MatchSymbol(ref string text, int offset, int textLength)
	{
		INGUIAtlas iNGUIAtlas = ((symbolAtlas != null) ? symbolAtlas : atlas);
		if (iNGUIAtlas == null)
		{
			return null;
		}
		List<BMSymbol> list = symbols;
		int count = list.Count;
		if (count == 0)
		{
			return null;
		}
		textLength -= offset;
		for (int i = 0; i < count; i++)
		{
			BMSymbol bMSymbol = list.get_Item(i);
			int length = bMSymbol.length;
			if (length == 0 || textLength < length)
			{
				continue;
			}
			bool flag = true;
			for (int j = 0; j < length; j++)
			{
				if (text.get_Chars(offset + j) != bMSymbol.sequence.get_Chars(j))
				{
					flag = false;
					break;
				}
			}
			if (flag && bMSymbol.Validate(iNGUIAtlas))
			{
				return bMSymbol;
			}
		}
		if (text.get_Chars(offset) == '[' && offset + 6 < text.Length && text.get_Chars(offset + 1) == 's' && text.get_Chars(offset + 2) == 'p' && text.get_Chars(offset + 3) == '=')
		{
			if (mEmbeddedSymbols == null)
			{
				mEmbeddedSymbols = new List<BMSymbol>();
				foreach (UISpriteData sprite in iNGUIAtlas.spriteList)
				{
					BMSymbol bMSymbol2 = new BMSymbol();
					bMSymbol2.sequence = "[sp=" + sprite.name + "]";
					bMSymbol2.spriteName = sprite.name;
					mEmbeddedSymbols.Add(bMSymbol2);
				}
			}
			list = mEmbeddedSymbols;
			count = list.Count;
			for (int k = 0; k < count; k++)
			{
				BMSymbol bMSymbol3 = list.get_Item(k);
				int length2 = bMSymbol3.length;
				if (length2 == 0 || textLength < length2)
				{
					continue;
				}
				bool flag2 = true;
				for (int l = 0; l < length2; l++)
				{
					if (text.get_Chars(offset + l) != bMSymbol3.sequence.get_Chars(l))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2 && bMSymbol3.Validate(iNGUIAtlas))
				{
					return bMSymbol3;
				}
			}
		}
		return null;
	}

	public BMSymbol AddSymbol(string sequence, string spriteName)
	{
		BMSymbol symbol = GetSymbol(sequence, createIfMissing: true);
		symbol.spriteName = spriteName;
		MarkAsChanged();
		return symbol;
	}

	public void RemoveSymbol(string sequence)
	{
		BMSymbol symbol = GetSymbol(sequence, createIfMissing: false);
		if (symbol != null)
		{
			symbols.Remove(symbol);
		}
		MarkAsChanged();
	}

	public void RenameSymbol(string before, string after)
	{
		BMSymbol symbol = GetSymbol(before, createIfMissing: false);
		if (symbol != null)
		{
			symbol.sequence = after;
		}
		MarkAsChanged();
	}

	public bool UsesSprite(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			if (s.Equals(spriteName))
			{
				return true;
			}
			List<BMSymbol> list = symbols;
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				BMSymbol bMSymbol = list.get_Item(i);
				if (s.Equals(bMSymbol.spriteName))
				{
					return true;
				}
			}
		}
		return false;
	}
}
