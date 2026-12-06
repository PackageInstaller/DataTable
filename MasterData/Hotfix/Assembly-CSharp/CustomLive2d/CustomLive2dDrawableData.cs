using System;
using UnityEngine;

namespace CustomLive2d;

[Serializable]
public class CustomLive2dDrawableData
{
	public byte Flags;

	public float Opacity;

	public int DrawOrder;

	public int RenderOrder;

	[SerializeField]
	private Vector2[] _vertexPositions;

	[NonSerialized]
	private Vector2[] _sharedVertices;

	public Vector2[] VertexPositions
	{
		get
		{
			return _sharedVertices ?? _vertexPositions;
		}
		set
		{
			_vertexPositions = value;
			_sharedVertices = null;
		}
	}

	public bool IsVisible => BCHOGIGHINA.FGBENMAHLFD(Flags);

	public bool IsVisibilityDirty => BCHOGIGHINA.CCLFOPCEDAE(Flags);

	public bool IsOpacityDirty => BCHOGIGHINA.HJCGMDDGIKI(Flags);

	public bool IsDrawOrderDirty => BCHOGIGHINA.DOOMOMAKIHN(Flags);

	public bool IsRenderOrderDirty => BCHOGIGHINA.MLJPKDAOHAJ(Flags);

	public bool AreVertexPositionsDirty => BCHOGIGHINA.OBAHIMMDAKC(Flags);

	internal CustomLive2dDrawableData CFNAOEAFCEB()
	{
		return (CustomLive2dDrawableData)MemberwiseClone();
	}

	public CustomLive2dDrawableData()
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

	internal void BPPOOMHFFEB(Vector2[] JDEPPHKMMHG)
	{
		_vertexPositions = null;
		_sharedVertices = JDEPPHKMMHG;
	}
}
