namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[UsedByNativeCode]
	[NativeHeader("Modules/Terrain/Public/TerrainDataScriptingInterface.h")]
	[NativeHeader("TerrainScriptingClasses.h")]
	public sealed class DetailPrototype
	{
		internal static readonly Color DefaultHealthColor = new Color(67f / 255f, 249f / 255f, 42f / 255f, 1f);

		internal static readonly Color DefaultDryColor = new Color(205f / 255f, 188f / 255f, 26f / 255f, 1f);

		internal GameObject m_Prototype = null;

		internal Texture2D m_PrototypeTexture = null;

		internal Color m_HealthyColor = DefaultHealthColor;

		internal Color m_DryColor = DefaultDryColor;

		internal float m_MinWidth = 1f;

		internal float m_MaxWidth = 2f;

		internal float m_MinHeight = 1f;

		internal float m_MaxHeight = 2f;

		internal int m_NoiseSeed = 0;

		internal float m_NoiseSpread = 0.1f;

		internal float m_Density = 1f;

		internal float m_HoleEdgePadding = 0f;

		internal int m_RenderMode = 2;

		internal int m_UsePrototypeMesh = 0;

		internal int m_UseInstancing = 0;

		internal int m_UseDensityScaling = 0;

		internal float m_AlignToGround = 0f;

		internal float m_PositionJitter = 0f;

		internal float m_TargetCoverage = 1f;

		public override bool Equals(object obj)
		{
			return Equals(obj as DetailPrototype);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		private bool Equals(DetailPrototype other)
		{
			if (other == null)
			{
				return false;
			}
			if (other == this)
			{
				return true;
			}
			if (GetType() != other.GetType())
			{
				return false;
			}
			return m_Prototype == other.m_Prototype && m_PrototypeTexture == other.m_PrototypeTexture && m_HealthyColor == other.m_HealthyColor && m_DryColor == other.m_DryColor && m_MinWidth == other.m_MinWidth && m_MaxWidth == other.m_MaxWidth && m_MinHeight == other.m_MinHeight && m_MaxHeight == other.m_MaxHeight && m_NoiseSeed == other.m_NoiseSeed && m_NoiseSpread == other.m_NoiseSpread && m_Density == other.m_Density && m_HoleEdgePadding == other.m_HoleEdgePadding && m_RenderMode == other.m_RenderMode && m_UsePrototypeMesh == other.m_UsePrototypeMesh && m_UseInstancing == other.m_UseInstancing && m_TargetCoverage == other.m_TargetCoverage && m_UseDensityScaling == other.m_UseDensityScaling;
		}
	}
}
