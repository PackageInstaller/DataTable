using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dExpressionData : ScriptableObject
{
	[Serializable]
	public struct ExpressionFrameData
	{
		[SerializeField]
		public Vector3[] Vertices;

		[SerializeField]
		public int Frame;

		[SerializeField]
		public float ModelOpacity;

		[SerializeField]
		public bool Enable;

		[SerializeField]
		public int RenderOrder;
	}

	[Serializable]
	public struct DrawableFrameData
	{
		[CompilerGenerated]
		private sealed class LIIKKHGCBCM
		{
			public CustomLive2dDrawableData[] frames;

			public CustomLive2dVertexPool previousPool;

			public LIIKKHGCBCM()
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

			internal Vector2[] OOELMILOBNN(int index)
			{
				CustomLive2dDrawableData customLive2dDrawableData = frames[index];
				if (customLive2dDrawableData == null)
				{
					return null;
				}
				if (previousPool == null)
				{
					return customLive2dDrawableData.VertexPositions;
				}
				return previousPool.CJOLDHAGNHI(index);
			}
		}

		[SerializeField]
		public CustomLive2dDrawableData[] FrameDatas;

		[SerializeField]
		public CustomLive2dVertexPool VertexPool;

		[SerializeField]
		private bool _hasVertexPool;

		[NonSerialized]
		private IFMJIDOHILA _frameStateCache;

		private CustomLive2dVertexPool CICCFGBPNHH()
		{
			if (!_hasVertexPool)
			{
				return null;
			}
			if (VertexPool == null || VertexPool.FrameVertexIndices == null || FrameDatas == null || VertexPool.FrameVertexIndices.Length != FrameDatas.Length)
			{
				throw new InvalidOperationException("Invalid Live2D vertex pool frame mapping.");
			}
			return VertexPool;
		}

		private void FPMCBLCGFBJ()
		{
			CustomLive2dVertexPool customLive2dVertexPool = CICCFGBPNHH();
			if (customLive2dVertexPool == null)
			{
				return;
			}
			CustomLive2dDrawableData[] array = new CustomLive2dDrawableData[FrameDatas.Length];
			for (int i = 0; i < array.Length; i++)
			{
				CustomLive2dDrawableData customLive2dDrawableData = FrameDatas[i];
				if (customLive2dDrawableData != null)
				{
					customLive2dDrawableData = customLive2dDrawableData.CFNAOEAFCEB();
					Vector2[] array2 = customLive2dVertexPool.CJOLDHAGNHI(i);
					customLive2dDrawableData.VertexPositions = ((array2 != null) ? ((Vector2[])array2.Clone()) : null);
				}
				array[i] = customLive2dDrawableData;
			}
			FrameDatas = array;
			VertexPool = null;
			_hasVertexPool = false;
		}

		public CustomLive2dDrawableData NHOPMILLDMK(int PMPFKPHJBBP)
		{
			CustomLive2dDrawableData customLive2dDrawableData = FrameDatas[PMPFKPHJBBP];
			if (customLive2dDrawableData == null)
			{
				return null;
			}
			CustomLive2dVertexPool customLive2dVertexPool = CICCFGBPNHH();
			if (customLive2dVertexPool != null)
			{
				customLive2dDrawableData.BPPOOMHFFEB(customLive2dVertexPool.CJOLDHAGNHI(PMPFKPHJBBP));
			}
			return customLive2dDrawableData;
		}

		public bool BAJFDJFMNKF(int PMPFKPHJBBP, out GKKGDDHLDJD DCNCKLOKFJM)
		{
			CustomLive2dVertexPool jEKBCECGHJP = CICCFGBPNHH();
			if (_frameStateCache == null || !_frameStateCache.EFCMENNDHPI(FrameDatas, jEKBCECGHJP))
			{
				_frameStateCache = new IFMJIDOHILA(FrameDatas, jEKBCECGHJP);
			}
			return _frameStateCache.BAJFDJFMNKF(PMPFKPHJBBP, out DCNCKLOKFJM);
		}

		public void AJCOJCMIPFJ(int EKBHLHACOJD, CustomLive2dDrawableData IKJAJAGAAOA)
		{
			_frameStateCache = null;
			FPMCBLCGFBJ();
			if (IKJAJAGAAOA != null)
			{
				Vector2[] vertexPositions = IKJAJAGAAOA.VertexPositions;
				IKJAJAGAAOA = IKJAJAGAAOA.CFNAOEAFCEB();
				IKJAJAGAAOA.VertexPositions = vertexPositions;
			}
			if (FrameDatas == null)
			{
				FrameDatas = new CustomLive2dDrawableData[EKBHLHACOJD + 1];
			}
			if (FrameDatas.Length <= EKBHLHACOJD)
			{
				CustomLive2dDrawableData[] array = new CustomLive2dDrawableData[EKBHLHACOJD + 1];
				Array.Copy(FrameDatas, array, FrameDatas.Length);
				FrameDatas = array;
			}
			FrameDatas[EKBHLHACOJD] = IKJAJAGAAOA;
		}

		public void AJCOJCMIPFJ(int EKBHLHACOJD, Vector3[] JDEPPHKMMHG)
		{
			_frameStateCache = null;
			FPMCBLCGFBJ();
			if (FrameDatas == null)
			{
				FrameDatas = new CustomLive2dDrawableData[EKBHLHACOJD + 1];
			}
			if (FrameDatas.Length <= EKBHLHACOJD)
			{
				CustomLive2dDrawableData[] array = new CustomLive2dDrawableData[EKBHLHACOJD + 1];
				Array.Copy(FrameDatas, array, FrameDatas.Length);
				FrameDatas = array;
			}
			CustomLive2dDrawableData customLive2dDrawableData = FrameDatas[EKBHLHACOJD] ?? new CustomLive2dDrawableData();
			customLive2dDrawableData.VertexPositions = IGAJMMDJDLK.EOHCBHCNLCP(JDEPPHKMMHG);
			FrameDatas[EKBHLHACOJD] = customLive2dDrawableData;
		}

		public void BEACNGNEDAE()
		{
			LIIKKHGCBCM CS_0024_003C_003E8__locals9 = new LIIKKHGCBCM();
			_frameStateCache = null;
			CS_0024_003C_003E8__locals9.previousPool = CICCFGBPNHH();
			if (FrameDatas == null || FrameDatas.Length == 0)
			{
				VertexPool = null;
				_hasVertexPool = false;
				return;
			}
			CS_0024_003C_003E8__locals9.frames = FrameDatas;
			CustomLive2dVertexPool customLive2dVertexPool = CustomLive2dVertexPool.CPHAJOBJLKL(CS_0024_003C_003E8__locals9.frames.Length, (int index) =>
			{
				CustomLive2dDrawableData customLive2dDrawableData2 = CS_0024_003C_003E8__locals9.frames[index];
				if (customLive2dDrawableData2 == null)
				{
					return (Vector2[])null;
				}
				return (CS_0024_003C_003E8__locals9.previousPool == null) ? customLive2dDrawableData2.VertexPositions : CS_0024_003C_003E8__locals9.previousPool.CJOLDHAGNHI(index);
			});
			CustomLive2dDrawableData[] array = new CustomLive2dDrawableData[CS_0024_003C_003E8__locals9.frames.Length];
			for (int num = 0; num < CS_0024_003C_003E8__locals9.frames.Length; num++)
			{
				CustomLive2dDrawableData customLive2dDrawableData = CS_0024_003C_003E8__locals9.frames[num];
				if (customLive2dDrawableData != null)
				{
					customLive2dDrawableData = customLive2dDrawableData.CFNAOEAFCEB();
					customLive2dDrawableData.BPPOOMHFFEB(customLive2dVertexPool.CJOLDHAGNHI(num));
				}
				array[num] = customLive2dDrawableData;
			}
			FrameDatas = array;
			VertexPool = customLive2dVertexPool;
			_hasVertexPool = true;
		}
	}

	[SerializeField]
	public string ExpressionName = "";

	[SerializeField]
	public float FadeInTime = 0.15f;

	[SerializeField]
	public float FadeOutTime = 0.15f;

	[SerializeField]
	public DrawableFrameData[] DrawableFrameDataList;

	[SerializeField]
	public string[] DrawableNameIndex;

	[SerializeField]
	public int FrameCount;

	[SerializeField]
	public float MouthOpenValue;

	[NonSerialized]
	private string[] _evaluatedDrawableNames;

	[NonSerialized]
	private Dictionary<string, int> _evaluatedDrawableIndices;

	public void LPGHBBNLIFA(string ELCCGHFPCJJ, string[] ADFNDAOIILE)
	{
		_evaluatedDrawableIndices = null;
		_evaluatedDrawableNames = null;
		ExpressionName = ELCCGHFPCJJ;
		DrawableNameIndex = ADFNDAOIILE;
		DrawableFrameDataList = new DrawableFrameData[ADFNDAOIILE.Length];
		for (int i = 0; i < ADFNDAOIILE.Length; i++)
		{
			DrawableFrameDataList[i] = default;
		}
	}

	public bool BAJFDJFMNKF(string BLDBPLGAPEH, int PMPFKPHJBBP, out GKKGDDHLDJD DCNCKLOKFJM)
	{
		DCNCKLOKFJM = default;
		int num = LCMGHIMKEIL(BLDBPLGAPEH);
		if (DrawableFrameDataList == null || num < 0 || num >= DrawableFrameDataList.Length)
		{
			return false;
		}
		DrawableFrameData drawableFrameData = DrawableFrameDataList[num];
		bool result = drawableFrameData.BAJFDJFMNKF(PMPFKPHJBBP, out DCNCKLOKFJM);
		DrawableFrameDataList[num] = drawableFrameData;
		return result;
	}

	private int LCMGHIMKEIL(string BLDBPLGAPEH)
	{
		if (DrawableNameIndex == null || BLDBPLGAPEH == null)
		{
			return -1;
		}
		if (_evaluatedDrawableIndices == null || _evaluatedDrawableNames != DrawableNameIndex)
		{
			_evaluatedDrawableNames = DrawableNameIndex;
			_evaluatedDrawableIndices = new Dictionary<string, int>(DrawableNameIndex.Length);
			for (int i = 0; i < DrawableNameIndex.Length; i++)
			{
				string text = DrawableNameIndex[i];
				if (text != null && !_evaluatedDrawableIndices.ContainsKey(text))
				{
					_evaluatedDrawableIndices.Add(text, i);
				}
			}
		}
		if (!_evaluatedDrawableIndices.TryGetValue(BLDBPLGAPEH, out var value))
		{
			return -1;
		}
		return value;
	}

	public int GJOOGOPJNIB(string BLDBPLGAPEH)
	{
		if (DrawableNameIndex == null)
		{
			return -1;
		}
		int result = -1;
		for (int i = 0; i < DrawableNameIndex.Length; i++)
		{
			if (BLDBPLGAPEH == DrawableNameIndex[i])
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void AJCOJCMIPFJ(int EKBHLHACOJD, string BLDBPLGAPEH, CustomLive2dDrawableData IKJAJAGAAOA)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < DrawableFrameDataList.Length)
		{
			DrawableFrameData drawableFrameData = DrawableFrameDataList[num];
			drawableFrameData.AJCOJCMIPFJ(EKBHLHACOJD, IKJAJAGAAOA);
			DrawableFrameDataList[num] = drawableFrameData;
			FrameCount = EKBHLHACOJD;
		}
	}

	public CustomLive2dDrawableData NHOPMILLDMK(string BLDBPLGAPEH, int PMPFKPHJBBP)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (DrawableFrameDataList == null || num >= DrawableFrameDataList.Length || num < 0 || PMPFKPHJBBP < 0)
		{
			return null;
		}
		DrawableFrameData drawableFrameData = DrawableFrameDataList[num];
		if (drawableFrameData.FrameDatas == null || drawableFrameData.FrameDatas.Length == 0)
		{
			return null;
		}
		if (PMPFKPHJBBP >= drawableFrameData.FrameDatas.Length)
		{
			if (drawableFrameData.FrameDatas.Length == 1)
			{
				return null;
			}
			PMPFKPHJBBP = drawableFrameData.FrameDatas.Length - 1;
		}
		return drawableFrameData.NHOPMILLDMK(PMPFKPHJBBP);
	}

	public void BEACNGNEDAE()
	{
		if (DrawableFrameDataList != null)
		{
			for (int i = 0; i < DrawableFrameDataList.Length; i++)
			{
				DrawableFrameData drawableFrameData = DrawableFrameDataList[i];
				drawableFrameData.BEACNGNEDAE();
				DrawableFrameDataList[i] = drawableFrameData;
			}
		}
	}

	public void AJCOJCMIPFJ(int EKBHLHACOJD, string BLDBPLGAPEH, Vector3[] JDEPPHKMMHG)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < DrawableFrameDataList.Length)
		{
			DrawableFrameData drawableFrameData = DrawableFrameDataList[num];
			drawableFrameData.AJCOJCMIPFJ(EKBHLHACOJD, JDEPPHKMMHG);
			DrawableFrameDataList[num] = drawableFrameData;
		}
	}
}
