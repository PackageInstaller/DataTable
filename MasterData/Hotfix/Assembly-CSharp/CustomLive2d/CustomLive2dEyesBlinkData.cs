using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace CustomLive2d;

public class CustomLive2dEyesBlinkData : ScriptableObject
{
	[Serializable]
	public struct EyesFrameData
	{
		[SerializeField]
		[FormerlySerializedAs("Vertices")]
		private Vector2[] _vertices;

		[NonSerialized]
		private Vector2[] _sharedVertices;

		[SerializeField]
		public int Frame;

		[SerializeField]
		public bool Enable;

		public Vector2[] Vertices
		{
			get
			{
				return _sharedVertices ?? _vertices;
			}
			set
			{
				_vertices = value;
				_sharedVertices = null;
			}
		}

		internal void BPPOOMHFFEB(Vector2[] JDEPPHKMMHG)
		{
			_vertices = null;
			_sharedVertices = JDEPPHKMMHG;
		}
	}

	[Serializable]
	public struct DrawableEyeFrameData
	{
		[CompilerGenerated]
		private sealed class LIHGCGGKEGO
		{
			public EyesFrameData[] frames;

			public CustomLive2dVertexPool previousPool;

			public LIHGCGGKEGO()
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
				EyesFrameData eyesFrameData = frames[index];
				if (previousPool == null)
				{
					return eyesFrameData.Vertices;
				}
				return previousPool.CJOLDHAGNHI(index);
			}
		}

		[SerializeField]
		public EyesFrameData[] FrameDatas;

		[SerializeField]
		public CustomLive2dVertexPool VertexPool;

		[SerializeField]
		private bool _hasVertexPool;

		public void AJCOJCMIPFJ(int EKBHLHACOJD, EyesFrameData IKJAJAGAAOA)
		{
			FPMCBLCGFBJ();
			Vector2[] vertices = IKJAJAGAAOA.Vertices;
			IKJAJAGAAOA.Vertices = vertices;
			if (FrameDatas == null)
			{
				FrameDatas = new EyesFrameData[EKBHLHACOJD + 1];
			}
			if (FrameDatas.Length <= EKBHLHACOJD)
			{
				EyesFrameData[] array = new EyesFrameData[EKBHLHACOJD + 1];
				Array.Copy(FrameDatas, array, FrameDatas.Length);
				FrameDatas = array;
			}
			FrameDatas[EKBHLHACOJD] = IKJAJAGAAOA;
		}

		public EyesFrameData NHOPMILLDMK(int PMPFKPHJBBP)
		{
			EyesFrameData result = FrameDatas[PMPFKPHJBBP];
			CustomLive2dVertexPool customLive2dVertexPool = CICCFGBPNHH();
			if (customLive2dVertexPool != null)
			{
				result.BPPOOMHFFEB(customLive2dVertexPool.CJOLDHAGNHI(PMPFKPHJBBP));
			}
			return result;
		}

		public void AJCOJCMIPFJ(int EKBHLHACOJD, Vector3[] JDEPPHKMMHG)
		{
			FPMCBLCGFBJ();
			if (FrameDatas == null)
			{
				FrameDatas = new EyesFrameData[EKBHLHACOJD + 1];
			}
			if (FrameDatas.Length <= EKBHLHACOJD)
			{
				EyesFrameData[] array = new EyesFrameData[EKBHLHACOJD + 1];
				Array.Copy(FrameDatas, array, FrameDatas.Length);
				FrameDatas = array;
			}
			EyesFrameData eyesFrameData = FrameDatas[EKBHLHACOJD];
			eyesFrameData.Frame = EKBHLHACOJD;
			eyesFrameData.Vertices = IGAJMMDJDLK.EOHCBHCNLCP(JDEPPHKMMHG);
			FrameDatas[EKBHLHACOJD] = eyesFrameData;
		}

		private void FPMCBLCGFBJ()
		{
			CustomLive2dVertexPool customLive2dVertexPool = CICCFGBPNHH();
			if (customLive2dVertexPool != null)
			{
				EyesFrameData[] array = new EyesFrameData[FrameDatas.Length];
				for (int i = 0; i < array.Length; i++)
				{
					EyesFrameData eyesFrameData = FrameDatas[i];
					Vector2[] array2 = customLive2dVertexPool.CJOLDHAGNHI(i);
					eyesFrameData.Vertices = ((array2 != null) ? ((Vector2[])array2.Clone()) : null);
					array[i] = eyesFrameData;
				}
				FrameDatas = array;
				VertexPool = null;
				_hasVertexPool = false;
			}
		}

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

		public void BEACNGNEDAE()
		{
			LIHGCGGKEGO CS_0024_003C_003E8__locals9 = new LIHGCGGKEGO();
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
				EyesFrameData eyesFrameData2 = CS_0024_003C_003E8__locals9.frames[index];
				return (CS_0024_003C_003E8__locals9.previousPool == null) ? eyesFrameData2.Vertices : CS_0024_003C_003E8__locals9.previousPool.CJOLDHAGNHI(index);
			});
			EyesFrameData[] array = new EyesFrameData[CS_0024_003C_003E8__locals9.frames.Length];
			for (int num = 0; num < CS_0024_003C_003E8__locals9.frames.Length; num++)
			{
				EyesFrameData eyesFrameData = CS_0024_003C_003E8__locals9.frames[num];
				eyesFrameData.BPPOOMHFFEB(customLive2dVertexPool.CJOLDHAGNHI(num));
				array[num] = eyesFrameData;
			}
			FrameDatas = array;
			VertexPool = customLive2dVertexPool;
			_hasVertexPool = true;
		}
	}

	[SerializeField]
	public DrawableEyeFrameData[] DrawableFrameDataList;

	[SerializeField]
	public string[] DrawableNames;

	[SerializeField]
	public string ExpressionName;

	public int GJOOGOPJNIB(string BLDBPLGAPEH)
	{
		if (DrawableNames == null)
		{
			return -1;
		}
		int result = -1;
		for (int i = 0; i < DrawableNames.Length; i++)
		{
			if (BLDBPLGAPEH == DrawableNames[i])
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void LPGHBBNLIFA(string[] ADFNDAOIILE)
	{
		int num = ADFNDAOIILE.Length;
		DrawableNames = ADFNDAOIILE;
		DrawableFrameDataList = new DrawableEyeFrameData[num];
		for (int i = 0; i < num; i++)
		{
			DrawableFrameDataList[i] = default;
		}
	}

	public EyesFrameData? NHOPMILLDMK(string BLDBPLGAPEH, int PMPFKPHJBBP)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (DrawableFrameDataList == null || num >= DrawableFrameDataList.Length)
		{
			return null;
		}
		DrawableEyeFrameData drawableEyeFrameData = DrawableFrameDataList[num];
		if (drawableEyeFrameData.FrameDatas.Length == 0)
		{
			return null;
		}
		if (PMPFKPHJBBP >= drawableEyeFrameData.FrameDatas.Length)
		{
			PMPFKPHJBBP = drawableEyeFrameData.FrameDatas.Length - 1;
		}
		return drawableEyeFrameData.NHOPMILLDMK(PMPFKPHJBBP);
	}

	public void BEACNGNEDAE()
	{
		if (DrawableFrameDataList != null)
		{
			for (int i = 0; i < DrawableFrameDataList.Length; i++)
			{
				DrawableEyeFrameData drawableEyeFrameData = DrawableFrameDataList[i];
				drawableEyeFrameData.BEACNGNEDAE();
				DrawableFrameDataList[i] = drawableEyeFrameData;
			}
		}
	}

	public void AJCOJCMIPFJ(int EKBHLHACOJD, string BLDBPLGAPEH, EyesFrameData IKJAJAGAAOA)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < DrawableFrameDataList.Length)
		{
			DrawableEyeFrameData drawableEyeFrameData = DrawableFrameDataList[num];
			drawableEyeFrameData.AJCOJCMIPFJ(EKBHLHACOJD, IKJAJAGAAOA);
			DrawableFrameDataList[num] = drawableEyeFrameData;
		}
	}

	public CustomLive2dEyesBlinkData()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
