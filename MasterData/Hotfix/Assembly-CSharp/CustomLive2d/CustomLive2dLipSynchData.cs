using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace CustomLive2d;

public class CustomLive2dLipSynchData : ScriptableObject
{
	[Serializable]
	public struct MouthFrameData
	{
		[SerializeField]
		[FormerlySerializedAs("Vertices")]
		private Vector2[] _vertices;

		[NonSerialized]
		private Vector2[] _sharedVertices;

		[SerializeField]
		public byte Flag;

		[SerializeField]
		public float Opacity;

		[SerializeField]
		public bool IsVisible;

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

		public bool IsOpacityDirty => BCHOGIGHINA.EADKNMLKMFB(Flag, 0);

		public bool IsVisibleDirty => BCHOGIGHINA.EADKNMLKMFB(Flag, 1);

		public bool IsVeritcesDirty => BCHOGIGHINA.EADKNMLKMFB(Flag, 2);

		internal void BPPOOMHFFEB(Vector2[] JDEPPHKMMHG)
		{
			_vertices = null;
			_sharedVertices = JDEPPHKMMHG;
		}
	}

	public struct AHFFMCLPLPP
	{
		public MouthFrameData POCODBPIKJM;

		public MouthFrameData MCHDLFOLIFB;

		public float NAEJIDJEDKH;
	}

	[Serializable]
	public struct DrawableMouthFrameData
	{
		[CompilerGenerated]
		private sealed class NJONHENLMGP
		{
			public MouthFrameData[] frames;

			public CustomLive2dVertexPool previousPool;

			public NJONHENLMGP()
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
				MouthFrameData mouthFrameData = frames[index];
				if (previousPool == null)
				{
					return mouthFrameData.Vertices;
				}
				return previousPool.CJOLDHAGNHI(index);
			}
		}

		[SerializeField]
		public MouthFrameData[] FrameDatas;

		[SerializeField]
		public CustomLive2dVertexPool VertexPool;

		[SerializeField]
		private bool _hasVertexPool;

		public void AJCOJCMIPFJ(int EKBHLHACOJD, MouthFrameData IKJAJAGAAOA)
		{
			FPMCBLCGFBJ();
			Vector2[] vertices = IKJAJAGAAOA.Vertices;
			IKJAJAGAAOA.Vertices = vertices;
			if (FrameDatas == null)
			{
				FrameDatas = new MouthFrameData[EKBHLHACOJD + 1];
			}
			if (FrameDatas.Length <= EKBHLHACOJD)
			{
				MouthFrameData[] array = new MouthFrameData[EKBHLHACOJD + 1];
				Array.Copy(FrameDatas, array, FrameDatas.Length);
				FrameDatas = array;
			}
			FrameDatas[EKBHLHACOJD] = IKJAJAGAAOA;
		}

		public MouthFrameData NHOPMILLDMK(int PMPFKPHJBBP)
		{
			MouthFrameData result = FrameDatas[PMPFKPHJBBP];
			CustomLive2dVertexPool customLive2dVertexPool = CICCFGBPNHH();
			if (customLive2dVertexPool != null)
			{
				result.BPPOOMHFFEB(customLive2dVertexPool.CJOLDHAGNHI(PMPFKPHJBBP));
			}
			return result;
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

		public void AJCOJCMIPFJ(int EKBHLHACOJD, Vector3[] JDEPPHKMMHG)
		{
			FPMCBLCGFBJ();
			if (FrameDatas == null)
			{
				FrameDatas = new MouthFrameData[EKBHLHACOJD + 1];
			}
			if (FrameDatas.Length <= EKBHLHACOJD)
			{
				MouthFrameData[] array = new MouthFrameData[EKBHLHACOJD + 1];
				Array.Copy(FrameDatas, array, FrameDatas.Length);
				FrameDatas = array;
			}
			MouthFrameData mouthFrameData = FrameDatas[EKBHLHACOJD];
			mouthFrameData.Vertices = IGAJMMDJDLK.EOHCBHCNLCP(JDEPPHKMMHG);
			FrameDatas[EKBHLHACOJD] = mouthFrameData;
		}

		private void FPMCBLCGFBJ()
		{
			CustomLive2dVertexPool customLive2dVertexPool = CICCFGBPNHH();
			if (customLive2dVertexPool != null)
			{
				MouthFrameData[] array = new MouthFrameData[FrameDatas.Length];
				for (int i = 0; i < array.Length; i++)
				{
					MouthFrameData mouthFrameData = FrameDatas[i];
					Vector2[] array2 = customLive2dVertexPool.CJOLDHAGNHI(i);
					mouthFrameData.Vertices = ((array2 != null) ? ((Vector2[])array2.Clone()) : null);
					array[i] = mouthFrameData;
				}
				FrameDatas = array;
				VertexPool = null;
				_hasVertexPool = false;
			}
		}

		public void BEACNGNEDAE()
		{
			NJONHENLMGP CS_0024_003C_003E8__locals9 = new NJONHENLMGP();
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
				MouthFrameData mouthFrameData2 = CS_0024_003C_003E8__locals9.frames[index];
				return (CS_0024_003C_003E8__locals9.previousPool == null) ? mouthFrameData2.Vertices : CS_0024_003C_003E8__locals9.previousPool.CJOLDHAGNHI(index);
			});
			MouthFrameData[] array = new MouthFrameData[CS_0024_003C_003E8__locals9.frames.Length];
			for (int num = 0; num < CS_0024_003C_003E8__locals9.frames.Length; num++)
			{
				MouthFrameData mouthFrameData = CS_0024_003C_003E8__locals9.frames[num];
				mouthFrameData.BPPOOMHFFEB(customLive2dVertexPool.CJOLDHAGNHI(num));
				array[num] = mouthFrameData;
			}
			FrameDatas = array;
			VertexPool = customLive2dVertexPool;
			_hasVertexPool = true;
		}
	}

	[SerializeField]
	public DrawableMouthFrameData[] DrawableFrameDataList;

	[SerializeField]
	public string[] DrawableNames;

	[SerializeField]
	public string ExpressionName;

	public void BEACNGNEDAE()
	{
		if (DrawableFrameDataList != null)
		{
			for (int i = 0; i < DrawableFrameDataList.Length; i++)
			{
				DrawableMouthFrameData drawableMouthFrameData = DrawableFrameDataList[i];
				drawableMouthFrameData.BEACNGNEDAE();
				DrawableFrameDataList[i] = drawableMouthFrameData;
			}
		}
	}

	public CustomLive2dLipSynchData()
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

	public void AJCOJCMIPFJ(int EKBHLHACOJD, string BLDBPLGAPEH, MouthFrameData IKJAJAGAAOA)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (num < DrawableFrameDataList.Length)
		{
			DrawableMouthFrameData drawableMouthFrameData = DrawableFrameDataList[num];
			drawableMouthFrameData.AJCOJCMIPFJ(EKBHLHACOJD, IKJAJAGAAOA);
			DrawableFrameDataList[num] = drawableMouthFrameData;
		}
	}

	public void LPGHBBNLIFA(string[] ADFNDAOIILE)
	{
		int num = ADFNDAOIILE.Length;
		DrawableNames = ADFNDAOIILE;
		DrawableFrameDataList = new DrawableMouthFrameData[num];
		for (int i = 0; i < num; i++)
		{
			DrawableFrameDataList[i] = default;
		}
	}

	public MouthFrameData? NHOPMILLDMK(string BLDBPLGAPEH, int PMPFKPHJBBP)
	{
		int num = GJOOGOPJNIB(BLDBPLGAPEH);
		if (DrawableFrameDataList == null || num >= DrawableFrameDataList.Length)
		{
			return null;
		}
		DrawableMouthFrameData drawableMouthFrameData = DrawableFrameDataList[num];
		if (drawableMouthFrameData.FrameDatas.Length == 0)
		{
			return null;
		}
		if (PMPFKPHJBBP >= drawableMouthFrameData.FrameDatas.Length)
		{
			PMPFKPHJBBP = drawableMouthFrameData.FrameDatas.Length - 1;
		}
		return drawableMouthFrameData.NHOPMILLDMK(PMPFKPHJBBP);
	}
}
