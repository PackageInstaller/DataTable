using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;

namespace Lens.Gameplay.Modules.Azur;

public sealed class WorldAreaUnitField : ICollisionField, ICollisionComponent, IHandles, ISDF, ISDF<float3>
{
	public AreaCheckInfo OwnerInfo;

	private AreaCheckWorldAreaUnitCfg m_AreaCheck;

	public ECollisionMask kMask => ECollisionMask.WorldAreaUnit;

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public WorldAreaUnitField(AreaCheckWorldAreaUnitCfg areaCheck)
	{
		m_AreaCheck = areaCheck;
		if (m_AreaCheck != null)
		{
			((ICollisionField)this).UpdateField((ISDF)this, m_AreaCheck.GetBoundsGBox());
		}
	}

	public float SDF(float3 p)
	{
		if (m_AreaCheck == null)
		{
			return 1f;
		}
		if (!m_AreaCheck.UpdateCheckIn_thread(p))
		{
			return 1f;
		}
		return -1f;
	}
}
