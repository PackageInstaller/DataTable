using Azur.Gameplay.Core.Pool;
using NativeTrees;

namespace Lens.Gameplay.Modules.Azur;

public class AOICalcData : ICacheAble
{
	public int sId;

	public bool isPosChanged;

	public bool isVisible;

	public float dist2D;

	public float dist3D;

	public EAOICalcType calcType;

	public bool ignorePlayerRange;

	public bool ignoreHeight;

	public int heightDist;

	public bool isAlways;

	public EAOILevel aoiLevel = EAOILevel.None;

	public EAOIExcludeType excludeType;

	public int excludeId;

	public float camDist2D;

	public float camDist3D;

	public int parentId;

	public bool inViewCone;

	public float viewAngleDeg;

	public bool slientPosChanged;

	private AABB2D m_Bounds;

	public AABB2D Bounds
	{
		get
		{
			return m_Bounds;
		}
		set
		{
			m_Bounds = value;
		}
	}

	public bool cacheFlag { get; set; }

	public void SetIgnoreHeight(bool iHeight)
	{
		ignoreHeight = iHeight;
	}

	public void SetHeightDist(int dist)
	{
		heightDist = dist;
	}

	public void Init(AOIItemBase itemBase)
	{
		sId = itemBase.GetSID();
		m_Bounds = itemBase.GetBounds();
		isPosChanged = itemBase.IsPosChangeItem();
		ignorePlayerRange = AOIHelper.IsItemIgnorePlayerRange(itemBase);
		calcType = AOIHelper.GetAOICalcType(itemBase);
		ignoreHeight = itemBase.IgnoreHeight();
		heightDist = itemBase.GetHeightDist();
		isAlways = itemBase.GetBaseInfo().isAlways;
		excludeType = AOIHelper.GetExcludeType(itemBase);
		excludeId = AOIHelper.GetExcludeId(itemBase);
		slientPosChanged = itemBase.GetSlientPosChange();
		parentId = itemBase.GetParentId();
	}

	public void Init(int aoiId, AABB2D b, bool iPosChange = false, bool iPlayerRange = false, EAOICalcType cType = EAOICalcType.Rect, bool iHeight = false, int hDist = 0, bool isAlways = false, bool slientPosChange = false, int parentId = 0)
	{
		sId = aoiId;
		m_Bounds = b;
		isPosChanged = iPosChange;
		ignorePlayerRange = iPlayerRange;
		calcType = cType;
		ignoreHeight = iHeight;
		heightDist = hDist;
		this.isAlways = isAlways;
		slientPosChanged = slientPosChange;
		this.parentId = parentId;
	}

	public void Reset2Cache()
	{
		sId = 0;
		isPosChanged = false;
		isVisible = false;
		dist2D = 0f;
		dist3D = 0f;
		m_Bounds = default;
		calcType = EAOICalcType.None;
		ignorePlayerRange = false;
		ignoreHeight = false;
		heightDist = 0;
		aoiLevel = EAOILevel.None;
		isAlways = false;
		inViewCone = false;
		viewAngleDeg = 0f;
		excludeType = EAOIExcludeType.None;
		excludeId = 0;
		camDist2D = 0f;
		camDist3D = 0f;
		slientPosChanged = false;
		parentId = 0;
	}
}
