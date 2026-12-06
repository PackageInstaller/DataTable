using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dMotionData : ScriptableObject
{
	[Serializable]
	public struct DrawableMotionFrameData
	{
		[CompilerGenerated]
		private sealed class KPLOIPNAKNI
		{
			public CustomLive2dDrawableData[] frames;

			public CustomLive2dVertexPool previousPool;

			public KPLOIPNAKNI()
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

		public void BEACNGNEDAE()
		{
			KPLOIPNAKNI CS_0024_003C_003E8__locals9 = new KPLOIPNAKNI();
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

		public bool BAJFDJFMNKF(int PMPFKPHJBBP, out GKKGDDHLDJD DCNCKLOKFJM)
		{
			CustomLive2dVertexPool jEKBCECGHJP = CICCFGBPNHH();
			if (_frameStateCache == null || !_frameStateCache.EFCMENNDHPI(FrameDatas, jEKBCECGHJP))
			{
				_frameStateCache = new IFMJIDOHILA(FrameDatas, jEKBCECGHJP);
			}
			return _frameStateCache.BAJFDJFMNKF(PMPFKPHJBBP, out DCNCKLOKFJM);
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
	}

	[SerializeField]
	public string MotionName = "";

	[SerializeField]
	public DrawableMotionFrameData[] DrawableFrameDataList;

	[SerializeField]
	public string[] DrawableNameIndex;

	[SerializeField]
	public int[] MotionAffectVisibleIndex;

	[NonSerialized]
	private string[] _evaluatedDrawableNames;

	[NonSerialized]
	private Dictionary<string, int> _evaluatedDrawableIndices;

	public void FOCMFAINHCC(int[] CNLNGONMEBM)
	{
		MotionAffectVisibleIndex = CNLNGONMEBM;
	}

	public void BEACNGNEDAE()
	{
		if (DrawableFrameDataList != null)
		{
			for (int i = 0; i < DrawableFrameDataList.Length; i++)
			{
				DrawableMotionFrameData drawableMotionFrameData = DrawableFrameDataList[i];
				drawableMotionFrameData.BEACNGNEDAE();
				DrawableFrameDataList[i] = drawableMotionFrameData;
			}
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
		DrawableMotionFrameData drawableMotionFrameData = DrawableFrameDataList[num];
		bool result = drawableMotionFrameData.BAJFDJFMNKF(PMPFKPHJBBP, out DCNCKLOKFJM);
		DrawableFrameDataList[num] = drawableMotionFrameData;
		return result;
	}

	private int GJOOGOPJNIB(string BLDBPLGAPEH)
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

	public CustomLive2dDrawableData NHOPMILLDMK(string BLDBPLGAPEH, int PMPFKPHJBBP)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (DrawableFrameDataList == null || num >= DrawableFrameDataList.Length || num < 0)
		{
			return null;
		}
		DrawableMotionFrameData drawableMotionFrameData = DrawableFrameDataList[num];
		if (drawableMotionFrameData.FrameDatas == null || drawableMotionFrameData.FrameDatas.Length == 0)
		{
			return null;
		}
		if (PMPFKPHJBBP >= drawableMotionFrameData.FrameDatas.Length)
		{
			if (drawableMotionFrameData.FrameDatas.Length == 1)
			{
				return null;
			}
			PMPFKPHJBBP = drawableMotionFrameData.FrameDatas.Length - 1;
		}
		return drawableMotionFrameData.NHOPMILLDMK(PMPFKPHJBBP);
	}

	public bool CBIDKLMBOEL(string BLDBPLGAPEH)
	{
		if (MotionAffectVisibleIndex == null)
		{
			return false;
		}
		int num = LCMGHIMKEIL(BLDBPLGAPEH);
		if (num == -1)
		{
			return false;
		}
		for (int i = 0; i < MotionAffectVisibleIndex.Length; i++)
		{
			if (MotionAffectVisibleIndex[i] == num)
			{
				return true;
			}
		}
		return false;
	}

	public void LPGHBBNLIFA(string LLJFIHGHKJK, string[] ADFNDAOIILE)
	{
		_evaluatedDrawableIndices = null;
		_evaluatedDrawableNames = null;
		MotionName = LLJFIHGHKJK;
		DrawableNameIndex = ADFNDAOIILE;
		DrawableFrameDataList = new DrawableMotionFrameData[ADFNDAOIILE.Length];
		for (int i = 0; i < ADFNDAOIILE.Length; i++)
		{
			DrawableFrameDataList[i] = default;
		}
	}

	public void AJCOJCMIPFJ(int EKBHLHACOJD, string BLDBPLGAPEH, CustomLive2dDrawableData IKJAJAGAAOA)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < DrawableFrameDataList.Length)
		{
			DrawableMotionFrameData drawableMotionFrameData = DrawableFrameDataList[num];
			drawableMotionFrameData.AJCOJCMIPFJ(EKBHLHACOJD, IKJAJAGAAOA);
			DrawableFrameDataList[num] = drawableMotionFrameData;
		}
	}

	public void AJCOJCMIPFJ(int EKBHLHACOJD, string BLDBPLGAPEH, Vector3[] JDEPPHKMMHG)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < DrawableFrameDataList.Length)
		{
			DrawableMotionFrameData drawableMotionFrameData = DrawableFrameDataList[num];
			drawableMotionFrameData.AJCOJCMIPFJ(EKBHLHACOJD, JDEPPHKMMHG);
			DrawableFrameDataList[num] = drawableMotionFrameData;
		}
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
}
