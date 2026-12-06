using System;
using UnityEngine;

[Serializable]
public class LobbyPostEffectData
{
	public enum KDOFMLPNEHG
	{
		ColorAdjustments,
		PaniniProjection,
		ChromaticAberration,
		RollbackEffect,
		RadialBlur,
		LensDistortion
	}

	[Serializable]
	public class RollbackEffectAssetData
	{
		public bool isEnabled;

		public Vector3 intensity = Vector3.zero;

		public Texture texture;

		public Vector4 textureTiling = new Vector4(1f, 1f, 0f, 0f);

		public Vector2 texturePanner = Vector2.zero;

		public bool IsActive;
	}

	[Serializable]
	public class ChromaticAberrationAssetData
	{
		public float intensity;

		public bool IsActive;

		public ChromaticAberrationAssetData()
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
	}

	[Serializable]
	public class PaniniProjectionAssetData
	{
		public float distance;

		public float cropToFit;

		public bool IsActive;

		public PaniniProjectionAssetData()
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
	}

	[Serializable]
	public class ColorAdjustmentsAssetData
	{
		public float postExposure;

		public float contrast;

		public Color colorFilter = Color.white;

		public float hueShift;

		public float saturation;

		public bool IsActive;
	}

	[Serializable]
	public class RadialBlurAssetData
	{
		public float intensity;

		public float blurStep;

		public int downScale;

		public Vector2 center = Vector2.zero;

		public float centerRadius;

		public int gaussianStep;

		public bool IsActive;
	}

	[Serializable]
	public class LensDistortionAssetData
	{
		public float intensity;

		public float xMultiplier;

		public float yMultiplier;

		public Vector2 center = new Vector2(0.5f, 0.5f);

		public float scale;

		public bool IsActive;
	}

	public bool IsImmediateSet;

	public KDOFMLPNEHG PostEffect;

	public ColorAdjustmentsAssetData ColorAdjustments;

	public PaniniProjectionAssetData PaniniProjection;

	public ChromaticAberrationAssetData ChromaticAberration;

	public RollbackEffectAssetData RollbackEffect;

	public RadialBlurAssetData RadialBlur;

	public LensDistortionAssetData LensDistortion;

	public LobbyPostEffectData()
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
}
